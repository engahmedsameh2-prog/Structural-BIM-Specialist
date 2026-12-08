[void][Reflection.Assembly]::LoadFrom("C:\Program Files\Computers and Structures\ETABS 23\CSiAPIv1.dll")
$h = New-Object CSiAPIv1.Helper
$m = $h.GetObject("CSI.ETABS.API.ETABSObject").SapModel
[void]$m.SetPresentUnits(6)  # kN_m_C
$out = "$PSScriptRoot\tables"
New-Item -ItemType Directory -Force -Path $out | Out-Null
$tables = @(
 "Project Information","Program Control","Story Definitions","Tower and Base Story Definitions",
 "Load Pattern Definitions","Load Pattern Definitions - Auto Seismic - ASCE 7-16","Load Pattern Definitions - Auto Wind - ASCE 7-16",
 "Load Case Definitions - Summary","Load Case Definitions - Linear Static","Load Case Definitions - Response Spectrum","Load Case Definitions - Damping - Modal",
 "Modal Case Definitions - Ritz","Functions - Response Spectrum - ASCE7-16","Functions - Response Spectrum - UBC 97",
 "Load Combination Definitions","Mass Source Definition","P-Delta Option Definition","Diaphragm Definitions",
 "Area Load Assignments - Uniform Load Sets","Shell Uniform Load Sets","Area Load Assignments - Non-uniform","Area Load Assignments - Temperature",
 "Frame Loads Assignments - Distributed","Frame Loads Assignments - Point","Joint Loads Assignments - Force",
 "Area Assignments - Section Properties","Area Assignments - Diaphragms","Slab Property Definitions","Wall Property Definitions - Specified","Deck Property Definitions",
 "Area Section Property Definitions - Summary","Frame Section Property Definitions - Summary","Frame Section Property Definitions - Concrete Rectangular",
 "Frame Assignments - Section Properties","Frame Assignments - Property Modifiers","Frame Assignments - Releases and Partial Fixity",
 "Material Properties - General","Material Properties - Basic Mechanical Properties","Material Properties - Concrete Data","Material Properties - Rebar Data","Material Properties - Steel Data",
 "Joint Assignments - Restraints","Spring Property Definitions - Point Springs","Spring Property Definitions - Area Springs",
 "Concrete Frame Design Preferences - ACI 318-19","Concrete Frame Design Load Combination Data","Concrete Slab Design Preferences - ACI 318-19",
 "Shear Wall Design Preferences - ACI 318-14","Steel Frame Design Preferences - AISC 360-16","Analysis Options - Cracking Analysis Options",
 "Area Assignments - Summary","Material List by Story","Link Property Definitions - Linear","Link Property Definitions - Gap","Link Assignments - Summary"
)
foreach ($t in $tables) {
  $fk = [string[]]@(); $ver = 0
  $f = Join-Path $out (($t -replace '[\\/:*?"<>|]','_') + ".csv")
  $r = $m.DatabaseTables.GetTableForDisplayCSVFile($t, [ref]$fk, "All", [ref]$ver, $f, ",")
  "$r  $t"
}
