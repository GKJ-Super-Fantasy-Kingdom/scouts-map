param(
    [string]$GameDir = $env:GameDir,
    [string]$ProfileDir = $env:ProfileDir,
    [string]$ModPath = (Join-Path $PSScriptRoot '../bin/Release/netstandard2.1/ScoutsMap.dll')
)

$ErrorActionPreference = 'Stop'
if (!$GameDir -or !$ProfileDir) { throw 'Set GameDir and ProfileDir to the selected game and BepInEx profile.' }

$managed = Join-Path $GameDir 'Super Fantasy Kingdom_Data/Managed'
foreach ($library in 'UnityEngine.CoreModule.dll', 'UnityEngine.dll') {
    [void][Reflection.Assembly]::LoadFrom((Join-Path $managed $library))
}
[void][Reflection.Assembly]::LoadFrom((Join-Path $ProfileDir 'BepInEx/core/BepInEx.dll'))
$assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $ModPath).Path)
$displayType = $assembly.GetType('ScoutsMap.MarkerDisplay', $true)
$groupsType = $assembly.GetType('ScoutsMap.MarkerGroups', $true)
$stateType = $assembly.GetType('ScoutsMap.MarkerState', $true)
$instance = [Reflection.BindingFlags]'Instance,NonPublic'
$constructor = $displayType.GetConstructor($instance, $null, [type[]]@([BepInEx.Configuration.ConfigFile]), $null)
$groupsConstructor = $groupsType.GetConstructor($instance, $null, [type[]]@([BepInEx.Configuration.ConfigFile]), $null)
$placement = $displayType.GetMethod('ShowsPlacement', $instance)
$stateFilter = $displayType.GetMethod('ShowsState', $instance)
$category = $groupsType.GetMethod('IsVisible', [Reflection.BindingFlags]'Static,NonPublic')

function Assert-Equal($Expected, $Actual, $Case) {
    if ($Expected -cne $Actual) { throw "$Case expected '$Expected', got '$Actual'." }
}

$fixture = [IO.Path]::GetTempFileName()
try {
    @'
[Markers]
Shops = True
Trades = false
Restoration = WhileDetailsHeld
'@ | Set-Content -LiteralPath $fixture
    $config = [BepInEx.Configuration.ConfigFile]::new($fixture, $false)
    $arguments = [object[]]::new(1)
    $arguments[0] = $config
    $display = $constructor.Invoke($arguments)
    [void]$groupsConstructor.Invoke($arguments)

    $settings = @{}
    foreach ($key in 'OnScreenBadges', 'EdgeArrows', 'HideUnavailable', 'EdgeArrowLimit', 'BadgeSizePercent') {
        $settings[$key] = $config.get_Item([BepInEx.Configuration.ConfigDefinition]::new('MarkerDisplay', $key))
    }
    $availableChoices = @{
        OnScreenBadges = @('Always', 'While Details Held', 'Off')
        EdgeArrows = @('Always', 'While Details Held', 'Off')
        EdgeArrowLimit = @(0, 4, 8, 12, 16)
        BadgeSizePercent = @(100, 80, 85, 90, 95, 105, 110, 115, 120, 125)
    }
    foreach ($key in $availableChoices.Keys) {
        $choices = $availableChoices[$key]
        Assert-Equal $choices[0] $settings[$key].BoxedValue "$key default"
        Assert-Equal ($choices -join ',') ($settings[$key].Description.AcceptableValues.AcceptableValues -join ',') "$key choices"
    }
    Assert-Equal $false $settings.HideUnavailable.BoxedValue 'HideUnavailable default'

    $categoryModes = [ordered]@{ Shops = 'true'; Trades = 'false'; Restoration = 'While Details Held' }
    foreach ($key in $categoryModes.Keys) {
        $entry = $config.get_Item([BepInEx.Configuration.ConfigDefinition]::new('Markers', $key))
        Assert-Equal $categoryModes[$key] $entry.BoxedValue "$key legacy config"
        foreach ($isEdge in @($false, $true)) {
            $keyToSet = if ($isEdge) { 'EdgeArrows' } else { 'OnScreenBadges' }
            $otherKey = if ($isEdge) { 'OnScreenBadges' } else { 'EdgeArrows' }
            $settings[$otherKey].BoxedValue = 'Always'
            foreach ($mode in $availableChoices[$keyToSet]) {
                $settings[$keyToSet].BoxedValue = $mode
                foreach ($held in @($false, $true)) {
                    $categoryVisible = $category.Invoke($null, [object[]]@($entry.BoxedValue, $held))
                    $placementVisible = $placement.Invoke($display, [object[]]@($isEdge, $held))
                    $otherPlacement = $placement.Invoke($display, [object[]]@(!$isEdge, $held))
                    $expected = ($key -eq 'Shops' -or ($key -eq 'Restoration' -and $held)) -and
                        ($mode -eq 'Always' -or ($mode -eq 'While Details Held' -and $held))
                    Assert-Equal $expected ($categoryVisible -and $placementVisible) "$key with $keyToSet=$mode and Details=$held"
                    Assert-Equal $true $otherPlacement "$otherKey remains enabled when setting $keyToSet"
                }
            }
        }
    }

    foreach ($hide in @($false, $true)) {
        $settings.HideUnavailable.BoxedValue = $hide
        foreach ($state in [Enum]::GetValues($stateType)) {
            $expected = $state.ToString() -ne 'Hidden' -and (!$hide -or $state.ToString() -eq 'Available')
            Assert-Equal $expected ($stateFilter.Invoke($display, [object[]]@($state))) "HideUnavailable=$hide for $state"
        }
    }
    foreach ($limit in $availableChoices.EdgeArrowLimit) {
        $settings.EdgeArrowLimit.BoxedValue = $limit
        Assert-Equal $limit ($displayType.GetProperty('EdgeArrowLimit', $instance).GetValue($display)) 'EdgeArrowLimit'
    }
    foreach ($size in $availableChoices.BadgeSizePercent) {
        $settings.BadgeSizePercent.BoxedValue = $size
        Assert-Equal ([single]($size / 100)) ($displayType.GetProperty('BadgeScale', $instance).GetValue($display)) 'BadgeScale'
    }

    $settings.OnScreenBadges.BoxedValue = 'Off'
    $settings.EdgeArrows.BoxedValue = 'While Details Held'
    $settings.EdgeArrowLimit.BoxedValue = 8
    $settings.BadgeSizePercent.BoxedValue = 85
    $config.Save()
    $config.Reload()
    Assert-Equal 'Off' $settings.OnScreenBadges.BoxedValue 'On-screen choice round-trip'
    Assert-Equal 'While Details Held' $settings.EdgeArrows.BoxedValue 'Spaced Details choice round-trip'
    Assert-Equal $true $settings.HideUnavailable.BoxedValue 'Unavailable choice round-trip'
    Assert-Equal 8 $settings.EdgeArrowLimit.BoxedValue 'Edge cap round-trip'
    Assert-Equal 85 $settings.BadgeSizePercent.BoxedValue 'Badge size round-trip'
    'PASS display defaults and choices, category and Details combinations, availability, cap, size, and config round-trip.'
} finally {
    Remove-Item -LiteralPath $fixture
}
