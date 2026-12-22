// Run with Node from this folder to validate the brief and create a portable copy.
const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict')
const read=name=>fs.readFileSync(name,'utf8')
const src=['catalog.js','farms.js','art.js','brief.js']
const data=vm.runInNewContext(read(src[0])+'\n'+read(src[1])+'\n'+read(src[2])+'\n({methods,studies,buffs,plants,crops,devices,blockGroups,prep,dishes,expand,grow,reward,meal,installView,specimen,crewPlan,pumpCount,origins,totals,orderPlan,cultivation,profiles})')
const {plants,crops,devices,prep,dishes,expand,grow,reward,meal,installView,specimen}=data
const checkSvg=s=>assert.ok(s.startsWith('<svg')&&!/NaN|undefined|Infinity/.test(s))
const used=new Set()
for(const d of dishes){
 checkSvg(meal(d))
 const {raw,steps}=expand(d.parts)
 for(const k in raw){assert.ok(crops[k]||k==='ice');used.add(k)}
 for(const s of steps)used.add(s.key)
 for(let i=0;i<5;i++)assert.ok(reward(d,i).pct>0&&reward(d,i).mins>0)
}
for(const k of [...Object.keys(crops),...Object.keys(prep)])assert.ok(used.has(k),k)
assert.equal(Object.keys(data.buffs).length,32)
for(const [name,[,base,group,rule,master]] of Object.entries(data.buffs)){
 const choices=dishes.filter(d=>d.buff===name)
 assert.equal(choices.length,5,name)
 assert.ok(rule && group && base<master && master<=40)
 for(const dish of choices)assert.equal(reward(dish,4,5).pct,Math.min(master*1.25,dish.type.cap))
}
assert.equal(dishes.filter(d=>data.buffs[d.buff][2]==='Combat').length,30)
const plates={}
const {studies}=data
assert.equal(devices.length,25)
const guideGroups=Array.from(data.blockGroups,([name,,indices])=>[
 name,Array.from(indices,i=>studies[devices[i][7]].replace(/-fit$/,''))
])
assert.deepEqual(guideGroups,require('./tools/sdk-catalog.cjs').groups,'Equipment guide must match the four G-menu groups')
for(const d of devices){
 const sizes=d[2].replace(/ m$/,'').split(' × ').map(Number)
 assert.equal(sizes.length,3,d[0])
 assert(sizes.every(x=>x>0&&Number.isInteger(x*2)),d[0]+' must use half-meter increments')
 if(studies[d[7]]){
  const name=studies[d[7]].replace(/-fit$/,'')
  const collider=JSON.parse(read('Mod/HaxHarvest/Assets/'+name+'/Geometry/'+name+'_collision.gltf')).accessors[0]
  const measured=[0,2,1].map(i=>collider.max[i]-collider.min[i])
  assert.deepEqual(sizes,measured,name+' dimensions in the brief must match the SDK collision mesh')
  continue
 }
 const img=fs.readFileSync('plates/'+d[7]+'.webp')
 assert.equal(img.toString('ascii',8,12),'WEBP')
 plates[d[7]]='data:image/webp;base64,'+img.toString('base64')
}
for(let face=0;face<6;face++)for(let turn=0;turn<4;turn++){
 checkSvg(installView(face,turn,1))
 for(const g of [0,.1,.11,.3,.6,1,1.5,2]){
  for(const c of plants)for(const kind of ['Flow','Pod']){
   const result=grow(c,g,kind,face,turn)
   assert.deepEqual(result,grow(c,g,kind))
   if(kind==='Pod')assert.deepEqual({...result,capacity:4},{...grow(c,g,'Flow',face,turn)})
  }
 }
 assert.equal(!grow(crops.wheat,1,'Bed',face,turn).reason,face===0)
 assert.equal(grow(crops.tomato,1,'auto',face,turn).type,face?'Flow':'Bed')
}
for(const c of plants){
 for(let i=0;i<5;i++)checkSvg(specimen(c,i))
 for(const g of [0,.1,.11,.29,.3,.38,.6,.7,1,1.3,2])for(const h of ['auto','Bed','Flow','Dark']){
 const r=grow(c,g,h)
 assert.ok(r.reason||r.minutes>0&&r.ice>0&&r.energy>0)
 }
}
for(const sun of [0,25,50,75,100]){
 checkSvg(installView(0,0,1,true,sun))
 const w=grow(crops.wheat,1,'Bed',0,0,sun)
 assert.equal(w.minutes,sun?Math.ceil(2800/sun):null)
 assert.equal(w.energy,sun?.5*28/60:0)
 assert.equal(!!w.reason,!sun)
 assert.equal(grow(crops.tomato,1,'auto',0,0,sun).type,sun?'Bed':'Flow')
 for(const key of ['Flow','Pod','Dark'])for(const c of plants){
  assert.deepEqual(grow(c,1,key,0,0,sun),grow(c,1,key))
 }
}
assert.deepEqual([0,1,2,3,4].map(i=>reward(dishes[0],i).pct),[8,14,22,30,40])
assert.equal(reward(dishes[0],4).mins,43)
assert.equal(reward(dishes[0],4,5).pct,50)
assert.equal(reward(dishes[0],4,5).mins,45)
assert.deepEqual([0,.1,2,2.01,4].map(data.pumpCount),[0,1,1,2,2])
assert.equal(grow(crops.lettuce,0).minutes,12)
assert.equal(grow(crops.lettuce,0).ice,.75)
assert.ok(grow(crops.wheat,.29).reason&&grow(crops.sky,.11).reason)
assert.ok(!grow(crops.wheat,.3).reason&&!grow(crops.sky,.1).reason)
assert.equal(data.crewPlan(dishes[0],2,1,4).servings,2)
assert.equal(data.crewPlan(dishes[0],2,1,4).coverage,132)
assert.equal(data.crewPlan(dishes[0],2,1,1).coverage,0)
for (const [g,expected] of [[0,92],[1,77]]){
 const count=dishes.filter(d=>Object.keys(expand(d.parts).raw).every(k=>k==='ice'||!grow(crops[k],g).reason)).length
 assert.equal(count,expected)
}
assert.equal(plants.length,56)
assert.equal(dishes.length,160)
assert.equal(new Set(dishes.map(d=>d.name)).size,dishes.length)
assert.equal(new Set(dishes.map(d=>JSON.stringify(Object.entries(d.parts).sort()))).size,dishes.length)
assert.equal(new Set(plants.map(c=>c.id)).size,plants.length)
assert.deepEqual([...data.totals],[45,32,47,36])
const ranges={Ration:[20,35,10,20,180,720,20,.15],Fresh:[35,55,20,30,3,7,40,.5],Gourmet:[50,80,30,45,1,3,50,.8]}
for(const [tier,counts] of Object.entries({Ration:[17,0,15,0],Fresh:[28,32,32,0],Gourmet:[0,0,0,36]})){
 const list=dishes.filter(d=>d.tier===tier)
 assert.deepEqual(counts.map((_,i)=>list.filter(d=>data.origins[d.i]===i).length),counts)
 const [low,high,min,max,first,last,cap,kg]=ranges[tier]
 for(const d of list){
  assert.ok(d.food>=low&&d.food<=high&&d.days>=first&&d.days<=last&&d.type.kg===kg,d.name)
  for(let grade=1;grade<=5;grade++)for(let rank=0;rank<=4;rank++){
   const p=reward(d,rank,grade)
   assert.ok(p.pct<=cap&&p.mins>=min&&p.mins<=max,d.name)
  }
 }
}
const {cultivation,orderPlan}=data
assert.equal(cultivation(crops.oats,.38,'Bed',0,0,75,4).grade,5)
assert.equal(cultivation(crops.wheat,.38,'Bed',0,0,25,2).grade,1)
assert.equal(cultivation(crops.lettuce,0,'Pod',1,3,0,1).units,8)
assert.equal(cultivation(crops.lettuce,0,'Pod',0,0,0,3).ice,.563)
for(const d of dishes){
 for(const grade of [1,2,3,4,5])assert.ok(reward(d,4,grade).pct>reward(d,0,grade).pct)
 for(const kitchen of [0,1])for(const priority of [0,1,2,3])for(const strain of [0,1,2,3,4]){
  const a=orderPlan(d,6,{kitchen,priority,strain,profile:strain})
  assert.ok(a.viable&&a.grade>=1&&a.grade<=5&&a.ice>0&&a.energy>0&&a.arrival>0)
  for(const row of a.rows)assert.ok(row.spare>=0&&row.cells>=1&&row.minutes>0)
  if(data.origins[d.i]===3)assert.ok(a.cargo>0)
  if(priority===0)assert.equal(a.cargo===0,[0,kitchen+1].includes(data.origins[d.i]))
 }
}
const special=dishes[data.origins.indexOf(3)]
for(const water of [1,2,3])for(const c of plants){
 const a=cultivation(c,1,'auto',0,0,100,0,water)
 assert.ok(a.reason&&a.energy===0&&a.ice===0&&a.minutes===null)
}
for(const d of dishes){
 for(let g=1;g<=5;g++)for(let rank=1;rank<=4;rank++){
  const current=reward(d,rank,g),previous=reward(d,rank-1,g)
  assert.ok(current.pct>previous.pct&&current.pct<=50&&current.mins>previous.mins)
 }
 assert.ok(!orderPlan(d,1,{surfaceWater:1,orbitWater:1}).viable)
 for(const site of [0,1]){
  const p=orderPlan(d,1,{surfaceWater:site,orbitWater:1-site})
  assert.equal(p.viable,[0,site+1].includes(data.origins[d.i]))
  if(p.viable)assert.ok(p.farms[site].pumps>0&&p.farms[1-site].pumps===0)
 }
}
const lettuce=cultivation(crops.lettuce,0,'Pod',0,0,100,0)
assert.equal(lettuce.flow,.0625)
assert.equal(lettuce.energy,.83125)
for(const [freight,life] of [90,360,480].entries()){
 assert.ok(orderPlan(special,1,{freight,transit:life-1}).viable)
 assert.equal(orderPlan(special,1,{freight,transit:life}).grade,null)
}

