<#
.SYNOPSIS
    Lists all automation-accessible elements in a running application window.

.DESCRIPTION
    Connects to a running process by name and enumerates all UI Automation
    elements, printing their AutomationId, Name, ControlType, and class name.
    Use this script to discover element identifiers before writing page objects.

.PARAMETER ProcessName
    The process name of the target application (without .exe).

.PARAMETER OutputPath
    Optional. Path to write the element list as a CSV file.

.EXAMPLE
    .\discover-elements.ps1 -ProcessName "notepad"
    .\discover-elements.ps1 -ProcessName "YourApp" -OutputPath "elements.csv"
#>

param(
    [Parameter(Mandatory = $true)]
    [string]$ProcessName,

    [Parameter(Mandatory = $false)]
    [string]$OutputPath
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

# Load UIAutomation assembly
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes

function Get-AutomationElements {
    param(
        [System.Windows.Automation.AutomationElement]$RootElement,
        [int]$Depth = 0,
        [int]$MaxDepth = 10
    )

    if ($Depth -gt $MaxDepth) { return }

    $condition = [System.Windows.Automation.Condition]::TrueCondition
    $children = $RootElement.FindAll(
        [System.Windows.Automation.TreeScope]::Children,
        $condition
    )

    foreach ($child in $children) {
        $props = $child.Current
        [PSCustomObject]@{
            Depth          = $Depth
            AutomationId   = $props.AutomationId
            Name           = $props.Name
            ControlType    = $props.ControlType.ProgrammaticName
            ClassName      = $props.ClassName
            IsEnabled      = $props.IsEnabled
            IsOffscreen    = $props.IsOffscreen
        }
        Get-AutomationElements -RootElement $child -Depth ($Depth + 1) -MaxDepth $MaxDepth
    }
}

Write-Host "Looking for process: $ProcessName" -ForegroundColor Cyan

$process = Get-Process -Name $ProcessName -ErrorAction SilentlyContinue | Select-Object -First 1
if ($null -eq $process) {
    Write-Error "Process '$ProcessName' is not running. Start the application first."
    exit 1
}

Write-Host "Found process: $($process.Name) (PID $($process.Id))" -ForegroundColor Green

$desktop = [System.Windows.Automation.AutomationElement]::RootElement
$condition = New-Object System.Windows.Automation.PropertyCondition(
    [System.Windows.Automation.AutomationElement]::ProcessIdProperty,
    $process.Id
)
$appRoot = $desktop.FindFirst([System.Windows.Automation.TreeScope]::Children, $condition)

if ($null -eq $appRoot) {
    Write-Error "Could not find the root automation element for process '$ProcessName'."
    exit 1
}

Write-Host "Enumerating elements..." -ForegroundColor Cyan
$elements = Get-AutomationElements -RootElement $appRoot

Write-Host "`nFound $($elements.Count) elements" -ForegroundColor Green
$elements | Format-Table -AutoSize

if ($OutputPath) {
    $elements | Export-Csv -Path $OutputPath -NoTypeInformation -Encoding UTF8
    Write-Host "`nElement list saved to: $OutputPath" -ForegroundColor Green
}
