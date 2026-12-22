const $=id=>document.getElementById(id)
const state={water:0,surfaceWater:0,orbitWater:0,profile:0,strain:0,kitchen:1,priority:0,transit:30,freight:0,grade:3,sun:100,g:0,crop:'tomato',stage:4,system:'auto',face:0,turn:0,activity:1,rank:0,dish:0,count:1,cells:1,action:1,food:65,crew:2}
const round=n=>Number(n.toFixed(3))
const names={Bed:'Garden bed',Flow:'Hydroponic rack',Dark:'Culture cabinet',Hybrid:'Bed or rack',Orbit:'Low-g rack'}
const groupNames=['Seed','Sprout','Growth','Set','Harvest']
const unique=a=>[...new Set(a)]
const entries=o=>Object.entries(o)
const chips=(key,labels,value=state[key])=>`<div class="chips">${labels.map((a,i)=>{
 const [v,l]=Array.isArray(a)?a:[i,a]
 return `<button data-key="${key}" data-value="${v}" aria-pressed="${v===value}">${l}</button>`
}).join('')}</div>`
const gravity=prefix=>`<div class="unit"><label for="${prefix}-g">Effective gravity</label><strong id="${prefix}-gravity">${state.g.toFixed(2)} g</strong></div>
<input id="${prefix}-g" type="range" min="0" max="2" value="${state.g}" step=".01">
<div class="presets">${gPresets()}</div>
 <div class="unit"><label>Sunlight on the garden</label></div>
 ${chips('sun',[[100,'Full sun'],[75,'75%'],[50,'50%'],[25,'25%'],[0,'No sun']])}
 <p class="mountnote">Estimate the share of time a soil row sees direct sun. At 50% exposure, allow twice as long for a harvest. Hydroponics and cultures are unaffected.</p>
 <label>Local irrigation</label>${chips('water',waterStates)}
 <p class="mountnote">One working small conveyor connection per growing block carries both supply and return. Test a failure here or in the galley.</p>`