for(const [key,name] of Object.entries(studies)){
 plates[key]='data:image/png;base64,'+fs.readFileSync('models/'+name+'.png').toString('base64')
}
for(const crop of ['lettuce','tomato','wheat','crop-atlas']){
 plates[crop]='data:image/png;base64,'+fs.readFileSync('botany/'+crop+'.png').toString('base64')
}
const html=read('index.html').replace('<link rel="stylesheet" href="field.css">',()=>'<style>'+read('field.css')+'</style>').replace(/<script src="(.*?)"><\/script>/g,(_,f)=>'<script>'+read(f).replace('/* embedded plates */{}',()=>JSON.stringify(plates))+'</script>')
assert.equal(html.match(/data:image\/(?:webp|png);base64/g).length,devices.length+4)
assert.doesNotMatch(html,/<script src=|<link rel="stylesheet"/)
// Share the same recipe identities and power curves with the standalone plugin.
const role=name=>name.replaceAll(' ','')
const rows=dishes.map(d=>`        new(${JSON.stringify(d.name)}, Benefit.${role(d.buff)}, ${d.food}, ${d.mins}, ${d.base}, ${d.master}, MealType.${d.tier}, ${d.days}, FarmOrigin.${['Either','Surface','Space','Both'][data.origins[d.i]]}),`)
const generated=`// Generated by build.cjs from catalog.js. See Catalog.g.cs for the playable products.
namespace HaxHarvest;
internal enum Benefit { None, ${Object.keys(data.buffs).map(role).join(', ')} }
internal static class Menu
{
    internal static readonly Recipe[] Dishes=[
${rows.join('\n')}
    ];
    internal static readonly Recipe Salad=Dishes.Single(d=>d.Name=="First harvest salad");
}
`
fs.writeFileSync('Plugin/Meals.g.cs',generated)
require('./compile-catalog.cjs')({read,plants,prep,dishes,methods:data.methods,data,role,assert,fs})
fs.mkdirSync('bin',{recursive:true})
const cases=[]
for(const d of dishes)for(let rank=0;rank<5;rank++)for(let grade=1;grade<=5;grade++){
 const result=reward(d,rank,grade)
 cases.push([d.i,[0,5,15,35,70][rank],grade,result.pct,Math.round(60*result.mins)].join('|'))
}
fs.writeFileSync('bin/meal-checks.txt',cases.join('\n'))
fs.writeFileSync('HaxHarvest.html',html)
console.log(plants.length*5+' crop stages, '+devices.length+' blocks and '+dishes.length+' dishes verified. Built HaxHarvest.html.')
