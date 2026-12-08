[void][Reflection.Assembly]::LoadFrom("C:\Program Files\Computers and Structures\ETABS 23\CSiAPIv1.dll")
$m = (New-Object CSiAPIv1.Helper).GetObject("CSI.ETABS.API.ETABSObject").SapModel
[void]$m.SetPresentUnits(6)
$out = "$PSScriptRoot\roof_slab"
$pn=0;$pnames=$null; [void]$m.PointObj.GetNameListOnStory("ROOF",[ref]$pn,[ref]$pnames)
$l = New-Object System.Collections.Generic.List[string]; $l.Add("Point,X,Y,Z")
foreach ($p in $pnames) { $x=0;$y=0;$z=0; [void]$m.PointObj.GetCoordCartesian($p,[ref]$x,[ref]$y,[ref]$z,"Global"); $l.Add("$p,$x,$y,$z") }
$l | Out-File -Encoding utf8 "$out\roof_points.csv"
$n=0; $names=$null; [void]$m.AreaObj.GetNameListOnStory("ROOF",[ref]$n,[ref]$names)
$g = New-Object System.Collections.Generic.List[string]; $g.Add("Area,Section,Point")
foreach ($a in $names) { $sec=""; [void]$m.AreaObj.GetProperty($a,[ref]$sec); $np=0;$pts=$null; [void]$m.AreaObj.GetPoints($a,[ref]$np,[ref]$pts); foreach ($p in $pts) { $g.Add("$a,$sec,$p") } }
$g | Out-File -Encoding utf8 "$out\roof_area_points.csv"
# elements (meshed) points for shell results
$ne=0;$en=$null; [void]$m.AreaElm.Count()
"points $pn areas $n DONE"
