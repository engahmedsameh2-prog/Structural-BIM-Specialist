$ErrorActionPreference = "Continue"
$log = "$PSScriptRoot\run_design.log"
function L($s) { $t = (Get-Date -Format "HH:mm:ss") + "  " + $s; $t | Out-File -Append -Encoding utf8 $log; $t }
"" | Out-File -Encoding utf8 $log
[void][Reflection.Assembly]::LoadFrom("C:\Program Files\Computers and Structures\ETABS 23\CSiAPIv1.dll")
$h = New-Object CSiAPIv1.Helper
$m = $h.GetObject("CSI.ETABS.API.ETABSObject").SapModel
L ("Open file: " + $m.GetModelFilename($true))
$copyDir = "$PSScriptRoot\design_copy"
New-Item -ItemType Directory -Force -Path $copyDir | Out-Null
$copy = "$copyDir\All_rev42_DESIGN_COPY.EDB"
$r = $m.File.Save($copy); L "SaveAs copy ret=$r -> $copy"
if ($r -ne 0) { L "ABORT: could not save copy"; exit 1 }
L ("Now working on: " + $m.GetModelFilename($true))
$r = $m.Analyze.RunAnalysis(); L "RunAnalysis ret=$r"
L ("Locked after analysis: " + $m.GetModelIsLocked())
$r = $m.DesignConcrete.StartDesign(); L "Concrete StartDesign ret=$r"
$r = $m.File.Save($copy); L "Save copy after design ret=$r"
L "DONE"
