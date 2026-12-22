// Regenerate editable SDK definitions. Run sdk-catalog-icons.cjs separately for art.
// Preserve the original asset paths, component slots and first three recipe keys.
const path=require("node:path"),assert=require("node:assert/strict")
const {
 compact,compactStacks,galleyDish,groups,ids,plants,prep,dishes,buffs,cartridge,produce,ingredient,meal,sites,slots,order,additional,
 read,write,asset,meta,guid,itemId,stem,seedName,assets
}=require("./sdk-catalog.cjs")
const textFile="HaxHarvest.loc-texts",labels=read(textFile)
const ice="6ae64849-8c10-4341-88da-dbe385cbb3bb"
const kit={
 CultureCabinet:[1.5,2,"Culture cabinet","Grow fungi and dark cultures without sunlight. Connect an ice processor and load a cartridge in each numbered feed."],
 IngredientMill:[1,1,"Ingredient mill","Mill grains, seeds and beans into flour, oil, milk and other cooking ingredients.","Mill"],
 PrepCounter:[2,1,"Prep counter","Prepare fresh meals and mix ingredients. Use a genetics lab for new crop varieties.","Prep"],
 Fermenter:[1,1.5,"Fermenter","Combine harvested crops with cultures to produce curd, paste, pickles and kraut.","Fermenter"],
 VacuumDryer:[1.5,1,"Vacuum dryer","Dry harvested ingredients and prepare long-lasting rations.","Dryer"],
 ColdLocker:[1,2,"Cold locker","Store freshly harvested crops, prepared ingredients and finished meals."],
 NutrientRecycler:[1,1.5,"Nutrient recycler","Recover nutrients from dead plant matter. Use them in a genetics lab."],
 MealDispenser:[1,1.5,"Meal dispenser","Load prepared meals and select a serving at the block."],
 CompactIngredientMill:[.5,1,"Compact ingredient mill","All milling recipes at half speed. Eight stacks.","Mill"],
 CompactFermenter:[.5,1,"Compact fermenter","All fermentation recipes at half speed. Eight stacks.","Fermenter"],
 CompactVacuumDryer:[.5,1,"Compact vacuum dryer","All drying recipes at half speed. Eight stacks.","Dryer"],
 CompactNutrientRecycler:[.5,1,"Compact nutrient recycler","Recycle two dead plant matter into one nutrient at half speed."],
 CompactColdLocker:[.5,1,"Compact cold locker","Chill up to 12 stacks with two minutes of backup cooling."],
 CompactMealDispenser:[.5,1,"Compact meal dispenser","Store up to eight stacks of prepared meals. Soonest expiry first."],
 CompactGalley:[1,1.5,"Compact galley","Basic hot and cold meals from raw ingredients at half speed. Eight stacks.","Galley"],
 CulturePod:[.5,1.5,"Culture pod","One dark culture cell. Connect a powered ice processor and insert a culture cartridge."],
 CompactGardenBed:[.5,.5,"Compact garden bed","One garden plot. Face up in gravity and direct sunlight. Connect an ice processor."],
 GeneticsLab:[1.5,2,"Genetics lab","Develop new crop varieties from fresh produce, nutrients and empty cartridges. Stores 32 stacks."],
 CompactGeneticsLab:[.5,1.5,"Compact genetics lab","Develop new crop varieties from fresh produce, nutrients and empty cartridges. Stores eight stacks."]
}
assert.deepEqual(Object.keys(kit),additional)
const stations={Cooker:"kitchen"}
for(const [key,[,,name,,station]] of Object.entries(kit))if(station&&!compact.includes(key))stations[station]=name.toLowerCase()
const siteNames={Bed:"a garden bed",Hybrid:"a garden bed, hydroponic pod or rack",Dark:"a culture cabinet or pod",Flow:"a hydroponic pod or rack",Orbit:"a hydroponic pod or rack"}
const seedKeys=[],byId=Object.fromEntries(plants.map(p=>[p.id,p]))
const mass={ice:1}
function portion(parts){
 return Object.entries(parts).reduce((n,[id,count])=>n+count*(mass[id]??portion(prep[id][2])),0)
}
const recipeText=parts=>Object.entries(parts).map(([key,n])=>
 (key==="ice"?n+" kg ice":n+" × "+(byId[key]?.name||prep[key][0]))).join(", ")
