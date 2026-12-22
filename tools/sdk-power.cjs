// Opt-in native power trial. Transform only Build-Mod's isolated staging copy.
// Replacing the grid-block object builder is not a migration for existing saves.
const fs=require("node:fs"),p=require("node:path"),vm=require("node:vm")
const assert=require("node:assert/strict")
const {root,ids,order,stem,write}=require("./sdk-catalog.cjs")
const [mode,sdkRoot,staged]=process.argv.slice(2)
assert(["stage","verify"].includes(mode))
const build=p.dirname(p.resolve(staged))
assert.equal(p.dirname(build),p.join(root,"bin"))
assert.match(p.basename(build),/^power-build-\d{8}-\d{6}-\d{3}$/)
assert.equal(p.basename(staged),"HaxHarvest")
const load=file=>JSON.parse(fs.readFileSync(file,"utf8").replace(/^\uFEFF/,""))
const vanilla=file=>load(p.join(sdkRoot,"GameData/Vanilla/Assets",file)).$Value
const electricity=vanilla("System/ResourceTypes/Electricity.def")
assert.equal(electricity.Name,"ResourceElectricity")
assert.equal(electricity.FlowRateUnits,"Kilowatts")
const production=vanilla("Templates/Blocks/BaseDefinitions/ProductionPowerableBlockDefinition.partialdef")
const power=vanilla("Templates/Blocks/BaseDefinitions/PowerableBlockDefinition.def")
const cargo=vanilla("Templates/Blocks/BaseDefinitions/CargoContainersFunctionalBlockDefinition.partialdef").Manipulator
assert.equal(production.BaseDefinition,power.Guid)
assert.equal(production.Manipulator.ConsumedResource.Type,electricity.Guid)
const devices=vm.runInNewContext(fs.readFileSync(p.join(root,"catalog.js"),"utf8")+"\n;devices")
const lookup={bed:"GardenBed",hydro:"HydroponicRack",culture:"CultureCabinet",ice:"IceProcessor",
 mill:"IngredientMill",prep:"PrepCounter",cook:"Kitchen",ferment:"Fermenter",dryer:"VacuumDryer",
 fridge:"ColdLocker",tile:"HydroponicPod",largeice:"IceProcessorLarge",recycler:"NutrientRecycler",serve:"MealDispenser"}
