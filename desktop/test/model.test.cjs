const test=require('node:test')
const assert=require('node:assert/strict')
const {placement,savedPlacement,partition,proxyConfig,web}=require('../app/model.cjs')
const primary={id:1,workArea:{x:0,y:28,width:1440,height:872}}
const external={id:2,workArea:{x:-1080,y:0,width:1080,height:1920}}
test('negative display origin and window position',()=>{
  const b={x:-1043,y:258,width:469,height:824}
  assert.deepEqual(placement(savedPlacement(b,external),[primary,external],primary),b)
})
test('unplugged display, taskbar and corrupt bounds',()=>{
  const b=placement({screen:'2',width:2000,height:6000},[primary],primary)
  assert.deepEqual(b,{x:0,y:28,width:1440,height:872})
  assert.deepEqual(placement({screen:'1',top:-5,left:9999},[primary],primary),{x:1046,y:28,width:394,height:780})
})
test('six persistent profiles, no direct fallback in SOCKS mode',()=>{
  const keys=[0,1,2].flatMap(i=>[partition(i,true),partition(i,false)])
  assert.equal(new Set(keys).size,6)
  assert.ok(keys.every(k=>k.startsWith('persist:')))
  assert.equal(proxyConfig(true).proxyRules,'socks5://127.0.0.1:10808')
  assert.deepEqual(proxyConfig(false),{mode:'system'})
})
test('web views reject local files and non-HTTPS navigation',()=>{
  for(const s of ['javascript:1','file:///tmp/','data:text/plain,x','http://example.org','custom://start','about:blank'])assert.equal(web(s),false)
  assert.ok(web('https://www.tiktok.com/'))
})
