'use strict'
const fs=require('node:fs'),path=require('node:path'),os=require('node:os')
const crypto=require('node:crypto')
const exec=require('node:util').promisify(require('node:child_process').execFile)
const repo='wakeuppara1yzed/ADHD-Plus'
const version=/^(0|[1-9]\d{0,6})\.(0|[1-9]\d{0,6})\.(0|[1-9]\d{0,6})$/
function newer(a,b){
  if(!version.test(a)||!version.test(b))return false
  const x=a.split('.'),y=b.split('.')
  for(let i=0;i<3;i++)if(+x[i]!==+y[i])return +x[i]>+y[i]
  return false
}
function filename(v,platform,arch,archLinux){
  if(platform==='darwin'&&['arm64','x64'].includes(arch))
    return 'ADHD-Plus-'+v+'-macOS-'+(arch==='arm64'?'Apple-Silicon':'Intel')+'.zip'
  if(platform==='linux'&&arch==='x64')return archLinux?'adhd-plus-'+v+'-1-x86_64.pkg.tar.zst':'adhd-plus_'+v+'_amd64.deb'
}
function verifiedHash(data,sig,name){
  const n=Buffer.from(fs.readFileSync(path.join(__dirname,'update-key.txt'),'utf8'),'base64').toString('base64url')
  const key=crypto.createPublicKey({format:'jwk',key:{kty:'RSA',n,e:'AQAB'}})
  if(!crypto.verify('sha256',data,key,sig))throw Error('Signature')
  const lines=data.toString('utf8').split(/\r?\n/).filter(s=>s.slice(64)==='  '+name)
  if(lines.length!==1||!/^[a-f0-9]{64}  /.test(lines[0]))throw Error('Checksum')
  return lines[0].slice(0,64)
}
async function download(fetch,url,limit,onChunk,timeout){
  const res=await fetch(url,{signal:AbortSignal.timeout(timeout),credentials:'omit',cache:'no-store',headers:{'User-Agent':'ADHD-Plus-Updater'}})
  if(!res.ok||!res.url.startsWith('https://'))throw Error('HTTP '+res.status)
  let size=0
  for await(const chunk of res.body){
    size+=chunk.length
    if(size>limit)throw Error('Size')
    await onChunk(chunk,size)
  }
  return size
}
async function bytes(fetch,url,limit){
  const chunks=[]
  await download(fetch,url,limit,c=>chunks.push(c),7000)
  return Buffer.concat(chunks)
}
async function replaceMac(file){
  const current=path.resolve(process.resourcesPath,'../..')
  if(path.basename(current)!=='ADHD+.app'||current.includes('/AppTranslocation/'))throw Error('Move ADHD+.app to Applications')
  const dir=fs.mkdtempSync(path.join(path.dirname(current),'.adhd-update-'))
  const next=path.join(dir,'ADHD+.app'),previous=path.join(dir,'previous.app')
  try{
    await exec('/usr/bin/ditto',['-x','-k',file,dir])
    await exec('/usr/bin/codesign',['--verify','--deep','--strict',next])
    fs.renameSync(current,previous)
    try{fs.renameSync(next,current)}catch(e){fs.renameSync(previous,current);throw e}
  }finally{
    if(fs.existsSync(current))await fs.promises.rm(dir,{recursive:true,force:true}).catch(()=>{})
  }
}
async function update(app,fetch,notify){
  let dir,announced=false,installing=false
  const archLinux=fs.existsSync('/etc/arch-release')
  const current=app.getVersion()
  try{
    const list=JSON.parse((await bytes(fetch,'https://api.github.com/repos/'+repo+'/releases?per_page=20',2097152)).toString())
    let v=current,asset
    for(const release of list){
      if(release.draft||!release.tag_name.startsWith('v'))continue
      const tag=release.tag_name.slice(1)
      if(!newer(tag,v))continue
      const name=filename(tag,process.platform,process.arch,archLinux)
      const candidate=release.assets.find(a=>a.name===name)
      if(candidate&&['SHA256SUMS.txt','SHA256SUMS.txt.sig'].every(f=>release.assets.some(a=>a.name===f))){
        v=tag;asset=candidate
      }
    }
    if(!asset||!Number.isSafeInteger(asset.size)||asset.size<1||asset.size>536870912)return
    const base='https://github.com/'+repo+'/releases/download/v'+v+'/'
    const [data,sig]=await Promise.all([bytes(fetch,base+'SHA256SUMS.txt',65536),bytes(fetch,base+'SHA256SUMS.txt.sig',1024)])
    const expected=verifiedHash(data,sig,asset.name)
    if(!notify({stage:'Download',v,percent:0}))return
    announced=true
    dir=fs.mkdtempSync(path.join(os.tmpdir(),'adhd-plus-'))
    const file=path.join(dir,asset.name),hash=crypto.createHash('sha256')
    const fd=await fs.promises.open(file,'wx',0o600)
    const start=Date.now()
    let last=0,count
    try{
      count=await download(fetch,base+asset.name,asset.size,async(chunk,total)=>{
        hash.update(chunk)
        await fd.writeFile(chunk)
        const now=Date.now()
        if(now-last>180||total===asset.size){
          last=now
          const seconds=Math.ceil((asset.size-total)*(now-start)/total/1000)
          if(!notify({stage:'Download',v,percent:Math.floor(total*100/asset.size),seconds}))throw Error('Closed')
        }
      },900000)
    }finally{await fd.close()}
    if(count!==asset.size||hash.digest('hex')!==expected)throw Error('Integrity')
    if(!notify({stage:'Install',v,percent:100}))return
    installing=true
    if(process.platform==='darwin')await replaceMac(file)
    else await exec('/usr/bin/pkexec',archLinux?['/usr/bin/pacman','-U','--noconfirm',file]:['/usr/bin/dpkg','-i',file])
    app.relaunch()
    app.quit()
  }catch(err){
    console.warn('Update failed',err.code||err.name)
    if(announced)notify({stage:'UpdateError',installing})
  }finally{
    if(dir)await fs.promises.rm(dir,{recursive:true,force:true}).catch(()=>{})
  }
}
module.exports={update,newer,filename,verifiedHash}
