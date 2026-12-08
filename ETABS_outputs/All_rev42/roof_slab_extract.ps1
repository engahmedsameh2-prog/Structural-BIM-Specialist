[void][Reflection.Assembly]::LoadFrom("C:\Program Files\Computers and Structures\ETABS 23\CSiAPIv1.dll")
$m = (New-Object CSiAPIv1.Helper).GetObject("CSI.ETABS.API.ETABSObject").SapModel
[void]$m.SetPresentUnits(6)
"File: " + $m.GetModelFilename($true) + " Locked=" + $m.GetModelIsLocked()
$out = "$PSScriptRoot\roof_slab"; New-Item -ItemType Directory -Force -Path $out | Out-Null
$story = "ROOF"
$n=0; $names=$null; [void]$m.AreaObj.GetNameListOnStory($story,[ref]$n,[ref]$names)
"areas on ROOF: $n"
# geometry
$geo = New-Object System.Collections.Generic.List[string]; $geo.Add("Area,Section,Point,X,Y,Z")
foreach ($a in $names) {
  $sec=""; [void]$m.AreaObj.GetProperty($a,[ref]$sec)
  $np=0; $pts=$null; [void]$m.AreaObj.GetPoints($a,[ref]$np,[ref]$pts)
  foreach ($p in $pts) { $x=0;$y=0;$z=0; [void]$m.PointObj.GetCoordCartesian($p,[ref]$x,[ref]$y,[ref]$z); $geo.Add("$a,$sec,$p,$x,$y,$z") }
}
$geo | Out-File -Encoding utf8 "$out\roof_area_geometry.csv"
# results
[void]$m.Results.Setup.DeselectAllCasesAndCombosForOutput()
foreach ($c in @("ENV.ULT","S1-(DL)","S2(3)-(DL+LL+H)")) { $r=$m.Results.Setup.SetComboSelectedForOutput($c,$true); "select $c ret=$r" }
$rows = New-Object System.Collections.Generic.List[string]
$rows.Add("Area,Elm,Point,Combo,StepType,F11,F22,F12,M11,M22,M12,V13,V23")
foreach ($a in $names) {
  $NR=0;$Obj=$null;$Elm=$null;$PE=$null;$LC=$null;$ST=$null;$SN=$null
  $F11=$null;$F22=$null;$F12=$null;$FMax=$null;$FMin=$null;$FAng=$null;$FVM=$null
  $M11=$null;$M22=$null;$M12=$null;$MMax=$null;$MMin=$null;$MAng=$null;$V13=$null;$V23=$null;$VMax=$null;$VAng=$null
  $r=$m.Results.AreaForceShell($a,[CSiAPIv1.eItemTypeElm]::ObjectElm,[ref]$NR,[ref]$Obj,[ref]$Elm,[ref]$PE,[ref]$LC,[ref]$ST,[ref]$SN,[ref]$F11,[ref]$F22,[ref]$F12,[ref]$FMax,[ref]$FMin,[ref]$FAng,[ref]$FVM,[ref]$M11,[ref]$M22,[ref]$M12,[ref]$MMax,[ref]$MMin,[ref]$MAng,[ref]$V13,[ref]$V23,[ref]$VMax,[ref]$VAng)
  for ($i=0;$i -lt $NR;$i++) { $rows.Add("$a,$($Elm[$i]),$($PE[$i]),$($LC[$i]),$($ST[$i]),$($F11[$i]),$($F22[$i]),$($F12[$i]),$($M11[$i]),$($M22[$i]),$($M12[$i]),$($V13[$i]),$($V23[$i])") }
}
$rows | Out-File -Encoding utf8 "$out\roof_shell_forces.csv"
"shell rows: $($rows.Count)"
# local axes of areas
$ax = New-Object System.Collections.Generic.List[string]; $ax.Add("Area,Angle")
foreach ($a in $names) { $ang=0;$adv=$false; [void]$m.AreaObj.GetLocalAxes($a,[ref]$ang,[ref]$adv); $ax.Add("$a,$ang") }
$ax | Out-File -Encoding utf8 "$out\roof_area_axes.csv"
# joint displacements at ROOF points
[void]$m.Results.Setup.DeselectAllCasesAndCombosForOutput()
foreach ($c in @("S1-(DL)","S2(3)-(DL+LL+H)")) { [void]$m.Results.Setup.SetComboSelectedForOutput($c,$true) }
foreach ($c in @("LL-Reducible","LL-Non reducible","Live_RF-S","FLOOR COVER","E_M","PARTITIONS","S_SDL","S_Facade","TEMP")) { [void]$m.Results.Setup.SetCaseSelectedForOutput($c,$true) }
$pn=0;$pnames=$null; [void]$m.PointObj.GetNameListOnStory($story,[ref]$pn,[ref]$pnames)
$d = New-Object System.Collections.Generic.List[string]; $d.Add("Point,Case,StepType,U3,X,Y")
foreach ($p in $pnames) {
  $x=0;$y=0;$z=0; [void]$m.PointObj.GetCoordCartesian($p,[ref]$x,[ref]$y,[ref]$z)
  $NR=0;$O=$null;$E=$null;$LC=$null;$ST=$null;$SN=$null;$U1=$null;$U2=$null;$U3=$null;$R1=$null;$R2=$null;$R3=$null
  [void]$m.Results.JointDispl($p,[CSiAPIv1.eItemTypeElm]::ObjectElm,[ref]$NR,[ref]$O,[ref]$E,[ref]$LC,[ref]$ST,[ref]$SN,[ref]$U1,[ref]$U2,[ref]$U3,[ref]$R1,[ref]$R2,[ref]$R3)
  for ($i=0;$i -lt $NR;$i++) { $d.Add("$p,$($LC[$i]),$($ST[$i]),$($U3[$i]),$x,$y") }
}
$d | Out-File -Encoding utf8 "$out\roof_joint_displ.csv"
"displ rows: $($d.Count)"
# connectivity tables
foreach ($t in @("Beam Object Connectivity","Column Object Connectivity","Concrete Slab Design Load Combination Data","Tributary Area and LLRF")) { $fk=[string[]]@(); $ver=0; $r=$m.DatabaseTables.GetTableForDisplayCSVFile($t,[ref]$fk,"All",[ref]$ver,(Join-Path $out ($t+".csv")),","); "$r $t" }
# column forces at ROOF columns (top) for ENV.ULT
[void]$m.Results.Setup.DeselectAllCasesAndCombosForOutput(); [void]$m.Results.Setup.SetComboSelectedForOutput("ENV.ULT",$true)
$fn=0;$fnames=$null; [void]$m.FrameObj.GetNameListOnStory($story,[ref]$fn,[ref]$fnames)
$cf = New-Object System.Collections.Generic.List[string]; $cf.Add("Frame,Station,StepType,P,V2,V3,M2,M3")
foreach ($f in $fnames) {
  $o=[CSiAPIv1.eFrameDesignOrientation]::Null; [void]$m.FrameObj.GetDesignOrientation($f,[ref]$o)
  if ($o -ne [CSiAPIv1.eFrameDesignOrientation]::Column) { continue }
  $NR=0;$O=$null;$OS=$null;$E=$null;$ES=$null;$LC=$null;$ST=$null;$SN=$null;$P=$null;$V2=$null;$V3=$null;$T=$null;$M2=$null;$M3=$null
  [void]$m.Results.FrameForce($f,[CSiAPIv1.eItemTypeElm]::ObjectElm,[ref]$NR,[ref]$O,[ref]$OS,[ref]$E,[ref]$ES,[ref]$LC,[ref]$ST,[ref]$SN,[ref]$P,[ref]$V2,[ref]$V3,[ref]$T,[ref]$M2,[ref]$M3)
  for ($i=0;$i -lt $NR;$i++) { $cf.Add("$f,$($OS[$i]),$($ST[$i]),$($P[$i]),$($V2[$i]),$($V3[$i]),$($M2[$i]),$($M3[$i])") }
}
$cf | Out-File -Encoding utf8 "$out\roof_column_forces.csv"
"column rows: $($cf.Count)"
"DONE"