function label(key,name,desc){
 const root="HaxHarvest_"+key
 labels[root+"Name"]=name
 labels[root+"Description"]=desc
 return {Name:root+"Name",Description:root+"Description"}
}
function item(key,name,description,weight){
 const relative="Items/"+key
 const def=read("Items/DriftLettuce.def")
 const info=label(key,name,description)
 Object.assign(def.$Value,{Guid:itemId(key),DisplayName:info.Name,Description:info.Description,
   Icon:"{G}"+guid(relative+"_Icon.png"),MassPerUnit:Math.round(weight*10000)/10000})
 asset(relative+".def",def)
 meta(relative+"_Icon.png")
}
for(const plant of plants){
 const where=siteNames[plant.system]
 assert(where)
 const key=cartridge(plant)
 seedKeys.push(key)
 const source=ids.starters.includes(plant.id)?"Assemble four from one Wire and one Glass.":"Develop in a genetics lab."
 item(key,plant.name+" cartridge",source+" Load a numbered seed feed on "+where+". Reuse after harvest.",.15)
 const unit=mass[plant.id]={Grain:.10,Leaf:.075,Root:.12,Herb:.04,Spice:.025,Culture:.075,Protein:.10,Fruit:.125}[plant.family]
 assert(unit>0)
 item(produce(plant),plant.name,"Grown in "+where+". "+plant.tip,unit)
}
for(const [key,[name,station,parts]] of Object.entries(prep)){
 const how="Make at the "+stations[station]+" with "+recipeText(parts)+"."
 item(ingredient(key),name,how,mass[key]=portion(parts))
}
for(const d of dishes){
 const how="Prepare at the "+stations[d.station]+(galleyDish(d)?" or compact galley":"")+" with "+recipeText(d.parts)+"."
 const buff=buffs[d.buff]
 item(meal(d),d.name,d.type.label+" · "+d.shelf+" at ambient temperature. "+how+" "+d.food+" food. "+buff[0]+" for "+d.mins+" min at novice, grade 3.",d.type.kg)
}
item("TomatoSalad","Tomato salad","Fresh meal · 3 days at ambient temperature. Two Drift lettuce and one Orbit tomato. 35 food.",.5)
item("TomatoFlatbread","Tomato flatbread","Fresh meal · 7 days at ambient temperature. Two Sun wheat and one Orbit tomato. 44 food.",.5)
item("Nutrients","Plant nutrients","Recycle two units of dead plant matter. Use in a genetics lab.",.15)
item("EmptyCartridge","Empty cartridge","Assemble four from one Wire and one Glass. Load a genetics lab to produce seed cartridges.",.15)
const recipeFile="Recipes/AssemblerHarvest.partialdef"
const assembler=read(recipeFile),patch=assembler.$Value.Manipulator.Recipes
const first=["LettuceCartridge","TomatoCartridge","WheatCartridge"]
patch.Keys=patch.Keys.slice(0,10+first.length)
patch.Changed=patch.Changed.slice(0,first.length)
const active=new Set(ids.starters.map(id=>cartridge(byId[id])).concat("EmptyCartridge"))
for(const seed of [...seedKeys,"EmptyCartridge"]){
 if(first.includes(seed))continue
 const file="Recipes/"+seed+".def"
 const recipe=read("Recipes/LettuceCartridge.def")
 const v=recipe.$Value
 v.Guid=guid(file)
 for(const part of ["Inputs","Outputs"])for(const [i,x] of v[part].entries())x.Key=guid(file+part+i)
 v.Outputs[0].Value.Item=itemId(seed)
 asset(file,recipe)
 // Keep the GUIDs for saved queues resolvable, but do not advertise old
 // non-starter recipes in any assembler's RecipeDefinitions.
 if(!active.has(seed))continue
 patch.Changed.push({Kind:"Insert",Index:patch.Keys.length,Value:v.Guid})
 patch.Keys.push(guid(file+"membership"))
}
write(path.join(assets,recipeFile),assembler)

