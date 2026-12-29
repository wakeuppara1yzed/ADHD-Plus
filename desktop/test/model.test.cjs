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

const {newer,filename,verifiedHash}=require('../app/update.cjs')
test('only newer numeric releases qualify',()=>{
  assert.equal(newer('0.10.0','0.9.9'),true)
  for(const tag of ['0.7.0','0.6.1','0.8.0-rc','0.08.0','../2.0.0','0.8.0/'])
    assert.equal(newer(tag,'0.7.0'),false)
})
test('updates use the exact platform package',()=>{
  assert.equal(filename('0.7.0','darwin','x64'),'ADHD-Plus-0.7.0-macOS-Intel.zip')
  assert.equal(filename('0.7.0','darwin','arm64'),'ADHD-Plus-0.7.0-macOS-Apple-Silicon.zip')
  assert.equal(filename('0.7.0','linux','x64',true),'adhd-plus-0.7.0-1-x86_64.pkg.tar.zst')
  assert.equal(filename('0.7.0','linux','x64',false),'adhd-plus_0.7.0_amd64.deb')
  assert.equal(filename('0.7.0','linux','arm64'),undefined)
})
test('reject unsigned checksums',()=>{
  assert.throws(()=>verifiedHash(Buffer.from('0'.repeat(64)+'  sample'),Buffer.alloc(384),'sample'),/Signature/)
})
