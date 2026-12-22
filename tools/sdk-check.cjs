const fs=require("node:fs"),p=require("node:path"),assert=require("node:assert/strict")
const root=p.resolve(__dirname,"..")
const project="HaxHarvest"
const {compact,compactStacks,galleyDish,slots:feedCount,groups,ids:manifest,plants,prep,dishes,order,additional,cartridge,produce,ingredient,meal,itemId}=require("./sdk-catalog.cjs")
assert.deepEqual(JSON.parse(fs.readFileSync(p.join(__dirname,"sdk-ids.json"),"utf8")),manifest,"Stale SDK manifest")
// In catalog order. Dims are the half-extents, in metres.
const dimensions={
 HydroponicPod:[.25,.75,.25], IceProcessor:[.25,.75,.25],
 IceProcessorLarge:[.75,1,.75], HydroponicRack:[1.25,.75,.25], GardenBed:[1.25,.25,.25],
 Kitchen:[1.25,1.25,.5], CultureCabinet:[.75,1,.5], IngredientMill:[.5,.5,.5],
 PrepCounter:[1,.5,.5], Fermenter:[.5,.75,.5], VacuumDryer:[.75,.5,.5],
 ColdLocker:[.5,1,.5], NutrientRecycler:[.5,.75,.5], MealDispenser:[.5,.75,.5],
 ...Object.fromEntries(compact.slice(0,6).map(k=>[k,[.25,.5,.25]])),
 CompactGalley:[.5,.75,.25],CulturePod:[.25,.75,.25],CompactGardenBed:[.25,.25,.25],
 GeneticsLab:[.75,1,.75],CompactGeneticsLab:[.25,.75,.25]
}
assert.deepEqual(order,Object.keys(dimensions))
// Every supported hydroponic species can use either enclosure and any feed.
function compatible(...systems){
 const supported=Array.from(plants).filter(c=>systems.includes(c.system))
 return [supported.map(cartridge),[...supported.map(produce),"DeadPlantMatter"]]
}
const hydroponics=compatible("Flow","Hybrid","Orbit")
const growerInventories={
 HydroponicPod:hydroponics,
 HydroponicRack:hydroponics,
 GardenBed:compatible("Bed","Hybrid"),CultureCabinet:compatible("Dark"),
 CompactGardenBed:compatible("Bed","Hybrid"),CulturePod:compatible("Dark")
}
const ice="6ae64849-8c10-4341-88da-dbe385cbb3bb"
const raw=Object.values(manifest.crops).map(v=>v.produce)
const allMeals=Object.values(manifest.meals)
const staples=Object.values(manifest.prep)
const seedItems=Object.values(manifest.crops).map(v=>v.seed)
const stationType={CompactGalley:"Galley",CompactIngredientMill:"Mill",CompactVacuumDryer:"Dryer",CompactFermenter:"Fermenter",IngredientMill:"Mill",VacuumDryer:"Dryer",PrepCounter:"Prep",Fermenter:"Fermenter"}
function allowedItems(name){
 if(name==="CompactGalley")return [...raw,ice,...dishes.filter(galleyDish).map(d=>manifest.meals[d.i]),
     manifest.meals.TomatoSalad,manifest.meals.TomatoFlatbread,manifest.dead]
 name=name.replace(/^Compact/,"")
 if(name==="NutrientRecycler")return [manifest.dead,manifest.nutrient]
 if(name==="GeneticsLab")return [...raw,...seedItems,manifest.nutrient,manifest.emptyCartridge,manifest.dead]
 if(name==="ColdLocker")return [...raw,...staples,...allMeals,manifest.dead]
 if(name==="MealDispenser")return [...allMeals,manifest.dead]
 const type=stationType[name]
 assert(type)
 const products=dishes.filter(d=>d.station===type).map(d=>manifest.meals[d.i])
 return [...raw,...staples,ice,...products,...(type==="Prep"?[manifest.meals.TomatoSalad,...seedItems,manifest.nutrient]:[]),manifest.dead]
}
const read=file=>JSON.parse(fs.readFileSync(file,"utf8").replace(/^\uFEFF/,"")).$Value
const folder=p.join(root,"Mod",project), assets=p.join(folder,"Assets")
for(const part of ["Seeds","Harvest"]){
 const filter=name=>{
   const {WhitelistedItems,WhitelistedTypes}=read(p.join(assets,name,name+"_"+part+".def"))
   return {WhitelistedItems,WhitelistedTypes}
 }
 assert.deepEqual(filter("HydroponicPod"),filter("HydroponicRack"),"Hydroponic "+part+" filters must match")
}
const vrg=read(p.join(folder,project+".vrgproj"))
assert.equal(vrg.Type,"Mod")
assert.equal(vrg.Name,project)
assert.deepEqual(vrg.ProjectDependencies.map(x=>x.Guid),["56dacb76-e25e-468a-9432-21964a9a0569"])
assert.equal(read(assets+".meta").InternalItems[0].DefinitionSetName,"World")
const ids=new Set([vrg.ProjectID.Guid])
const blocks=fs.readdirSync(assets,{withFileTypes:true}).filter(x=>x.isDirectory() && !["Items","Recipes"].includes(x.name))
assert.deepEqual(blocks.map(b=>b.name).sort(),Object.keys(dimensions).sort())
const labels=JSON.parse(fs.readFileSync(p.join(assets,project+".loc-texts"),"utf8"))
const plugin=p.join(root,"Plugin")
const hooks=fs.readdirSync(plugin,{recursive:true}).filter(file=>file.endsWith(".cs")&&!file.split(p.sep).some(d=>["bin","obj"].includes(d)))
 .map(file=>fs.readFileSync(p.join(plugin,file),"utf8")).join("\n")
