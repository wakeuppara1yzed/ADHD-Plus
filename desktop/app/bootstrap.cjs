'use strict'
const {app,Menu}=require('electron')
const {start}=require('./main.cjs')
const check=process.argv.includes('--adhd-check-startup')
app.name='ADHD+'
if(check){
  const fs=require('node:fs'),path=require('node:path')
  app.setPath('userData',fs.mkdtempSync(path.join(app.getPath('temp'),'adhd-test-')))
  setTimeout(()=>app.exit(1),25000)
}
if(!app.requestSingleInstanceLock())app.quit()
else {
  let win
  app.on('second-instance',()=>{if(win&&!win.isDestroyed()){if(win.isMinimized())win.restore();win.show();win.focus()}})
  app.whenReady().then(()=>{
    Menu.setApplicationMenu(process.platform==='darwin'?Menu.buildFromTemplate([{role:'appMenu'},{role:'editMenu'},{role:'windowMenu'}]):null)
    win=start(undefined,app.isPackaged&&!check).win
    if(check)win.webContents.once('did-finish-load',async()=>{
      const ok=await win.webContents.executeJavaScript(`new Promise(resolve=>{
        const timer=setInterval(()=>{
          if(document.querySelectorAll('#cards button').length===3 && document.querySelectorAll('#languages button').length===12){
            clearInterval(timer);resolve(true)
          }
        },80)
      })`)
      console.log('Packaged startup',process.platform,process.arch,ok)
      app.exit(ok?0:1)
    })
  })
  app.on('window-all-closed',()=>app.quit())
}
