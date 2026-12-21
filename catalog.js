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
 'Pilot':["Suit jetpack efficiency",8,"EVA","Spend less hydrogen per impulse, including braking.",32],
 'Runner':["Sprint endurance",12,"Travel","Increase continuous sprint time on foot.",40],
 'Keeper':["Slower hunger loss",20,"Survival","Reduce hunger drain even while working. The clock keeps running.",40],
 'Grower':["Faster manual tending",15,"Farm","Finish pruning, pollination and hand tending faster.",40],
 'Cook':["Faster attended prep",15,"Kitchen","Shorten hands-on prep at a staffed station.",40],
 'Boarder':["Reload speed",10,"Combat","Swap magazines faster on foot. Interrupting the reload cancels the swap normally.",40],
 'Sentinel':["Recoil recovery",12,"Combat","Steady a held weapon sooner between shots. The first shot and spread stay unchanged.",40],
 'Bulwark':["Blast resistance",6,"Combat","Reduce explosion damage to the wearer. Hull damage and knockback stay unchanged.",20],
 'Skirmisher':["Weapon draw speed",15,"Combat","Switch from tool to personal weapon faster. Fire rate stays unchanged.",40],
 'Vanguard':["Projectile resistance",4,"Combat","Take less damage from small arms. Excludes explosions, ship weapons and collisions.",16],
 'Evacuee':["Emergency sprint speed",5,"Combat","After taking hostile damage below 35% health, sprint faster for 6 seconds. Cooldown 60 seconds.",16],
 'Medic':["Medical station recovery",12,"Recovery","Restore health faster while using a powered medical station.",40],
 'Second wind':["Emergency healing",8,"Recovery","Once below 25% health, recover this share of missing health over 12 seconds. A hit cancels recovery. Cooldown 10 minutes.",32],
 'Breather':["Oxygen savings",8,"EVA","Slow suit oxygen consumption in vacuum. An empty tank still runs out.",32],
 'Technician':["Hand tool efficiency",10,"Tools","Use less suit energy per second while drilling, grinding or welding.",40],
 'Lamplighter':["Suit light efficiency",20,"Exploration","Keep a helmet light on longer for the same battery charge.",40],
 'Prospector':["Ore detection range",8,"Exploration","Extend a personal ore detector while the drill is equipped. Respect hidden deposits and scanner permissions.",32],
 'Surveyor':["Beacon reception range",10,"Exploration","Improve suit reception of permitted broadcasts within transmitter range.",40],
 'Climber':["Jump impulse",5,"Travel","Jump higher in gravity with boots released. Preview the landing before a leap.",20],
 'Acrobat':["Fall resistance",10,"Travel","Soften a feet-first landing. Vehicle impacts are excluded.",40],
 'Hauler':["Loaded walking speed",6,"Travel","Walk faster with over 75% of suit inventory volume occupied. Sprint speed is the ceiling.",24],
 'Recycler':["Nutrient recovery",10,"Farm","Recover a larger share from hand-fed organic waste, capped at the original nutrients.",40],
 'Botanist':["Trial credit",12,"Farm","Earn extra breeding progress on a completed hand-inspected trial. The three harvest minimum remains.",40],
 'Preserver':["Shelf life",10,"Kitchen","Seal a freshly prepared portion by hand for extra time before spoilage. Repacking cannot refresh it.",40],
 'Mentor':["Recipe mastery credit",12,"Kitchen","Earn extra credit for qualifying attended dishes. Carry fractional credits per recipe.",40],
 'Quartermaster':["Packing speed",12,"Kitchen","Bundle freight orders and unpack sealed ingredient crates faster by hand.",40],
 'Diver':["Emergency oxygen reserve",8,"Survival","At 10% suit oxygen, release this share of a carried bottle into the suit once. Debit the exact transfer.",32],
 'Restorer':["Suit recharge rate",10,"Recovery","Charge the suit faster at a powered block, within available grid output.",40],
 'Drifter':["Jetpack braking force",8,"EVA","Increase suit dampener braking while coasting. Consume fuel for the extra impulse.",32]
}
const methods={Prep:1,Mill:1,Cooker:2,Fermenter:6,Dryer:4}
const dishes=`Space-ghetti and Meepballs|Mains|Cooker|noodles mince sauce basil|Builder|44|18|pasta
Orbital red pasta|Mains|Cooker|noodles sauce|Keeper|34|12|pasta
Green engine linguine|Mains|Cooker|noodles pesto pea|Pilot|39|16|pasta
Solar rigatoni|Mains|Cooker|noodles corn pepper oil|Salvager|42|18|pasta
Ringworld ramen|Mains|Cooker|noodles stock paste kelp|Miner|45|20|soup
Zero-g noodle bowl|Mains|Cooker|noodles protein kelp|Pilot|38|16|pasta
Meepball sub|Mains|Prep|wrap mince sauce|Runner|42|16|wrap
Orbital garden pizza|Mains|Cooker|wrap sauce curd basil|Builder|46|20|pizza
Loaded iron potato|Mains|Cooker|potato:2 curd pepper|Miner|40|15|bowl
Reactor rice|Mains|Cooker|rice:2 pea pepper oil|Vanguard|38|16|bowl
Golden harvest curry|Mains|Cooker|rice squash stock pepper|Keeper|44|18|bowl
Moonbase skillet|Mains|Cooker|potato fungus onion oil|Salvager|40|16|bowl
Crater shepherd’s pie|Mains|Cooker|potato:2 mince pea stock|Bulwark|48|20|pie
Cap cluster risotto|Mains|Cooker|rice:2 fungus stock|Grower|41|17|bowl
Starboard tacos|Mains|Prep|wrap corn soy pepper|Boarder|39|16|wrap
Kelp and curd rolls|Mains|Prep|rice kelp curd|Preserver|37|16|wrap
Black sky broth|Soups|Cooker|paste kelp ice:0.5|Breather|28|12|soup
Landing pad stew|Soups|Cooker|potato carrot stock|Builder|34|14|soup
Red giant soup|Soups|Cooker|sauce stock basil|Hauler|32|15|soup
Lunar chowder|Soups|Cooker|corn potato milk|Medic|36|15|soup
Purple borscht|Soups|Cooker|beet:2 stock pickle|Second wind|38|16|soup
Dawn pea soup|Soups|Cooker|pea:2 mint ice:0.5|Runner|28|12|soup
Cap and bean chili|Soups|Cooker|mince tomato pepper soy|Sentinel|43|18|soup
Solar squash bisque|Soups|Cooker|squash milk onion|Cook|35|15|soup
First harvest salad|Fresh|Prep|lettuce:2|Grower|18|8|salad
Drifter salad|Fresh|Prep|lettuce pea basil|Surveyor|25|12|salad
Light loop bowl|Fresh|Prep|lettuce spirulina kelp|Recycler|26|12|salad
Comet slaw|Fresh|Prep|carrot lettuce pickle|Salvager|30|14|salad
Meep bean salad|Fresh|Prep|soy tomato basil|Cook|27|12|salad
Rainbow garden|Fresh|Prep|beet corn tomato lettuce|Grower|32|16|salad
Moon melon cups|Fresh|Prep|sky mint strawberry|Climber|30|15|bowl
Star berry parfait|Fresh|Prep|strawberry curd syrup|Botanist|33|16|bowl
Pocket potato|Field|Cooker|potato:2|Keeper|25|10|bowl
Vacuum greens|Field|Dryer|lettuce kelp|Breather|23|11|pack
Algae hardtack|Field|Dryer|protein flour|Vanguard|31|13|pack
Rover ration|Field|Dryer|soy corn carrot|Prospector|32|14|pack
Pepper jerky|Field|Dryer|mince pepper|Boarder|35|15|pack
Sunseed trail mix|Field|Dryer|sunflower berry|Runner|27|12|pack
Deep space bar|Field|Dryer|protein chocolate berry|Breather|32|16|pack
Sea crisps|Field|Dryer|flakes pea|Lamplighter|25|12|pack
Mint infusion|Drinks|Prep|mint ice:0.4|Restorer|8|8|drink
Coolant smoothie|Drinks|Prep|mint sky ice:0.2|Diver|15|12|drink
Nova fizz|Drinks|Prep|berry ice:0.4|Skirmisher|12|9|drink
Dusk cocoa|Drinks|Cooker|chocolate milk|Drifter|20|12|drink
Strawberry shake|Drinks|Prep|strawberry milk|Mentor|18|10|drink
Spicy tomato tonic|Drinks|Prep|tomato pepper ice:0.3|Evacuee|12|10|drink
Solar cocoa tart|Desserts|Cooker|flour chocolate milk|Technician|32|14|pie
Berry pie|Desserts|Cooker|flour berry:2 oil|Mentor|32|15|pie
Luna loaf|Desserts|Cooker|flour squash milk|Drifter|33|15|pie
Orbital brownies|Desserts|Cooker|flour chocolate oil|Acrobat|35|16|pie
Meep milk pudding|Desserts|Cooker|milk rice syrup|Second wind|30|15|bowl
Sky melon ice|Desserts|Prep|sky mint syrup|Surveyor|23|14|bowl
Saffron dockyard paella|Mains|Cooker|barley saffron oyster pepper|Sentinel|49|23|bowl
Cloud ravioli|Mains|Cooker|noodles cream spinach garlic|Drifter|51|24|pasta
Stardust hash|Mains|Cooker|potato:2 spice lentil chive|Salvager|50|23|bowl
Veil mushroom pierogi|Mains|Cooker|flour potato veil onion|Preserver|51|24|wrap
Lace fishless tacos|Mains|Prep|wrap crisps cabbage cilantro|Quartermaster|44|21|wrap
Pear and spinach flatbread|Mains|Cooker|wrap pear curd spinach|Botanist|45|21|pizza
Two worlds carbonara|Mains|Cooker|noodles jerky milk garlic|Builder|52|24|pasta
Lunar yam dumplings|Mains|Cooker|yam flour cloud chive|Runner|49|22|wrap
Radiant harvest pizza|Mains|Cooker|wrap sauce veil star|Cook|47|23|pizza
Orbit express sandwich|Mains|Prep|bread mince kraut lace|Boarder|48|22|wrap
Sunset satay|Mains|Cooker|butter veil rice cucumber|Prospector|49|24|bowl
Eclipse pot pie|Mains|Cooker|flour stock saffron cloud|Bulwark|52|24|pie
Twin harvest udon|Mains|Cooker|silk ginger carrot oyster|Diver|47|23|pasta
Ring station ribollita|Soups|Cooker|bread stock veil tomato|Quartermaster|45|22|soup
Saffron barley broth|Soups|Cooker|barley saffron stock spinach|Medic|43|22|soup
Cloud corn chowder|Soups|Cooker|corn cream chive pepper|Technician|43|20|soup
Black garlic consommé|Soups|Cooker|garlic paste lace star|Lamplighter|36|20|soup
Smoked veil borscht|Soups|Cooker|beet jerky stock lemon|Miner|46|23|soup
Sunside slaw|Fresh|Prep|radish lace cabbage lemon|Climber|32|18|salad
Halo hummus wrap|Fresh|Prep|wrap hummus spirulina|Recycler|43|20|wrap
Crimson rendezvous|Fresh|Prep|beet comet lettuce sesame|Second wind|35|18|salad
Pilot’s pear salad|Fresh|Prep|pear peanut carrot mint|Pilot|35|20|salad
Sky melon crunch|Fresh|Prep|sky oatmeal strawberry|Acrobat|36|19|bowl
Lagrange trail cake|Field|Dryer|yam jerky sesame|Surveyor|45|23|pack
Sun and shadow granola|Field|Dryer|oatmeal jam butter|Vanguard|48|24|pack
Long haul rye crisps|Field|Dryer|bread spice flakes|Breather|42|23|pack
Comet lunch parcel|Field|Dryer|bread jam cloud|Hauler|44|22|pack
Spiced EVA brittle|Field|Dryer|peanut star sesame|Skirmisher|41|24|pack
Blue ginger tonic|Drinks|Prep|azure ginger lemon ice:0.4|Diver|18|17|drink
Midnight malt|Drinks|Cooker|barley vanilla milk|Sentinel|25|18|drink
Orchard spice punch|Drinks|Cooker|apple ginger star ice:0.3|Evacuee|21|18|drink
Cloud cream éclair|Desserts|Cooker|flour cream chocolate|Restorer|42|22|pie
Orbital orchard crumble|Desserts|Cooker|oatmeal pear vanilla|Mentor|39|22|pie
Comet jam roly-poly|Desserts|Cooker|flour jam milk|Botanist|41|22|pie
Hearth loaf sandwich|Mains|Prep|bread tomato spinach|Builder|32|15|wrap
Roast garlic mash|Mains|Cooker|potato garlic milk|Bulwark|38|17|bowl
Engine room dhal|Mains|Cooker|lentil stock ginger|Technician|41|19|bowl
Root cellar hotpot|Mains|Cooker|barley carrot yam onion|Salvager|43|18|bowl
Meep breakfast toast|Mains|Prep|bread butter berry|Runner|37|15|wrap
Frontier falafel|Mains|Cooker|wrap chickpea garlic cilantro|Climber|40|17|wrap
Caramel onion pizza|Mains|Cooker|wrap onion spinach curd|Recycler|42|18|pizza
Homestead porridge|Mains|Cooker|oatmeal milk apple|Keeper|37|17|bowl
Pioneer noodles|Mains|Cooker|noodles butter cilantro ginger|Lamplighter|44|18|pasta
Rye and oyster stew|Soups|Cooker|bread oyster onion ice:0.4|Miner|39|17|soup
Carrot ginger bisque|Soups|Cooker|carrot ginger milk|Medic|33|16|soup
Field hand broth|Soups|Cooker|stock lentil barley|Hauler|40|16|soup
Sweet yam soup|Soups|Cooker|yam garlic paste ice:0.5|Drifter|36|17|soup
Radish garden rolls|Fresh|Prep|radish cucumber lettuce|Grower|25|12|wrap
Ginger apple slaw|Fresh|Prep|ginger apple cabbage|Acrobat|27|13|salad
Barley tabbouleh|Fresh|Prep|barley tomato cilantro lemon|Quartermaster|34|15|salad
Oat and seed biscuit|Field|Dryer|oatmeal sesame sunflower|Preserver|35|18|pack
Miner’s peanut bar|Field|Dryer|butter chocolate oats|Miner|38|19|pack
Radish chips|Field|Dryer|radish oil pepper|Skirmisher|25|15|pack
Red root juice|Drinks|Prep|beet apple ginger|Evacuee|14|11|drink
Spiced oat latte|Drinks|Cooker|brew oatmeal milk|Mentor|19|12|drink
Carrot loaf|Desserts|Cooker|carrot flour yeast milk|Restorer|37|17|pie
Copper yam tart|Desserts|Cooker|yam flour syrup|Climber|34|16|pie
Apple hand pie|Desserts|Cooker|apple flour oil|Quartermaster|32|15|pie
Silk noodle stir fry|Mains|Cooker|silk pea pepper oil|Technician|41|18|pasta
Cloud curd scramble|Mains|Cooker|cloud tomato chive|Keeper|34|16|bowl
Weightless pilaf|Mains|Cooker|saffron rice lentil|Prospector|43|19|bowl
Star pepper skewers|Mains|Cooker|star veil soy|Boarder|37|18|bowl
Ice lace maki|Mains|Prep|lace rice cucumber|Pilot|33|15|wrap
Orbit chef’s special|Mains|Cooker|silk paste cloud star|Cook|42|20|pasta
Peppered pearl risotto|Mains|Cooker|pearl cream pepper|Hauler|40|18|bowl
Veil hotpot|Soups|Cooker|veil paste kelp ice:0.4|Bulwark|37|17|soup
Green comet soup|Soups|Cooker|spirulina pea chive ice:0.4|Diver|31|16|soup
Lace noodle broth|Soups|Cooker|silk lace miso ice:0.5|Medic|36|17|soup
Sky cream bisque|Soups|Cooker|cream squash spice|Drifter|40|20|soup
Bubble pear salad|Fresh|Prep|pear spinach sesame|Surveyor|28|14|salad
Drift fruit medley|Fresh|Prep|comet sky pear|Botanist|30|15|bowl
Nebula lettuce cups|Fresh|Prep|lettuce pearl hummus|Quartermaster|32|16|wrap
Cloud garden|Fresh|Prep|cloud cucumber mint|Recycler|26|13|salad
Smoked veil strips|Field|Dryer|jerky soy|Lamplighter|36|20|pack
Solar sail crackers|Field|Dryer|crisps protein sesame|Breather|35|18|pack
Comet fruit leather|Field|Dryer|jam apple|Preserver|31|17|pack
Cloud coffee|Drinks|Prep|brew cream ice:0.2|Sentinel|17|12|drink
Azure iced tea|Drinks|Prep|azure tea ice:0.5|Evacuee|12|11|drink
Pear fizz|Drinks|Prep|pear mint ice:0.4|Skirmisher|13|12|drink
Floating islands|Desserts|Cooker|cream vanilla syrup|Restorer|33|17|bowl
Saffron pearl pudding|Desserts|Cooker|pearl milk saffron|Second wind|36|18|bowl
Comet sundae|Desserts|Prep|jam cream chocolate|Acrobat|34|17|bowl
Outpost rice bowl|Mains|Cooker|rice lentil tomato|Vanguard|36|16|bowl
Cucumber hummus cups|Fresh|Prep|hummus lettuce cucumber|Technician|28|14|wrap
Spicy bean cabbage rolls|Mains|Cooker|cabbage soy pepper|Hauler|35|16|wrap
Farmer’s stuffed squash|Mains|Cooker|squash chickpea oil|Grower|38|17|bowl
Seared oyster caps|Mains|Cooker|oyster oil chive|Prospector|33|15|bowl
Sesame rice rolls|Mains|Prep|rice sesame spinach|Pilot|31|16|wrap
Meep kraut skillet|Mains|Cooker|mince kraut pepper|Bulwark|39|18|bowl
Creamy pea curry|Mains|Cooker|pea lentil milk cilantro|Preserver|40|17|bowl
Oyster miso soup|Soups|Cooker|oyster paste chive ice:0.4|Medic|30|14|soup
Lemon lentil pot|Soups|Cooker|lentil lemon spinach ice:0.5|Diver|32|16|soup
Chilled cucumber soup|Soups|Prep|cucumber mint curd|Acrobat|27|12|soup
Greenhouse gazpacho|Soups|Prep|tomato cucumber pepper|Botanist|25|12|soup
Cabbage crunch|Fresh|Prep|cabbage sesame lemon|Prospector|24|13|salad
Spinach and berry toss|Fresh|Prep|spinach strawberry oil|Mentor|26|13|salad
Dockside pickle bowl|Fresh|Prep|kraut cucumber chive|Surveyor|26|14|bowl
Garden chickpea salad|Fresh|Prep|chickpea tomato cucumber cilantro|Recycler|31|15|salad
Airlock apple chips|Field|Dryer|apple:2|Evacuee|22|12|pack
Sesame snaps|Field|Dryer|sesame syrup|Boarder|29|16|pack
Red lentil crisps|Field|Dryer|lentil pepper|Vanguard|30|17|pack
Long watch coffee|Drinks|Prep|brew ice:0.3|Sentinel|10|11|drink
Citrus tea|Drinks|Prep|tea lemon ice:0.4|Lamplighter|11|10|drink
Mint lemonade|Drinks|Prep|lemon mint ice:0.4|Restorer|11|11|drink
Berry espresso|Drinks|Prep|brew syrup ice:0.2|Skirmisher|16|12|drink
Mochi moons|Desserts|Cooker|rice chocolate strawberry|Cook|33|16|bowl
Baked sun drops|Desserts|Cooker|apple syrup lemon|Climber|30|15|bowl
Cocoa coffee cream|Desserts|Prep|brew chocolate curd|Second wind|29|16|bowl`.split('\n').map((l,i)=>{
 const [name,group,station,list,buff,food,mins,art]=l.split('|')
 const parts=Object.fromEntries(list.split(' ').map(t=>{const [k,n]=t.split(':');return [k,Number(n||1)]}))
 return {i,name,group,station,parts,buff,food:+food,mins:+mins,art}
})
const studies={bed:'GardenBed-fit',ice:'IceProcessor',tile:'HydroponicPod-fit',hydro:'HydroponicRack-fit',cook:'Kitchen',largeice:'IceProcessorLarge'}
const devices=[
 ['Garden bed','BED / 01','2.5 × 0.5 × 0.5 m','4 plots','0.5 kW per active plot','Four open plots sit flush along a narrow bed. A slim edge lets adjacent rows share the sunlight. Allow a meter above the soil for mature plants.','Connect one small port to a powered Ice processor and face the soil toward the sky. Plant Orbit tomatoes or Sun wheat. Each plot uses the cartridge in its numbered seed feed and deposits picked crops in Harvest.','bed'],
 ['Hydroponic rack','HYD / 02','2.5 × 0.5 × 1.5 m','4 cells','4 kW per cell','A closed loop keeps water against the roots in every orientation. The tall cabinet leaves room for Orbit tomatoes alongside Drift lettuce.','One powered circulation route supplies all four cells. Load one cartridge type in each numbered seed feed to plant that cell. The four harvest stacks stay separate from the cartridges.','hydro'],
 ['Culture cabinet','BIO / 03','1.5 × 1 × 2 m','4 cells','2 kW per cell','Opaque shutters shield fungal trays. An inspection strip reveals caps without opening the cabinet.','Connect a small port for humidity and circulation. Grow cap clusters and koji at any gravity. A filter indicator warns before the next substrate refill.','culture'],
 ['Ice processor','ICE / 04','0.5 × 0.5 × 1.5 m','2 kg/min','5 kW active','A compact ice melter and circulation pump fits between rows or behind a cockpit. Stock its hopper with ice. Each lit bar covers up to one minute at full flow. The 10-bar scale spans 20 kg.','Connect from the top, bottom, low rear or either side. A working conveyor path must carry both supply and return. Add processors to share demand.','ice'],
 ['Ingredient mill','MIL / 05','1 × 1 × 1 m','2 input slots','4 kW active','A feed funnel and enclosed cutting head turn grain, seeds and beans into usable ingredients.','Choose mill, press or puree automatically from the recipe. The catch tray remains closed until the head stops.','mill'],
 ['Prep counter','PRE / 06','2 × 1 × 1 m','1 board','1 kW active','A magnetic cutting board, retractable scale and lidded ingredient bins secure food in a moving kitchen.','Hand preparation, assembly and cold meals. The portable starter kit covers salad and mint infusion without a bench.','prep'],
 ['Kitchen','HOT / 07','2.5 × 1 × 2.5 m','32 servings in queue','6 kW active','A galley with two induction rings, covered saucepan, built-in oven and front terminal. A full meter of depth keeps the cabinets aligned with half-meter modules.','Load ingredients through the left, right, bottom or rear conveyor into local storage. Queue one or five servings at a time. Pick up the cooked food or eat a serving at the terminal.','cook'],
 ['Fermenter','FER / 08','1 × 1 × 1.5 m','2 culture jars','2 kW per jar','Dark glass vessels, sample taps and temperature bands for curds, pickles and pastes.','The batch remembers its remaining time during an outage. A failed seal pauses the culture.','ferment'],
 ['Vacuum dryer','DRY / 09','1.5 × 1 × 1 m','4 drying slots','5 kW per slot','Flat trays and a heat seal jaw turn ingredients into stackable expedition packs.','Dry a field recipe or make flakes. Packaging folds into the item model and has no separate crafting cost.','dryer'],
 ['Cold locker','COL / 10','1 × 1 × 2 m','48 meal slots','2 kW idle','Insulated drawers show oldest meals first. A strip indicates cooling and remaining hold time.','While powered, slows freshness loss to a quarter of the ambient rate. Ten minutes of insulated hold after power loss.','fridge'],
 ['Hydroponic pod','POD / 11','0.5 × 0.5 × 1.5 m','1 cell','4 kW per cell','A sealed single-cell version of the rack for a cockpit recess, ceiling or narrow passage. Its footprint matches the small ice processor. Its height matches the rack.','Works at every mounting angle with the same rates and ice costs per cell as the rack. Connect one small conveyor port for supply and return. Every hydroponic crop fits either block. Load one cartridge in Seed feed 1 and collect produce from Harvest.','tile'],
 ['Ice processor · large','ICE / 12','1.5 × 1.5 × 2 m','8 kg/min','20 kW active','One high-volume pump serves a station farm at four times the flow of the compact model. Its 10-bar scale spans 80 kg of ice.','Feed ice from a side, top, bottom or low rear port. Both sizes can supply the same network. The planner counts each large processor as four small units.','largeice'],
 ['Nutrient recycler','REC / 13','1 × 1 × 1.5 m','4 input slots','3 kW active','An optional sealed digester for Expedition worlds. Reclaim four spoiled units or two fresh produce units into one substrate charge in two minutes.','Only pull spoiled stock by default. Fresh crops require explicit consent. The prep counter can make the same charge manually, so the first farm never depends on this machine.','recycler'],
 ['Meal dispenser','EAT / 14','1 × 1 × 1.5 m','2 pickup slots','0.5 kW active','A mess-hall pickup window with a job filter. Choose a role, see the buff and collect one sealed portion for here or for EVA.','Draw from permitted storage on demand, oldest usable first. Preserve cook, rank and expiry. Return unclaimed orders to cold storage after 30 seconds if space is available. No duplication or automatic eating.','serve']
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
 const [name,base]=buffs[d.buff]
 const power=base+(masterPower[d.buff]-base)*progress[r]
 return {name,pct:Math.round(power*qualityPower[grade-1]*100+1e-9)/100,mins:Math.round(d.mins*duration[r]*(10+(grade-3)*.5)+1e-9)/10}
}
function crewPlan(d,people,activity,n){
 const drain=[36,60,90][activity]
 return {drain,servings:people*Math.ceil(drain/d.food),spare:n-people*Math.ceil(drain/d.food),
  coverage:Math.floor(Math.floor(n/people)*d.food*60/drain)}
}
