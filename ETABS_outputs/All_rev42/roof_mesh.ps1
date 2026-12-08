[void][Reflection.Assembly]::LoadFrom("C:\Program Files\Computers and Structures\ETABS 23\CSiAPIv1.dll")
$m = (New-Object CSiAPIv1.Helper).GetObject("CSI.ETABS.API.ETABSObject").SapModel
[void]$m.SetPresentUnits(6)
$out = "$PSScriptRoot\roof_slab"
$pts = Get-Content "$out\mesh_points.txt"
[void]$m.Results.Setup.DeselectAllCasesAndCombosForOutput()
foreach ($c in @("S1-(DL)","S2(3)-(DL+LL+H)")) { [void]$m.Results.Setup.SetComboSelectedForOutput($c,$true) }
foreach ($c in @("LL-Reducible","LL-Non reducible","FLOOR COVER","E_M","OW","TEMP")) { [void]$m.Results.Setup.SetCaseSelectedForOutput($c,$true) }
$l = New-Object System.Collections.Generic.List[string]; $l.Add("Point,X,Y,Z,Case,U3")
foreach ($p in $pts) {
  $x=0;$y=0;$z=0; [void]$m.PointElm.GetCoordCartesian($p,[ref]$x,[ref]$y,[ref]$z,"Global")
  $NR=0;$O=$null;$E=$null;$LC=$null;$ST=$null;$SN=$null;$U1=$null;$U2=$null;$U3=$null;$R1=$null;$R2=$null;$R3=$null
  [void]$m.Results.JointDispl($p,[CSiAPIv1.eItemTypeElm]::Element,[ref]$NR,[ref]$O,[ref]$E,[ref]$LC,[ref]$ST,[ref]$SN,[ref]$U1,[ref]$U2,[ref]$U3,[ref]$R1,[ref]$R2,[ref]$R3)
  for ($i=0;$i -lt $NR;$i++) { $l.Add("$p,$x,$y,$z,$($LC[$i]),$($U3[$i])") }
}
$l | Out-File -Encoding utf8 "$out\roof_mesh_displ.csv"
"rows $($l.Count)"
