// Render the catalog's original illustrations as transparent 200 px inventory art.
// node tools/sdk-catalog-icons.cjs [optional asset keys]; requires Inkscape 1.4.
const fs=require("node:fs"),p=require("node:path"),vm=require("node:vm")
const {spawnSync}=require("node:child_process")
const {root,assets,plants,prep,dishes,cartridge,produce,ingredient,meal}=require("./sdk-catalog.cjs")
const draw=vm.runInNewContext(["catalog.js","farms.js","art.js"].map(f=>fs.readFileSync(p.join(root,f),"utf8")).join("\n")+"\n;({plant,meal,expand,path,oval,box,at,times})")
const {oval,box,at,path,times}=draw
const output=p.join(assets,"Items"), temp=p.join(root,"bin","sdk-icons")
fs.mkdirSync(temp,{recursive:true})
fs.mkdirSync(output,{recursive:true})
const palette={Hybrid:"#ff9960",Orbit:"#72d7ff",Flow:"#92e97a",Bed:"#ffd45c",Dark:"#dbaffa"}
const inks=["#66d0ba","#ffac46","#cee55d","#ff8971","#b7a6ee","#68bfe0"]
const metal='<defs><linearGradient id="metal" x2="0.4" y2="1"><stop stop-color="#fbfffb"/><stop offset=".6" stop-color="#abc1c9"/><stop offset="1" stop-color="#586c7b"/></linearGradient><linearGradient id="glass"><stop stop-color="#ffffff" stop-opacity=".43"/><stop offset=".35" stop-color="#ffffff" stop-opacity="0"/><stop offset=".86" stop-color="#17273c" stop-opacity=".24"/><stop offset="1" stop-color="#17273c" stop-opacity=".55"/></linearGradient></defs>'
const label=(x,y,t,color="#f7f7e8",size=17)=>'<text font-family="Consolas, DejaVu Sans Mono, monospace" font-weight="bold" font-size="'+size+'" text-anchor="middle" x="'+x+'" y="'+y+'" fill="'+color+'">'+t+'</text>'
const panel=(d,c)=>path(d,c,"#192d3d",2.3)
const badge=(tag,color,x=116,y=151)=>at(x,y,panel("M1 5L7 0H70V23L64 29H1Z","#192d3b")+box(7,6,4,17,color)+box(14,6,4,17,color)+label(43,21,tag))
const modern=new Set(["LettuceCartridge","TomatoCartridge","WheatCartridge","DriftLettuce","SunWheat","OrbitTomato","FirstHarvestSalad"])
const files=[],filter=process.argv.slice(2)
function icon(id,body){
 if(modern.has(id)||filter.length&&!filter.includes(id))return
 if(!/^[A-Za-z0-9]+$/.test(id)||/undefined|NaN|Infinity/.test(body))throw Error(id)
 fs.writeFileSync(p.join(temp,id+".svg"),'<svg xmlns="http://www.w3.org/2000/svg" width="200" height="200" viewBox="0 0 200 200">'+metal+body+"</svg>")
 files.push(id)
}
const tag=c=>c.id.slice(0,3).toUpperCase()
const query=plants.map(c=>{
 const file="bounds_"+c.id+".svg"
 fs.writeFileSync(p.join(temp,file),'<svg xmlns="http://www.w3.org/2000/svg" width="200" height="200"><g id="plant_'+c.id+'">'+draw.plant(c,4)+'</g></svg>')
 return "file-open:"+file+";query-all;file-close"
})
const bounds=new Map(batch(query).split(/\r?\n/).filter(line=>line.startsWith("plant_")).map(line=>{
 const [key,...size]=line.split(",")
 return [key.slice(6),size.map(Number)]
}))
function fitted(c,cx,cy,w,h){
 const [x,y,width,height]=bounds.get(c.id)
 const k=Math.min(w/width,h/height)
 return at(cx-k*(x+width/2),cy-k*(y+height/2),draw.plant(c,4),k)
}
for(const c of [...plants,null]){
 // An unfilled case retains the cartridge silhouette. Its clear sight glass,
 // empty recess and white registration marks are visible at inventory scale.
 const color=c?palette[c.system]:"#d8e8ec"
 const window=c?fitted(c,79,97,72,65):
   path("M49 71V60L61 62 M97 69L109 71V82 M49 110V121L61 123 M97 130L109 132V121","none","#aad9e0",3)+
   path("M59 112L87 70H98L70 114Z M75 116L102 77V88L82 117Z","#56839a66")+
   path("M59 92L99 99","none","#9ab5bc",4)
 const cartridgeArt=panel("M30 36L75 12L156 24L170 37V149L130 187L39 172L30 159Z","#3e5b6e")+
   panel("M30 36L75 12L156 24L168 36L128 57Z","url(#metal)")+
   panel("M30 36L128 55V187L39 172L30 159Z","url(#metal)")+
   panel("M39 48L119 63V147L39 132Z","#132b36")+
   panel("M48 29L78 18L138 27L114 41Z","#324658")+
   path("M53 29L79 22L131 29L112 37Z",c?color:"#07161e")+
   window+
   path("M39 49L119 63V146L39 132Z","url(#glass)")+
   times(5,j=>path("M138 "+(66+8*j)+"l22 -13","none","#142637",4))+
   panel("M31 139L128 156V178L31 160Z",color)+
   at(80,164,label(0,0,c?tag(c):"EMPTY","#142637",18),1,10)+
   path("M141 145L158 131V148L141 163Z",color)
 icon(c?cartridge(c):"EmptyCartridge",cartridgeArt)
 if(!c)continue
 const image=fitted(c,100,89,175,148)
 icon(produce(c),oval(99,160,60,9,"#08141340")+image+badge(tag(c),color,116,159))
}
const byId=Object.fromEntries(plants.map(p=>[p.id,p]))
function jar(id,name,raw,n){
 const palette=["#eeb950","#f4d599","#b86230","#ea7541","#ffe9b3","#fff2d4","#edbf3a","#9c732c","#dfbb75","#9b5431","#6d9e49","#e89935","#72993e","#bf4b84","#92c44f","#518974","#ebc585","#d79949","#ac732d","#ecbd75","#86472a","#a74a75","#e66a39","#fdd994","#9ebd6c","#e5efe9","#bfd964","#965137","#63c4a0"]
 const c=palette[n%palette.length]
 const detail=times(62,i=>oval(54+i*39%93,68+i*23%72,1.5+(i%4),1.8+(i%3),i%3?"#fff6d362":"#49352188"))
 const symbol=raw?fitted(raw,100,106,68,42):path("M71 107Q73 71 125 76Q124 109 88 110L112 86L79 115Z","#a5f576")
 const container=panel("M46 50L58 36H142L156 50V154L145 173H55L44 154Z","#243b47")+
   box(49,56,102,97,c,9)+detail+box(49,54,102,101,"url(#glass)",7)+
   box(52,82,96,49,"#142e37",4)+symbol+box(57,88,4,36,"#e7f4ec",2)+
   panel("M40 34L47 23H152L162 34V56H40Z","url(#metal)")+
   times(11,i=>box(49+10*i,37,5,14,"#344e5d",2))+
   box(45,57,111,5,c)+panel("M44 147H156V165L144 179H56L44 165Z","url(#metal)")+
   label(100,170,name.slice(0,6).toUpperCase(),"#142c38",16)
 icon(id,at(0,0,container))
}
for(const [n,[key,v]] of Object.entries(prep).entries()){
 const raw=Object.keys(draw.expand(v[2]).raw).find(k=>byId[k])
 jar(ingredient(key),v[0],byId[raw],n)
}
jar("Nutrients","FEED",null,28)
for(const d of dishes){
 const code=String(d.i+1).padStart(3,"0"), packageArt=["pack","drink"].includes(d.art)
 const artwork=draw.meal(d).replace(/^<svg[^>]*>/,"").replace(/<\/svg>$/,"")
 // One distinct garnish from the actual recipe for each fresh or plated meal.
 const raw=Object.keys(draw.expand(d.parts).raw).map(k=>byId[k]).filter(Boolean)
 const garnish=raw.length?at(packageArt?98:126,packageArt?112:106,draw.plant(raw[d.i%raw.length],4),packageArt?.18:.21,22-d.i%40):""
 const scale=packageArt?.70:.58
 icon(meal(d),at(100-scale*190,88-scale*132,artwork,scale)+garnish+badge(code,inks[d.i%inks.length],114,149))
}
function batch(tasks){
const installed=p.join(process.env.USERPROFILE||"", "scoop","apps","inkscape","current","bin","inkscape.com")
const cli=process.env.INKSCAPE || (fs.existsSync(installed)?installed:"inkscape")
fs.writeFileSync(p.join(temp,"batch.txt"),tasks.join("\n")+"\nquit\n")
const inputs=fs.openSync(p.join(temp,"batch.txt"),"r")
const logs=fs.openSync(p.join(temp,"inkscape.log"),"w")
const run=spawnSync(cli,["--shell"],{cwd:temp,windowsHide:true,stdio:[inputs,logs,logs],env:{...process.env,INKSCAPE_PROFILE_DIR:temp}})
fs.closeSync(inputs)
fs.closeSync(logs)
const result=fs.readFileSync(p.join(temp,"inkscape.log"),"utf8")
if(run.error||run.status!==0)throw run.error||Error(result.slice(-1200))
return result
}
for(const id of files)fs.rmSync(p.join(temp,id+".png"),{force:true})
batch(files.map(id=>"file-open:"+id+".svg;export-filename:"+id+".png;export-do;file-close"))
for(const id of files){
 const png=fs.readFileSync(p.join(temp,id+".png"))
 if(png.readUInt32BE(16)!==200||png.readUInt32BE(20)!==200)throw Error("Unexpected dimensions for "+id)
 const file=p.join(output,id+"_Icon.png")
 if(!fs.existsSync(file)||!png.equals(fs.readFileSync(file)))fs.writeFileSync(file,png)
}
console.log("Rendered",files.length,"inventory icons into",output)
