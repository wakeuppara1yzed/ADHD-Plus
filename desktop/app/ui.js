'use strict'
const $=s=>document.querySelector(s)
const api=window.shellAPI,send=api.send
const names=['Reels','TikTok','Shorts']
let state,menu=$('#languages'),dialog=$('dialog'),lastLang
const node=(tag,text='')=>{
  const n=document.createElement(tag);n.textContent=text;return n
}
const logo=i=>{
  const el=node('img');el.alt='';el.src=i===3?'icon.png':'p'+i+'.png';el.draggable=false;return el
}
const labels={home:'Home',info:'Info',reset:'Reset',pin:'Pin',close:'Close',min:'Min',reload:'Reload',back:'Back',connection:'Settings',language:'Language',dismiss:'Close'}
function hideMenu(){
  menu.hidden=true;$('#language').setAttribute('aria-expanded','false')
}
function render(s){
  const t=s.labels
  state=s
  document.body.classList.toggle('feed',s.current>=0)
  document.documentElement.lang=s.language
  $('#language').textContent=s.language.toUpperCase()
  $('[data-action=pin]').classList.toggle('on',s.pinned)
  for(const b of document.querySelectorAll('button[data-action]')){
    const key=b.dataset.action
    if(!labels[key])continue
    b.title=t[key==='pin'&&s.pinned?'Unpin':labels[key]]
    b.setAttribute('aria-label',b.title)
  }
  $('#connection').textContent=s.proxy?'SOCKS5 · 127.0.0.1:10808':t.System
  if(s.language!==lastLang){
    lastLang=s.language
    document.querySelectorAll('[data-i]').forEach(n=>n.textContent=t[n.dataset.i])
    menu.replaceChildren()
    for(const [code,name] of s.languages){
      const b=node('button')
      b.append(node('small',code.toUpperCase()),node('bdi',name))
      b.classList.toggle('selected',code===s.language)
      b.onclick=()=>{hideMenu();send('language',code);$('#language').focus()}
      menu.append(b)
    }
    $('nav').replaceChildren();$('#cards').replaceChildren()
    names.forEach((name,i)=>{
      const b=node('button'),c=node('button'),text=node('span')
      b.append(logo(i),name)
      text.append(node('strong',name),node('small',['Instagram',t.ForYou,'YouTube'][i]))
      c.append(logo(i),text)
      b.onclick=c.onclick=()=>send('select',i)
      $('nav').append(b);$('#cards').append(c)
    })
  }
  if(s.current>=0)hideMenu()
  Array.from($('nav').children).forEach((b,i)=>b.classList.toggle('selected',i===s.current))
  const error=s.status==='error'||!s.status
  $('#notice').hidden=s.current<0 || s.status==='ok'
  if(!$('#notice').hidden){
    $('#notice img').src='p'+s.current+'.png'
    $('#notice h2').textContent=error?t.Failed:t.Opening+' '+names[s.current]+'…'
    $('#notice p').textContent=error&&s.proxy?'SOCKS5 · 127.0.0.1:10808':''
    $('#notice button').hidden=!error
  }
}
function modal(help){
  const t=state.labels
  $('dialog h2').textContent=help?t.Info:t.Settings
  $('#description').textContent=help?t.Help:(state.proxy?t.ProxyOff:t.ProxyOn)
  $('#keys').hidden=!help
  $('#keys').replaceChildren()
  if(help)[...names,t.Home].forEach((label,i)=>{
    const row=node('div'),spacer=node('span');spacer.className='spacer'
    row.append(logo(i),label,spacer,node('kbd','Alt'),'+',node('kbd',i===3?'Home':String(i+1)))
    $('#keys').append(row)
  })
  $('#note').textContent=t.Sites
  $('footer [data-action=dismiss]').textContent=help?t.Close:t.Cancel
  $('footer [data-action=dismiss]').classList.toggle('primary',help)
  $('[data-action=apply]').hidden=help
  for(const n of dialog.querySelectorAll('p,h2'))n.dir='auto'
  dialog.showModal()
  $('footer [data-action=dismiss]').focus()
}
document.addEventListener('click',e=>{
  const b=e.target.closest('button'),cmd=b?.dataset.action
  if(cmd!=='language')hideMenu()
  if(!cmd)return
  switch(cmd){
    case 'language':
      menu.hidden=!menu.hidden
      b.setAttribute('aria-expanded',String(!menu.hidden))
      break
    case 'info':case 'connection':modal(cmd==='info');break
    case 'dismiss':dialog.close();break
    case 'apply':dialog.close();send('proxy',!state.proxy);break
    case 'home':send('select',-1);break
    default:send(cmd)
  }
})
document.addEventListener('keydown',e=>{
  if(e.key==='Escape')hideMenu()
  if(!menu.hidden && ['ArrowDown','ArrowUp'].includes(e.key)){
    e.preventDefault()
    const pos=Array.from(menu.children).indexOf(document.activeElement)
    menu.children[(pos+(e.key==='ArrowDown'?1:-1)+menu.children.length)%menu.children.length].focus()
  }
})
let first,skipClick=false,delta=0,previous=0
for(const area of [$('nav'),$('#home')]){
  area.onpointerdown=e=>{if(e.button===0)first={x:e.clientX,y:e.clientY}}
  area.onpointercancel=()=>{first=null}
  area.addEventListener('click',e=>{if(skipClick){e.stopImmediatePropagation();skipClick=false}},true)
  area.onpointerup=e=>{
    if(!first)return
    const dx=e.clientX-first.x,dy=e.clientY-first.y;first=null
    if(Math.abs(dx)>48&&Math.abs(dx)>Math.abs(dy)*1.5){
      skipClick=true;setTimeout(()=>{skipClick=false},180);send('step',dx<0?1:-1)
    }
  }
  area.onwheel=e=>{
    const d=e.shiftKey?e.deltaY:e.deltaX
    if(!d)return
    if(Date.now()-previous>220)delta=0
    previous=Date.now();delta+=d
    if(Math.abs(delta)>65){send('step',Math.sign(delta));delta=0}
  }
}
api.observe(render)
send('ready')
