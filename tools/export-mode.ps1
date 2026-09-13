# Playworks asmdef derleyemiyorsa export öncesi "on", sonra "off".
# Unity '~' ile biten dosya/klasörleri yok sayar. "on" dosyaları yerinde '~' son ekiyle yeniden adlandırır:
#   X.asmdef -> X.asmdef~, X.asmdef.meta -> X.asmdef.meta~, Tests -> Tests~, Tests.meta -> Tests.meta~
# (Unity sahipsiz .meta görmez). Mantık ve runtime kodu Assembly-CSharp'a, editör kodu
# Assembly-CSharp-Editor'a katılır; testler dışarıda kalır. "off" aynı adları birebir geri verir.
param([Parameter(Mandatory = $true)][ValidateSet("on", "off")] [string]$Mode)
$ErrorActionPreference = "Stop"
$root = Join-Path $PSScriptRoot "..\TowerPop\Assets\TowerPop"
$items = @("Logic\TowerPop.Logic.asmdef", "Runtime\TowerPop.Runtime.asmdef", "Editor\TowerPop.Editor.asmdef", "Tests")

$moves = @()
foreach ($item in $items) {
    $plain = Join-Path $root $item
    if ($Mode -eq "on") {
        $moves += , @($plain, "$plain~")
        $moves += , @("$plain.meta", "$plain.meta~")
    }
    else {
        $moves += , @("$plain~", $plain)
        $moves += , @("$plain.meta~", "$plain.meta")
        # Eski sürümün bıraktığı adlar (X.asmdef~.meta, Tests~.meta).
        $moves += , @("$plain~.meta", "$plain.meta")
    }
}

# Önce hepsini doğrula, sonra taşı: yarım kalmış bir yeniden adlandırma bırakma.
$todo = @()
foreach ($m in $moves) {
    if (-not (Test-Path -LiteralPath $m[0])) { continue }
    if (Test-Path -LiteralPath $m[1]) { throw "export-mode: target already exists: $($m[1])" }
    foreach ($t in $todo) { if ($t[1] -eq $m[1]) { throw "export-mode: two sources map to the same target: $($m[1])" } }
    $todo += , $m
}
foreach ($m in $todo) { Move-Item -LiteralPath $m[0] -Destination $m[1] }
Write-Output "export-mode: $Mode ($($todo.Count) renames)"
