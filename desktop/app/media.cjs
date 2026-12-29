// This isolated preload has no page-facing API. It only handles media playback.
const {ipcRenderer}=require('electron')
if(process.isMainFrame){
  let hidden=false, resume=new Map()
  let multiple=false,timer
  function startVisible(){
    let tries=0,busy=false
    const attempt=()=>{
      if(++tries>60){clearInterval(timer);return}
      if(busy)return
      let best,area=0
      for(const v of document.querySelectorAll('video')){
        const r=v.getBoundingClientRect()
        const a=Math.max(0,Math.min(innerWidth,r.right)-Math.max(0,r.left))*
          Math.max(0,Math.min(innerHeight,r.bottom)-Math.max(0,r.top))
        if(a>area && v.readyState>=1 && getComputedStyle(v).visibility!=='hidden'){
          area=a;best=v
        }
      }
      if(!best)return
      if(!best.paused){clearInterval(timer);return}
      busy=true
      best.play().then(()=>clearInterval(id),()=>{busy=false})
    }
    const id=timer=setInterval(attempt,200)
    attempt()
  }
  function stop(media){
    if(media instanceof HTMLMediaElement && !media.paused && !media.ended){
      if(!resume.has(media))resume.set(media,media.currentSrc)
      media.pause()
    }
  }
  document.addEventListener('play',e=>{if(hidden)stop(e.target)},true)
  ipcRenderer.on('visibility',(_,value,all)=>{
    if(!all)clearInterval(timer)
    hidden=!value
    if(hidden)document.querySelectorAll('video,audio').forEach(stop)
    else {
      for(const [media,src] of resume){
        if(media.isConnected && media.currentSrc===src && media.paused)media.play().catch(()=>{})
      }
      resume.clear()
      if(all&&!multiple)startVisible()
    }
    multiple=all
  })
}
