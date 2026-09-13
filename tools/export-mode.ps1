# Playworks asmdef derleyemiyorsa export öncesi "on", sonra "off".
# Unity '~' ile biten dosya/klasörleri yok sayar: mantık ve runtime kodu
# Assembly-CSharp'a, editör kodu Assembly-CSharp-Editor'a katılır; testler dışarıda kalır.
param([Parameter(Mandatory = $true)][ValidateSet("on", "off")] [string]$Mode)
$root = Join-Path $PSScriptRoot "..\TowerPop\Assets\TowerPop"
$files = @("Logic\TowerPop.Logic.asmdef", "Runtime\TowerPop.Runtime.asmdef", "Editor\TowerPop.Editor.asmdef")
foreach ($f in $files) {
    $on = Join-Path $root $f
    $off = "$on~"
    if ($Mode -eq "on" -and (Test-Path $on)) { Move-Item $on $off; if (Test-Path "$on.meta") { Move-Item "$on.meta" "$off.meta" } }
    if ($Mode -eq "off" -and (Test-Path $off)) { Move-Item $off $on; if (Test-Path "$off.meta") { Move-Item "$off.meta" "$on.meta" } }
}
$tests = Join-Path $root "Tests"
if ($Mode -eq "on" -and (Test-Path $tests)) { Move-Item $tests "$tests~"; if (Test-Path "$tests.meta") { Move-Item "$tests.meta" "$tests~.meta" } }
if ($Mode -eq "off" -and (Test-Path "$tests~")) { Move-Item "$tests~" $tests; if (Test-Path "$tests~.meta") { Move-Item "$tests~.meta" "$tests.meta" } }
Write-Output "export-mode: $Mode"
