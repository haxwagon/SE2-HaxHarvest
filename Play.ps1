#requires -Version 7.0
<#
.SYNOPSIS
Open an isolated HaxHarvest test with the gameplay plugin and matching content.
.EXAMPLE
.\Play.ps1 -CheckOnly
.EXAMPLE
.\Play.ps1 -ResumeTrial trial-20261220-220751-838
#>
[CmdletBinding(DefaultParameterSetName='Fresh')]
param(
    [Parameter(ParameterSetName='Fresh')][switch]$GridPower,
    [Parameter(ParameterSetName='Resume', Mandatory)]
    [ValidatePattern('^trial-[0-9]{8}-[0-9]{6}-[0-9]{3}$')][string]$ResumeTrial,
    [switch]$WithInventory,
    [switch]$CheckOnly
)
$ErrorActionPreference='Stop'
$launch = @{WithPlugin=$true;WithInventory=$WithInventory;CheckOnly=$CheckOnly}
if ($ResumeTrial) {
    $launch.ResumeTrial=$ResumeTrial
    $launch.NativePower=Test-Path -LiteralPath "$PSScriptRoot/bin/$ResumeTrial/native-power.txt"
} else {
    $launch.FreshTest=$true
    $launch.NativePower=!$GridPower
}
& "$PSScriptRoot/Start-Mod.ps1" @launch
