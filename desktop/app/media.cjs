// This isolated preload has no page-facing API. It only handles media playback.
const {ipcRenderer}=require('electron')
if(process.isMainFrame){
  let hidden=false, resume=new Map()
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
}
