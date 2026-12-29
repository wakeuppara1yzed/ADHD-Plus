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
const labels={news:'News',home:'Home',info:'Info',reset:'Reset',pin:'Pin',close:'Close',min:'Min',reload:'Reload',back:'Back',connection:'Settings',language:'Language',dismiss:'Close'}
function hideMenu(){
  menu.hidden=true;$('#language').setAttribute('aria-expanded','false')
}
const entry=$('#entry'),input=$('#entry input')
const notices=names.map((_,i)=>i?$('#notices').appendChild($('.notice').cloneNode(true)):$('.notice'))
function submit(){
  send('unlock',input.value)
  entry.close()
}
$('#entry button').onclick=submit
input.onkeydown=e=>{if(e.key==='Enter'&&!e.isComposing)submit()}
entry.onclose=()=>{input.value=''}
function render(s){
  const t=s.labels
  state=s
  $('#news').hidden=!s.unread
  const panel=$('#update'),p=s.progress
  if(p){
    dialog.close();entry.close();$('#changes').close();hideMenu()
    $('#update strong').textContent='ADHD+ '+(p.v||'')
    $('#update p').textContent=t[p.stage]+(p.stage==='Download'?' · '+p.percent+'%':'')
    const fail=p.stage==='UpdateError'
    $('#update progress').hidden=fail
    $('#update progress').value=p.percent||0
    $('#eta').textContent=p.seconds>0?t.Remaining+' ≈ '+Math.floor(p.seconds/60)+':'+String(p.seconds%60).padStart(2,'0'):''
    $('#update button').hidden=!fail
    $('#update button').textContent=t.Close
    panel.oncancel=e=>{e.preventDefault();if(fail)send('dismissUpdate')}
    if(!panel.open)panel.showModal()
  }else panel.close()
  $('[data-action=triple]').hidden=!s.unlocked
  $('[data-action=triple]').setAttribute('aria-pressed',String(s.triple))
  document.body.classList.toggle('unlocked',s.unlocked)
  if(s.current>=0){dialog.close();entry.close()}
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
  notices.forEach((notice,i)=>{
    const status=s.statuses[i],error=status==='error'||!status
    notice.hidden=s.current<0||(!s.triple&&s.current!==i)
    if(notice.hidden)return
    notice.classList.toggle('loaded',status==='ok')
    notice.querySelector('img').src='p'+i+'.png'
    notice.querySelector('h2').textContent=error?t.Failed:t.Opening+' '+names[i]+'…'
    notice.querySelector('p').textContent=error&&s.proxy?'SOCKS5 · 127.0.0.1:10808':''
    const retry=notice.querySelector('button')
    retry.hidden=!error
    retry.onclick=e=>{e.stopPropagation();send(s.triple?'retry':'reload',i)}
  })
}
function modal(help){
  const t=state.labels
  $('dialog h2').textContent=help?t.Info:t.Settings
  if(help){
    const first=t.Info.split(/[ 与と]/u)[0],word=node('span',first)
    word.onclick=()=>{dialog.close();entry.showModal();input.focus()}
    $('dialog h2').replaceChildren(word,t.Info.slice(first.length))
  }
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
    case 'news':
      $('#changes strong').textContent=state.labels.News+' · '+state.version
      $('#changes p').textContent=state.labels.Changes
      $('#changes p').dir='auto'
      $('#changes button').textContent=state.labels.Close
      $('#changes button').onclick=()=>$('#changes').close()
      $('#changes').showModal()
      send('news')
      break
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
api.observe(render)
send('ready')
