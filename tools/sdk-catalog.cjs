// Rebuild the HaxHarvest source definitions from the reviewed catalog.
// IDs are UUIDv5 of the project GUID plus the slash-separated path below Assets.
// Existing file names are intentionally independent of display names.
const fs=require("node:fs"), path=require("node:path"), vm=require("node:vm")
const {createHash}=require("node:crypto")
const assert=require("node:assert/strict")
const root=path.resolve(__dirname,".."), assets=path.join(root,"Mod","HaxHarvest","Assets")
const parse=file=>JSON.parse(fs.readFileSync(file,"utf8").replace(/^\uFEFF/,""))
const read=relative=>parse(path.join(assets,relative))
const data=vm.runInNewContext(fs.readFileSync(path.join(root,"catalog.js"),"utf8")+"\n;({plants,prep,dishes,buffs,expand})")
const {plants,prep,dishes,buffs}=data
assert.equal(plants.length,56)
assert.equal(Object.keys(prep).length,28)
assert.equal(dishes.length,160)
const project=read("../HaxHarvest.vrgproj").$Value.ProjectID.Guid
function guid(name){
 const bytes=createHash("sha1").update(Buffer.from(project.replaceAll("-",""),"hex")).update(name).digest().subarray(0,16)
 bytes[6]=(bytes[6]&15)|80
 bytes[8]=(bytes[8]&63)|128
 return bytes.toString("hex").replace(/^(.{8})(.{4})(.{4})(.{4})(.{12})$/,"$1-$2-$3-$4-$5")
}
const initial=["HydroponicPod","IceProcessor","IceProcessorLarge","HydroponicRack","GardenBed","Kitchen"]
const additional=["CultureCabinet","IngredientMill","PrepCounter","Fermenter","VacuumDryer","ColdLocker","NutrientRecycler","MealDispenser"]
const compact=["CompactIngredientMill","CompactFermenter","CompactVacuumDryer","CompactNutrientRecycler","CompactColdLocker","CompactMealDispenser","CompactGalley","CulturePod","CompactGardenBed"]
additional.push(...compact,"GeneticsLab","CompactGeneticsLab")
compact.push("CompactGeneticsLab")
const order=[...initial,...additional]
const compactStacks={CompactIngredientMill:8,CompactFermenter:8,CompactVacuumDryer:8,CompactNutrientRecycler:2,
 CompactColdLocker:12,CompactMealDispenser:8,CompactGalley:8,CompactGeneticsLab:8}
const galleyDish=d=>["Prep","Cooker"].includes(d.station)&&d.tier!=="Gourmet"&&
 Object.keys(d.parts).length<=3&&!Object.keys(d.parts).some(k=>prep[k])
// The first block supplies the group file and initial toolbar icon. Keep the
// original hydroponic pod group ID for existing toolbar bindings.
// Each pair is [standard, compact]. Preserve the Grow tile's original leader.
const families=[
 ["Grow / Create",[["HydroponicRack","HydroponicPod"],["GardenBed","CompactGardenBed"],["CultureCabinet","CulturePod"],["IceProcessorLarge","IceProcessor"],["GeneticsLab","CompactGeneticsLab"]]],
 ["Process",[["IngredientMill","CompactIngredientMill"],["Fermenter","CompactFermenter"],["VacuumDryer","CompactVacuumDryer"],["NutrientRecycler","CompactNutrientRecycler"]]],
 ["Prepare",[["Kitchen","CompactGalley"],["PrepCounter"]]],
 ["Store",[["ColdLocker","CompactColdLocker"],["MealDispenser","CompactMealDispenser"]]]
]
const groups=families.map(([name,pairs])=>[name,pairs.flatMap(pair=>
 pair[0]==="HydroponicRack"||pair[0]==="IceProcessorLarge"?[...pair].reverse():pair)])
assert.deepEqual(groups.flatMap(([,keys])=>keys).sort(),[...order].sort())
const sites={HydroponicPod:["Flow","Hybrid","Orbit"],HydroponicRack:["Flow","Hybrid","Orbit"],GardenBed:["Bed","Hybrid"],CultureCabinet:["Dark"],CulturePod:["Dark"],CompactGardenBed:["Bed","Hybrid"]}
const slots=key=>!sites[key]?0:key==="HydroponicPod"||compact.includes(key)?1:4
const stockInventory="ea51881b-d3df-428b-9321-19ca4b06887a"
const seedName=i=>"Seeds"+(i===1?"":i)
const stem=key=>key+"/"+key+"_"
const idFor=(key,part)=>guid(stem(key)+part)
const itemId=key=>guid("Items/"+key+".def")
const pascal=text=>text.replace(/(?:^|[^a-z0-9]+)([a-z0-9])/gi,(_,letter)=>letter.toUpperCase()).replace(/[^a-z0-9]/gi,"")
const cartridge=plant=>pascal(plant.id)+"Cartridge"
const produce=plant=>pascal(plant.name)
const ingredient=id=>"Prep"+pascal(id)
const meal=d=>d.name==="First harvest salad"?"FirstHarvestSalad":"Meal"+String(d.i).padStart(3,"0")
const trials=["TomatoSalad","TomatoFlatbread"]
const ids={blocks:{},crops:{},prep:{},meals:{},dead:itemId("DeadPlantMatter"),nutrient:itemId("Nutrients"),
 emptyCartridge:itemId("EmptyCartridge"),starters:["lettuce","tomato","wheat","potato","soy","fungus"]}
for(const key of order){
 const count=slots(key)
 const block=ids.blocks[key]={
   block:idFor(key,"Block.partialdef"),server:idFor(key,"ServerComposition.partialdef"),
   client:idFor(key,"ClientComposition.partialdef"),
   feeds:Array.from({length:count},(_,i)=>idFor(key,seedName(i+1)+".def")),
   harvest:count?idFor(key,"Harvest.def"):null,
   inventory:count?null:initial.includes(key)?stockInventory:idFor(key,"Inventory.def")
 }
 if(initial.includes(key)) for(const [prop,part] of [["block","Block"],["server","ServerComposition"],["client","ClientComposition"]])
   block[prop]=read(stem(key)+part+".partialdef").$Value.Manipulator.Guid
}
for(const plant of plants)ids.crops[plant.id]={seed:itemId(cartridge(plant)),produce:itemId(produce(plant))}
for(const id of Object.keys(prep))ids.prep[id]=itemId(ingredient(id))
for(const d of dishes)ids.meals[d.i]=itemId(meal(d))
for(const name of trials)ids.meals[name]=itemId(name)
const bundle={"Game2":"4.1.1.97","System.Runtime":"1.0.0.0","VRage":"4.1.1.97"}
function write(file,obj){
 const text=JSON.stringify(obj,null,2)+"\n"
 if(fs.existsSync(file)&&fs.readFileSync(file,"utf8").replaceAll("\r","")===text)return
 fs.mkdirSync(path.dirname(file),{recursive:true})
 fs.writeFileSync(file,text)
}
const save=(relative,obj)=>write(path.join(assets,relative),obj)
function meta(relative){
 const obj=read("HydroponicPod.meta")
 obj.$Value.AssetID=guid(relative)
 save(relative+".meta",obj)
}
function asset(relative,doc){
 save(relative,doc)
 meta(relative)
}
if(require.main===module)write(path.join(__dirname,"sdk-ids.json"),ids)
module.exports={families,compact,compactStacks,galleyDish,groups,ids,plants,prep,dishes,buffs,cartridge,produce,ingredient,meal,sites,slots,order,additional,initial,read,write,asset,meta,guid,itemId,stem,seedName,root,bundle,assets}