const gPresets=()=>chips('g',[[0,'Free fall'],[.38,'0.38 g'],[1,'1 g'],[1.5,'1.5 g']])
const metrics=arr=>`<div class="metrics">${arr.map(([l,v])=>`<div><small>${l}</small><b>${v}</b></div>`).join('')}</div>`
const head=(n,t,p)=>`<div class="intro"><small>Field guide &nbsp; / &nbsp; ${n}</small><h1>${t}</h1><p>${p}</p></div>`
const section=(n,t)=>`<div class="section"><small>${n}</small><h2>${t}</h2></div>`
const notes=arr=>`<div class="notes">${arr.map(([a,b])=>`<article><h3>${a}</h3><p>${b}</p></article>`).join('')}</div>`
const jump=(target,s)=>`<a class="link" href="#${target}">${s} &nbsp; ↗</a>`
const panel=(name,body,cls='')=>`<div class="card ${cls}"><small>${name}</small>${body}</div>`
function overview(){
 return `<div class="hero"><div class="shell lead"><div class="copy"><small><i></i> Space Engineers 2 &nbsp; / &nbsp; Mod concept</small>
 <h1>A farm in<br><em>free fall.</em></h1><p>Turn ice into a garden, grow dinner on a moving ship and master a signature dish worth sharing with your crew.</p>
 <div class="cta"><a class="button" href="#crops">Plan a harvest &nbsp; ↗</a><a href="#galley">Browse ${dishes.length} recipes →</a></div></div>
 <figure>${illustration(devices[1])}<figcaption>FIG. 01 &nbsp; / &nbsp; HYDROPONIC RACK &nbsp; · &nbsp; FOUR CELLS</figcaption></figure></div></div>
 <div class="shell"><div class="counts">${[['crops',plants.length,'Crops'],['crops',5,'Growth stages'],['hardware',devices.length,'Blocks'],['galley',dishes.length,'Recipes'],['survival',entries(buffs).length,'Meal buffs']].map(([to,n,s])=>`<a href="#${to}"><b>${n}</b> ${s}</a>`).join('')}</div>
 ${notes([["Single-player test · 25 blocks","Start with an Ice processor, a grower and a Kitchen. The local build includes 56 crops and the full meal catalog. The route planner, future systems and balance simulations are design targets. Live testing is pending."],["Water reserve","Both processor gauges read local ice. At maximum flow, green means over four minutes left, amber means two to four minutes, and red means two minutes or less. A red exclamation mark means empty. Open the Control Panel for exact stock."],["Four plots · eight stacks","Each rack and bed has four numbered seed feeds plus four Harvest stacks. The pod has one of each. One cartridge supplies one active plot. Load the cartridge in the feed with the matching plot number."],["Kitchen test","Load two leaves for First harvest salad. Add a tomato for Tomato salad, or use two wheat and one tomato for Tomato flatbread. Choose Cook 1 or Cook 5, then Eat to try the bonus."]])}
 ${networkTeaser()}<div class="story"><div><small>First service &nbsp; / &nbsp; 01</small><h2>Space-ghetti<br>and Meepballs</h2>
 <p>Mill sun wheat into flour, knead fresh pasta and roll minced Meep beans with cap clusters. Finish with simmered Orbit tomatoes and Air basil and orbital Stardust pepper.</p>
 <p>With standard ingredients, a novice plate gives 66 hunger points and 8% faster welding for 35 minutes. A master’s plate gives the same food and <b>40% faster welding for 43 minutes</b>. With exceptional ingredients the master reaches <b>+50% for 45 minutes</b>. The engineer eating it gets the bonus, whoever did the cooking.</p>
 <a class="link" href="#galley" data-dish="0">Try the mastery slider &nbsp; ↗</a></div>
 <figure class="signature">${meal(dishes[0])}<figcaption>01 &nbsp; / &nbsp; BUILDER’S MEAL</figcaption></figure></div>
 ${section('The first hour','From an ice vein to three salads')}
 <div class="steps">${[['Pack the basics','Place a Kitchen, a powered processor and a pod. Put a reusable Drift lettuce cartridge in the pod. Growth starts when supplies are ready.'],['Connect the water supply','Join the small ports of an Ice processor and a pod or rack. Load at least 1 kg of ice into the processor hopper. In free fall, lettuce takes 12 minutes. Assemble four cartridges from one glass and one wire.'],['Pick six leaves','Press Harvest when ripe. Move the leaves to the Kitchen. Two leaves make a First harvest salad in one minute. The cartridge stays in the grower.'],['Expand the menu','Each salad restores 35 hunger. Grow tomatoes on a rack and import wheat from a garden bed to bake flatbread.']].map(([a,b],i)=>`<article><small>0${i+1}</small><h3>${a}</h3><p>${b}</p></article>`).join('')}</div>
 <div class="loop"><figure>${illustration(devices[3])}<figcaption>Ice processor</figcaption></figure>
 <div><small>Required · Small conveyor</small><div class="pipe">⇄</div><b>Water out · Return flow back</b><p>Mate the yellow ports directly or run conveyors between them. One powered processor can feed multiple growing blocks on the same network.</p></div>
 <figure>${illustration(devices[10])}<figcaption>Growing block</figcaption></figure></div>
 ${section('Design direction','What should feel different?')}
 ${notes([['A reason to land','Grow roots and grains in open, sunlit soil. Orbit farms supply delicate fruit, algae and quick greens. Either location can sustain a crew without importing food.'],['A reason to cook','Choose the next meal for the job ahead. A construction crew might order a chef’s pasta. A survey pilot might pack dried greens for a long EVA.'],['A reason to automate','Start by hand. Later, stock a galley from connected storage, protect life support reserves and grow only what your meal queue needs.']])}
 <div class="endbar">${jump('hardware','Inspect the block drawings')}${jump('survival','Review hunger and mastery')}${jump('systems','Read the implementation plan')}</div></div>`
}
function directory(kind,data,groups,placeholder){
 return `<aside class="card index"><input type="search" id="${kind}-search" placeholder="${placeholder}" aria-label="${placeholder}"><select id="${kind}-filter" aria-label="Filter list"><option value="">All ${kind==='crop'?'crop families':'dish categories'}</option>${groups.map(v=>`<option>${v}</option>`).join('')}</select>${kind==='dish'?`<select id="tier-filter" aria-label="Meal type"><option value="">All meal types</option>${entries(mealTypes).map(([key,t])=>`<option value="${key}">${t.label} (${dishes.filter(d=>d.tier===key).length})</option>`).join('')}</select><select id="role-filter" aria-label="Meal benefit"><option value="">All benefits</option>${unique(entries(buffs).map(([,b])=>b[2])).map(group=>`<optgroup label="${group}"><option value="@${group}">All ${group.toLowerCase()} meals</option>${entries(buffs).filter(([,b])=>b[2]===group).map(([key,b])=>`<option value="${key}">${b[0]}</option>`).join('')}</optgroup>`).join('')}</select><select id="origin-filter" aria-label="Farm requirements"><option value="">Any farm combination</option>${originNames.map((o,i)=>`<option value="${i}">${o} (${totals[i]})</option>`).join('')}</select><label class="localToggle"><input type="checkbox" id="local"> Grow locally <span id="localGravity"></span></label>`:''}<div id="${kind}-results" class="results"></div><small id="${kind}-found" aria-live="polite"></small></aside>`
}
function list(kind){
 const isCrop=kind==='crop',q=$(kind+'-search').value.toLowerCase().trim(),f=$(kind+'-filter').value
 if(!isCrop)$('localGravity').textContent='· '+state.g.toFixed(2)+' g'
 const rows=(isCrop?plants:dishes).filter(v=>{
 if(!isCrop&&$('tier-filter').value&&$('tier-filter').value!==v.tier)return false
 if(!isCrop&&$('origin-filter').value!==''&&origins[v.i]!==+$('origin-filter').value)return false
 if(!isCrop&&$('local').checked&&state.water)return false
 if(!isCrop&&$('local').checked&&Object.keys(expand(v.parts).raw).some(k=>k!=='ice'&&grow(crops[k],state.g,'auto',0,0,state.sun).reason))return false
 if(!isCrop && !['',v.buff,'@'+buffs[v.buff][2]].includes($('role-filter').value))return false
 const keys=isCrop?[v.name,v.family,v.system,names[v.system]]:[v.name,v.type.label,v.shelf,v.buff,...buffs[v.buff].slice(0,4),v.station,v.group,...Object.keys(v.parts).map(label),...Object.keys(expand(v.parts).raw).map(label)]
 return (!f||f===(isCrop?v.family:v.group))&&keys.join(' ').toLowerCase().includes(q)
 })
 $(kind+'-found').textContent=rows.length+' results'
 $(kind+'-results').innerHTML=rows.map(v=>{
 const key=isCrop?v.id:v.i
 return `<button data-key="${kind}" data-value="${key}" aria-pressed="${key===state[kind]}">${v.name}<span>${isCrop?names[v.system]:v.type.label+' · '+buffs[v.buff][0]}</span></button>`
 }).join('')||'<p>No matches. Try a broader search.</p>'
}
function garden(){
 return `<div class="shell">${head('02','Crop atlas','Select a plant, advance its growth and change the gravity. Each soil row or hydroponic cell holds one variety. The illustrations share plant shapes across related varieties. Compare a surface garden with a ship in free fall.')}
 <div class="library">${directory('crop',plants,unique(plants.map(c=>c.family)),'Find a crop or system')}<div class="detail"><div id="crop"></div>
 <div class="card controls">${gravity('crop')}<hr><label>Growing system</label>${chips('system',[['auto','Auto'],['Bed','Garden bed'],['Flow','Rack'],['Pod','Pod'],['Dark','Culture']])}
 ${strainPicker()}<div id="mounts" class="mountbox"><div><label>Mounting face</label>${chips('face',mounts)}<label>Rotation on face</label>${chips('turn',['0°','90°','180°','270°'])}</div><div id="pose" class="graph"></div></div>
 <p class="mountnote">The orange line points out of the service side. In this example the deck is level. Hydroponic racks and pods work at every angle, including upside down. Only the garden bed needs a downward drain.</p>
 <div class="unit"><label id="cellLabel" for="cells">Occupied cells</label><input id="cells" type="number" min="1" max="100" value="${state.cells}"></div><div id="harvest" aria-live="polite"></div></div></div></div>
 ${section('Field notes','Where plants thrive')}
 ${notes([['Garden beds','Root vegetables, wheat and corn need at least 0.30 g toward the floor. An open bed uses direct sunlight. With the sun on the leaves, growth speed is 115% at 0.70–1.30 g and 85% elsewhere in the supported range.'],['Hydroponic racks and pods','Root sleeves and a closed loop use 75% of the listed base ice. Growth is 120% up to 0.10 g, 100% through 0.60 g, then 90%. Sky melon and Halo algae require 0.10 g or less.'],['Hybrids and cultures','Hybrids can use beds or racks. Auto recommends an upright bed from 0.30 g if the site gets some sun. Otherwise it recommends a rack. Planted crops stay where you sowed them. Choose manually to save ice. Koji and fungi grow at a constant rate in a dark cabinet.'],['Seeds and cuttings','Harvest returns one reusable cartridge. Spend two harvested units and one prep minute to propagate a second one. A world starter crate stocks each variety. Traders could restock lost cartridges. No dependency on random seed drops.'],['A visible life cycle','Seed at planting, sprout at 10%, growth at 35%, set at 65%, harvest at 100%. A tuber shows shoulders, a fruit shows buds, a fungus shows pins. Ripe crops stay on the plant until you press Harvest or Harvest ripe. Each plot waits for its entire stack to leave before replanting. A blocked output holds the crop without drawing more ice.'],['Tending is optional','Clean a filter or prune a cell with a five-second interaction once per cycle for one extra produce unit. Automation gives base yield. A Grower meal shortens the interaction. Estimates assume untended cells.']])}
 ${breeding()}<div class="endbar">${jump('systems','Gravity sensing and irrigation')}${jump('galley','Build a meal')}</div></div>`
}
function cropCard(){
 const c=crops[state.crop]
 $('crop').innerHTML=`<div class="specimen graph"><figure>${specimen(c,state.stage)}</figure><div><small>${c.family} &nbsp; / &nbsp; ${names[c.system]}</small><h2>${c.name}</h2><p>${c.tip}</p><b>${c.time} min · ${c.ice} kg base ice · ${c.yield} units</b></div></div>${chips('stage',groupNames.map((s,i)=>s+' '+[0,10,35,65,100][i]+'%'))}`
 const r=cultivation(c,state.g,state.system,state.face,state.turn,state.sun,state.strain,state.water),n=state.cells
 $('pose').innerHTML=installView(state.face,state.turn,state.g,r.type==='Bed',state.sun)
 $('cellLabel').textContent=r.type==='Bed'?'Planted rows':'Occupied cells'
 $('harvest').innerHTML=r.reason?`<p class="warning">Growth paused · ${r.reason}. No ice consumed. Existing growth is retained.</p>`:
 metrics([['Est. harvest',r.minutes+' min'],['Total yield',r.units*n+' units'],['Grade',gradeName(r.grade)],['Ice',round(r.ice*n)+' kg'],['Energy',+((r.energy*n).toFixed(2))+' kWh']])+`<p>${Math.ceil(n/r.capacity)} × ${r.capacity===1?'Hydroponic pod':names[r.type]} · ${r.kw*n} kW for growing.  ${r.type==='Bed'?r.active+' minutes of direct sun required. ':''}Peak flow ${round(r.flow*n)} kg/min requires ${pumpCount(r.flow*n)} × Ice processor. Allow up to ${r.kw*n+5*pumpCount(r.flow*n)} kW at full load. Energy includes the processor at proportional load.</p>`
}
function galley(){
 return `<div class="shell">${head('03','Galley cookbook','Search for a meal, crop or buff. Choose how many servings to cook, then compare a novice and a master plate. Each recipe makes one serving. “Grow locally” filters the list by gravity and keeps your selected recipe open for comparison.')}
 <div class="library">${directory('dish',dishes,unique(dishes.map(d=>d.group)),'Search dishes, buffs or crops')}
 <div class="detail"><div id="recipe"></div><div class="card controls">
 <div class="unit"><label for="rank">Dish mastery</label><strong id="level"></strong></div>
 <input type="range" min="0" max="4" value="${state.rank}" step="1" id="rank">
 <label>Ingredient grade · preview</label>${chips('grade',grades.map((v,i)=>[i+1,v]))}
 <p class="mountnote">The delivery planner calculates ingredient grade from the actual crops. This preview lets you compare any grade with the same chef.</p>
 <div class="unit"><label for="count">Servings</label><input id="count" type="number" min="1" max="150" value="${state.count}"></div><div id="effect"></div>
 <hr><small>Provision a crew · one hour</small>
 <div class="unit"><label for="crew">Engineers</label><input type="number" min="1" max="12" id="crew" value="${state.crew}"></div>
 ${chips('action',['Seated','Normal','Heavy work'])}<div id="provision"></div>
 <hr>${gravity('dish')}<p>Sunlight and gravity are shared with the crop atlas. The galley assumes room for correctly oriented beds and racks.</p></div><div id="plan"></div></div></div>
 ${section('Pantry reference','Intermediate ingredients')}
 <div class="gridtable">${table(['Output × 1','Inputs','Station','Minutes'],entries(prep).map(([k,[name,station,inputs]])=>[name,partText(inputs),station,methods[station]]))}</div>
 <div class="endbar">${jump('survival','How mastery works')}${jump('hardware','See the stations')}</div></div>`
}
const partText=(obj,n=1)=>entries(obj).map(([k,v])=>round(n*v)+(k==='ice'?' kg ':' × ')+label(k)).join(' · ')
const table=(heads,rows)=>`<div class="table"><table><thead><tr>${heads.map(a=>`<th>${a}</th>`).join('')}</tr></thead><tbody>${rows.map(row=>`<tr>${row.map(v=>`<td>${v}</td>`).join('')}</tr>`).join('')}</tbody></table></div>`
function recipeCard(){
 const d=dishes[state.dish],n=state.count,r=reward(d,state.rank,state.grade),{raw,steps}=expand(d.parts)
 $('recipe').innerHTML=`<div class="specimen peach"><figure>${meal(d)}</figure><div><small>${d.type.label} &nbsp; / &nbsp; ${d.buff} · ${originNames[origins[d.i]]}</small><h2>${d.name}</h2><p>${partText(d.parts)}</p><b>${d.station} · ${methods[d.station]} min per serving</b><p>${d.shelf} ambient · ${d.type.kg} kg per serving</p></div></div>`
 $('rank').value=state.rank
 $('level').textContent=ranks[state.rank]+' · '+thresholds[state.rank]+' credits'
 $('effect').innerHTML=metrics([['Per serving','+'+d.food+' food'],[r.name,'+'+r.pct+'%'],['Duration',r.mins+' min'],['Next rank',state.rank===4?'Mastered':thresholds[state.rank+1]+' credits']])
 $('effect').innerHTML+=`<p><b>${buffs[d.buff][2]} · ${d.buff}</b> ${buffs[d.buff][3]}</p><div class="rankchart"><small>${r.name} · ${grades[state.grade-1]} ingredients</small>${ranks.map((name,i)=>{
  const v=reward(d,i,state.grade)
  return `<button class="rankline" data-key="rank" data-value="${i}" aria-pressed="${state.rank===i}"><span>${name}</span><i><b style="width:${v.pct*2}%"></b></i><strong>+${v.pct}%</strong><span>${v.mins} min</span></button>`
 }).join('')}</div>`
 if(buffs[d.buff][2]==='Combat'){
  const rate=1+r.pct/100
  const example={
   Boarder:'A 3 second reload takes '+round(3/rate)+' seconds.',
   Sentinel:'Recover from a 0.6 second recoil in '+round(.6/rate)+' seconds.',
   Bulwark:'A 60 point blast deals '+round(60*(2-rate))+' damage.',
   Skirmisher:'A 1.5 second weapon draw takes '+round(1.5/rate)+' seconds.',
   Vanguard:'A 25 point rifle hit deals '+round(25*(2-rate))+' damage.',
   Evacuee:'A 6 m/s escape sprint reaches '+round(6*rate)+' m/s for six seconds.'
  }[d.buff]
  $('effect').innerHTML+='<p><b>Example at this rank</b> '+example+' These are illustrative base values for the proposed combat rules.</p>'
 }
 const demand=crewPlan(d,state.crew,state.action,n)
 $('provision').innerHTML=metrics([['Servings needed',demand.servings],['Planned',n],['Reserve coverage',demand.coverage+' min']])+
 `<p>Replace ${demand.drain} hunger per engineer per hour. ${demand.spare>0?demand.spare+' spare portions. Stagger cooking or chill the excess.':demand.spare<0?'Prepare '+(-demand.spare)+' more for the full shift.':'This order covers the shift.'} Assumes equal portions, no buff, no waste and no carryover between engineers.</p>`+
 `<button class="button" data-key="count" data-value="${demand.servings}">Plan ${demand.servings} servings ↓</button>`
 let flow=0,ice=0,energy=0,imports=[],cells=0,max=0
 const rows=entries(raw).filter(([k])=>k!=='ice').map(([k,v])=>{
  const c=crops[k],g=cultivation(c,state.g,'auto',0,0,state.sun,state.strain,state.water)
  if(g.reason){imports.push(v*n+' × '+c.name);return [c.name,v*n,'Import',g.reason,'—','—']}
  const m=Math.ceil(v*n/g.units)
  flow+=m*g.flow;cells+=m;ice+=m*g.ice;energy+=m*g.energy;max=Math.max(max,g.minutes)
  return [c.name,v*n,m+' × '+names[g.type],g.minutes+' min',round(m*g.ice)+' kg',m*g.units-v*n]
 })
 let work=0
 const jobs=[...steps,{key:null,name:d.name,n:1,station:d.station,input:d.parts}].map(({name,station,n:m,input})=>{
  const time=methods[station]*m*n;work+=time
  return [name+' × '+n*m,partText(input,n*m),station,time+' min']
 })
 const direct=round((raw.ice||0)*n)
 $('plan').innerHTML=`<div class="card plan"><small>01 / Supply plan · ${n} serving${n>1?'s':''}</small>
 ${state.water?'<p class="warning">Local growing paused · '+waterFaults[state.water]+'. Only stored or imported ingredients can be used.</p>':''}
 ${imports.length?`<p class="warning">Bring aboard &nbsp; <b>${imports.join(' · ')}</b>. You can also import prepared ingredients and skip the corresponding steps.</p>`:'<p class="positive">Every crop can grow here with the right equipment.</p>'}
 ${table(['Crop','Need','Cells','Cycle','Ice','Spare'],rows)}
 ${metrics([['Local irrigation',round(ice)+' kg'],['Kitchen ice',direct+' kg'],['Total ice',round(ice+direct)+' kg'],['Grow energy',+energy.toFixed(2)+' kWh']])}
 <p>${cells?cells+' simultaneous cells · '+max+' min for the slowest local crop · '+pumpCount(flow)+' × Ice processor at '+round(flow)+' kg/min peak.':'No local crops in this order.'} Whole harvests, empty pantry, auto hardware and the ${strains[state.strain]} seed line. Imports arrive ready for prep. Grow energy includes pumping. Imported production and kitchen power are excluded.</p>
 ${jump('trade','Compare both farms for this order')}<hr><small>02 / Kitchen queue · ${work} min serial</small>${table(['Make','Use','Station','Time'],jobs)}
 <p>Work top to bottom. The time assumes one task at a time, with no speed buffs. Separate stations can run independent jobs together.</p></div>`
}
const plates=/* embedded plates */{}

