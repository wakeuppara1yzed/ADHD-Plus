// This isolated preload has no page-facing API. It only handles media and gestures.
const {ipcRenderer}=require('electron')
if(process.isMainFrame){
  let hidden=false, resume=new Map(), first
  function stop(media){
    if(media instanceof HTMLMediaElement && !media.paused && !media.ended){
      if(!resume.has(media))resume.set(media,media.currentSrc)
      media.pause()
    }
  }
  document.addEventListener('play',e=>{if(hidden)stop(e.target)},true)
  ipcRenderer.on('visibility',(_,value)=>{
    hidden=!value
    if(hidden)document.querySelectorAll('video,audio').forEach(stop)
    else {
      for(const [media,src] of resume){
        if(media.isConnected && media.currentSrc===src && media.paused)media.play().catch(()=>{})
      }
      resume.clear()
    }
  })
  document.addEventListener('pointerdown',e=>{
    first=e.isTrusted && e.button===0 && e.isPrimary && !e.target.closest?.('input,textarea,button,select,[contenteditable=true],[role=slider]')?
      {x:e.clientX,y:e.clientY,id:e.pointerId}:null
  },true)
  document.addEventListener('pointerup',e=>{
    const f=first
    first=null
    if(!e.isTrusted||!f||f.id!==e.pointerId)return
    const dx=e.clientX-f.x
    if(Math.abs(dx)>70 && Math.abs(dx)>Math.abs(e.clientY-f.y)*1.6)ipcRenderer.send('step',dx<0?1:-1)
  },true)
  document.addEventListener('pointercancel',()=>{first=null},true)
}
