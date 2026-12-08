[void][Reflection.Assembly]::LoadFrom("C:\Program Files\Computers and Structures\ETABS 23\CSiAPIv1.dll")
$h = New-Object CSiAPIv1.Helper
$m = $h.GetObject("CSI.ETABS.API.ETABSObject").SapModel
[void]$m.SetPresentUnits(6)  # kN_m_C
"File: " + $m.GetModelFilename($true) + "  Locked: " + $m.GetModelIsLocked()
$out = "$PSScriptRoot\design_tables"
New-Item -ItemType Directory -Force -Path $out | Out-Null
$n = 0; $keys = $null; $names = $null; $imp = $null
[void]$m.DatabaseTables.GetAvailableTables([ref]$n, [ref]$keys, [ref]$names, [ref]$imp)
$keys | Out-File -Encoding utf8 "$out\_available_after_design.txt"
$pat = 'Concrete Column|Concrete Joint|Concrete Beam-Column|Concrete Frame Design|Column Object Connectivity|Point Object Connectivity|Story Definitions|Concrete Column Overwrites|Frame Section Property Definitions - Concrete Circle|Section Designer|Base Reactions|Modal Participating Mass Ratios|Story Drifts'
foreach ($t in $keys) {
  if ($t -match $pat) {
    $fk = [string[]]@(); $ver = 0
    $f = Join-Path $out (($t -replace '[\\/:*?"<>|]','_') + ".csv")
    $r = $m.DatabaseTables.GetTableForDisplayCSVFile($t, [ref]$fk, "All", [ref]$ver, $f, ",")
    "$r  $t"
  }
}
