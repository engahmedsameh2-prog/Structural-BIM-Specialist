$log = "$PSScriptRoot\run_design2.log"
function L($s) { $t = (Get-Date -Format "HH:mm:ss") + "  " + $s; $t | Out-File -Append -Encoding utf8 $log; $t }
"" | Out-File -Encoding utf8 $log
[void][Reflection.Assembly]::LoadFrom("C:\Program Files\Computers and Structures\ETABS 23\CSiAPIv1.dll")
$m = (New-Object CSiAPIv1.Helper).GetObject("CSI.ETABS.API.ETABSObject").SapModel
L ("File: " + $m.GetModelFilename($true))
if ($m.GetModelFilename($true) -notmatch "DESIGN_COPY") { L "ABORT: not the copy"; exit 1 }
[void]$m.SetPresentUnits(6)
$r = $m.Analyze.RunAnalysis(); L "RunAnalysis ret=$r locked=$($m.GetModelIsLocked())"
# select columns only
[void]$m.SelectObj.ClearSelection()
$f=0;$fn=$null; [void]$m.FrameObj.GetNameList([ref]$f,[ref]$fn)
$cols = @()
foreach ($n in $fn) { $o = [CSiAPIv1.eFrameDesignOrientation]::Null; [void]$m.FrameObj.GetDesignOrientation($n,[ref]$o); if ($o -eq [CSiAPIv1.eFrameDesignOrientation]::Column) { [void]$m.FrameObj.SetSelected($n,$true); $cols += $n } }
L "Columns selected: $($cols.Count)"
$cols | Out-File -Encoding utf8 "$PSScriptRoot\column_names.txt"
$r = $m.DesignConcrete.StartDesign(); L "StartDesign ret=$r available=$($m.DesignConcrete.GetResultsAvailable())"
$r = $m.File.Save($m.GetModelFilename($true) -replace '\.\$et$','.EDB'); L "Save ret=$r locked=$($m.GetModelIsLocked())"
# export immediately
$out = "$PSScriptRoot\design_tables"; New-Item -ItemType Directory -Force -Path $out | Out-Null
$n = 0; $keys = $null; $names = $null; $imp = $null
[void]$m.DatabaseTables.GetAvailableTables([ref]$n, [ref]$keys, [ref]$names, [ref]$imp)
$keys | Out-File -Encoding utf8 "$out\_available_after_design.txt"
$pat = 'Concrete Column|Concrete Joint|Concrete Beam-Column|Concrete Design|Modal Participating Mass Ratios|Base Reactions|Story Drifts|Column Object Connectivity|Point Object Connectivity'
foreach ($t in $keys) { if ($t -match $pat) { $fk=[string[]]@(); $ver=0; $fpath = Join-Path $out (($t -replace '[\\/:*?"<>|]','_') + ".csv"); $r=$m.DatabaseTables.GetTableForDisplayCSVFile($t,[ref]$fk,"All",[ref]$ver,$fpath,","); L "export $r  $t" } }
L "DONE locked=$($m.GetModelIsLocked())"