// The native postprocessor populates each group from the kinds in priority order.
assert.equal(groups.length,4)
assert.equal(fs.readdirSync(assets,{recursive:true}).filter(f=>f.endsWith("_Group.def")).length,groups.length)
const membership=new Map(),subkeys=new Set()
for(const [index,[title,keys]] of groups.entries()){
 const file=p.join(assets,keys[0],keys[0]+"_Group.def")
 const group=read(file)
 assert.equal(group.Guid,read(file+".meta").AssetID)
 if(index===0)assert.equal(group.Guid,"52f0b307-d86d-5a80-bea5-d118a3028e03")
 assert.equal(labels[group.Name],"HaxHarvest · "+title)
 assert.equal(group.Order,110+index)
 assert.deepEqual(group.BlockKinds,[])
 assert.equal(group.Subcategories.length,1)
 assert.equal(group.Subcategories[0].Value,"09a848b8-022f-4069-b5c5-27be95ab9a82")
 subkeys.add(group.Subcategories[0].Key)
 for(const [slot,key] of keys.entries())membership.set(key,{guid:group.Guid,priority:slot+1})
}
assert.equal(subkeys.size,groups.length)
const requiredPluginIds=[]
// Check every asset points at an existing file and owns a unique persistent ID.
const allAssetIds=new Set()
for(const relative of fs.readdirSync(assets,{recursive:true})){
 const item=p.join(assets,relative)
 if(!relative.endsWith(".meta")){
   assert(fs.existsSync(item+".meta"),"Missing metadata for "+relative)
   if(relative.endsWith("_Icon.png")){
     const png=fs.readFileSync(item)
     assert.equal(png.readUInt32BE(0),0x89504e47)
     assert.deepEqual([png.readUInt32BE(16),png.readUInt32BE(20)],[200,200])
   }
   continue
 }
 assert(fs.existsSync(item.slice(0,-5)),"Orphaned metadata "+relative)
 const id=read(item).AssetID
 assert(id && !allAssetIds.has(id),"Duplicate asset ID on "+relative)
 allAssetIds.add(id)
}
for(const {name} of blocks){
 const blockdir=p.join(assets,name)
 function load(part){
   const file=p.join(blockdir,name+"_"+part+(["Group","Kind"].includes(part)?".def":".partialdef"))
   const doc=read(file)
   const value=doc.Manipulator??doc
   assert.equal(value.Guid,read(file+".meta").AssetID)
   assert(!ids.has(value.Guid));ids.add(value.Guid)
   if(doc.Manipulator){
     assert.equal(doc.PartialDefinitionKind,"Copy")
     assert.notEqual(doc.BaseDefinition,value.Guid)
   }
   return value
 }
 const kind=load("Kind"),def=load("Block"),bind=load("Binding")
 assert.equal(def.Guid,manifest.blocks[name].block)
 requiredPluginIds.push([name,def.Guid])
 assert.equal(kind.OrderingPriority,membership.get(name).priority)
 assert.equal(kind.BlockGroups.length,1)
 const model=load("Model")
 assert.equal(JSON.parse(fs.readFileSync(p.join(blockdir,name+"_Model.partialdef"))).$Value.BaseDefinition,"f104e970-bdcc-4a09-892d-8cc96e039998")
 // Each farm module has a single rigid collider. SE2 rejects inherited breakable
 // prefabs at world load, even if the SDK built the geometry successfully.
 const fractureSlot="bc5652a0-1296-4040-adc3-a2b9c35d5afc"
 const ref=file=>"{G}"+read(p.join(blockdir,file+".meta")).AssetID
 assert.equal(def.UIData.Icon,ref(name+"_Icon.png"))
 const geo="Geometry/"+name
 assert.equal(model.Model,ref(geo+".model"))
 // CargoContainer250 switches to the final model only at full integrity.
 // Retain its midpoint threshold with standalone, non-fractured meshes.
 const stages=model.BuildProgressModels.map(x=>x.Value)
 assert.deepEqual(stages.map(stage=>stage.BuildRatioLowerBound),[0,.5333,1])
 assert.deepEqual(stages.map(stage=>stage.Model),[ref(geo+"_Foundation.model"),ref(geo+"_Assembly.model"),model.Model])
 assert.equal(new Set(model.BuildProgressModels.map(x=>x.Key)).size,3)
 const meshes=[]
 for(const stem of [geo+"_Foundation",geo+"_Assembly",geo]){
   const data=read(p.join(blockdir,stem+".model"))
   const assigned=new Set(data.MaterialAssignments.map(x=>x.MaterialName))
   assert(assigned.size>0 && assigned.size<=8)
   const mesh=fs.readFileSync(p.join(blockdir,stem+".fbx"))
   assert(!meshes.some(previous=>previous.equals(mesh)),name+" has duplicate welding meshes")
   meshes.push(mesh)
   // SDK 4.1 checks each mesh independently, including the open Kitchen frame.
   const fiveLods=name==="IceProcessorLarge" || name==="GeneticsLab" ||
     (name==="Kitchen" && !stem.endsWith("_Foundation"))
   assert.equal(data.GeometryAssets.length,fiveLods?5:4,
     stem+" LOD count changed, verify against the SDK")
   for(const [i,lod] of data.GeometryAssets.entries()) {
     assert(lod.UsedMaterials.every(m=>assigned.has(m)),name+" has unbound materials")
     if(name==="CompactGardenBed")assert(lod.UsedMaterials.length<=[4,3,1,1][i],stem+" exceeds the small block material budget")
     assert.equal(lod.AssetReference,ref(stem+(i?"_LOD"+i:"")+".fbx"))
   }
   assert.equal(data.CollisionShapesAsset.AssetReference,ref(geo+"_collision.gltf"))
 }
 for(const stage of stages)assert.deepEqual(stage.PartChanges._data,[])
 const asset=read(p.join(blockdir,geo+".model"))
 if(name==="GardenBed"){
   const soil=read(p.join(blockdir,"Geometry/Soil.def"))
   assert.equal(asset.MaterialAssignments.find(m=>m.MaterialName==="HaxHarvestSoil")?.MaterialReference,soil.Guid)
   assert.equal(soil.Guid,read(p.join(blockdir,"Geometry/Soil.def.meta")).AssetID)
   for(const [slot,map,image] of [["ColorMetalTexture","cm","albedo"],["NormalRoughnessTexture","nr","normal"]]){
     const file="Geometry/Soil_"+map+".comptex"
     assert.equal(soil[slot],ref(file))
     const channels=read(p.join(blockdir,file)).PresetModel.TextureSourceModels
     assert(channels.slice(0,3).every(channel=>channel.Texture===ref("Geometry/Soil_"+image+".png")))
     if(map==="cm")assert.equal(channels[3].ConstantValue,0)
     else assert(channels[3].ConstantValue>.8)
   }
 }
 const body=JSON.parse(fs.readFileSync(p.join(blockdir,geo+"_collision.gltf")))
 const [x,y,z]=dimensions[name]
 const centerY=.125,centerZ=.125,portZ=z===.5?.375:.125
 for(let axis=0;axis<3;axis++){
   const size=body.accessors[0].max[axis]-body.accessors[0].min[axis]
   assert(size>0 && Number.isInteger(size/.5),name+" requires dimensions in 0.5 m increments")
 }
 assert.deepEqual(body.nodes.map(n=>n.translation),[[.125,centerY,centerZ]])
 assert.deepEqual(body.accessors[0].min,[-x,-y,-z])
 assert.deepEqual(body.accessors[0].max,[x,y,z])
 const dummies=model.Dummies.Changed.map(c=>c.Value)
 assert.equal(new Set(model.Dummies.Keys).size,dummies.length)
 assert.deepEqual(model.Dummies.Changed.map(c=>c.Index),dummies.map((_,i)=>i))
 assert.deepEqual(dummies.find(d=>d.Name==="Particles").Transform.Transform.Position,{X:.125,Y:centerY,Z:centerZ})
 assert(dummies.every(d=>d.SupportingFracture===null))
 const ports=dummies.filter(d=>d.Type==="29d45e5b-2ddf-4ba5-9031-885260550947")
 const axis=name==="CompactGalley"?-.125:.125
 const expectedPorts=[
   ["ConveyorLeft", {X:.125-x,Y:centerY-y+.25,Z:portZ},{X:0,Y:90,Z:0}],
   ["ConveyorRight",{X:.125+x,Y:centerY-y+.25,Z:portZ},{X:0,Y:-90,Z:0}],
   ["ConveyorBottom",{X:axis,Y:centerY-y,Z:portZ},{X:-90,Y:0,Z:0}]
 ]
 if(name.startsWith("IceProcessor"))expectedPorts.push(["ConveyorTop",{X:.125,Y:centerY+y,Z:.125},{X:90,Y:0,Z:0}])
 if(name.startsWith("IceProcessor")||name==="GeneticsLab"||z===.5||compactStacks[name])expectedPorts.push(
   ["ConveyorBack",{X:axis,Y:centerY-y+.25,Z:centerZ+z},{X:0,Y:180,Z:0}]
 )
 assert.deepEqual(ports.map(d=>[d.Name,d.Transform.Transform.Position,d.Transform.EulerHint]),expectedPorts)
 const terminal=dummies.find(d=>d.Name==="TerminalFront")
 assert.deepEqual(terminal.Transform.Transform.Position,{X:.125,Y:centerY-y+(name==="CompactGalley"?1:name==="Kitchen"||compactStacks[name]?.75:.25),Z:centerZ-z+.018})
 assert.deepEqual(terminal.Scale,{X:.42,Y:.21,Z:.055})
 for(const port of ports)assert.deepEqual(port.Scale,{X:.5,Y:.5,Z:.05})
 assert.equal(dummies.filter(d=>d.Type==="b15d441f-88d0-4722-a377-7adfd75579e7").length,1)
 assert.equal(def.BlockKind,kind.Guid)
 assert.equal(def.UIData.Name,kind.Name)
 assert(labels[def.UIData.Name] && labels[kind.Description])
 assert.equal(kind.BlockGroups[0].Value,membership.get(name).guid)
 for(const side of ["Server","Client"]){
   const prefab=load(side),comp=load(side+"Composition")
   assert.equal(comp.Guid,manifest.blocks[name][side.toLowerCase()])
   if(side==="Server")
     assert(fs.readFileSync(p.join(plugin,"Game","Content.g.cs"),"utf8").includes(comp.Guid), name+" missing save-load registration")
   const changes=comp.Components.Changed
   assert.equal(prefab._entity.Definition,comp.Guid)
   assert(changes.some(change=>change.Value.Definition===def.Guid && comp.Components.Keys[change.Index]))
   assert(changes.some(change=>change.Value.Definition===model.Guid && comp.Components.Keys[change.Index]))
   for(const table of [comp.Components,prefab._entity.ObjectBuilders]){
     assert(!table.Keys.includes(fractureSlot))
     assert.deepEqual(table.Removed,[fractureSlot])
     assert(table.Keys.includes("60e7c36a-2b7a-4a26-bf52-3bf6a5278d7e")) // conveyor
   }
   assert.deepEqual(comp.TagSlots.RemovedKeys.slice().sort(),["BreakableBlockComponent","IBlockPhysicsColliderProvider","IIntegrityModifier","IMountPointModifier","PhysicsColliderProvider"])
   const component=key=>changes.find(c=>comp.Components.Keys[c.Index]===key)?.Value.Definition
   assert.equal(component("d358358e-30b3-484a-b8b8-2e5568c7298b"),model.Guid)
   assert.equal(component("91e12dcf-837b-4bec-8269-cf48c52a1e1f"),def.Guid)
   if(side==="Server"){
     assert.equal(bind.ServerComposite,comp.Guid)
     const feeds=["890eced6-417c-4097-a79b-a3a2f085713e","2c96277d-19a3-545d-b1a9-9a83d0c903d8",
       "7e3bc65b-9a74-5737-b2b9-5cd6067f30c5","4ef8573c-f1c1-5635-9bc1-ffb84ccc74e7"]
     if(!growerInventories[name]){
       const inventory=component(feeds[0])
       assert.equal(inventory,manifest.blocks[name].inventory)
       if(additional.includes(name)){
         const file=p.join(blockdir,name+"_Inventory.def")
         const bin=read(file)
         assert.equal(bin.Guid,read(file+".meta").AssetID)
         assert.equal(bin.Guid,inventory)
         assert(labels[bin.InventoryName].startsWith("{Entity} · "))
         assert.equal(bin.WhitelistedTypes,stationType[name]?"Ore, Component":"Component")
         assert.deepEqual(bin.WhitelistedItems,allowedItems(name))
         assert.equal(bin.MaxStacks,compactStacks[name]??(name==="ColdLocker"?48:name==="NutrientRecycler"?2:32))
         if(compactStacks[name])assert.equal(bin.MaxMass,name==="CompactNutrientRecycler"?25:100)
         assert(!bin.PreventStockpilingFromAddingItems && !bin.PreventStockpilingFromRemovingItems)
       }else assert.equal(inventory,"ea51881b-d3df-428b-9321-19ca4b06887a")
       continue
     }
     const tags=Object.fromEntries(comp.TagSlots.ModifiedKeys.map(t=>[t.$Key,t.$Value]))
     const builders=prefab._entity.ObjectBuilders
     const plots=feedCount(name)
     const slots=[...feeds.slice(0,plots),"5aa2dde8-f700-4f7b-baee-b930367a3b36"]
     assert.deepEqual(comp.Components.Keys.filter(k=>slots.includes(k)),slots)
     assert.deepEqual(builders.Keys.filter(k=>slots.includes(k)),slots)
     assert.equal(comp.Components.Keys.length,8+plots)
     assert.equal(builders.Keys.length,8+plots)
     for(const [i,slot] of slots.entries()){
       const harvest=i===plots
       const suffix=i===0?"":String(i+1)
       const part=harvest?"Harvest":"Seeds"+suffix
       const file=p.join(blockdir,name+"_"+part+".def")
       const inventory=read(file)
       assert.equal(inventory.Guid,harvest?manifest.blocks[name].harvest:manifest.blocks[name].feeds[i])
       requiredPluginIds.push([name+" "+part,inventory.Guid])
       assert.equal(inventory.Guid,read(file+".meta").AssetID)
       assert.equal(component(slot),inventory.Guid)
       assert.equal(comp.Components.Keys.indexOf(slot),i===0?4:7+i)
       assert.equal(tags[harvest?"InventoryOutput":"InventoryInput"+suffix],slot)
       if(i>0){
         const componentEntry=changes.find(c=>comp.Components.Keys[c.Index]===slot)
         const builder=builders.Changed.find(c=>builders.Keys[c.Index]===slot)
         assert.equal(componentEntry.Kind,"Insert")
         assert(componentEntry.Value.Type.endsWith(".InventoryComponent"))
         assert.equal(builder.Kind,"Insert")
         assert(builder.Value.$Type.endsWith(".InventoryObjectBuilder"))
         assert.deepEqual(builder.Value.Items,[])
       }
       assert.equal(labels[inventory.InventoryName],"{Entity} · "+(harvest?"Harvest":"Seed feed "+(i+1)),
         name+" must identify the owning block and plot in each inventory header")
       assert.equal(inventory.MaxStacks,harvest?plots:1)
       assert.equal(inventory.WhitelistedTypes,"Component")
       assert.equal(inventory.PreventStockpilingFromRemovingItems,!harvest)
       assert.equal(inventory.PreventStockpilingFromAddingItems,harvest)
       const list=growerInventories[name][harvest?1:0]
       assert.deepEqual(inventory.WhitelistedItems,list.map(id=>read(p.join(assets,"Items",id+".def")).Guid))
     }
   }
   else assert.equal(bind.ClientPrefab,prefab.Guid)
 }
 console.log("PASS",name,"menu, welding stages, block, binding, models")
}
const items={}
const prior=["LettuceCartridge","TomatoCartridge","WheatCartridge"]
const seeds=[...prior,...plants.map(cartridge).filter(key=>!prior.includes(key))]
const itemNames=[...seeds,...plants.map(produce),...Object.keys(prep).map(ingredient),...dishes.map(meal),
  "TomatoSalad","TomatoFlatbread","DeadPlantMatter","Nutrients","EmptyCartridge"]
