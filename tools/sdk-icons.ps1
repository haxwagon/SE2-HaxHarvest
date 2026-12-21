#requires -Version 7
using namespace System.Drawing
using namespace System.Drawing.Drawing2D
param([string]$Only)
# Original inventory art. Regenerate from a Windows PowerShell 7 session.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$folder = Join-Path $PSScriptRoot '../Mod/HaxHarvest/Assets/Items'
function Get-Tint([string]$Hex) { [ColorTranslator]::FromHtml("#$Hex") }
function Write-HarvestIcon([string]$Name, [scriptblock]$Draw) {
    if ($Only -and $Only -ne $Name) { return }
    $buffer = [Bitmap]::new(800,800)
    $g = [Graphics]::FromImage($buffer)
    $g.SmoothingMode = [SmoothingMode]::AntiAlias
    $g.ScaleTransform(4,4)
    try {
        & $Draw
        $icon = [Bitmap]::new(200,200)
        $canvas = [Graphics]::FromImage($icon)
        try {
            $canvas.InterpolationMode = [InterpolationMode]::HighQualityBicubic
            $canvas.DrawImage($buffer,0,0,200,200)
            $icon.Save((Join-Path $folder ($Name + '_Icon.png')), [Imaging.ImageFormat]::Png)
        } finally { $canvas.Dispose(); $icon.Dispose() }
    } finally { $g.Dispose(); $buffer.Dispose() }
}
function Add-Face([string]$From,[string]$To,[float[]]$XY,[string]$Border='203340',[float]$Angle=65) {
    $path = [GraphicsPath]::new()
    $points = for ($i=0; $i -lt $XY.Length; $i+=2) {
        [PointF]::new($XY[$i],$XY[$i+1])
    }
    $path.AddPolygon([PointF[]]$points)
    $brush = [LinearGradientBrush]::new($path.GetBounds(), (Get-Tint $From), (Get-Tint $To), $Angle)
    $pen = [Pen]::new((Get-Tint $Border),1.8)
    $pen.LineJoin = [LineJoin]::Round
    $g.FillPath($brush,$path)
    $g.DrawPath($pen,$path)
    $brush.Dispose(); $path.Dispose(); $pen.Dispose()
}
function Add-Seam([string]$Color,[float]$Width,[float[]]$XY) {
    $pen = [Pen]::new((Get-Tint $Color),$Width)
    $pen.LineJoin = [LineJoin]::Round
    $points = for ($i=0; $i -lt $XY.Length; $i+=2) { [PointF]::new($XY[$i],$XY[$i+1]) }
    $g.DrawLines($pen,[PointF[]]$points)
    $pen.Dispose()
}
function Add-Blade([float]$X,[float]$Y,[float]$Rotation,[float]$Size,[string]$Edge='afd752') {
    $state = $g.Save()
    $g.TranslateTransform($X,$Y)
    $g.RotateTransform($Rotation)
    $g.ScaleTransform($Size,$Size)
    Add-Face $Edge '16543b' (0,0,-19,-17,-34,-36,-29,-42,-39,-55,-29,-59,-33,-72,-20,-74,-18,-89,-10,-86,0,-98,18,-91,15,-84,31,-81,27,-74,36,-65,29,-52,36,-49,26,-33,18,-14) '204c28' 105
    Add-Seam '99df68' 2.5 (-30,-70,-20,-72,-18,-87,-10,-84,0,-96,16,-89)
    Add-Seam 'dbef87' 3 (0,0,-3,-32,0,-63,1,-82)
    foreach ($level in 21,38,54) {
        Add-Seam 'a6dc69' 1.8 (-24,(-$level-12),-14,(-$level-9),-2,(-$level+3),21,(-$level-16))
    }
    $g.Restore($state)
}
Write-HarvestIcon DriftLettuce {
    Add-Blade 103 149 -55 1.1 '69b855'
    Add-Blade 98 140 45 1.15 '88db5e'
    Add-Blade 92 145 -12 1.25
    Add-Blade 98 148 -76 .9 '9bcc4b'
    Add-Blade 98 148 72 .94 'a1d963'
    Add-Blade 98 150 20 1 'e7e85b'
    Add-Blade 103 153 -35 .85 'a4e04a'
    Add-Blade 100 152 99 .68 'c1e066'
    Add-Blade 100 152 -105 .68 'b5d447'
    Add-Face 'f8f6c4' '8b9c52' (86,153,104,146,116,156,109,178,93,180) '4c652d'
}
function Add-Tomato([float]$X,[float]$Y,[float]$Size,[float]$Rotation) {
    $state = $g.Save()
    $g.TranslateTransform($X,$Y)
    $g.RotateTransform($Rotation)
    $g.ScaleTransform($Size,$Size)
    Add-Face 'fb7241' '840f1c' (-45,-15,-38,-30,-24,-36,-7,-32,9,-34,26,-33,42,-24,49,-11,50,5,43,23,28,39,11,46,-8,45,-29,35,-43,21,-49,2) '5e221d'
    Add-Face 'ffa042' 'd72319' (-43,-15,-36,-27,-25,-30,-8,-28,-10,-5,-6,17,-14,31,-30,26,-40,15,-45,1) 'e94322'
    Add-Face 'ec6432' 'b51215' (-4,-22,21,-25,33,-16,38,-1,34,11,27,23,16,33,5,34,-1,22,-6,7) 'd53119'
    Add-Seam 'ffee9e' 5 (-37,-6,-33,-15,-28,-18)
    Add-Seam 'fc8557' 2 (42,8,36,20,27,28)
    Add-Face 'b3d860' '1c572d' (-4,-35,-7,-50,-2,-54,2,-36,17,-43,29,-42,11,-33,29,-24,15,-23,5,-27,-3,-12,-8,-27,-23,-25,-33,-28,-15,-32,-26,-41,-13,-40) '22442a'
    $g.Restore($state)
}
function Add-WheatEar([float]$X,[float]$Y,[float]$Size,[float]$Rotation) {
    $state = $g.Save()
    $g.TranslateTransform($X,$Y)
    $g.RotateTransform($Rotation)
    $g.ScaleTransform($Size,$Size)
    Add-Seam '593b1b' 7 (0,0,0,-94)
    Add-Seam 'ffc360' 3 (0,0,0,-94)
    Add-Face 'fff4ad' 'b36710' (0,-96,-6,-104,0,-122,6,-104) '9e5d21'
    foreach ($row in 0..4) {
        foreach ($side in -1,1) {
            $branch=$g.Save()
            $g.TranslateTransform(0,(-90+11*$row+$side*2))
            $g.ScaleTransform($side,1)
            Add-Seam 'ffdf7d' 1.8 (8,-8,15,-29)
            Add-Face 'ffeba6' 'de8e12' (0,0,0,-8,5,-14,12,-18,13,-9,8,-3) '905316'
            $g.Restore($branch)
        }
    }
    $g.Restore($state)
}
Write-HarvestIcon OrbitTomato {
    Add-Tomato 128 74 1.16 30
    Add-Tomato 77 114 1.4 -20
}
Write-HarvestIcon SunWheat {
    Add-WheatEar 109 176 1.26 -29
    Add-WheatEar 92 175 1.23 30
    Add-WheatEar 104 180 1.38 5
    Add-Face 'fcd468' 'ad611a' (90,161,64,143,40,105,75,130) '84512b'
    Add-Face 'ffe788' 'dba438' (108,161,138,128,160,117,145,142) '936633'
    Add-Face 'e7ddbe' '7a8170' (84,156,117,155,114,170,88,169) '55432b'
    Add-Seam 'f2c136' 3 (87,161,114,163)
}
Write-HarvestIcon DeadPlantMatter {
    # Bent stems, exposed torn ends, wilted broad leaves and a twine binding.
    function Add-WiltedLeaf([float]$X,[float]$Y,[float]$Scale,[int]$Facing,[float]$Tilt,[string]$Light,[string]$Mid) {
        $pose=$g.Save()
        $g.TranslateTransform($X,$Y)
        $g.RotateTransform($Tilt)
        $g.ScaleTransform(($Scale*$Facing),$Scale)
        Add-Face $Light $Mid (0,0,12,-9,26,-9,39,-4,49,7,47,14,55,18,60,31,58,45,63,55,58,69,53,80,50,91,41,83,36,68,38,63,30,61,22,51,23,44,18,44,12,33,12,25,7,13) '442b23' 107
        Add-Face $Mid '4e3023' (1,0,13,3,22,11,35,33,39,52,49,70,50,90,41,83,36,68,38,63,30,61,22,51,23,44,18,44,12,33,12,25,7,13) '603b29'
        Add-Seam 'ebc285' 2.3 (1,0,13,3,23,12,35,33,39,52,48,69)
        Add-Seam 'e0ab68' 1.7 (14,29,23,13,37,9,45,12)
        Add-Seam 'd9a56a' 1.6 (26,49,35,34,49,28)
        Add-Seam 'e3ab6f' 1.4 (40,52,55,44)
        Add-Seam $Light 2 (14,-7,25,-7,36,-3,45,6)
        Add-Face 'a4653d' '553524' (53,80,58,68,62,56,57,61,51,65,50,74) '583623'
        $g.Restore($pose)
    }
    function Add-DryStem([float[]]$Nodes) {
        Add-Seam '392922' 8 $Nodes
        Add-Seam 'b58250' 4.6 $Nodes
        Add-Seam 'e6bb80' 1.3 $Nodes
    }
    Add-DryStem (121,178,94,119,78,104,56,70,63,41)
    Add-DryStem (85,181,105,132,112,91,126,69,128,42,143,28)
    Add-Seam '4e3429' 5 (127,52,113,41,114,28)
    Add-Seam 'bd834d' 2.5 (127,52,113,41,114,28)
    Add-WiltedLeaf 122 72 .88 1 -19 'b6a56a' '7b6238'
    Add-WiltedLeaf 79 65 1 -1 4 'd4a269' '925538'
    Add-DryStem (101,186,96,135,84,92,79,52,83,34,95,24)
    Add-WiltedLeaf 95 24 .84 -1 -17 'd7a764' '946542'
    Add-DryStem (78,175,102,136,118,112,126,90,135,78)
    Add-WiltedLeaf 135 78 .87 1 8 'd3a162' '875136'
    Add-DryStem (110,182,99,137,80,108,71,100)
    Add-WiltedLeaf 72 100 .82 -1 8 'c6a761' '885b37'
    Add-WiltedLeaf 84 64 .93 1 13 'eba96a' '9f5731'
    Add-Face 'bc915d' '644329' (79,137,117,143,111,160,78,153) '47332b'
    Add-Seam 'efc184' 2.5 (80,139,114,153)
    Add-Seam 'd3b581' 2.5 (79,149,113,144)
    Add-Seam 'e6bb82' 2.5 (78,152,111,158)
    Add-Face 'e7c99c' '916338' (92,142,101,141,104,150,97,155,90,151) '513928'
}
foreach ($crop in 'Lettuce','Tomato','Wheat') {
Write-HarvestIcon ($crop+'Cartridge') {
    Add-Face 'a1adb0' '34424a' (37,37,76,12,150,23,164,36,164,152,125,188,47,172,37,163)
    Add-Face '677d85' '182432' (125,49,164,30,164,152,125,188)
    Add-Face 'f8feff' '9fabb7' (37,37,76,12,150,23,164,30,125,54)
    Add-Face 'faf9ed' '8296a2' (37,37,125,54,125,188,47,172,37,163)
    Add-Face '36414a' '172129' (46,60,116,74,116,147,46,132)
    Add-Face '23644f' '173437' (51,65,111,78,111,140,51,129) '6d8382'
    switch ($crop) {
        'Lettuce' {
            Add-Blade 72 127 -18 .49
            Add-Blade 75 128 32 .54 'def452'
        }
        'Tomato' { Add-Tomato 80 102 .55 12 }
        'Wheat' {
            Add-WheatEar 80 131 .5 -17
            Add-WheatEar 79 131 .45 20
        }
    }
    Add-Face 'ffda46' 'e99112' (37,139,125,156,125,172,37,155)
    Add-Seam '344354' 5 (55,144,46,154)
    Add-Seam '344354' 5 (69,147,60,157)
    Add-Seam 'ffffff' 2 (41,39,124,56,124,153)
    Add-Seam '415562' 7 (64,30,80,21,133,29,116,40,64,30)
    Add-Seam 'ffcf32' 4 (139,29,119,42)
    foreach ($offset in 0,9,18,27) { Add-Seam '16232a' 4 (132,(75+$offset),156,(59+$offset)) }
    Add-Seam '77f9be' 4 (90,55,114,60)
    Add-Face '606a6e' '1e292c' (136,138,155,122,155,147,136,164)
}
}
foreach ($meal in 'FirstHarvestSalad','TomatoSalad','TomatoFlatbread') {
Write-HarvestIcon $meal {
    Add-Face 'eff3f5' '3a515d' (10,97,90,53,190,88,181,135,101,180,23,151)
    Add-Face '3b5363' '18252e' (16,99,92,59,184,89,99,141)
    if ($meal -eq 'TomatoFlatbread') {
        Add-Face 'bd782d' '79352d' (19,79,28,64,70,42,164,59,182,81,177,106,151,122,102,145,42,117,19,105) '4e2d25'
        Add-Face 'fff0a5' 'df822e' (19,79,28,64,70,42,106,35,156,50,176,62,182,81,166,96,104,128,59,118,28,98) '623a28'
        Add-Face 'ffbf66' 'bf411d' (31,79,67,55,104,46,157,59,168,78,134,102,100,115,58,104) 'de872d'
        foreach ($xy in @(@(62,79),@(110,62),@(141,79),@(97,97))) {
            $state=$g.Save()
            $g.TranslateTransform($xy[0],$xy[1])
            Add-Face 'ff9255' 'b52217' (-23,0,-14,-12,7,-15,20,-9,24,3,8,14,-12,12) '98301c'
            Add-Seam 'ffd792' 2.5 (-16,-4,9,7)
            Add-Seam 'ffb073' 3 (-10,6,13,-8)
            $g.Restore($state)
        }
        Add-Seam 'fff1c1' 3 (30,68,68,48,105,40,133,47)
        Add-Seam '8b472a' 3 (74,53,82,50)
        Add-Seam '8b472a' 3 (152,62,162,65)
    } else {
    foreach ($x in 57,90,126,145) {
        Add-Blade $x 108 -35 .62
        Add-Blade $x 108 20 .67 'cfed68'
    }
    Add-Blade 85 126 -51 .69 'b1eb69'
    Add-Blade 91 131 23 .83
    Add-Blade 114 127 62 .65 'd8e97a'
    if ($meal -eq 'TomatoSalad') {
        Add-Tomato 67 79 .52 -30
        Add-Tomato 134 65 .55 20
        Add-Tomato 114 102 .57 12
    }
    }
    Add-Face 'fbf9eb' '79929e' (10,97,99,133,101,180,23,151)
    Add-Face '6c8999' '2d404f' (99,133,190,88,181,135,101,180)
    Add-Seam 'dbeaf1' 4 (12,97,99,132,188,88)
    Add-Seam '385462' 12 (23,124,90,152)
    Add-Seam '95da56' 6 (24,123,89,150)
    Add-Seam 'fbba15' 7 (111,144,182,108)
    Add-Seam 'b6cbd4' 2 (106,164,171,131)
}
}
