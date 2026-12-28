'use strict'
const feeds = [
  ['Reels', 'Instagram', 'https://www.instagram.com/reels/'],
  ['TikTok', 'ForYou', 'https://www.tiktok.com/foryou'],
  ['Shorts', 'YouTube', 'https://www.youtube.com/shorts']
]
const clamp = (n,lo,hi) => Math.min(hi,Math.max(lo,n))
function placement(saved, displays, primary) {
  const match = displays.find(d=>String(d.id)===saved?.screen)
  const {workArea:a} = match || primary
  const h = Math.min(780,a.height-26)
  const w = Math.min(394,Math.max(326,Math.floor(h*.535)))
  const width = clamp(Number.isSafeInteger(saved?.width)?saved.width:w,318,a.width)
  const height = clamp(Number.isSafeInteger(saved?.height)?saved.height:h,484,a.height)
  const x = match && Number.isSafeInteger(saved.left)?saved.left:Math.round((a.width-width)/2)
  const y = match && Number.isSafeInteger(saved.top)?saved.top:Math.round((a.height-height)/2)
  return {x:a.x+clamp(x,0,a.width-width),y:a.y+clamp(y,0,a.height-height),width,height}
}
function savedPlacement(bounds,display) {
  return {screen:String(display.id),left:bounds.x-display.workArea.x,top:bounds.y-display.workArea.y,
    width:bounds.width,height:bounds.height}
}
function web(url) {
  try {return new URL(url).protocol==='https:'} catch {return false}
}
function partition(i,proxy) {return 'persist:feed-'+i+'-'+(proxy?'socks':'system')}
function proxyConfig(proxy) {
  return proxy?{mode:'fixed_servers',proxyRules:'socks5://127.0.0.1:10808'}:{mode:'system'}
}
module.exports={feeds,placement,savedPlacement,web,partition,proxyConfig}