assert.equal(new Set(itemNames).size,305)
assert.equal(new Set([...raw,...seedItems,...staples,...allMeals,manifest.dead,manifest.nutrient,manifest.emptyCartridge]).size,305)
assert.deepEqual(fs.readdirSync(p.join(assets,"Items")).filter(name=>name.endsWith(".def")).sort(),itemNames.map(n=>n+".def").sort())
const iconHashes=new Set()
for(const name of itemNames){
 const file=p.join(assets,"Items",name)
 const item=read(file+".def")
 assert.equal(item.Guid,itemId(name))
 iconHashes.add(require("node:crypto").createHash("sha256").update(fs.readFileSync(file+"_Icon.png")).digest("hex"))
 requiredPluginIds.push([name,item.Guid])
 assert.equal(item.Guid,read(file+".def.meta").AssetID)
 assert.equal(item.Icon,"{G}"+read(file+"_Icon.png.meta").AssetID)
 assert(labels[item.DisplayName] && labels[item.Description])
 assert.equal(item.Flags,"Stackable")
 assert.equal(item.Type,"Component")
 assert.equal(item.ShouldAutoEquip,false)
 assert(item.MassPerUnit>0)
 items[name]=item
}
for(const d of dishes){
 const item=items[meal(d)]
 assert.equal(item.MassPerUnit,d.type.kg,d.name)
 assert.equal(labels[item.DisplayName],d.name)
 const description=labels[item.Description]
 assert(description.includes(d.type.label)&&description.includes(d.shelf)&&description.includes(d.food+" food"),d.name)
}
for(const key of ["TomatoSalad","TomatoFlatbread"])assert.equal(items[key].MassPerUnit,.5)
console.log("PASS fixed meal masses, names, storage labels and food values")
assert.equal(iconHashes.size,305,"Shared inventory icon art")
assert(!Object.values(labels).some(v=>/undefined|\bNaN\b/.test(v)))
// Cross-check the actual playable table, including extra recipes that are
// absent from the design catalog. A station must accept every ingredient,
// ice where needed, the finished stack, and dead matter from spoilage.
const sources={deadmatter:manifest.dead,nutrient:manifest.nutrient,ice,...manifest.prep}
for(const [key,crop] of Object.entries(manifest.crops))sources[key]=crop.produce
const machines={Cooker:"Kitchen",Recycler:"NutrientRecycler"}
for(const [machine,kind] of Object.entries(stationType))machines[kind]=machine
const recipes=fs.readFileSync(p.join(plugin,"Catalog.g.cs"),"utf8")
const registered=new Set()
for(const m of recipes.matchAll(/new\("([a-f0-9-]{36})"\),\d+,\[([^\]]*)\],Station\.(\w+),"[^"]+",Species\.\w+,(\d+)\)/g)){
 const [,output,parts,station,meltwater]=m
 assert(!registered.has(output),"Duplicate product "+output)
 registered.add(output)
 const machine=machines[station]
 assert(machine,"Unknown recipe station "+station)
 const targets=machine==="Kitchen"?[]:[machine]
 if(compactStacks["Compact"+machine])targets.push("Compact"+machine)
 if(allowedItems("CompactGalley").includes(output))targets.push("CompactGalley")
 const ingredients=Array.from(parts.matchAll(/Species\.(\w+)/g),part=>sources[part[1].toLowerCase()])
 if(Number(meltwater))ingredients.push(ice)
 for(const target of targets){
   const bin=read(p.join(assets,target,target+"_Inventory.def"))
   for(const id of [output,...ingredients,manifest.dead])
     assert(bin.WhitelistedItems.includes(id),target+" recipe "+output+" rejects "+id)
 }
}
assert.deepEqual(registered,new Set([...allMeals,...staples,manifest.nutrient]),"Every recipe needs a station and a product")
console.log("PASS",registered.size,"runtime recipes and station inventory filters")
const assembler=read(p.join(assets,"Recipes/AssemblerHarvest.partialdef"))
assert.equal(assembler.PartialDefinitionKind,"Override")
assert.equal(assembler.BaseDefinition,"5a4d831d-5608-41ed-8a87-8bc54bd4e1fd")
const patch=assembler.Manipulator.Recipes
assert.deepEqual(patch.Removed,[])
assert.deepEqual(manifest.starters,["lettuce","tomato","wheat","potato","soy","fungus"])
const craftable=manifest.starters.map(id=>cartridge(plants.find(p=>p.id===id))).concat("EmptyCartridge")
const retained=seeds.concat("EmptyCartridge")
assert.equal(patch.Changed.length,craftable.length)
assert.equal(new Set(patch.Keys).size,patch.Keys.length)
assert.equal(patch.Keys.length,10+craftable.length)
assert.deepEqual(fs.readdirSync(p.join(assets,"Recipes")).filter(name=>name.endsWith(".def")).sort(),retained.map(n=>n+".def").sort())
for(const seed of retained){
 const file=p.join(assets,"Recipes",seed+".def")
 const recipe=read(file)
 assert.equal(recipe.Guid,read(file+".meta").AssetID)
 assert.deepEqual(recipe.Outputs.map(x=>x.Value),[{Item:items[seed].Guid,Amount:4}])
 assert.deepEqual(recipe.Inputs.map(x=>x.Value),[
   {Item:"e1f56096-b043-4f8e-aca0-40423c54b603",Amount:1},
   {Item:"f882a509-434f-4d05-ad2d-41491f6591b5",Amount:1}
 ])
 assert.equal(recipe.TimeToConvert,40000000)
 const i=craftable.indexOf(seed)
 if(i>=0)assert.deepEqual(patch.Changed[i],{Kind:"Insert",Index:10+i,Value:recipe.Guid})
 else assert(!patch.Changed.some(change=>change.Value===recipe.Guid),seed+" must only be available through genetics")
 const hint=labels[items[seed].Description]
 assert.equal(hint.includes("Assemble four"),i>=0,seed+" crafting instructions")
}
console.log("PASS six starter cartridges and one empty cartridge in assembler, 50 retired recipes retained for saved queues, 305 distinct inventory icons")
for(const [name,id] of requiredPluginIds)assert(hooks.includes(id),"Plugin missing "+name)
console.log("PASS block, item and split inventory plugin IDs")