const rated={}
for(const [name,,,capacity,rate,,,tag] of devices){
 const key=lookup[tag]??tag
 assert(key && !rated[key],"Unknown or duplicate device "+name)
 const kw=Number.parseFloat(rate)*(rate.includes(" per ")?Number.parseInt(capacity,10):1)
 assert(rate.includes(" kW") && kw>0 && Number.isFinite(kw),name+" needs a rated grid load")
 rated[key]=kw
}
assert.deepEqual(Object.keys(rated).sort(),order.slice().sort())
assert.equal(rated.GeneticsLab,60)
assert.equal(rated.CompactGeneticsLab,15)
const oldSlot="91e12dcf-837b-4bec-8269-cf48c52a1e1f"
const newSlot="4f2bc5f9-6a6d-4347-a1eb-5937cbce6727"
const templates={}
for(const side of ["Server","Client"]){
 const prefix="Templates/BasePowerableBlockBreakable_"+side
 const components=vanilla(prefix+"Composition.partialdef").Manipulator.Components
 const builders=vanilla(prefix+".partialdef").Manipulator._entity.ObjectBuilders
 const extract=t=>t.Changed.find(x=>x.Index===t.Keys.indexOf(newSlot)).Value
 const type=extract(components).Type,builder=extract(builders)
 assert(type.endsWith(".PowerableBlockComponent"))
 assert(builder.$Type.endsWith(".PowerableBlockObjectBuilder")&&builder.Enabled&&!builder.WasSupplied)
 // The older server template is migrated by the SDK on import. A 4.1
 // definition must already use the modern fields in the client template.
 if(builder.PreviewOnly===false){
   delete builder.PreviewOnly
   builder.Generated=false
   builder.EphemeralFirstItem=false
 }
 templates[side]={type,builder}
}
assert.deepEqual(templates.Client,templates.Server)
const tags=["GridBlockComponent","MaxHealthComponent","IBoundsProvider"]
function switchSlot(table,value){
 const index=table.Keys.indexOf(oldSlot)
 assert(index>=0&&!table.Keys.includes(newSlot))
 table.Keys[index]=newSlot
 table.Removed.push(oldSlot)
 table.Changed=table.Changed.filter(c=>c.Index!==index)
 table.Changed.push({Kind:"Insert",Index:index,Value:value})
 table.Changed.sort((a,b)=>a.Index-b.Index)
}
function checkSlot(table){
 assert(!table.Keys.includes(oldSlot)&&table.Removed.includes(oldSlot))
 assert.equal(table.Keys.filter(k=>k===newSlot).length,1)
 const entry=table.Changed.find(c=>c.Index===table.Keys.indexOf(newSlot))
 assert.equal(entry.Kind,"Insert")
 return entry.Value
}
for(const key of order){
 const target=part=>p.join(staged,mode==="stage"?"Assets":"Content",stem(key)+part+(mode==="stage"?".partialdef":".def"))
 const block=load(target("Block"))
 if(mode==="stage"){
   const v=block.$Value
   assert(v.DefinitionType.endsWith(".FunctionalBlockDefinition"))
   v.BaseDefinition=power.Guid
   v.DefinitionType=production.DefinitionType
   for(const field of ["Density","Recipe","RecipeEfficiency","PCU"])v.Manipulator[field]=cargo[field]
   v.Manipulator.ConsumedResource={Type:electricity.Guid,Amount:rated[key]}
   v.Manipulator.ConsumptionPriority=production.Manipulator.ConsumptionPriority
   write(target("Block"),block)
 }else{
   assert(block.$Type.endsWith(".PowerableBlockDefinitionObjectBuilder"))
   assert.equal(block.$Value.Guid,ids.blocks[key].block)
   assert.deepEqual(block.$Value.ConsumedResource,{Type:electricity.Guid,Amount:rated[key]})
   assert.equal(block.$Value.Recipe,cargo.Recipe)
 }
 for(const side of ["Server","Client"]){
   const composition=load(target(side+"Composition"))
   const prefab=load(target(side))
   const comp=composition.$Value.Manipulator??composition.$Value
   const entity=(prefab.$Value.Manipulator??prefab.$Value)._entity
   const {type,builder}=templates[side]
   assert.equal(comp.Guid,ids.blocks[key][side.toLowerCase()])
   assert.equal(entity.Definition,comp.Guid)
   const component={Definition:ids.blocks[key].block,Type:type}
   if(mode==="stage"){
     for(const doc of [composition,prefab])doc.$Bundles.Game2=block.$Bundles.Game2
     switchSlot(comp.Components,component)
     switchSlot(entity.ObjectBuilders,builder)
     // The stock power template binds bounds to fracture geometry. These rigid
     // meshes retain the cargo template's block-based bounds provider.
     for(const tag of tags){
       assert(!comp.TagSlots.ModifiedKeys.some(t=>t.$Key===tag))
       comp.TagSlots.ModifiedKeys.push({$Key:tag,$Value:newSlot})
     }
     write(target(side+"Composition"),composition)
     write(target(side),prefab)
   }
   assert.deepEqual(checkSlot(comp.Components),component)
   assert.deepEqual(checkSlot(entity.ObjectBuilders),builder)
   for(const tag of tags)assert.equal(comp.TagSlots.ModifiedKeys.find(t=>t.$Key===tag).$Value,newSlot)
 }
}
if(mode==="verify")write(p.join(build,"native-power.json"),{units:"kW",rated})
console.log("Native power "+mode+":",order.length,"devices,",Object.values(rated).reduce((n,v)=>n+v,0),"kW total at one of each.")
