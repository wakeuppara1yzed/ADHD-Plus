'use strict'
const {app,screen,BrowserWindow,WebContentsView,ipcMain,session,Menu}=require('electron')
const fs=require('node:fs')
const path=require('node:path')
const {pathToFileURL}=require('node:url')
const {feeds,placement,savedPlacement,web,partition,proxyConfig}=require('./model.cjs')
const local=path.join(__dirname,'index.html')
const mac=process.platform==='darwin'
const sandbox={sandbox:true,contextIsolation:true,nodeIntegration:false,webSecurity:true,webviewTag:false}
const here=file=>path.join(__dirname,file)
function configureSession(ses,proxy){
  ses.setPermissionRequestHandler((_wc,_perm,done)=>done(false))
  ses.setPermissionCheckHandler(()=>false)
  ses.on('will-download',event=>event.preventDefault())
  return ses.setProxy(proxyConfig(proxy))
}
function secureSite(wc){
  wc.on('will-navigate',(e,url)=>{if(!web(url))e.preventDefault()})
  wc.on('will-redirect',(e,url,_inPlace,top)=>{if(top&&!web(url))e.preventDefault()})
  wc.on('content-bounds-updated',e=>e.preventDefault())
}
function start(testPage,checkUpdates=false){
  const settings=path.join(app.getPath('userData'),'settings.json')
  let prefs={}
  try{prefs=JSON.parse(fs.readFileSync(settings,'utf8'))||{}}catch{}
  const lang=JSON.parse(fs.readFileSync(here('languages.json'),'utf8'))
  let language=Object.hasOwn(lang,prefs.language)?prefs.language:app.getLocale().split('-')[0]
  if(!Object.hasOwn(lang,language))language='en'
  let proxy=prefs.proxy===true
  const win=new BrowserWindow({...placement(prefs.bounds,screen.getAllDisplays(),screen.getPrimaryDisplay()),
    title:'ADHD+',frame:false,show:false,backgroundColor:'#0f1014',icon:here('icon.png'),
    minWidth:318,minHeight:484,autoHideMenuBar:true,fullscreenable:false,
    webPreferences:{...sandbox,preload:here('preload.cjs')}})
  const contents=win.webContents
  let readVersion=prefs.readVersion,progress=null
  let current=-1,ready=false,quitting=false,saveTimer
  let unlocked=prefs.unlocked===true,single=null
  const tabs=new Map(),popups=new Set()
  const mainFrame=e=>e.sender===contents && e.senderFrame===contents.mainFrame && contents.getURL()===pathToFileURL(local).href
  function save(){
    clearTimeout(saveTimer)
    if(win.isDestroyed())return
    const rect=single||win.getNormalBounds()
    const bounds=savedPlacement(rect,screen.getDisplayMatching(rect))
    try{
      fs.writeFileSync(settings+'.tmp',JSON.stringify({language,proxy,bounds,unlocked,readVersion}),{mode:0o600})
      fs.renameSync(settings+'.tmp',settings)
    }catch(err){console.error('Could not save preferences',err.code)}
  }
  function report(){
    if(!ready||quitting||contents.isDestroyed())return
    const tab=tabs.get(current)
    contents.send('state',{language,labels:lang[language],languages:Object.entries(lang).map(([code,l])=>[code,l.Name]),
      unread:readVersion!==app.getVersion(),progress,current,proxy,unlocked,triple:!!single,statuses:feeds.map((_,i)=>tabs.get(i)?.status),pinned:win.isAlwaysOnTop(),status:tab?.status,version:app.getVersion()})
  }
  function layout(){
    const [width,height]=win.getContentSize()
    for(const tab of tabs.values()){
      const edge=i=>Math.floor((width-4)*i/3)
      const x=single?edge(tab.index):0,end=single?edge(tab.index+1):width-4
      tab.view.setBounds({x:x+4,y:93,width:Math.max(1,end-x-4),height:Math.max(1,height-98)})
    }
  }
  function visibility(tab,show){
    const wc=tab.view.webContents
    if(wc.isDestroyed())return
    tab.view.setVisible(show && tab.status==='ok')
    wc.setAudioMuted(!show)
    if(tab.loaded)wc.send('visibility',show,show && !!single)
  }
  function refresh(tab){
    visibility(tab,(!!single||current===tab.index)&&!win.isMinimized())
    report()
  }
  function key(e,k){
    if(progress)return
    if(k.type!=='keyDown'||k.isAutoRepeat)return
    let dest
    if(k.alt && /^Digit[123]$/.test(k.code))dest=Number(k.code.slice(-1))-1
    if(k.alt && k.code==='Home')dest=-1
    if(dest!==undefined){e.preventDefault();select(dest)}
    if(k.code==='F5' && current>=0){e.preventDefault();reload()}
  }
  function create(index){
    const ses=session.fromPartition(partition(index,proxy))
    const view=new WebContentsView({webPreferences:{...sandbox,session:ses,preload:here('media.cjs'),
      autoplayPolicy:'no-user-gesture-required',disableDialogs:true}})
    const tab={view,index,status:'loading',loaded:false,session:ses}
    const wc=view.webContents
    tabs.set(index,tab)
    view.setBackgroundColor('#0f1014')
    win.contentView.addChildView(view)
    view.setVisible(false)
    layout()
    secureSite(wc)
    wc.on('before-input-event',key)
    wc.setWindowOpenHandler(({url})=>{
      if(!web(url)||popups.size>=3)return {action:'deny'}
      return {action:'allow',overrideBrowserWindowOptions:{parent:win,width:540,height:720,
        frame:true,autoHideMenuBar:true,webPreferences:{...sandbox,session:ses,preload:undefined}}}
    })
    wc.on('did-create-window',popup=>{
      popups.add(popup)
      secureSite(popup.webContents)
      popup.webContents.setWindowOpenHandler(()=>({action:'deny'}))
      popup.on('closed',()=>popups.delete(popup))
    })
    const active=()=>tabs.get(index)===tab && !quitting && !wc.isDestroyed()
    const error=()=>{if(active()){tab.status='error';tab.loaded=false;refresh(tab)}}
    wc.on('did-fail-load',(_,code,_description,_url,top)=>{if(top&&code!==-3)error()})
    wc.on('render-process-gone',error)
    wc.on('dom-ready',()=>{
      if(!active()||tab.status==='error')return
      tab.loaded=true;tab.status='ok';refresh(tab)
    })
    wc.on('did-start-navigation',(_e,_url,inPlace,top)=>{if(top&&!inPlace)tab.loaded=false})
    wc.on('destroyed',()=>{if(tabs.get(index)===tab){tabs.delete(index);report()}})
    tab.load=async()=>{
      tab.status='loading';tab.loaded=false;refresh(tab)
      try{
        await configureSession(ses,proxy)
        if(active())await wc.loadURL(testPage||feeds[index][2])
      }catch(err){if(err.code!=='ERR_ABORTED')error()}
    }
    void tab.load()
    return tab
  }
  function toggleTriple(){
    if(!unlocked)return
    if(single){
      const bounds=single
      single=null
      for(const tab of tabs.values())if(tab.index!==current)visibility(tab,false)
      win.setBounds(bounds)
    }else{
      if(win.isMaximized())win.unmaximize()
      single=win.getNormalBounds()
      const area=screen.getDisplayMatching(single).workArea
      const width=Math.min(area.width,single.width*3)
      const x=Math.max(area.x,Math.min(area.x+area.width-width,single.x-Math.floor((width-single.width)/2)))
      win.setBounds({...single,x,width})
      if(current<0)current=0
      feeds.forEach((_,i)=>refresh(tabs.get(i)||create(i)))
    }
    layout();select(current)
  }
  function select(index){
    if(!Number.isInteger(index)||index< -1||index>=feeds.length||quitting)return
    if(index===-1 && single)toggleTriple()
    if(!single && index!==current && tabs.has(current))visibility(tabs.get(current),false)
    current=index
    if(index>=0){
      const tab=tabs.get(index)||create(index)
      refresh(tab)
      if(tab.loaded)tab.view.webContents.focus()
    }else{contents.focus();report()}
  }
  function reload(){
    const tab=tabs.get(current)
    if(!tab){if(current>=0)select(current);return}
    if(tab.status==='ok')tab.view.webContents.reload()
    else void tab.load()
  }
  function clear(){
    for(const p of popups)if(!p.isDestroyed())p.destroy()
    for(const [i,t] of tabs){
      tabs.delete(i)
      t.session.flushStorageData()
      win.contentView.removeChildView(t.view)
      if(!t.view.webContents.isDestroyed())t.view.webContents.close()
    }
  }
  const route=(_e,cmd,arg)=>{
    if(!mainFrame(_e)||quitting)return
    if(progress&&!['ready','dismissUpdate','close','min'].includes(cmd))return
    switch(cmd){
      case 'dismissUpdate':
        if(progress?.stage==='UpdateError'){progress=null;report()}
        break
      case 'news':readVersion=app.getVersion();save();report();break
      case 'unlock':
        if(arg==='HESOYAM'){unlocked=true;save();report()}
        break
      case 'triple':toggleTriple();break
      case 'retry':
        if(single && Number.isInteger(arg) && arg>=0 && arg<feeds.length){
          select(arg);if(tabs.get(arg)?.status==='error')reload()
        }
        break
      case 'ready':ready=true;report();break
      case 'select':select(arg);break
      case 'back':{
        const h=tabs.get(current)?.view.webContents.navigationHistory
        if(h?.canGoBack())h.goBack();else select(-1)
        break
      }
      case 'reload':reload();break
      case 'language':
        if(typeof arg==='string' && Object.hasOwn(lang,arg)){language=arg;save();report()}
        break
      case 'proxy':
        if(current===-1 && typeof arg==='boolean' && arg!==proxy){clear();proxy=arg;save();report()}
        break
      case 'reset':{
        if(single)toggleTriple()
        if(win.isMaximized())win.unmaximize()
        const d=screen.getDisplayMatching(win.getBounds())
        const {left,top,screen:id}=savedPlacement(win.getBounds(),d)
        win.setBounds(placement({screen:id,left,top},[d],d))
        save();break
      }
      case 'pin':win.setAlwaysOnTop(!win.isAlwaysOnTop());report();break
      case 'min':win.minimize();break
      case 'close':win.close();break
    }
  }
  ipcMain.on('command',route)
  contents.setWindowOpenHandler(()=>({action:'deny'}))
  contents.on('will-navigate',e=>e.preventDefault())
  contents.on('before-input-event',key)
  win.on('resize',layout)
  for(const event of ['resize','move'])win.on(event,()=>{clearTimeout(saveTimer);saveTimer=setTimeout(save,300)})
  for(const event of ['minimize','restore'])win.on(event,()=>{for(const tab of tabs.values())refresh(tab)})
  win.on('close',e=>{
    if(progress?.stage==='Install'&&!quitting){e.preventDefault();return}
    quitting=true;save();ipcMain.off('command',route);clear()
  })
  win.once('ready-to-show',()=>{
    win.show()
    if(checkUpdates){
      const fetch=(url,options)=>require('electron').net.fetch(url,options)
      require('./update.cjs').update(app,fetch,value=>{
        if(quitting||win.isDestroyed())return false
        if(current!==-1)select(-1)
        progress=value;report()
        return true
      })
    }
  })
  app.once('before-quit',()=>{if(progress?.stage==='Install')progress=null})
  win.loadFile(local)
  return {win,tabs,select,save}
}
module.exports={start}
