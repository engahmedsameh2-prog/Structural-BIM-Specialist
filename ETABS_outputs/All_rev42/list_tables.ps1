[void][Reflection.Assembly]::LoadFrom("C:\Program Files\Computers and Structures\ETABS 23\CSiAPIv1.dll")
$h = New-Object CSiAPIv1.Helper
$m = $h.GetObject("CSI.ETABS.API.ETABSObject").SapModel
$n = 0; $keys = $null; $names = $null; $imp = $null
$ret = $m.DatabaseTables.GetAvailableTables([ref]$n, [ref]$keys, [ref]$names, [ref]$imp)
"ret=$ret n=$n"
$keys | Out-File -Encoding utf8 "$PSScriptRoot\available_tables.txt"
"units=" + $m.GetPresentUnits()