const illustration=d=>`<img width="800" height="640" alt="${d[0]} model render" src="${plates[d[7]]||(studies[d[7]]?'models/'+studies[d[7]]+'.png':'plates/'+d[7]+'.webp')}">`
function equipment(){
 return `<div class="shell">${head('05','Equipment workshop','Twenty-three SDK models for Space Engineers 2. Select a render for a closer look. Dimensions follow width × depth × height in 0.5 m increments. Search for HaxHarvest under G → Logistics → Storage and pin each group separately. Native power figures are continuous while enabled.')}
 ${notes([['Salad starter · 10 kW','Connect a hydroponic pod to a small ice processor. Grow Drift lettuce and bring two leaves to the Prep counter. For hot meals and starter salads, use a Kitchen in its place for 15 kW total.'],['Complete kitchen · 35 kW','A Kitchen, Prep counter, Ingredient mill, Fermenter and Vacuum dryer cover the entire menu with supplied ingredients. Add a cold locker for perishables.'],['Orbital farm and kitchen · 64 kW','Add a small ice processor, hydroponic rack and culture cabinet to the complete kitchen. Import surface ingredients such as Sun wheat from a sunlit garden bed.']])}
 ${blockGroups.map(([name,why,ids])=>`<div class="group"><h2>${name}</h2><p>${why}</p></div><div class="blocks">${ids.map(i=>{
  const d=devices[i]
  return `<article class="block"><button data-zoom="${i}" aria-label="Enlarge ${d[0]}" class="graph">${illustration(d)}<span>＋</span></button>
  <div><small>${d[1]} · ${studies[d[7]]?"SDK model":"Concept"}</small><h3>${d[0]}</h3><div class="spec">${d[2]} <br>${d[3]} · ${d[4]}</div>
  <p>${d[5]}</p><p>${d[6]}</p></div></article>`
 }).join('')}</div>`).join('')}
 <dialog id="viewer"><div class="lightbox"><div id="enlarged"></div><button id="dismiss" aria-label="Close enlarged drawing">×</button></div></dialog>
 ${section('From seed to harvest','56 crops, five stages each')}
 <p>These Blender renders show the actual meshes. Pods and racks grow the same hydroponic plants, including tomatoes. Wheat grows in a garden bed. Select a crop to see the five stages side by side.</p>
 ${[['lettuce','Drift lettuce'],['tomato','Orbit tomato'],['wheat','Sun wheat']].map(([key,name])=>`<details class="study"><summary>${name}</summary><img alt="${name} from seed to harvest" src="${plates[key]||'botany/'+key+'.png'}"></details>`).join('')}
 <details class="study"><summary>All 56 crops at harvest · open the model atlas</summary><img alt="All 56 harvest meshes grouped by growing environment" src="${plates['crop-atlas']||'botany/crop-atlas.png'}"></details>
 ${section('Installation','Build the farm into the ship')}
 ${notes([['Any face, any roll','Both hydroponic blocks bolt down through the base plate in all 24 grid orientations. The liquid stays under pump pressure in a closed bladder. A wick feeds each root sleeve. A return pump removes excess without a drain or a gravity check.'],['Keep one face accessible','The yellow latch marks the harvest side. Doors slide into the casing. A ceiling-mounted crop stays clipped until it transfers to inventory. A blocked output holds the crop in its sleeve. Rotating a ship never drops produce or resets the timer.'],['Conveyor layout','Use the base or either end of a grower. Both processors add top and low rear ports. The Kitchen connects from the base, left, right or rear. One working two-way connection per grower is sufficient.'],['Where the direction matters','Garden beds need a stable pull toward their drain. Racks and pods use only the magnitude of felt gravity for crop rates. A slow roll changes nothing. A sustained acceleration can pause a low-g specialist, even on a perfectly mounted rack.'],['Control from either end','Use the face panel, the regular terminal or a group of matching blocks to sow, harvest or set stock targets. Keep labels readable from the service side. A hidden panel has no effect on automatic operation.'],['One network, no extra controller','The powered Ice processor provides circulation for the entire connected farm. Connected blocks coordinate reservations. A water tank, separate lamp, harvest arm and management console are unnecessary for the proposed first release.']])}
 <div class="endbar">${jump('mounts','Try all 24 orientations')}${jump('systems','Review supply rules')}</div>
${section('Art direction','From concept renders to game models')}
 ${notes([['Shared construction','Use the SE2 block palette as a reference. Build original beveled shells on a 25 cm grid with inset yellow conveyor collars, recessed fasteners, replaceable panels and exposed service handles. Confirm port centers against stock small conveyors.'],['Plant assets','Build five silhouettes per crop, 280 crop-stage combinations. Share leaf, root and fruit meshes where appropriate. Fit everything inside its block. Hand-place clusters, vary leaf yaw and use a cutout material for thin foliage.'],['Food and tools','Model cartridges, raw produce and all 28 prep items. Use nine plated or packed silhouettes with recipe-specific toppings and inventory renders. Animate the mill head, pressure locks, heat bands, mixer, seal jaw and harvest tray.'],['Readable while walking','A white strip means idle, teal pulses while active, a green check marks ready and an amber symbol identifies an unmet need. Show text and time remaining on inspection. Avoid screen overlays.'],['Service clearance','Use the front for interaction and keep moving lids inside the build envelope. Rear and side conveyor access where space allows. Separate solid frame collision from nonblocking foliage. Port, hand and panel targets must remain reachable in a row.'],['Quality gates','Review one full-resolution rack, one mature tomato and one plated meal first. Check UVs, tangents, material variants, three reduced LODs, collision and thumbnails. Test face flicker, dense farms, shadows, forced perspective and damaged blocks in game before mass production.']])}
 <div class="endbar">${jump('crops','Compare growth models')}${jump('systems','Automation and controls')}</div></div>`
}
function survival(){
 return `<div class="shell">${head('06','Hunger and mastery','Food should shape a loadout without interrupting every trip. The default is a forgiving survival loop. Try an activity and see how long the last meal carries you.')}
 <div class="split">${panel('Suit / food reserve',`<div class="unit"><label for="food">Current hunger reserve</label><strong id="reserve"></strong></div><input type="range" min="0" max="100" value="${state.food}" id="food">${chips('activity',['Seated','Normal','Heavy work'])}<div id="clock"></div>`)}
 ${panel('Quick comparison',`<h3>One standard meal, two cooks</h3>${table(['Space-ghetti','Novice','Master'],[['Hunger','+66','+66'],['Weld speed','+8%','+40%'],['Duration','35 min','43 min']])}<p>Training alters that cook’s future servings of this dish alone. A friend can eat the master’s portion and receive its full effect.</p>${jump('galley','Compare other dishes')}`)}</div>
 ${section('Hunger','A quiet part of the suit')}
 ${notes([['Active minutes','Start at 100. Seated time costs 0.6 points per minute, normal movement 1, sprinting or using a powered hand tool 1.5. Use the highest applicable rate. Pause in menus that stop simulation and for offline players.'],['Warnings and penalties','At 35 the suit icon turns amber. At 15 it turns red and sprint recovery slows by 15%. At zero, sprint recovery slows by 30% and manual work by 15%. Never disable movement, jetpack, welding or life support. No starvation death by default.'],['Eating','Use the meal in suit inventory or at a galley within reach. Show projected reserve, wasted food and the buff being replaced. Cap at 100. Allow deliberate eating while full for a buff. Sealed portions work during EVA.'],['One active effect','The newest meal replaces the old effect after confirmation. Matching effects of equal strength keep the longer remaining duration. Different strengths use the new serving’s timer. Death clears buffs, restores 50 hunger and retains the cookbook.'],['Freshness','Produce lasts 90 simulation minutes and intermediates last 120 minutes, or 480 for dried ingredients. The recipe sets the finished meal’s shelf life. A powered cold locker slows aging to one quarter for perishable goods and holds its temperature for ten minutes after power loss. Rations keep their full rated life anywhere.'],['No spoiled surprises','At 25% life remaining flag “Use soon”. At expiry, reject for cooking or eating and reclaim as compost. Close-to-expiry meals retain their advertised effect. Show remaining life before transfer. Cold storage slows aging without resetting age.']])}
 ${section('Proficiency','One notebook per cook')}
 <div class="split">${panel('Rank schedule',table(['Rank','Credits','Welding','Duration'],ranks.map((v,i)=>[v,thresholds[i],'+'+reward(dishes[0],i).pct+'%',reward(dishes[0],i).mins+' min']))+'<p>Shown for standard Space-ghetti. Every qualifying finished serving adds one credit. The serving uses the rank at the start of its final step. Bonuses never increase yield or hunger restoration.</p>')}
 ${panel('Progress rules','<p>All recipes are visible from day one. Select a locked ingredient to see its source. A manually started order grants up to five credits per dish per cook per ten simulation minutes. Failure, cancellation, reheating, unattended stock orders and creative spawning earn none.</p><p>Record the cook, recipe, rank, freshness and exact effect on completion. Automated orders use novice technique and retain the ingredient grade. Trading, docking and reloading preserve the plate. Only identical metadata can merge. A guest never gains cooking XP by eating.</p>')}</div>
 ${section('From grower to chef','Five grades, five ranks')}
 ${table(['Ingredient grade','Strength ×','Master weld speed','Master duration'],grades.map((v,i)=>{
 const r=reward(dishes[0],4,i+1)
 return [gradeName(i+1),qualityPower[i]+'×','+'+r.pct+'%',r.mins+' min']
 }))}
 <p>For Space-ghetti and Meepballs, start with the chef’s rank bonus, then apply ingredient quality within the meal type’s limits. For example, +50% means a weld that normally takes 60 seconds takes 40 seconds. Keep the same food value. Track grade points and raw crop counts through every intermediate. Ignore process ice. Round the weighted average once at plating, with halves going up. Drying for transport removes one grade per shipped unit, with a minimum of 1. Cooking never creates a second quality bonus.</p>
 ${section('Provisioning','Three kinds of meals')}
 <p>The recipe determines the final shelf life. Cook at any location with the right equipment and ingredients. One month is 30 days of simulation time. Nothing ages while the world is closed.</p>
 ${table(['Type','Recipes','Shelf life','Food','Maximum bonus','Duration','Mass'],[['Space ration',32,'6–24 months','20–35','20%','10–20 min','0.15 kg'],['Fresh meal',92,'3–7 days','35–55','40%','20–30 min','0.5 kg'],['Gourmet meal',36,'1–3 days','50–80','50%','30–45 min','0.8 kg']])}
 <p>All rations can be supplied in space. The fresh menu has 32 space-only dishes, 32 surface-only dishes and 28 that either farm can supply. All gourmet dishes need crops from both farms.</p>
 ${section('32 meal bonuses','Pick a meal for the next job')}
 ${table(['Role','Effect','Novice','Master','Master · exceptional','Use'],entries(buffs).map(([name,[s,p,t]])=>{
 const best=dishes.filter(d=>d.buff===name).sort((a,b)=>b.master-a.master)[0]
 return [name,s,reward(best,0).pct+'%',reward(best,4).pct+'%',reward(best,4,5).pct+'%',t]
 }))}
 <p>Each row shows the strongest recipe available for that role. Five dishes per bonus. Choose a job or individual benefit in the cookbook. Each bonus belongs to the eater. The highest grade increases strength by 25% over the standard master value. Time limits and cooldowns stay fixed for triggered abilities.</p>
 ${section('Combat meals','What do you need on the next sortie?')}
 ${notes(entries(buffs).filter(([,b])=>b[2]==='Combat').map(([name,[effect,,group,rule]])=>{
 const example=dishes.find(d=>d.buff===name)
 return [name+' · '+effect,rule+' <a href="#galley" data-dish="'+example.i+'">'+example.name+'</a> grants +'+reward(example,4,5).pct+'% at the highest grade.']
 }))}
 <p>One effect at a time. A boarding party can split roles. A single engineer must choose between taking less damage, changing weapons faster and escaping. Refreshing or switching a meal never resets a cooldown. Emergency healing triggers once per serving. Emergency oxygen transfers once per serving. Eating again never duplicates oxygen.</p>
 <p>Combat effects are proposed for single-player testing. Keep them off in multiplayer until the server validates damage sources, timing and ownership. If a required game event is missing, label that benefit unavailable before cooking and preserve the food value.</p>
 <div class="endbar">${jump('galley','Find a meal')}${jump('systems','World settings and safeguards')}</div></div>`
}
function clockCard(){
 const p=state.food,rate=[.6,1,1.5][state.activity]
 $('reserve').textContent=p+' / 100'
 $('clock').innerHTML=`<p class="${p<=35?'warning':'positive'}">${p===0?'Empty · Work and sprint penalties':p<=15?'Low · Sprint recovery penalty':p<=35?'Hungry · Time to eat':'Fed · No penalties'}</p>${metrics([['Drain / min',rate],['Amber in',Math.floor(Math.max(0,p-35)/rate)+' min'],['Empty in',Math.floor(p/rate)+' min']])}<p>Assumes continuous activity with no food buffs. Hunger stops falling at zero.</p>`
}
const systemsData=[
 ['01','Ice, energy and nutrients',[
 ['Pay as the plant grows','One kg of ice gives one kg of usable irrigation supply. The listed crop cost is net of recycling. Spend it proportionally to completed growth. Process ice for food is separate. No mass-generating loop from ice, crops or compost.'],
 ['A physical connection','Every garden bed, rack, pod and culture cabinet needs a small port with a working path to a powered Ice processor. One bidirectional path carries feed and return. Sharing a grid or touching armor is insufficient. Only the processor accepts irrigation ice by hand.'],
 ['Pump capacity','Small processors circulate up to 2 kg/min. Large processors handle 8 kg/min. The planner expresses capacity in small processors and estimates 5 kW at full flow per small unit. Add processors in parallel to cover peak demand. If undersized, divide available flow proportionally and slow growth by the same fraction. Planner estimates assume sufficient capacity.'],
 ['Loss of circulation','Check the path before each allocation and after a split, damaged conveyor, dock change or reload. Use another eligible processor if available. Otherwise pause only affected cells, consume no further ice and retain progress. Resume automatically once flow returns. A buffer at the processor cannot bypass a broken line.'],
 ['Protect the ship','Keep 20 kg of network ice untouched by default, adjustable per supply zone. Reserve applies to kitchen jobs and irrigation together. Manual deposits are explicit allocations. Pause before crossing the reserve and display the next shortfall in kg.'],
 ['Example station','Four lettuce cells use 3 kg over 12 minutes at 16 kW in free fall. They yield 24 leaves or 12 salads. One connected processor adds 0.625 kW at 0.25 kg/min, for 16.625 kW total.'],
 ['Light and soil','Open garden beds rely on the sun. Only hydroponic racks and pods have integrated grow lamps. Cultures grow in darkness. Starter cartridges include a reusable nutrient bed. Standard mode requires no extra inputs. Advanced mode adds composting. Sow a new crop by inserting its cartridge.'],
 ['Advanced husbandry','Optional nutrient mode consumes one substrate charge per cycle. Begin with ten per cell. Two produce units or four spoiled units yield one charge at Prep. Purchased mineral packs refill a depleted colony. No crop consumes oxygen or alters grid pressure in the first release.']]],
 ['02','Movement and environment',[
 ['Measure felt weight','A stationary surface bed feels weight. An orbiting ship is weightless even in a strong gravity field. Use local gravity minus the acceleration of the block’s world position, including rotation. Add artificial gravity only if exposed and not already counted.'],
 ['Direction matters','For beds measure the downward component and require the vector within 30° of the tray normal pointing into the soil. For hydroponics use magnitude only, even at zero. Growth follows the local lamps. Inverted beds pause. A sustained burn or rotating habitat could support a bed if measurements are reliable.'],
 ['Stop flicker','Sample twice per second, smooth over ten seconds, and require twenty continuous seconds before switching growth bands. Suspend progress during load, teleport and invalid measurements. Show measured g, orientation and pause cause in the panel.'],
 ['When supplies run out','After four continuous simulation hours without water or power, a planted plot sends one unit of dead plant matter to Harvest. Restoring supply resets the timer. Shade or low gravity alone pauses growth. Clear the output stack to free just that plot.'],
 ['Direct sun per row','Check a few points above each row against the sun direction. Count clear samples facing the sky. Terrain, roofs and passing ships cast shade. Half a row in direct sunlight earns half the progress. Stagger checks across frames and verify the game can report real sunlight before release.'],
 ['Night and shade','Plants keep their progress in darkness. No irrigation, growth power or ice is spent until direct sun returns. A passing shadow slows the affected row only. The calculator uses average exposure over the growing period, so the exact time depends on when the sun returns.'],
 ['Open air','Place garden beds outdoors with open sky. A player-built greenhouse could work if its glazing transmits sunlight in game. Test glass, eclipses, roof shadows and dawn before relying on them. Leave atmospheric requirements for a future version once local air and temperature can be checked reliably.'],
 ['Independent of HaxOrbital','Use measured acceleration in any world. If it cannot be measured, allow garden beds on supported static grids, identify mobile readings as unknown and keep general hydroponic crops available at baseline speed. Never infer orbit from altitude alone.']]],
 ['03','Controls and logistics',[
 ['Farm panel','Load a compatible cartridge in the numbered feed. Pick ripe crops manually and empty their output to replant. Show stage, remaining simulation time, effective g, power, ice, connected processor, live flow, demand and reason for any pause. Soil rows also show current sun exposure and minutes of sunlight still needed. Multi-select cells to apply a crop only to compatible slots.'],
 ['Galley panel','Search names, ingredients or benefits. Pick servings or a keep-stock count. Show available, reserved, missing and imported goods separately. Preview expiry, work time and personal rank. Use one confirmation to queue prerequisite jobs in dependency order. Predict spoilage against expected demand and stage fresh meals in small batches.'],
 ['Supply boundaries','Use the connected conveyor domain with owner access checks. Default to local grid storage. Crossing a dock requires both sides to opt into exports and imports. Exclude protected tanks, survival stores and player inventory. Players can hand-load the processor and move food or cartridges by hand. Irrigation always requires a working port connection.'],
 ['Avoid double spending','One elected coordinator per connected supply zone assigns jobs. Use stable block ID as tie-breaker and reserve inputs and output room together. Re-evaluate on dock, split or damage. Never pull a second copy while the first is in a machine.'],
 ['Priorities','Honor manual orders, then minimum emergency stocks, then routine replenishment. Consume oldest usable items first. Pause when storage is full. Cancellation returns unprocessed inputs once, leaving finished intermediates available to other recipes.'],
 ['Optional integration','HaxInventory could read stock goals, reservations and export permissions. Farm and kitchen panels must work independently. An LCD could show “Ready 3 · Growing 7 · Ice 18 min” plus the earliest shortage and the next three jobs. No mandatory shortcut.']]],
 ['04','World rules, data and recovery',[
 ['World presets','Creative defaults to a free cookbook and stage preview with hunger off. Standard uses gentle hunger and no lethal starvation. Expedition adds substrate, 1.25× drain and tighter storage. Allow independent hunger, spoilage, buffs and growth-speed controls.'],
 ['Existing worlds','Initialize each engineer once, fed with a starter kit. Check for inventory space and offer a claim button if full. Keep existing ice and cargo untouched until the player enables automatic draws on an Ice processor. No changes to existing terrain or spawns.'],
 ['Save with the world','Version player hunger, recipe credits, current effect and remaining times. Save per-cell cartridge, growth fraction, spent resources, pending harvest and per-station queue with unique job IDs. Use simulation ticks and checkpoint together. No offline catch-up by default.'],
 ['Failures and duplication','Persist each job as reserved, processing or delivered. Retry delivery idempotently after interruption. A split or destroyed grid reconciles outstanding reservations. Blueprint placement copies settings only. Never copy food, progress, an active buff or a personal rank.'],
 ['Multiplayer later','Start with local single-player. When supported, the server validates identity, access, distance, stock and completion. Replicate stage changes and panel data on demand. Test simultaneous harvest, trading and disconnects before enabling shared progression.'],
 ['Turning it off','Offer pause and prepare-for-removal actions. Stop new jobs, reconcile reservations, report custom items and blocks, and require a backup before content removal. Keep progress dormant. Never promise safe missing-definition loads until validated against the game.']]],
 ['05','Implementation gates',[
 ['A · Prove the game hooks','Verify port connectivity, bidirectional paths, custom consumables, item metadata, conveyor transfer, timekeeping, player identity, save callbacks, control panel access and usable buffs in a disposable world. If item data is unavailable, prototype distinct recipe and rank definitions. Avoid opaque inventory side files.'],
 ['B · First playable loop','An Ice processor, one connected rack, lettuce, ice, manual prep, three salads and a hunger meter. Test 0 g and 1 g, blocked ports, processor failover, automatic resumption and full inventory. Save mid-cycle, reload twice and confirm exactly one harvest. Validate the visual model at each stage.'],
 ['C · Signature dish','Check sunlit and shaded rows through sunset and reload. Add the bed, tomato, basil, wheat, Meep bean, fungus, culture cabinet, mill and cooker. Cook the signature meal through all ranks. Compare real weld times. Hand it to a second test identity and confirm the correct buff survives transfer.'],
 ['D · Colony scale','Complete the crop and dish lists, storage, processor, fermentation, drying, stock controls and optional integration. Profile 500 cells with batched updates and no per-frame crop physics. Test conveyor splits, dock transfers, loss of power and a depleted ice reserve.'],
 ['E · Distribution','Separate authored block and item content from runtime systems if required. Verify dependency detection and a clear missing-content message. Test a fresh install, upgrades and recovery before catalog submission. Keep multiplayer and unverified effects disabled until proven.'],
 ['Future migrations','When liquid water is available, retain the kg-equivalent buffer and accept both sources. If native hunger, farming, pressure or nutrition systems arrive, delegate supported mechanics and migrate once. Never charge hunger or water twice.']]]
]
function systems(){
 return `<div class="shell">${head('07','How the colony runs','Design targets for farm operation and the larger colony it should grow into. The calculations on this page are design targets. Engine support still needs to be tested.')}
 <div class="systemsnav">${systemsData.map(([n,t])=>`<button data-scroll="s${n}">${n} · ${t} ↓</button>`).join('')}</div>
 ${systemsData.map(([n,t,a])=>`<section id="s${n}">${section('Systems / '+n,t)}${notes(a)}</section>`).join('')}
 ${section('For review','Three decisions to try first')}
 ${notes([['How dependent on trade?','At 0 g, '+(totals[0]+totals[2])+' recipes are local. At 1 g with sunlight, '+(totals[0]+totals[1])+' are local. The draft reserves wheat and roots for gravity, algae and sky melon for free fall. Try the cookbook at both extremes. A gentler option would let racks grow slow, low-yield wheat.'],['How strong should mastery feel?','Try the same dish at all five ranks. Mastery increases duration within the limits for each type. Welding reaches +40% on a standard plate and +50% on an exceptional one.'],['How much pressure?','The draft gives 100 minutes from full to empty during ordinary play. Test a mining trip and a construction session before setting a harsher survival preset.']])}
 <div class="endbar">${jump('crops','Try a crop')}${jump('galley','Plan dinner')}</div></div>`
}
const pages={overview,crops:garden,galley,trade,hardware:equipment,survival,systems}
function sync(key){
 document.querySelectorAll('button[aria-pressed][data-key="'+key+'"]').forEach(b=>b.setAttribute('aria-pressed',String(state[key])===b.dataset.value))
}
function refresh(key){
 if(!key||key==='g'||key==='sun'||key==='water'){
  for(const prefix of ['crop','dish']){
   $(prefix+'-g').value=state.g
   $(prefix+'-gravity').textContent=state.g.toFixed(2)+' g'
  }
  list('dish')
 }
 if(!key||['g','sun','water','strain','crop','stage','system','face','turn','cells'].includes(key))cropCard()
 if(!key||['g','sun','water','strain','grade','rank','crew','action','count','dish'].includes(key))recipeCard()
 if(!key||key==='activity'||key==='food')clockCard()
 if(!key||key==='strain')document.querySelectorAll('.traitText').forEach(p=>p.textContent=traits[state.strain])
 if(!key||['surfaceWater','orbitWater','count','profile','kitchen','priority','transit','freight','strain','dish','rank'].includes(key))routeCard()
 if(key)sync(key)
}
function activeChapter(){
 const items=Object.keys(pages).filter(k=>$(k).getBoundingClientRect().top<=window.innerHeight*.28)
 const active=items.at(-1)||'overview'
 document.querySelectorAll('nav a').forEach(a=>a.hash==='#'+active?a.setAttribute('aria-current','location'):a.removeAttribute('aria-current'))
}
function render(){
 $('main').innerHTML=Object.entries(pages).map(([k,view])=>`<section class="chapter" id="${k}">${view()}</section>`).join('')
 list('crop')
 refresh()
 const target=document.getElementById(location.hash.slice(1))
 if(target)target.scrollIntoView()
 activeChapter()
}
document.addEventListener('click',e=>{
 if(e.target===$('viewer'))$('viewer').close()
 const el=e.target.closest('button,a')
 if(!el)return
 const {key,value,scroll,dish,zoom}=el.dataset
 if(zoom!==undefined){
  const d=devices[+zoom]
  $('enlarged').innerHTML=`<figure class="graph">${illustration(d)}</figure><h3>${d[0]}</h3><p>${d[2]} · ${d[3]} · ${d[4]}</p>`
  $('viewer').showModal()
 }
 if(el.id==='dismiss')$('viewer').close()
 if(el.dataset.origin!==undefined){
  $('origin-filter').value=el.dataset.origin
  $('local').checked=false
  $('role-filter').value=$('dish-search').value=$('dish-filter').value=''
  state.dish=origins.indexOf(+el.dataset.origin)
  list('dish')
  refresh('dish')
  $('dish-results').scrollTop=0
 }
 if(dish!==undefined){
  $('origin-filter').value=''
  state.dish=+dish
  $('role-filter').value=$('dish-search').value=$('dish-filter').value=''
  $('local').checked=false
  list('dish')
  refresh('dish')
  $('dish-results').scrollTop=0
 }
 if(scroll)$(scroll).scrollIntoView()
 if(!key)return
 if(key==='count')$('count').value=value
 state[key]=typeof state[key]==='number'?+value:value
 refresh(key)
 if(key==='count')$('plan').scrollIntoView()
 if(key==='rank')document.querySelector('.rankline[aria-pressed="true"]')?.focus({preventScroll:true})
 if(key==='stage')document.querySelector('[data-key="stage"][aria-pressed="true"]').focus({preventScroll:true})
})
document.addEventListener('input',e=>{
 const {id,value}=e.target
 if(id==='local'||id.endsWith('-filter')||id.endsWith('-search')){list(id.startsWith('crop-')?'crop':'dish');return}
 const key=id==='menu'?'dish':id==='quantity'?'count':id.endsWith('-g')?'g':id
 if(id==='menu'){
  $('tier-filter').value=$('origin-filter').value=$('role-filter').value=$('dish-search').value=$('dish-filter').value=''
  $('local').checked=false
  list('dish')
 }
 if(!Object.hasOwn(state,key)||!e.target.validity.valid||value==='')return
 state[key]=Number(value)
 refresh(key)
})
document.addEventListener('change',e=>{
 if(e.target.type==='number')e.target.value=state[e.target.id==='quantity'?'count':e.target.id]
})
addEventListener('scroll',activeChapter,{passive:true})
render()
