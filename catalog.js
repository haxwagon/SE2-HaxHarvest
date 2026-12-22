// All balance values are proposed. One crop row describes a single occupied cell.
const plants=`wheat|Sun wheat|Grain|Bed|32|8|2.4|grain|Tall amber heads. Mill two units into one bag of flour.
potato|Iron potato|Root|Bed|26|7|2|root|Deep tubers need a settled bed. The easiest baked meal.
carrot|Dust carrot|Root|Bed|22|6|1.6|carrot|Orange shoulders emerge as the roots sweeten.
onion|Ring onion|Root|Bed|28|6|1.5|onion|Copper bulbs split into clusters at harvest.
corn|Rocket corn|Grain|Bed|40|9|3|corn|Leave the space above the bed clear for tall stalks. Roast or grind.
beet|Ruby beet|Root|Bed|30|7|2|beet|Crimson bulbs for stews and pickles.
rice|Pearl rice|Grain|Hybrid|30|8|3.2|grain|Flood the root mat or grow in a sealed nutrient tray.
tomato|Orbit tomato|Fruit|Hybrid|28|8|2.4|tomato|Compact vines set green fruit before turning scarlet.
soy|Meep bean|Protein|Hybrid|32|8|2.4|bean|A protein-rich soybean cultivar for mince, milk and curds.
pepper|Engine pepper|Fruit|Hybrid|30|7|2|pepper|Bright red pods for concentrated hot sauce.
berry|Nova berry|Fruit|Hybrid|24|6|1.6|berry|Short bushes with violet fruit and white blooms.
squash|Luna squash|Fruit|Hybrid|42|8|3|squash|Wide leaves shade the fruit. Stores well for long trips.
cocoa|Cocoa dwarf|Fruit|Hybrid|55|6|4|cocoa|Slow ripening pods reward a patient baker.
sunflower|Solar sunflower|Grain|Hybrid|38|8|2.3|flower|Press the seeds for cooking oil.
lettuce|Drift lettuce|Leaf|Flow|14|6|1|leaf|Fast first harvest with thin, folding leaves.
basil|Air basil|Herb|Flow|15|6|.8|herb|Green aromatics for pesto and pasta.
kelp|Ribbon kelp|Leaf|Flow|20|8|1.2|kelp|A sealed loop and gentle flow keep the blades suspended.
pea|Comet pea|Protein|Flow|24|7|1.7|bean|Tender pods anchor to the trellis instead of growing upright.
mint|Coolant mint|Herb|Flow|16|7|.9|mint|Blue-green leaves for tea and field drinks.
strawberry|Star berry|Fruit|Flow|26|6|1.7|berry|Red fruit hangs from runners around the root cartridge.
fungus|Cap cluster|Protein|Dark|18|8|1.2|cap|Grow on a dark substrate rack and bind into Meepballs.
miso|Amber koji|Culture|Dark|22|6|1.1|cap|A culinary culture for paste, broth and preserving.
spirulina|Halo algae|Protein|Orbit|16|8|1|algae|Floating pearls develop only inside a low-g light loop.
sky|Sky melon|Fruit|Orbit|45|6|2.8|melon|Delicate water-filled fruit collapses under sustained weight.
oats|Prairie oats|Grain|Bed|25|9|1.8|grain|Loose heads for porridge, granola and travel biscuits.
barley|Ridge barley|Grain|Bed|35|10|2.4|grain|Chewy grain for long simmered stews.
rye|Rust rye|Grain|Bed|36|8|1.9|grain|Dense flour for dark bread and dumplings.
garlic|Pearl garlic|Root|Bed|23|7|1.2|onion|Aromatic cloves for savoury oils and broths.
ginger|Ember ginger|Root|Bed|31|6|1.7|root|Hot branching roots for pickling and tea.
yam|Copper yam|Root|Bed|37|9|2.7|carrot|Roast the sweet flesh for pies or dense trail cakes.
radish|Flare radish|Root|Bed|17|6|1.3|beet|A quick peppery crop between slower harvests.
peanut|Burrow nut|Protein|Bed|44|9|2.8|root|Pods mature below the soil. Mill into nut butter.
chickpea|Dune chickpea|Protein|Hybrid|28|8|1.6|bean|Pulse crop for hummus and fritters.
lentil|Red lentil|Protein|Hybrid|27|8|1.7|bean|Small red seeds thicken soups and bind patties.
apple|Dwarf apple|Fruit|Hybrid|48|10|3.1|tomato|Compact orchard stock trained to a low fan.
lemon|Sun drop lemon|Fruit|Hybrid|41|7|2.4|tomato|Tart juice for dressing and preserving.
coffee|Midwatch coffee|Fruit|Hybrid|54|7|3.4|berry|Pick red cherries and roast the beans for night shifts.
cucumber|Glass cucumber|Fruit|Hybrid|21|7|2.3|pepper|Clip the vine to its sleeve or train along a bed.
sesame|Gold sesame|Grain|Hybrid|29|8|1.4|grain|Tiny oil-rich seeds for brittle and savoury toppings.
spinach|Sail spinach|Leaf|Flow|16|7|1.1|leaf|Dark folding leaves for wraps, pies and noodles.
cabbage|Cradle cabbage|Leaf|Flow|27|9|1.9|leaf|Layered heads make robust slaw and fermented wraps.
cilantro|Comet coriander|Herb|Flow|15|6|.8|herb|Fresh citrus notes for rice, tacos and noodle bowls.
tea|Dockside tea|Herb|Flow|24|7|1.2|mint|Tender tips steep into a clear amber brew.
chive|Beacon chives|Herb|Flow|13|6|.7|kelp|Fine hollow stems for garnish and dumplings.
oyster|Pearl oyster caps|Protein|Dark|22|7|1.3|cap|Fleshy fans for skewers and slow braises.
yeast|Baker culture|Culture|Dark|17|8|.9|cap|A reusable starter for raised loaves and sweet rolls.
cloud|Cloud curds|Protein|Orbit|23|8|1.4|algae|Light protein clusters form in still, weightless solution.
veil|Veil fungus|Protein|Orbit|31|7|1.5|cap|Fragile hollow caps fruit in a low-g mist sleeve.
comet|Comet plum|Fruit|Orbit|36|7|2.1|berry|Violet fruit carried by fine suspended runners.
pear|Bubble pear|Fruit|Orbit|35|7|2.3|melon|Thin skinned fruit needs a floating support net.
saffron|Eclipse saffron|Spice|Orbit|49|5|1.4|flower|Collect golden threads from suspended flowers.
star|Stardust pepper|Spice|Orbit|29|6|1.1|pepper|Fragrant spice pods form only in gentle free fall.
lace|Ice lace|Leaf|Orbit|15|7|.9|kelp|Delicate leaves for translucent wraps and crisps.
pearl|Nebula pearls|Grain|Orbit|32|8|2|algae|Starchy pearls float off the parent mat at maturity.
vanilla|Halo vanilla|Spice|Orbit|52|5|1.7|bean|Long fragrant pods for the pastry station.
azure|Azure bloom|Herb|Orbit|20|6|1|flower|Blue flowers release colour in cold drinks.`.split('\n').map(line=>{
 const [id,name,family,system,time,yieldCount,ice,shape,tip]=line.split('|')
 return {id,name,family,system,time:+time,yield:+yieldCount,ice:+ice,shape,tip}
})
const crops=Object.fromEntries(plants.map(c=>[c.id,c]))
// Single-output recipes. Ice here is process ice, not irrigation.
const prep={
 flour:['Flour','Mill',{wheat:2}],noodles:['Fresh pasta','Prep',{flour:1,ice:.2}],
 mince:['Meepballs','Prep',{soy:2,fungus:1}],sauce:['Red sauce','Cooker',{tomato:2}],
 milk:['Bean milk','Mill',{soy:1,ice:.3}],curd:['Bean curd','Fermenter',{milk:2,miso:1}],
 oil:['Seed oil','Mill',{sunflower:2}],paste:['Koji paste','Fermenter',{soy:1,miso:1}],
 wrap:['Flatbread','Cooker',{flour:1,ice:.2}],chocolate:['Dark chocolate','Mill',{cocoa:2}],
 pickle:['Pickle mix','Fermenter',{onion:1,beet:1,miso:1}],stock:['Vegetable stock','Cooker',{carrot:1,onion:1,ice:.5}],
 pesto:['Pesto','Prep',{basil:2,oil:1}],syrup:['Fruit syrup','Cooker',{berry:2}],
 protein:['Protein flakes','Dryer',{spirulina:2}],flakes:['Dried kelp','Dryer',{kelp:2}],
 oatmeal:['Rolled oats','Mill',{oats:2}],bread:['Rye loaf','Cooker',{rye:2,yeast:1,ice:.3}],
 butter:['Nut butter','Mill',{peanut:2}],hummus:['Hummus','Prep',{chickpea:2,lemon:1,sesame:1}],
 brew:['Roasted coffee','Cooker',{coffee:2}],jam:['Comet jam','Cooker',{comet:2,lemon:1}],
 spice:['Stardust blend','Mill',{star:1,saffron:1}],silk:['Silk noodles','Prep',{pearl:2,ice:.2}],
 crisps:['Lace crisps','Dryer',{lace:2}],cream:['Cloud cream','Prep',{cloud:1,milk:1}],
 kraut:['Cabbage kraut','Fermenter',{cabbage:2,miso:1}],jerky:['Smoked veil','Dryer',{veil:2,star:1}]
}
// Effect, starting strength, activity, rule and standard master strength.
const buffs={
 'Builder':["Weld speed",8,"Tools","Finish structural work sooner with the same components.",40],
 'Salvager':["Grind speed",8,"Tools","Strip derelicts faster. Normal recovery rules still apply.",40],
 'Miner':["Hand drill speed",10,"Tools","Cut rock faster with a hand drill. Ore yield per voxel stays fixed.",40],
 'Pilot':["Suit jetpack efficiency",8,"EVA","Reduce fuel or energy use by the suit jetpack, including braking.",32],
 'Runner':["Sprint endurance",12,"Travel","Increase continuous sprint time on foot.",40],
 'Keeper':["Slower hunger loss",20,"Survival","Reduce hunger drain even while working. The clock keeps running.",40],
 'Grower':["Faster manual tending",15,"Farm","Finish pruning, pollination and hand tending faster.",40],
 'Cook':["Faster attended prep",15,"Kitchen","Shorten hands-on prep at a staffed station.",40],
 'Boarder':["Reload speed",10,"Combat","Swap magazines faster on foot. Interrupting the reload cancels the swap normally.",40],
 'Sentinel':["Recoil control",12,"Combat","Reduce the camera kick of a handheld weapon. Projectile spread stays unchanged.",40],
 'Bulwark':["Blast resistance",6,"Combat","Reduce explosion damage to the wearer. Hull damage and knockback stay unchanged.",20],
 'Skirmisher':["Weapon draw speed",15,"Combat","Switch from tool to personal weapon faster. Fire rate stays unchanged.",40],
 'Vanguard':["Projectile resistance",4,"Combat","Take less damage from small arms. Excludes explosions, ship weapons and collisions.",16],
 'Evacuee':["Emergency sprint speed",5,"Combat","After taking hostile damage below 35% health, sprint faster for 6 seconds. Cooldown 60 seconds.",16],
 'Medic':["Medical station recovery",12,"Recovery","Restore health faster while using a powered medical station.",40],
 'Second wind':["Emergency healing",8,"Recovery","Once below 25% health, recover this share of missing health over 12 seconds. A hit cancels recovery. Cooldown 10 minutes.",32],
 'Breather':["Oxygen savings",8,"EVA","Slow suit oxygen consumption in vacuum. An empty tank still runs out.",32],
 'Technician':["Hand tool efficiency",10,"Tools","Use less suit energy per second while drilling, grinding or welding.",40],
 'Lamplighter':["Suit light efficiency",20,"Exploration","Reduce suit life support energy use while the helmet light is on.",40],
 'Prospector':["Ore detection range",8,"Exploration","Extend a personal ore detector while the drill is equipped. Respect hidden deposits and scanner permissions.",32],
 'Surveyor':["Signal margin warning",10,"Exploration","See antenna count and nearest range in the suit inventory. Flag weakening signals in the outer portion of their broadcast range.",40],
 'Climber':["Jump impulse",5,"Travel","Jump higher in gravity with boots released. Preview the landing before a leap.",20],
 'Acrobat':["Fall resistance",10,"Travel","Soften a feet-first landing. Vehicle impacts are excluded.",40],
 'Hauler':["Loaded walking speed",6,"Travel","Walk faster above 75% backpack mass capacity. Sprint speed is the ceiling.",24],
 'Recycler':["Nutrient recovery",10,"Farm","Recover a larger share from hand-fed organic waste, capped at the original nutrients.",40],
 'Botanist':["Trial credit",12,"Farm","Earn extra trial credit per harvest. Reach 350 credits for a bonus grade on the third trial harvest. All strains require three harvests.",40],
 'Preserver':["Shelf life",10,"Kitchen","Extend the life of fresh produce when harvesting by hand. Finished meals keep their fixed shelf life.",40],
 'Mentor':["Recipe mastery credit",12,"Kitchen","Earn extra credit for qualifying attended dishes. Carry fractional credits per recipe.",40],
 'Quartermaster':["Attended drying speed",12,"Kitchen","Reduce time spent sealing rations while attending the vacuum dryer.",40],
 'Diver':["Emergency oxygen trigger",8,"Survival","Trigger a carried oxygen charge once at 5% plus the displayed percentage points. Uses a whole vanilla charge.",32],
 'Restorer':["Suit recharge rate",10,"Recovery","Charge the suit faster at a powered block, within available grid output.",40],
 'Drifter':["Jetpack braking force",8,"EVA","Increase suit dampener braking while coasting. Consume fuel for the extra impulse.",32]
}
const methods={Prep:1,Mill:1,Cooker:2,Fermenter:6,Dryer:4}
// One fixed serving per recipe. The final two columns are meal type and ambient shelf days.
// Keep the line order stable. Item IDs and saved cooking progress refer to these positions.
const mealTypes={
 Ration:{label:'Space ration',kg:.15,cap:20,maxMinutes:20},
 Fresh:{label:'Fresh meal',kg:.5,cap:40,maxMinutes:30},
 Gourmet:{label:'Gourmet meal',kg:.8,cap:50,maxMinutes:45}
}
const dishes=`Space-ghetti and Meepballs|Mains|Cooker|noodles mince sauce basil star|Builder|66|35|pasta|Gourmet|3
Orbital red pasta|Mains|Cooker|silk sauce|Keeper|40|22|pasta|Fresh|7
Green engine linguine|Mains|Cooker|silk pesto pea|Pilot|45|24|pasta|Fresh|7
Solar rigatoni|Mains|Cooker|noodles corn pepper oil|Salvager|48|24|pasta|Fresh|7
Ringworld ramen|Mains|Cooker|silk oyster paste kelp ice:0.4|Miner|51|24|soup|Fresh|7
Zero-g noodle bowl|Mains|Cooker|noodles protein kelp|Pilot|57|35|pasta|Gourmet|3
Meepball sub|Mains|Prep|wrap mince sauce|Runner|48|24|wrap|Fresh|7
Orbital garden pizza|Mains|Cooker|wrap sauce curd basil veil|Builder|68|35|pizza|Gourmet|3
Loaded iron potato|Mains|Cooker|potato:2 curd star|Miner|60|33|bowl|Gourmet|3
Reactor rice|Mains|Cooker|rice:2 pea pepper oil|Vanguard|35|14|bowl|Ration|360
Golden harvest curry|Mains|Cooker|rice squash saffron pepper|Keeper|50|24|bowl|Fresh|7
Moonbase skillet|Mains|Cooker|potato fungus onion oil|Salvager|46|24|bowl|Fresh|7
Crater shepherd’s pie|Mains|Cooker|potato:2 mince pea stock|Bulwark|54|24|pie|Fresh|7
Cap cluster risotto|Mains|Cooker|rice:2 fungus veil|Grower|47|24|bowl|Fresh|7
Starboard tacos|Mains|Prep|wrap corn soy pepper|Boarder|45|24|wrap|Fresh|7
Kelp and curd rolls|Mains|Prep|rice kelp curd|Preserver|43|24|wrap|Fresh|7
Black sky broth|Soups|Cooker|paste kelp ice:0.5|Breather|28|12|soup|Ration|360
Landing pad stew|Soups|Cooker|potato carrot stock|Builder|40|22|soup|Fresh|5
Red giant soup|Soups|Cooker|sauce star basil ice:0.4|Hauler|38|22|soup|Fresh|5
Lunar chowder|Soups|Cooker|corn potato milk|Medic|42|22|soup|Fresh|5
Purple borscht|Soups|Cooker|beet:2 stock pickle|Second wind|44|24|soup|Fresh|5
Dawn pea soup|Soups|Cooker|pea:2 mint ice:0.5|Runner|28|12|soup|Ration|360
Cap and bean chili|Soups|Cooker|mince tomato pepper soy|Sentinel|35|14|soup|Ration|360
Solar squash bisque|Soups|Cooker|squash milk cloud|Cook|41|22|soup|Fresh|5
First harvest salad|Salads|Prep|lettuce:2|Grower|35|22|salad|Fresh|3
Drifter salad|Salads|Prep|lettuce pea basil|Surveyor|35|22|salad|Fresh|3
Light loop bowl|Salads|Prep|lettuce spirulina kelp|Recycler|35|22|salad|Fresh|3
Comet slaw|Salads|Prep|carrot lettuce pickle|Salvager|36|22|salad|Fresh|3
Meep bean salad|Salads|Prep|soy tomato basil|Cook|35|22|salad|Fresh|3
Rainbow garden|Salads|Prep|beet corn tomato lettuce|Grower|38|24|salad|Fresh|3
Moon melon cups|Salads|Prep|sky mint strawberry|Climber|36|22|bowl|Fresh|3
Star berry parfait|Salads|Prep|strawberry curd syrup|Botanist|39|24|bowl|Fresh|3
Pocket potato|Field|Cooker|potato:2|Keeper|35|22|bowl|Fresh|7
Vacuum greens|Field|Dryer|lettuce kelp|Breather|24|12|pack|Ration|540
Algae hardtack|Field|Dryer|protein rice|Vanguard|31|12|pack|Ration|540
Rover ration|Field|Dryer|soy star squash|Prospector|32|14|pack|Ration|720
Pepper jerky|Field|Dryer|mince pepper|Boarder|34|14|pack|Ration|720
Sunseed trail mix|Field|Dryer|sunflower berry|Runner|27|12|pack|Ration|540
Deep space bar|Field|Dryer|protein chocolate berry|Breather|32|14|pack|Ration|720
Sea crisps|Field|Dryer|flakes pea|Lamplighter|26|12|pack|Ration|540
Mint infusion|Drinks|Prep|mint ice:0.4|Restorer|20|12|drink|Ration|180
Coolant smoothie|Drinks|Prep|mint sky ice:0.2|Diver|35|22|drink|Fresh|3
Nova fizz|Drinks|Prep|berry ice:0.4|Skirmisher|35|22|drink|Fresh|3
Dusk cocoa|Drinks|Cooker|chocolate milk|Drifter|21|12|drink|Ration|180
Strawberry shake|Drinks|Prep|strawberry milk|Mentor|35|22|drink|Fresh|3
Spicy tomato tonic|Drinks|Prep|tomato pepper ice:0.3|Evacuee|35|22|drink|Fresh|3
Solar cocoa tart|Desserts|Cooker|flour chocolate milk vanilla|Technician|50|33|pie|Gourmet|2
Berry pie|Desserts|Cooker|flour berry oil pear|Mentor|50|33|pie|Gourmet|2
Luna loaf|Desserts|Cooker|flour squash milk|Drifter|39|22|pie|Fresh|5
Orbital brownies|Desserts|Cooker|flour chocolate oil vanilla|Acrobat|53|35|pie|Gourmet|2
Meep milk pudding|Desserts|Cooker|milk rice syrup|Second wind|36|22|bowl|Fresh|5
Sky melon ice|Desserts|Prep|sky mint syrup|Surveyor|35|22|bowl|Fresh|5
Saffron dockyard paella|Mains|Cooker|barley saffron oyster pepper|Sentinel|73|36|bowl|Gourmet|3
Cloud ravioli|Mains|Cooker|noodles cream spinach garlic|Drifter|75|36|pasta|Gourmet|3
Stardust hash|Mains|Cooker|potato:2 spice lentil chive|Salvager|74|36|bowl|Gourmet|3
Veil mushroom pierogi|Mains|Cooker|flour potato veil onion|Preserver|75|36|wrap|Gourmet|3
Lace fishless tacos|Mains|Prep|wrap crisps cabbage cilantro|Quartermaster|66|36|wrap|Gourmet|3
Pear and spinach flatbread|Mains|Cooker|wrap pear curd spinach|Botanist|67|36|pizza|Gourmet|3
Two worlds carbonara|Mains|Cooker|noodles jerky milk garlic|Builder|77|36|pasta|Gourmet|3
Lunar yam dumplings|Mains|Cooker|yam flour cloud chive|Runner|73|36|wrap|Gourmet|3
Radiant harvest pizza|Mains|Cooker|wrap sauce veil star|Cook|70|36|pizza|Gourmet|3
Orbit express sandwich|Mains|Prep|bread mince kraut lace|Boarder|71|36|wrap|Gourmet|3
Sunset satay|Mains|Cooker|butter veil rice cucumber|Prospector|73|36|bowl|Gourmet|3
Eclipse pot pie|Mains|Cooker|flour stock saffron cloud|Bulwark|77|36|pie|Gourmet|3
Twin harvest udon|Mains|Cooker|silk ginger carrot oyster|Diver|70|36|pasta|Gourmet|3
Ring station ribollita|Soups|Cooker|bread stock veil tomato|Quartermaster|67|36|soup|Gourmet|1
Saffron barley broth|Soups|Cooker|barley saffron stock spinach|Medic|64|36|soup|Gourmet|1
Cloud corn chowder|Soups|Cooker|corn cream chive pepper|Technician|64|35|soup|Gourmet|1
Black garlic consommé|Soups|Cooker|garlic paste lace star|Lamplighter|54|35|soup|Gourmet|1
Smoked veil borscht|Soups|Cooker|beet jerky stock lemon|Miner|68|36|soup|Gourmet|1
Sunside slaw|Salads|Prep|radish lace cabbage lemon|Climber|50|35|salad|Gourmet|1
Halo hummus wrap|Salads|Prep|wrap hummus spirulina|Recycler|64|35|wrap|Gourmet|1
Crimson rendezvous|Salads|Prep|beet comet lettuce sesame|Second wind|53|35|salad|Gourmet|1
Pilot’s pear salad|Salads|Prep|pear peanut carrot mint|Pilot|53|35|salad|Gourmet|1
Sky melon crunch|Salads|Prep|sky oatmeal strawberry|Acrobat|54|35|bowl|Gourmet|1
Lagrange trail cake|Field|Dryer|rice jerky sesame|Surveyor|35|14|pack|Ration|720
Sun and shadow granola|Field|Dryer|sunflower jam sesame|Vanguard|35|14|pack|Ration|720
Long haul rice crisps|Field|Dryer|rice spice flakes|Breather|35|14|pack|Ration|720
Comet lunch parcel|Field|Dryer|rice jam cloud|Hauler|35|14|pack|Ration|720
Spiced EVA brittle|Field|Dryer|sunflower star sesame|Skirmisher|35|14|pack|Ration|720
Blue ginger tonic|Drinks|Prep|azure ginger lemon ice:0.4|Diver|50|35|drink|Gourmet|1
Midnight malt|Drinks|Cooker|barley vanilla milk|Sentinel|50|35|drink|Gourmet|1
Orchard spice punch|Drinks|Cooker|apple ginger star ice:0.3|Evacuee|50|35|drink|Gourmet|1
Cloud cream éclair|Desserts|Cooker|flour cream chocolate|Restorer|63|36|pie|Gourmet|2
Orbital orchard crumble|Desserts|Cooker|oatmeal pear vanilla|Mentor|59|36|pie|Gourmet|2
Comet jam roly-poly|Desserts|Cooker|flour jam milk|Botanist|61|36|pie|Gourmet|2
Hearth loaf sandwich|Mains|Prep|bread tomato spinach|Builder|38|22|wrap|Fresh|7
Roast garlic mash|Mains|Cooker|potato garlic milk|Bulwark|44|24|bowl|Fresh|7
Engine room dhal|Mains|Cooker|lentil stock ginger|Technician|47|24|bowl|Fresh|7
Root cellar hotpot|Mains|Cooker|barley carrot yam onion|Salvager|49|24|bowl|Fresh|7
Meep breakfast toast|Mains|Prep|bread butter berry|Runner|43|22|wrap|Fresh|7
Frontier falafel|Mains|Cooker|wrap chickpea garlic cilantro|Climber|46|24|wrap|Fresh|7
Caramel onion pizza|Mains|Cooker|wrap onion spinach curd|Recycler|48|24|pizza|Fresh|7
Homestead porridge|Mains|Cooker|oatmeal milk apple|Keeper|43|24|bowl|Fresh|7
Pioneer noodles|Mains|Cooker|noodles butter cilantro ginger|Lamplighter|50|24|pasta|Fresh|7
Rye and oyster stew|Soups|Cooker|bread oyster onion ice:0.4|Miner|45|24|soup|Fresh|5
Carrot ginger bisque|Soups|Cooker|carrot ginger milk|Medic|39|24|soup|Fresh|5
Field hand broth|Soups|Cooker|stock lentil barley|Hauler|46|24|soup|Fresh|5
Sweet yam soup|Soups|Cooker|yam garlic paste ice:0.5|Drifter|42|24|soup|Fresh|5
Radish garden rolls|Salads|Prep|radish cucumber lettuce|Grower|35|22|wrap|Fresh|3
Ginger apple slaw|Salads|Prep|ginger apple cabbage|Acrobat|35|22|salad|Fresh|3
Barley tabbouleh|Salads|Prep|barley tomato cilantro lemon|Quartermaster|40|22|salad|Fresh|3
Pearl and seed biscuit|Field|Dryer|pearl sesame sunflower|Preserver|34|14|pack|Ration|720
Miner’s sunseed bar|Field|Dryer|sunflower chocolate pearl|Miner|35|14|pack|Ration|720
Ice lace chips|Field|Dryer|lace oil pepper|Skirmisher|26|14|pack|Ration|540
Red root juice|Drinks|Prep|beet apple ginger|Evacuee|35|22|drink|Fresh|3
Spiced azure latte|Drinks|Cooker|brew azure milk|Mentor|20|12|drink|Ration|180
Carrot loaf|Desserts|Cooker|carrot flour yeast milk|Restorer|43|24|pie|Fresh|5
Copper yam tart|Desserts|Cooker|yam flour syrup|Climber|40|24|pie|Fresh|5
Apple hand pie|Desserts|Cooker|apple flour oil|Quartermaster|38|22|pie|Fresh|5
Silk noodle stir fry|Mains|Cooker|silk pea pepper oil|Technician|47|24|pasta|Fresh|7
Cloud curd scramble|Mains|Cooker|cloud tomato chive|Keeper|40|24|bowl|Fresh|7
Weightless pilaf|Mains|Cooker|saffron rice lentil|Prospector|49|24|bowl|Fresh|7
Star pepper skewers|Mains|Cooker|star veil soy|Boarder|43|24|bowl|Fresh|7
Ice lace maki|Mains|Prep|lace rice cucumber|Pilot|39|22|wrap|Fresh|7
Orbit chef’s special|Mains|Cooker|silk paste cloud star|Cook|48|24|pasta|Fresh|7
Peppered pearl risotto|Mains|Cooker|pearl cream pepper|Hauler|46|24|bowl|Fresh|7
Veil hotpot|Soups|Cooker|veil paste kelp ice:0.4|Bulwark|43|24|soup|Fresh|5
Green comet soup|Soups|Cooker|spirulina pea chive ice:0.4|Diver|37|24|soup|Fresh|5
Lace noodle broth|Soups|Cooker|silk lace miso ice:0.5|Medic|42|24|soup|Fresh|5
Sky cream bisque|Soups|Cooker|cream squash spice|Drifter|46|24|soup|Fresh|5
Bubble pear salad|Salads|Prep|pear spinach sesame|Surveyor|35|22|salad|Fresh|3
Drift fruit medley|Salads|Prep|comet sky pear|Botanist|36|22|bowl|Fresh|3
Nebula lettuce cups|Salads|Prep|lettuce pearl hummus|Quartermaster|38|24|wrap|Fresh|3
Cloud garden|Salads|Prep|cloud cucumber mint|Recycler|35|22|salad|Fresh|3
Smoked veil strips|Field|Dryer|jerky soy|Lamplighter|35|14|pack|Ration|720
Solar sail crackers|Field|Dryer|crisps protein sesame|Breather|34|14|pack|Ration|720
Comet fruit leather|Field|Dryer|jam apple|Preserver|31|14|pack|Ration|540
Cloud coffee|Drinks|Prep|brew cream ice:0.2|Sentinel|35|22|drink|Fresh|3
Azure iced tea|Drinks|Prep|azure tea ice:0.5|Evacuee|35|22|drink|Fresh|3
Pear fizz|Drinks|Prep|pear mint ice:0.4|Skirmisher|35|22|drink|Fresh|3
Floating islands|Desserts|Cooker|cream vanilla syrup|Restorer|39|24|bowl|Fresh|5
Saffron pearl pudding|Desserts|Cooker|pearl milk saffron|Second wind|42|24|bowl|Fresh|5
Comet sundae|Desserts|Prep|jam cream chocolate|Acrobat|40|24|bowl|Fresh|5
Outpost rice bowl|Mains|Cooker|rice lentil tomato|Vanguard|42|24|bowl|Fresh|7
Cucumber hummus cups|Salads|Prep|hummus lettuce cucumber|Technician|35|22|wrap|Fresh|3
Spicy bean cabbage rolls|Mains|Cooker|cabbage soy pepper|Hauler|41|24|wrap|Fresh|7
Farmer’s stuffed squash|Mains|Cooker|squash chickpea oil|Grower|44|24|bowl|Fresh|7
Seared oyster caps|Mains|Cooker|oyster oil chive|Prospector|39|22|bowl|Fresh|7
Sesame rice rolls|Mains|Prep|rice sesame spinach|Pilot|37|24|wrap|Fresh|7
Meep kraut skillet|Mains|Cooker|mince kraut pepper|Bulwark|45|24|bowl|Fresh|7
Creamy pea curry|Mains|Cooker|pea lentil milk cilantro|Preserver|46|24|bowl|Fresh|7
Oyster miso soup|Soups|Cooker|oyster paste chive ice:0.4|Medic|30|14|soup|Ration|360
Lemon lentil pot|Soups|Cooker|lentil lemon spinach ice:0.5|Diver|32|14|soup|Ration|360
Chilled cucumber soup|Soups|Prep|cucumber mint curd|Acrobat|35|22|soup|Fresh|5
Greenhouse gazpacho|Soups|Prep|tomato cucumber pepper|Botanist|35|22|soup|Fresh|5
Cabbage crunch|Salads|Prep|cabbage sesame lemon|Prospector|35|22|salad|Fresh|3
Spinach and berry toss|Salads|Prep|spinach strawberry oil|Mentor|35|22|salad|Fresh|3
Dockside pickle bowl|Salads|Prep|kraut cucumber chive|Surveyor|35|22|bowl|Fresh|3
Garden chickpea salad|Salads|Prep|chickpea tomato cucumber cilantro|Recycler|37|22|salad|Fresh|3
Airlock apple chips|Field|Dryer|apple:2|Evacuee|23|12|pack|Ration|540
Sesame snaps|Field|Dryer|sesame syrup|Boarder|29|14|pack|Ration|540
Red lentil crisps|Field|Dryer|lentil pepper|Vanguard|30|14|pack|Ration|540
Long watch coffee|Drinks|Prep|brew ice:0.3|Sentinel|20|12|drink|Ration|180
Citrus tea|Drinks|Prep|tea lemon ice:0.4|Lamplighter|20|12|drink|Ration|180
Mint lemonade|Drinks|Prep|lemon mint ice:0.4|Restorer|35|22|drink|Fresh|3
Berry espresso|Drinks|Prep|brew syrup ice:0.2|Skirmisher|35|22|drink|Fresh|3
Mochi moons|Desserts|Cooker|rice chocolate strawberry|Cook|39|24|bowl|Fresh|5
Baked sun drops|Desserts|Cooker|apple syrup lemon|Climber|36|22|bowl|Fresh|5
Cocoa coffee cream|Desserts|Prep|brew chocolate curd|Second wind|35|24|bowl|Fresh|5`.split('\n').map((l,i)=>{
 const [name,group,station,list,buff,food,mins,art,tier,days]=l.split('|')
 const parts=Object.fromEntries(list.split(' ').map(t=>{const [k,n]=t.split(':');return [k,Number(n||1)]}))
 const type=mealTypes[tier]
 const master=Math.min(type.cap*.8,buffs[buff][4])
 const base=Math.min(buffs[buff][1],Math.floor(master*.625))
 const shelf=tier==='Ration'?days/30+' months':days+(days==='1'?' day':' days')
 return {i,name,group,station,parts,buff,food:+food,mins:+mins,art,tier,type,days:+days,shelf,master,base}
})
const studies={culture:'CultureCabinet-fit',mill:'IngredientMill',prep:'PrepCounter',ferment:'Fermenter',dryer:'VacuumDryer',fridge:'ColdLocker',recycler:'NutrientRecycler',serve:'MealDispenser',bed:'GardenBed-fit',ice:'IceProcessor',tile:'HydroponicPod-fit',hydro:'HydroponicRack-fit',cook:'Kitchen',largeice:'IceProcessorLarge'}
Object.assign(studies,{"CompactIngredientMill":"CompactIngredientMill","CompactFermenter":"CompactFermenter","CompactVacuumDryer":"CompactVacuumDryer","CompactNutrientRecycler":"CompactNutrientRecycler","CompactColdLocker":"CompactColdLocker","CompactMealDispenser":"CompactMealDispenser","CompactGalley":"CompactGalley","CulturePod":"CulturePod-fit","CompactGardenBed":"CompactGardenBed-fit"})
Object.assign(studies,{GeneticsLab:"GeneticsLab",CompactGeneticsLab:"CompactGeneticsLab"})
const blockGroups=[
 ['Grow / Create','Grow crops, supply water and breed new varieties in the genetics laboratory.',[10,1,0,22,2,21,3,11,23,24]],
 ['Process','Mill, ferment or dry food, or reclaim plant waste. Dryers can also finish meals.',[4,14,7,15,8,16,12,17]],
 ['Prepare','The compact galley makes basic meals. Use a Kitchen for hot recipes and a Prep counter for cold dishes and pasta.',[6,20,5]],
 ['Store','Keep food fresh and serve it close to the crew.',[9,18,13,19]]
]
const devices=[
 ['Garden bed','BED / 01','2.5 × 0.5 × 0.5 m','4 plots','2 kW enabled','Four open plots sit flush along a narrow bed. A slim edge lets adjacent rows share the sunlight. Allow a meter above the soil for mature plants.','Connect one small port to a powered Ice processor and face the soil toward the sky. Plant Orbit tomatoes or Sun wheat. Each plot uses the cartridge in its numbered seed feed and deposits picked crops in Harvest.','bed'],
 ['Hydroponic rack','HYD / 02','2.5 × 0.5 × 1.5 m','4 cells','16 kW enabled','A closed loop keeps water against the roots in every orientation. The tall cabinet leaves room for Orbit tomatoes alongside Drift lettuce.','One powered circulation route supplies all four cells. Load one cartridge type in each numbered seed feed to plant that cell. The four harvest stacks stay separate from the cartridges.','hydro'],
 ['Culture cabinet','BIO / 03','1.5 × 1 × 2 m','4 cells','8 kW enabled','Opaque shutters shield fungal trays. An inspection strip reveals caps without opening the cabinet.','Connect a small port for humidity and circulation. Grow cap clusters and koji at any gravity.','culture'],
 ['Ice processor','ICE / 04','0.5 × 0.5 × 1.5 m','2 kg/min','5 kW enabled','A compact ice melter and circulation pump fits between rows or behind a cockpit. Stock its hopper with ice. Each lit bar covers up to one minute at full flow. The 10-bar scale spans 20 kg.','Connect from the top, bottom, low rear or either side. A working conveyor path must carry both supply and return. Add processors to share demand.','ice'],
 ['Ingredient mill','MIL / 05','1 × 1 × 1 m','32 stacks','4 kW enabled','A feed funnel and enclosed cutting head turn grain, seeds and beans into usable ingredients.','Choose mill, press or puree automatically from the recipe. The catch tray remains closed until the head stops.','mill'],
 ['Prep counter','PRE / 06','2 × 1 × 1 m','1 board','1 kW enabled','A magnetic cutting board, retractable scale and lidded ingredient bins secure food in a moving kitchen.','Hand preparation, assembly and cold meals. Use two Drift lettuce for a salad or combine mint and ice for an infusion. This is also the station for propagation and breeding.','prep'],
 ['Kitchen','HOT / 07','2.5 × 1 × 2.5 m','32 servings in queue','6 kW enabled','A galley with two induction rings, covered saucepan, built-in oven and front terminal. A full meter of depth keeps the cabinets aligned with half-meter modules.','Load ingredients through the left, right, bottom or rear conveyor into local storage. Queue one or five servings at a time. Pick up the cooked food or eat a serving at the terminal.','cook'],
 ['Fermenter','FER / 08','1 × 1 × 1.5 m','32 stacks','4 kW enabled','Dark glass vessels, sample taps and temperature bands for curds, pickles and pastes.','Load the ingredients and select a recipe. Without power the job pauses.','ferment'],
 ['Vacuum dryer','DRY / 09','1.5 × 1 × 1 m','32 stacks','20 kW enabled','Flat trays and a heat seal jaw turn ingredients into stackable expedition packs.','Dry a field recipe or make flakes. Packaging folds into the item model and has no separate crafting cost.','dryer'],
 ['Cold locker','COL / 10','1 × 1 × 2 m','48 meal slots','2 kW enabled','Insulated drawers show oldest meals first. A strip indicates cooling and remaining hold time.','Perishable food ages at one quarter speed with power. Cooling lasts ten minutes after power loss. Space rations keep the same shelf life anywhere.','fridge'],
 ['Hydroponic pod','POD / 11','0.5 × 0.5 × 1.5 m','1 cell','4 kW enabled','A sealed single-cell version of the rack for a cockpit recess, ceiling or narrow passage. Its footprint matches the small ice processor. Its height matches the rack.','Works at every mounting angle with the same rates and ice costs per cell as the rack. Connect one small conveyor port for supply and return. Every hydroponic crop fits either block. Load one cartridge in Seed feed 1 and collect produce from Harvest.','tile'],
 ['Ice processor · large','ICE / 12','1.5 × 1.5 × 2 m','8 kg/min','20 kW enabled','One high-volume pump serves a station farm at four times the flow of the compact model. Its 10-bar scale spans 80 kg of ice.','Feed ice from a side, top, bottom or low rear port. Both sizes can supply the same network. The planner counts each large processor as four small units.','largeice'],
 ['Nutrient recycler','REC / 13','1 × 1 × 1.5 m','2 stacks','3 kW enabled','Process two units of dead plant matter into one plant nutrient.','Bring nutrients to the genetics laboratory for research and breeding. Basic planting needs a cartridge, water and power.','recycler'],
 ['Meal dispenser','EAT / 14','1 × 1 × 1.5 m','32 stacks','0.5 kW enabled','Store prepared meals where the crew eats.','Load servings into the dispenser. Eat the soonest-expiring meal first or pick a serving for its effect.','serve'],
 ["Compact ingredient mill","MIL / 15","0.5 × 0.5 × 1 m","8 stacks","2 kW enabled","Mill grain, seeds, beans and other ingredients.","All mill recipes take twice as long.","CompactIngredientMill"],
 ["Compact fermenter","FER / 16","0.5 × 0.5 × 1 m","8 stacks","2 kW enabled","Ferment curd, pastes, pickles and kraut.","All fermentation recipes take twice as long.","CompactFermenter"],
 ["Compact vacuum dryer","DRY / 17","0.5 × 0.5 × 1 m","8 stacks","10 kW enabled","Make dried ingredients and sealed rations.","Drying takes twice as long. Shelf life stays the same.","CompactVacuumDryer"],
 ["Compact nutrient recycler","REC / 18","0.5 × 0.5 × 1 m","2 stacks · 25 kg","1.5 kW enabled","Recover one nutrient from two dead plant matter.","Each cycle takes two minutes at normal speed.","CompactNutrientRecycler"],
 ["Compact cold locker","COL / 19","0.5 × 0.5 × 1 m","12 stacks","1 kW enabled","Chill perishables to extend shelf life fourfold.","Two minutes of backup cooling after power loss.","CompactColdLocker"],
 ["Compact meal dispenser","EAT / 20","0.5 × 0.5 × 1 m","8 stacks","0.25 kW enabled","Keep prepared meals near a small crew.","Uses one quarter of the full dispenser’s stack count.","CompactMealDispenser"],
 ["Compact galley","HOT / 21","1 × 0.5 × 1.5 m","8 stacks","3 kW enabled","Cook basic hot and cold meals at half speed.","Use up to three raw ingredient types including ice. Gourmet dishes, prepared ingredients and breeding require other stations.","CompactGalley"],
 ["Culture pod","BIO / 22","0.5 × 0.5 × 1.5 m","1 cell","2 kW enabled","All cultures from the cabinet in one dark cell.","Connect a powered ice processor and load one culture cartridge.","CulturePod"],
 ["Compact garden bed","BED / 23","0.5 × 0.5 × 0.5 m","1 plot","0.5 kW enabled","One open plot for any garden crop.","Face it up in sunlight and at least 0.30 g. Connect a powered ice processor.","CompactGardenBed"],
 ["Genetics laboratory","DNA / 24","1.5 × 1.5 × 2 m","3 projects","60 kW enabled","Sequence produce, reconstruct varieties and cross independent plots.","Choose two parent lots, preview the offspring and complete three harvests to stabilize the new trait.","GeneticsLab"],
 ["Compact genetics laboratory","DNA / 25","0.5 × 0.5 × 1.5 m","1 project","15 kW enabled","All research and breeding options at half speed.","Use an empty cartridge from the Assembler. Supply nutrients from a recycler.","CompactGeneticsLab"]
]
const ranks=['Novice','Apprentice','Line cook','Chef','Master']
const thresholds=[0,5,15,35,70]
// Each rank earns a share of the gap between the role's base and its master bonus.
const progress=[0,3/16,7/16,11/16,1]
const duration=[1,1.1,1.2,1.35,1.5]
const qualityPower=[.8,.9,1,1.1,1.25]
const masterPower=Object.fromEntries(Object.entries(buffs).map(([name,b])=>[name,b[4]]))
const label=k=>k==='ice'?'Ice':crops[k]?.name||prep[k]?.[0]||k
function expand(parts){
 const raw={},steps=[]
 function add(items,multi){
  for(const [key,n] of Object.entries(items)){
   if(prep[key]){const [name,station,input]=prep[key];add(input,n*multi);steps.push({key,name,station,n:n*multi,input})}
   else raw[key]=(raw[key]||0)+n*multi
  }
 }
 add(parts,1);return {raw,steps}
}
function grow(c,g,system='auto',face=0,turn=0,sun=100){
 if(!Number.isFinite(sun)||sun<0||sun>100)throw Error('Invalid sunlight percentage')
 if(!Number.isInteger(face)||face<0||face>5||!Number.isInteger(turn)||turn<0||turn>3)throw Error('Unknown mount')
 const upright=face===0
 const bed=system==='auto'?(c.system==='Hybrid'?(g>=.3&&upright&&sun>0?'Bed':'Flow'):c.system):system
 const type=['Orbit','Pod'].includes(bed)?'Flow':bed
 const valid=type===(c.system==='Orbit'?'Flow':c.system)||c.system==='Hybrid'&&['Flow','Bed'].includes(type)
 const reason=!valid?'Needs '+({Hybrid:'a rack, pod or bed',Orbit:'a rack or pod',Flow:'a rack or pod',Dark:'a culture cabinet',Bed:'a garden bed'}[c.system]):type==='Bed'&&g<.3?'Needs at least 0.30 g':type==='Bed'&&!upright?'Drain must face down':type==='Bed'&&sun===0?'Waiting for direct sunlight':c.system==='Orbit'&&g>.1?'Needs 0.10 g or less':''
 const rate=type==='Dark'?1:type==='Bed'?(g>=.7&&g<=1.3?1.15:.85):g<=.1?1.2:g<=.6?1:.9
 const active=Math.ceil(c.time/rate)
 const minutes=reason?null:type==='Bed'?Math.ceil(active*100/sun):active
 const ice=+(c.ice*(type==='Flow'?.75:1)).toFixed(3),kw={Bed:.5,Flow:4,Dark:2}[type]
 return {reason,minutes,active,ice,kw,energy:reason?0:kw*active/60,type,capacity:bed==='Pod'?1:4}
}
function reward(d,r,grade=3){
 const [name]=buffs[d.buff]
 const power=d.base+(d.master-d.base)*progress[r]
 const span=(duration[r]-1)*1.6+(grade-3)*.10
 return {name,pct:Math.round(power*qualityPower[grade-1]*100+1e-9)/100,mins:Math.round((d.mins+(d.type.maxMinutes-d.mins)*span)*10+1e-9)/10}
}
function crewPlan(d,people,activity,n){
 const drain=[36,60,90][activity]
 return {drain,servings:people*Math.ceil(drain/d.food),spare:n-people*Math.ceil(drain/d.food),
  coverage:Math.floor(Math.floor(n/people)*d.food*60/drain)}
}
