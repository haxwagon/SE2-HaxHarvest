// Reference menu classification assumes an upright, sunlit 1 g farm and a 0 g station.
// Kitchen water is available at either end. All other inputs must be grown or imported.
const originNames=['Either farm','Surface only','Orbit only','Both farms']
const rawCrops=d=>Object.entries(expand(d.parts).raw).filter(([k])=>k!=='ice')
function menuOrigin(d){
 const produce=rawCrops(d).map(([k])=>crops[k])
 return Number(produce.some(c=>grow(c,0).reason))+2*Number(produce.some(c=>grow(c,1).reason))
}
const origins=dishes.map(menuOrigin)
const totals=originNames.map((_,i)=>origins.filter(x=>x===i).length)
const grades=['Utility','Common','Standard','Choice','Exceptional']
const strains=['Stock','Yield','Early','Water saver','Nutrition']
const traits=[
 'Unmodified seed. Compare other strains against this harvest.',
 'Two extra units per harvest. Uses 20% more ice.',
 '20% less growing time. Lose one ingredient grade.',
 '25% less irrigation. Takes 15% more growing time.',
 'One higher ingredient grade. Gives up one produce unit per harvest.'
]
const upland=['oats','barley','radish','garlic']
const waterStates=['Connected','Port disconnected','Processor off','Out of water']
const waterFaults=['','No conveyor path. Connect a small port to the Ice processor','Circulation stopped. Restore power to the Ice processor','Water buffer empty. Supply ice to the processor above the protected reserve']
// One bidirectional conveyor path to a pump. Size for simultaneous active growth.
function pumpCount(kgPerMinute){return Math.ceil(kgPerMinute/2-1e-10)||0}
function cultivation(c,g,system,face,turn,sun,strain,water=0){
 if(water)return {reason:waterFaults[water],type:grow(c,g,system,face,turn,sun).type,minutes:null,ice:0,energy:0,flow:0,kw:0,units:0}
 const base=grow(c,g,system,face,turn,sun)
 if(base.reason)return base
 const garden=base.type==='Bed'
 let grade=3
 if(garden){
  const ideal=upland.includes(c.id)?g>=.3&&g<.7:g>=.7&&g<=1.3
  grade+=ideal?1:-1
  if(sun<=25)grade--
 }else if(base.type==='Dark'||g<=.1)grade++
 const active=Math.ceil(base.active*(strain===2?.8:strain===3?1.15:1))
 const minutes=garden?Math.ceil(active*100/sun):active
 const ice=+(base.ice*(strain===1?1.2:strain===3?.75:1)).toFixed(3)
 const units=c.yield+(strain===1?2:strain===4?-1:0)
 grade=Math.min(5,Math.max(1,grade+(strain===4?1:strain===2?-1:0)))
 const flow=ice/active
 return {...base,ice,active,minutes,units,grade,flow,energy:base.kw*active/60+ice*5/120}
}
const profiles=[
 ['Sunny plain',1,100],['Short days',1,50],['Highland moon',.38,75],['Polar valley',1,25],['Heavy world',1.5,75]
]
const freightModes=['Fresh','Chilled','Dried']
const priorities=['Least freight','Least ice','Least energy','Best grade']
function orderPlan(d,n,{profile=0,strain=0,kitchen=1,priority=0,transit=30,freight=0,surfaceWater=0,orbitWater=0}={}){
 const [,gravity,sun]=profiles[profile]
 const sites=[{name:'Surface',gravity,sun,water:surfaceWater},{name:'Orbit',gravity:0,sun:0,water:orbitWater}]
 const needed=rawCrops(d)
 const missing=needed.filter(([k])=>sites.every(s=>s.water||grow(crops[k],s.gravity,'auto',0,0,s.sun).reason))
 if(missing.length)return {blocked:missing.map(([k])=>label(k)),viable:false,grade:null,arrival:null,rows:[],farms:[],cargo:0,ice:0,energy:0}
 const rows=needed.map(([key,qty])=>{
  const c=crops[key],need=n*qty,choices=[]
  sites.forEach(({gravity,sun,water},site)=>{
   if(water)return
   for(const system of ['Bed','Flow','Dark']){
    const r=cultivation(c,gravity,system,0,0,sun,strain)
    if(r.reason)continue
    const cells=Math.ceil(need/r.units),ship=site!==kitchen
    const loss=ship&&freight===2?1:0
    const grade=Math.max(1,r.grade-loss)
    const mass=ship?need:0
    const ice=r.ice*cells,energy=r.energy*cells
    choices.push({key,need,site,ship,cells,grade,ice,energy,mass,flow:r.flow*cells,type:r.type,minutes:r.minutes,spare:r.units*cells-need})
   }
  })
  // All costs are separable per crop when we have room for concurrent cells.
  const score=a=>[a.mass,a.ice,a.energy,-a.grade*need][priority]
  return choices.sort((a,b)=>score(a)-score(b)||a.mass-b.mass||b.grade-a.grade||a.energy-b.energy)[0]
 })
 const total=(list,field)=>list.reduce((a,b)=>a+b[field],0)
 const raw=expand(d.parts).raw
 const galleyIce=(raw.ice||0)*n
 const cargo=total(rows,'mass'),shelf=[90,360,480][freight]
 const viable=!cargo||transit<shelf
 const grade=viable?Math.round(rows.reduce((a,r)=>a+r.grade*r.need,0)/total(rows,'need')):null
 const prepTime=cargo&&freight===2?4*Math.ceil(cargo/16):0
 const arrival=Math.max(...rows.map(r=>r.minutes+(r.ship?transit+prepTime:0)))
 const farms=sites.map((s,i)=>{
  const list=rows.filter(r=>r.site===i)
  return {...s,pumps:pumpCount(total(list,'flow')),cells:total(list,'cells'),ice:total(list,'ice'),energy:total(list,'energy'),cargo:total(list,'mass')}
 })
 return {rows,farms,cargo,shelf,viable,grade,arrival,prepTime,galleyIce,ice:total(rows,'ice')+galleyIce,energy:total(rows,'energy')}
}
