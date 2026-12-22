// Shared crop, meal and freight controls in the portable review.
function networkTeaser(){
 return `<div class="bridge">
 <div>${illustration(devices[0])}</div>
 <div><small>Surface ↔ Orbit</small><h2>Two farms, one kitchen</h2>
 <p>Grow barley in the sun and saffron in free fall. Bring them together for a bowl of Saffron dockyard paella.</p>
 <a class="button" href="#trade" data-dish="${dishes.findIndex(d=>d.name==='Saffron dockyard paella')}">Plan a delivery →</a></div>
 <div>${illustration(devices[1])}</div></div>
 <div class="mix">${totals.map((n,i)=>`<a href="#galley" data-origin="${i}"><b>${n}</b> ${originNames[i]} ↗</a>`).join('')}</div>
 <p class="caption">Reference sites have every station, full sunlight at 1 g and a second farm in free fall. The ${totals[0]} flexible dishes count toward both local menus.</p>`
}
const gradeName=g=>g+' · '+grades[g-1]
const strainPicker=()=>`<label>Seed strain</label>${chips('strain',strains)}<p class="traitText">${traits[state.strain]}</p>`
function breeding(){
 return `${section('Selective breeding','Choose what to improve')}
 ${notes([['Build the archive','Assemble lettuce, tomato, wheat, potato, Meep bean or Cap cluster cartridges. Choose Open laboratory in the Genetics laboratory control panel. Follow donor links to unlock the other 50 varieties using fresh crops. Sequence unfamiliar produce to recover the base genome.'],['Select two parents','Grow the same crop in separate plots. Supply two fresh units from each, a blank cartridge and a recycled nutrient. Compare grade and vigor, then choose a trial trait. Tending and favorable conditions improve your breeding stock.'],['Preserve your line','Complete three harvests to stabilize a new trait. Cross stable lines to keep up to two inherited traits alongside a new trial. Back up your best strains with Copy. Synthesis restores only the base genome.']])}
 ${table(['Seed line','Benefit and tradeoff'],strains.map((v,i)=>[v,traits[i]]))}
 <p>Try a strain in the crop atlas or delivery planner. For comparison the calculators assume you already bred that strain for every variety. In the laboratory, Hardy doubles outage tolerance, Keeping extends produce life by 50% and Adapted reduces gravity penalties. These and multi-trait lines are available in game. The calculators below model individual starter traits.</p>
 ${section('Ingredient quality','What makes a better harvest?')}
 ${notes([['A crop’s best home','Start at grade 3. Most garden crops earn one grade at 0.70–1.30 g. Prairie oats, Ridge barley, Flare radish and Pearl garlic prefer 0.30 to below 0.70 g. Outside the preferred band lose one grade. Tend plants to add one grade.'],['The advantage of free fall','Hydroponics gain one grade at 0.10 g or less. A stable dark cabinet also adds one. Low-g specialists include Cloud curds, Veil fungus, Eclipse saffron and Halo vanilla. Use the low-g cartridge in a rack or pod. Veil fungus has a dark insert and internal mist feed.'],['From harvest to plate','Apply the seed trait last, then clamp to grades 1–5. Growth uses the sampled gravity band and the vigor of the planted line. Temperature preferences can follow when reliable climate data is available.']])}`
}
function trade(){
 return `<div class="shell">${head('04','Surface to orbit','Plan a shipment for the selected dish. Compare two sites with their own growing systems. Pick where to cook and decide whether ice, electricity, freight or quality matters most.')}
 <div class="split orderInputs">
 <div class="card"><small>01 / Order</small><div class="unit"><label for="menu">Dish</label>${jump('galley','Cookbook')}</div>
 <select id="menu">${[3,0,1,2].map(k=>`<optgroup label="${originNames[k]}">${dishes.filter(d=>origins[d.i]===k).map(d=>`<option value="${d.i}">${d.name}</option>`).join('')}</optgroup>`).join('')}</select>
 <div class="unit"><label for="quantity">Servings</label><input id="quantity" type="number" value="1" min="1" max="150"></div>
 <label for="profile">Surface site</label>
 <select id="profile">${profiles.map(([name,g,sun],i)=>`<option value="${i}">${name} · ${g} g · ${sun}% sun</option>`).join('')}</select>
 <label>Surface irrigation</label>${chips('surfaceWater',['Connected','Offline'])}
 <label>Orbital irrigation</label>${chips('orbitWater',['Connected','Offline'])}
 <p class="mountnote">Each site needs its own conveyor route to a powered Ice processor. Offline sites can still receive food and cook. These switches are independent of the local crop preview.</p>
 <label>Kitchen</label>${chips('kitchen',['Surface','Orbit'])}
 <label>Priority</label>${chips('priority',priorities)}</div>
 <div class="card"><small>02 / Production & transport</small>
 <div class="unit"><label for="transit">Door-to-door minutes</label><input id="transit" type="number" min="0" max="1440" value="${state.transit}"></div>
 <label>Freight</label>${chips('freight',freightModes)}
 <p>Fresh produce lasts 90 minutes, chilled 360 and dried 480. Drying costs one ingredient grade. Only exported crops travel.</p>
 ${strainPicker()}</div></div>
 <div id="route" aria-live="polite"></div>
 ${section('Logistics','Keep a colony supplied')}
 ${notes([['Preserve before launch','Fresh and chilled cargo keep their grade. The dryer seals up to four units per slot in four minutes. A four-slot dryer processes 16 units per wave. Hold later harvests on the plant until their slot opens. Add a separate drying pass before takeoff. Assume the galley can use dried ingredients directly.'],['Plan the crossing','Time includes loading, transit, docking and unloading. The delivery check assumes fresh stock at dispatch, powered cooling and a single shipment. A real order must deduct previous aging and leave enough shelf life to finish prep. Switching containers never resets age.'],['Schedule the harvest','Choose target meals, pantry reserve and minimum grade per dish. Expand the queue into crop units, deduct usable stock and in-flight orders, then round up to whole harvests. Stagger planting to finish together. Rotate to the next deficit when a cell clears.'],['Coordinate with HaxInventory','Publish demand by variety, grade and use-by time. Reserve seed parents, life-support ice and local meal quotas first. Balance only like-tagged containers. Automated dock transfers need export and import enabled on opposite ends. The ship can still push surplus manually.'],['Recover safely','Give shipments a persistent order ID. An undock pauses pickup. Count dispatched stock once until receipt, loss or cancellation is confirmed. Recompute deficits on network changes, spoilage or a missed harvest. Never spawn missing ingredients.'],['Start small','A pod connected to a powered Ice processor plus a manual prep kit can sustain one engineer on lettuce. The special menus reward a second farm. Neither HaxInventory nor HaxOrbital is required. Use the farm queue and manual transport when playing independently.']])}
 <div class="endbar">${jump('crops','Breed a crop')}${jump('hardware','Explore equipment')}</div></div>`
}
function routeCard(){
 const d=dishes[state.dish],n=state.count
 $('menu').value=state.dish
 if(+$('quantity').value!==n)$('quantity').value=n
 if(+$('count').value!==n)$('count').value=n
 const p=orderPlan(d,n,state)
 if(p.blocked){
  $('route').innerHTML=`<div class="card plan"><small>03 / ${d.name}</small><p class="warning"><b>Order blocked · No irrigation</b><br>${p.blocked.join(', ')} cannot grow at any connected site. Restore the ${state.surfaceWater&&state.orbitWater?'surface and orbital':state.surfaceWater?'surface':'orbital'} conveyor supply. The order stays queued without consuming ice.</p></div>`
  return
 }
 const effect=p.viable?reward(d,state.rank,p.grade):null
 const stats=p.farms.map((f,i)=>`<div class="depot">${illustration(devices[i])}<div><small>${f.name} · ${f.gravity} g</small><b>${f.cells} cell${f.cells===1?'':'s'}</b><span>${round(f.ice)} kg ice · ${+f.energy.toFixed(2)} kWh</span><span class="pumpLabel">${f.water?'Irrigation offline':f.pumps?f.pumps+' × Ice processor':'No growing demand'}</span></div></div>`)
 const shipment=p.rows.filter(r=>r.ship).map(r=>r.need+' × '+label(r.key)).join(', ')
 const heading=p.cargo?p.farms[1-state.kitchen].name+' → '+p.farms[state.kitchen].name:'Local supply'
 const notice=!p.cargo?'No shipment needed. All ingredients can grow at the kitchen site.':p.viable?
  `${freightModes[state.freight]} cargo arrives with ${p.shelf-state.transit} min left. ${p.prepTime?'Allow '+p.prepTime+' min to dry the shipment.':''}`:
  `Cargo expires before unloading finishes. Keep the trip under ${p.shelf} minutes, change preservation or choose another menu.`
 $('route').innerHTML=`<div class="card plan"><small>03 / ${d.name} · ${n} serving${n===1?'':'s'}</small>
 <div class="depots">${stats[0]}<b>${!p.cargo?'·':state.kitchen?'→':'←'}</b>${stats[1]}</div>
 <p class="${p.viable?'positive':'warning'}"><b>${heading}${shipment?' · '+shipment:''}</b><br>${notice}</p>
 ${table(['Crop','Location','System','Cells','Need','Surplus','Cycle','Grade'],p.rows.map(r=>[label(r.key),p.farms[r.site].name,names[r.type],r.cells,r.need,r.spare,r.minutes+' m',r.grade]))}
 ${metrics([['Freight',p.cargo+' units'],['Ice incl. kitchen',round(p.ice)+' kg'],['Grow energy',+p.energy.toFixed(2)+' kWh'],['Ready for prep',p.viable?p.arrival+' min':'Blocked']])}
 <p>The two sites grow whole harvests in parallel and make one shipment. The surface preset here is independent of the local gravity slider. The orbital site stays at 0 g. Includes ${round(p.galleyIce)} kg of process ice. Energy covers cells and their shared processors sized for peak flow. Kitchen power is separate. Harvest times assume enough cells to plant the entire order at once.</p>
 ${p.viable?`<h3>${ranks[state.rank]} · ${gradeName(p.grade)} ingredients</h3>
 <p>${effect.name} +${effect.pct}% for ${effect.mins} minutes. The recipe restores ${d.food} hunger. ${jump('galley','Change chef mastery')}</p>`:''}
 <hr><small>Compare priorities · same order</small>
 ${table(['Strategy','Units shipped','Ice (kg)','Grow kWh','Grade','Prep starts'],priorities.map((l,i)=>{
  const a=orderPlan(d,n,{...state,priority:i})
  return [i===state.priority?'✓ '+l:l,a.cargo,round(a.ice),+a.energy.toFixed(2),a.grade||'—',a.viable?a.arrival+' min':'Expired']
 }))}<p>Each crop goes to one eligible site. Ties prefer fewer exports, higher grade, then lower energy. Shipment size counts produce units, regardless of mass. The planner checks expiry after allocation.</p></div>`
}
