// Original vector concept plates. Coordinates in plant groups originate at the root.
const times=(n,f)=>Array.from({length:n},(_,i)=>f(i)).join('')
const grp=(tr,s)=>`<g transform="${tr}">${s}</g>`
const at=(x,y,s,k=1,a=0)=>grp(`translate(${x} ${y}) rotate(${a}) scale(${k})`,s)
const oval=(x,y,w,h,f)=>`<ellipse cx="${x}" cy="${y}" rx="${w}" ry="${h}" fill="${f}"/>`
const box=(x,y,w,h,f,r=0)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" fill="${f}" rx="${r}"/>`
const path=(d,f='none',l='none',w=1)=>`<path d="${d}" fill="${f}" stroke="${l}" stroke-width="${w}" stroke-linejoin="round" stroke-linecap="round"/>`
const ink='#172f32',metal='#748789',light='#f3f6e8',amber='#ffa734',mint='#97fae8'
const txt=(x,y,s,c=ink,z=10)=>`<text x="${x}" y="${y}" fill="${c}" font-family="Consolas,monospace" font-size="${z}" font-weight="bold" letter-spacing="1">${s}</text>`
const plate=(w,h,name,s)=>`<svg viewBox="0 0 ${w} ${h}" role="img" aria-label="${name}" xmlns="http://www.w3.org/2000/svg">${s}</svg>`
function leaf(angle,k=1,i=0){
 const p=[['#328343','#6fb53c'],['#547e28','#97cf3e'],['#8bb82a','#c7e34c'],['#207558','#50bb86'],['#32763e','#6eab37']][i%5]
 return at(0,0,path('M0 0Q-29 -22 -3 -52Q23 -25 0 0',p[0])+path('M0 0Q5 -31 -3 -52Q24 -27 0 0',p[1])+path('M0 0Q4 -26 -2 -44M1 -15L12 -28M1 -23L-8 -33','none','#e1f699',1.2),k,angle)
}
function berry(x,y,r,a,b){
 return at(x,y,oval(0,0,20,19,b)+oval(-2,-3,18,15,a)+oval(-8,-8,4,3,'#ffffff94')+path('M-1 -17L-10 -10L-6 -17L-15 -19L-4 -21L-4 -27L2 -21L14 -20L6 -17L10 -10Z','#385e27')+path('M-2 -19L-7 -25L1 -20L12 -19L2 -17L-8 -13Z','#91ba35'),r/20)
}
function plant(c,stage=4){
 const t=c.shape,ripe=stage===4,green=!ripe
 if(!stage)return oval(0,-4,9,5,'#bc7836')+oval(-2,-6,7,3,'#f5cc7d')
 if(t==='cap'&&c.id!=='fungus'&&c.id!=='miso'){
  const [head,edge]=c.id==='oyster'?['#cfaa85','#8f6347']:c.id==='veil'?['#c8e3f7','#7386b1']:['#eec777','#b68c50']
  return times(2+stage,i=>at((i%2?1:-1)*(8+i*3),-i*7,path('M-9 0L-5 -50H4L10 0Z',head)+path('M0 -37Q-62 -55 -42 -75Q-19 -96 28 -83Q69 -65 0 -37',head,edge,1.5)+times(7,j=>path(`M0 -40L${j*11-33} ${-76+j%2*5}`,'none',edge,1)),(.13*stage+.23)*(c.id==='yeast'?.62:1),i%2?i*6:-i*6))
 }
 if(t==='cap')return times(stage+1,i=>at([0,-38,36,-16,18][i],i*4-16,path('M-11 0L-4 -50L6 -50L12 0Z','#f1deac')+oval(0,-45,31,10,'#9d5b37')+path('M-32 -45Q-29 -93 3 -85Q29 -82 32 -45Q2 -60 -32 -45',c.id==='miso'?'#eb9930':'#ba6943')+oval(-8,-73,8,4,'#ffdc9f')+oval(7,-67,4,3,'#fcd892'),(.25+.22*stage)*(i===0?1.26:.75),i%2?-12:10))
 if(t==='algae')return times(stage*8,i=>oval(42*Math.sin(i*3.66),-8-i*4,5+i%6,5+i%6,(c.id==='pearl'?['#f7de97','#dda24c','#ffedad']:c.id==='cloud'?['#bbcefa','#609caa','#c7eaf1']:['#349b70','#60b781','#80d42d'])[i%3])+oval(42*Math.sin(i*3.66)-2,-10-i*4,2,2,mint))
 if(stage===1)return path('M0 0V-20','none','#528643',3)+at(0,-18,leaf(-60,.5)+leaf(46,.6,2))
 const k=[0,0,.55,.83,1][stage]
 let s=''
 if(['grain','corn','kelp'].includes(t)){
  const a=t==='kelp',g=green?'#96c234':({rice:'#f9e3a1',rye:'#c2773a',oats:'#edca73',sesame:'#d8854d',barley:'#e5a521'}[c.id]||'#ffbc38')
  s=times(t==='corn'?3:7,i=>{
   const h=100+(i*23)%43
   return at(0,0,a?path('M0 0C-42 -36 26 -57 -10 -124C53 -68 -4 -43 12 -2Z',c.id==='lace'?(i%2?'#80d3bf':'#409c94'):c.id==='chive'?'#438623':i%2?'#3ea47d':'#91d644'):
    path(`M0 0V-${h}`,'none',green?'#69a235':'#cf9621',4)+path('M0 -25Q-35 -54 -22 -85L0 -31M0 -59Q10 -96 37 -99L0 -53','#83b32f')+(stage<3?'':times(10,j=>at(j%2?-5:5,-h+22-j*4,oval(0,0,t==='corn'?10:5,10,g)+oval(0,-3,2,5,'#fff5b0'),1,j%2?-35:35))),.95,t==='corn'?i*19-18:i*10-30)
  })
 }else if(['root','carrot','beet','onion'].includes(t)){
  const b={garlic:'#efdca9',ginger:'#c29864',yam:'#bc5d22',peanut:'#e49f59',radish:'#f1405a'}[c.id]||{root:'#b47739',carrot:'#fb7920',beet:'#af274c',onion:'#d49330'}[t]
  s=times(3,i=>at((i-1)*32,0,times(5,j=>leaf(28*j-55,1.4+.4*(j%2),j))+(stage<3?'':t==='carrot'?path('M-16 -8Q0 -20 16 -8L3 57Z',b):oval(0,0,21,25,b))+oval(-6,-5,4,2,'#ffffff75'),i===1?1:.75,(i-1)*20))
 }else if(['leaf','herb','mint'].includes(t)){
  s=times(14,i=>at((i%4-1.5)*13,-i%4*9,leaf((i*57)%169-84,2.35-i*.095,c.id==='tea'?0:c.id==='cabbage'?2:c.id==='spinach'?4:c.id==='cilantro'?1:t==='mint'?3:i%4)))
 }else{
  s=times(3,i=>at(0,0,path('M0 0Q-9 -87 0 -141','none','#437331',6)+times(7,j=>at(0,-36-j*17,leaf(j%2?-61:56,1.15-j*.07,j+i))),.88+i*.06,[27,-26,0][i]))
  if(stage>=3)s+=times(t==='flower'?1:t==='squash'||t==='melon'?2:6,i=>{
   let x=[-28,35,-8,-43,12,45][i],y=[-108,-93,-62,-46,-134,-32][i]
   if(t==='flower'&&c.id!=='sunflower')return at(0,-136,times(8,j=>at(0,0,oval(0,-23,13,24,green?'#8aac4f':c.id==='azure'?'#3079d2':'#9a56cc'),1,45*j))+oval(0,0,14,14,amber)+times(5,j=>at(0,0,oval(0,-13,3,10,'#cf5824'),1,j*72)))
   if(c.id==='lemon'||c.id==='apple')return at(x,y,oval(0,1,19,23,green?'#9abc34':c.id==='lemon'?'#ffc72d':'#be2618')+oval(-6,-6,9,13,green?'#bfd346':c.id==='lemon'?'#ffeb62':'#f44923')+at(0,-16,leaf(66,.43,1)),green?.58:1,i%2?22:-24)
   if(c.id==='pear')return at(x,-31+i*10,path('M-10 -12Q-12 -42 0 -41Q12 -42 10 -12C10 -2 43 25 1 26C-39 26 -13 -5 -10 -12',green?'#99b654':'#e1e751','#80b24b',2)+oval(-8,6,5,10,'#ffff9f')+at(0,-39,leaf(55,.4)),green?.6:1)
   if(t==='flower')return at(0,-144,times(14,j=>at(0,0,oval(0,-27,8,19,'#ffbc22'),1,j*360/14))+oval(0,0,23,23,'#754226')+times(15,j=>oval(Math.sin(j*2)*15,Math.cos(j*3)*15,2,2,amber)))
   if(t==='melon'||t==='squash')return at(x,-41+i*11,oval(0,0,34,34,green?'#73ad41':t==='melon'?'#418e70':'#da5018')+oval(0,-3,22,31,green?'#8db335':t==='melon'?'#72dca1':'#fa8826')+oval(-5,-6,8,27,green?'#bddd59':t==='melon'?mint:'#ffc441'))
   if(t==='bean'||t==='pepper'||t==='cocoa')return at(x,y,path('M-9 -9Q3 -16 11 -5Q19 26 -8 42Q4 17 -9 -9',!green&&['vanilla','lentil','chickpea','star','cucumber'].includes(c.id)?{vanilla:'#6f3327',lentil:'#bc5c2d',chickpea:'#dcb763',star:'#f18424',cucumber:'#29974d'}[c.id]:green||t==='bean'?'#98ce2c':t==='pepper'?'#eb4320':'#a05132')+path('M1 -4Q9 10 0 28','none','#ffffff60',3),green?.6:1,i%2?14:-20)
   if(t==='berry')return times(4,j=>berry(x+(j%2)*14,y+Math.floor(j/2)*13,9,green?'#bbc852':c.id==='comet'?'#7828b2':c.id==='coffee'?'#b03231':c.id==='berry'?'#865797':'#f54a35',green?'#87a431':'#712c47'))
   return berry(x,y,green?10:17+i%3*2,green?'#bcdc45':'#fd4924',green?'#678b30':'#bd2a1e')
  })
 }
 return at(0,0,s,k)
}
function specimen(c,n){
 return plate(260,260,c.name+' growth stage '+(n+1),oval(130,229,94,9,'#132f2820')+box(57,171,146,50,metal,7)+box(64,177,132,49,light,5)+box(52,170,156,11,ink,4)+oval(130,170,77,11,ink)+oval(130,168,68,8,'#664631')+at(130,168,plant(c,n),.8)+box(78,192,38,20,ink,3)+box(82,196,30,4,mint)+txt(132,207,'HH / 0'+(n+1))+times(4,i=>box(82+i*7,204,4,4,amber)))
}
// A level example grid. Turn rotates the service face around the mounting normal.
const mounts=['Deck','Ceiling','Port wall','Starboard wall','Forward wall','Aft wall']
function installView(face,turn,g,garden=false,sun=100){
 const up=[[0,0,1],[0,0,-1],[1,0,0],[-1,0,0],[0,-1,0],[0,1,0]][face]
 const cross=(a,b)=>a.map((_,i)=>a[(i+1)%3]*b[(i+2)%3]-a[(i+2)%3]*b[(i+1)%3])
 let front=face<2?[0,-1,0]:[0,0,1]
 for(let i=0;i<turn;i++)front=cross(up,front)
 const right=cross(up,front)
 const xyz=(x,y,z)=>up.map((v,i)=>right[i]*x+front[i]*y+v*z)
 const proj=([x,y,z])=>[153+x*.86+y*.54,128+.28*x-.44*y-.86*z]
 const depth=([x,y,z])=>x*.54-y*.86+z*.52
 function block(z,w,d,h,paints){
  const half=[w/2,d/2,h/2]
  return times(3,k=>{
   const next=(k+1)%3,last=(k+2)%3
   let normal=[0,0,0];normal[k]=1
   const sign=Math.sign(depth(xyz(...normal)))
   const points=[[-1,-1],[-1,1],[1,1],[1,-1]].map(([i,j])=>{
    const p=[0,0,z];p[k]+=sign*half[k];p[next]+=i*half[next];p[last]+=j*half[last]
    return proj(xyz(...p)).join(' ')
   })
   return path('M'+points.join('L')+'Z',paints[k],'#183d39',1.5)
  })
 }
 const parts=[block(-52,156,102,6,['#65817a','#a3b3a4','#c5d3c7']),block(-34,132,82,29,['#557073','#829897','#e6eee5']),block(5,122,77,48,['#22725d','#49a464','#95c94e']),block(36,134,84,15,['#567478','#afc0bc','#fffef0'])]
 if(garden){
  parts.splice(2,2,block(-18,127,79,5,['#67462e','#503321','#835333']))
  const stems=times(4,i=>{
   const p=proj(xyz(-44+i*29,0,-17))
   const stem=proj(xyz(-44+i*29,0,28))
   const angle=Math.atan2(stem[1]-p[1],stem[0]-p[0])*180/Math.PI+90
   return at(...p,leaf(-32,.84,i)+leaf(34,.78,1)+leaf(0,1,2),1,angle)
  })
  parts.push(stems)
 }
 const mark=proj(xyz(0,43,-34)),tip=proj(xyz(0,93,-34))
 const line=path('M'+mark.join(' ')+'L'+tip.join(' '),'none','#ffad22',4)+oval(...mark,6,6,'#ffad22')+oval(...tip,4,4,'#ffad22')
 const arrow=g?path('M313 62V159M305 148L313 159L321 148','none',ink,3)+txt(296,49,'DOWN'):txt(278,47,'0 G')
 return plate(345,256,mounts[face]+' · '+turn*90+'° · orange service face',(depth(up)>0?parts:parts.reverse()).join('')+line+arrow+(garden&&sun?oval(37,37,14,14,'#ffb922')+times(8,i=>at(37,37,path('M0 -19V-24','none','#cf850b',3),1,45*i)):'') )
}
function meal(d){
 const kind=d.art,raw=expand(d.parts).raw
 const color=raw.azure?'#3372bc':raw.coffee?'#783f23':raw.comet?'#833187':raw.cocoa?'#803720':raw.berry||raw.beet?'#a03d6d':raw.strawberry?'#f76860':raw.mint||raw.pea||raw.basil&&!raw.tomato?'#6ba542':raw.tomato||raw.pepper?'#d94921':'#e8a52d'
 let s=oval(12,22,145,102,'#292f2420')+oval(0,9,148,106,'#8ea59e')+oval(0,0,148,105,'#fffef0')+oval(0,0,126,88,'#d7dfd3')+oval(0,5,122,84,'#f9f5e3')
 const scatter=(n,f)=>times(n,i=>at(Math.cos(i*11)*((i*47)%93),Math.sin(i*11)*((i*47)%63),f(i),1,i*77))
 if(kind==='pasta'){
  s+=oval(0,0,115,76,color)
  s+=times(31,i=>at(47*Math.cos(i*2),31*Math.sin(i*2),path('M-48 0C-76 -47 67 -34 55 -4C40 28 -47 23 -38 -9Q-26 -36 41 -12Q55 10 -21 5','none','#af4c19',9)+path('M-48 0C-76 -47 67 -34 55 -4C40 28 -47 23 -38 -9Q-26 -36 41 -12Q55 10 -21 5','none',i%2?'#ffcc53':'#ffe295',6),.9,i%3*16-16))
  if(!d.i)s+=[[-55,-24],[32,-34],[74,7],[-62,30],[6,35]].map(([x,y])=>at(x,y,oval(2,4,26,21,'#843920')+oval(0,0,25,20,'#ad4c23')+oval(-4,-5,18,13,'#d56427')+times(15,j=>oval(Math.cos(8*j)*j,Math.sin(8*j)*j,3,2,j%2?'#89391e':'#fda146')))).join('')
  s+=scatter(32,i=>box(0,0,9,3,i%4?'#fffbb7':'#448230',2))
 }else if(kind==='drink'||kind==='pack'){
  s=oval(0,92,92,19,'#00000022')+at(0,0,kind==='drink'?path('M-63 -78H63L52 80Q0 99 -52 80Z',color)+box(-68,-94,136,21,ink,6)+box(-18,-109,36,16,metal,3)+box(-47,-68,12,123,'#ffffff4f',6):box(-78,-108,156,202,color,13)+times(2,i=>box(-81,i*190-110,162,14,ink,4)),1,9)+box(-45,-33,90,63,light,4)+txt(-31,5,'HH / '+(d.i+1),ink,13)
 }else if(kind==='wrap')s+=times(3,i=>at(68*i-65,-6,box(-27,-51,56,121,'#dd9233',22)+box(-24,-64,50,117,'#ffdc88',19)+oval(0,-41,24,18,color)+leaf(i*28-50,.98,1)+berry(3,-42,11,'#f23d1f','#ae241c')+box(-27,-12,56,55,'#f5f2d9',5)+box(-27,25,56,6,color),1,19))
 else if(kind==='salad')s+=scatter(42,i=>leaf(i*77,.85,i%4))
 else s+=oval(0,0,116,79,kind==='soup'?color:'#dd8733')+oval(0,-6,107,68,color)+scatter(32,i=>oval(0,0,6,4,i%3?'#ffeaad':'#559338'))+(kind==='pie'?times(5,i=>box(i*36-77,-52,12,99,'#ffcb62',6)):kind==='pizza'?times(8,i=>at(0,0,path('M0 0L0 78','none','#7e4528',2),1,45*i)):'')
 if(kind!=='drink'&&kind!=='pack')s+=at(0,-10,leaf(-70,.93)+leaf(38,.86,1)+leaf(88,.73,3))
 return plate(380,270,d.name,at(190,132,s))
}