labels.HaxHarvest_HydroponicPodDescription="Mount in any orientation. Connect an ice processor and load one hydroponic cartridge. Clear Harvest to free the plot."
labels.HaxHarvest_HydroponicRackDescription="Mount in any orientation. Connect an ice processor and load hydroponic cartridges in up to four numbered feeds."
labels.HaxHarvest_GardenBedDescription="Requires gravity and direct sunlight. Face the soil up, connect an ice processor and load garden cartridges in the numbered feeds."
labels.HaxHarvest_KitchenDescription="Cook hot meals and prepared ingredients here. Load the recipe ingredients and choose a dish from the block controls."
for(const [key,systems] of Object.entries(sites)){
 const accepted=plants.filter(p=>systems.includes(p.system))
 const template=key==="CultureCabinet"?"HydroponicRack":compact.includes(key)?"HydroponicPod":key
 const count=slots(key)
 for(let i=1;i<=count+1;i++){
   const output=i>count
   const suffix=(output?"Harvest":seedName(i))+".def"
   const inv=read(stem(template)+suffix)
   inv.$Value.Guid=guid(stem(key)+suffix)
   inv.$Value.WhitelistedItems=accepted.map(p=>ids.crops[p.id][output?"produce":"seed"])
   if(output)inv.$Value.WhitelistedItems.push(ids.dead)
   asset(stem(key)+suffix,inv)
 }
}
const raw=Object.values(ids.crops).map(x=>x.produce),intermediate=Object.values(ids.prep),meals=Object.values(ids.meals)
function inventory(key){
 const [,,label,,station]=kit[key]
 const base=key.replace(/^Compact/,"")
 let allowed,stacks=32
 if(base==="ColdLocker"){allowed=[...raw,...intermediate,...meals];stacks=48}
 else if(base==="MealDispenser")allowed=[...meals]
 else if(base==="NutrientRecycler"){allowed=[ids.dead,ids.nutrient];stacks=2}
 else if(base==="GeneticsLab")allowed=[...raw,...Object.values(ids.crops).map(x=>x.seed),ids.nutrient,ids.emptyCartridge]
 else {
   assert(station)
   if(station==="Galley")allowed=[...raw,ice,...dishes.filter(galleyDish).map(d=>ids.meals[d.i]),ids.meals.TomatoSalad,ids.meals.TomatoFlatbread]
   else allowed=[...raw,...intermediate,ice,...dishes.filter(d=>d.station===station).map(d=>ids.meals[d.i])]
   if(key==="PrepCounter")allowed.push(ids.meals.TomatoSalad,...Object.values(ids.crops).map(x=>x.seed),ids.nutrient)
 }
 // Food that spoils must remain a valid item in its current container.
 if(!allowed.includes(ids.dead))allowed.push(ids.dead)
 const inv=read("HydroponicRack/HydroponicRack_Seeds.def")
 const title="HaxHarvest_"+key+"InventoryName"
 labels[title]="{Entity} · "+(station?"Ingredients and products":base==="GeneticsLab"?"Genetics":base==="NutrientRecycler"?"Recycling":base==="MealDispenser"?"Meals":"Food")
 Object.assign(inv.$Value,{Guid:ids.blocks[key].inventory,MaxStacks:compactStacks[key]??stacks,
   WhitelistedTypes:station?"Ore, Component":"Component",WhitelistedItems:allowed,
   InventoryName:title,PreventStockpilingFromAddingItems:false,PreventStockpilingFromRemovingItems:false,ExcludeFromCapacityStats:false})
 if(compact.includes(key))inv.$Value.MaxMass=key==="CompactNutrientRecycler"?25:100
 asset(stem(key)+"Inventory.def",inv)
}
const parts=["Block.partialdef","Kind.def","Model.partialdef","ClientComposition.partialdef","ServerComposition.partialdef","Client.partialdef","Server.partialdef","Binding.partialdef"]
function block(key){
 const [w,h,name,description]=kit[key]
 meta(key)
 label(key,name,description)
 const template=key==="CultureCabinet"?"HydroponicRack":sites[key]?"HydroponicPod":"IceProcessor"
 const map=new Map(parts.map(part=>[guid(stem(template)+part),guid(stem(key)+part)]))
 const before=ids.blocks[template],after=ids.blocks[key]
 if(after.feeds.length){
   before.feeds.forEach((slot,i)=>map.set(slot,after.feeds[i]))
   map.set(before.harvest,after.harvest)
 }else{
   map.set(before.inventory,after.inventory)
   inventory(key)
 }
 for(const part of parts){
   const orig=read(stem(template)+part)
   const doc=JSON.parse(JSON.stringify(orig),(_,v)=>typeof v==="string"?map.get(v)||v.replace("HaxHarvest_"+template,"HaxHarvest_"+key):v)
   const dst=doc.$Value.Manipulator||doc.$Value
   assert.equal(dst.Guid,guid(stem(key)+part))
   if(part==="Kind.def"){
     dst.BlockGroups[0].Key=guid(stem(key)+"membership")
   }
   if(part==="Block.partialdef")dst.UIData.Icon="{G}"+guid(stem(key)+"Icon.png")
   if(part==="Model.partialdef"){
     const dummies=read("IceProcessor/IceProcessor_Model.partialdef").$Value.Manipulator.Dummies
     const low=.125-h/2
     const small=compact.includes(key),galley=key==="CompactGalley"
     const depth=small?.5:key==="GeneticsLab"?1.5:1
     const portZ=depth===1?.375:.125,axis=galley ? -.125 : .125
     const terminal=galley ? 1 : small&&!sites[key] ? .75 : .25
     const centers={TerminalFront:[.125,low+terminal,Number((.125-depth/2+.018).toFixed(3))],ConveyorLeft:[.125-w/2,low+.25,portZ],
       ConveyorRight:[.125+w/2,low+.25,portZ],ConveyorBottom:[axis,low,portZ],
       ConveyorBack:[axis,low+.25,.125+depth/2],Particles:[.125,.125,.125]}
     dummies.Changed=dummies.Changed.filter(c=>c.Value.Name!=="ConveyorTop"&&!(small&&sites[key]&&c.Value.Name==="ConveyorBack"))
     dummies.Keys=dummies.Changed.map((change,i)=>{
       change.Index=i
       const dummy=change.Value
       const [X,Y,Z]=centers[dummy.Name]
       dummy.Transform.Transform.Position={X,Y,Z}
       return guid(stem(key)+dummy.Name)
     })
     dst.Dummies=dummies
     for(const [i,suffix] of ["_Foundation","_Assembly",""].entries()){
       const stage=dst.BuildProgressModels[i]
       stage.Key=guid(stem(key)+"progress"+suffix)
       stage.Value.Model="{G}"+guid(key+"/Geometry/"+key+suffix+".model")
     }
     dst.Model=dst.BuildProgressModels[2].Value.Model
   }
   asset(stem(key)+part,doc)
 }
}
for(const key of additional)block(key)
const templateGroup=read("HydroponicPod/HydroponicPod_Group.def")
for(const [index,[title,keys]] of groups.entries()){
 const file=stem(keys[0])+"Group.def"
 const group=structuredClone(templateGroup)
 const value=group.$Value
 value.Guid=guid(file)
 value.Order=110+index
 if(index){
   value.Name="HaxHarvest_"+keys[0]+"GroupName"
   value.Subcategories[0].Key=guid(file+"subcategory")
 }
 labels[value.Name]="HaxHarvest · "+title
 asset(file,group)
 for(const [slot,key] of keys.entries()){
   const kindFile=stem(key)+"Kind.def"
   const kind=read(kindFile)
   kind.$Value.OrderingPriority=slot+1
   kind.$Value.BlockGroups[0].Value=value.Guid
   write(path.join(assets,kindFile),kind)
 }
}
write(path.join(assets,textFile),labels)
write(path.join(__dirname,"sdk-ids.json"),ids)
console.log("Prepared",order.length,"blocks,",active.size,"assembler recipes,",Object.keys(ids.meals).length,"meals.")
