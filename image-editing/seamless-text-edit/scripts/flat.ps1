#requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Source,
    [Parameter(Mandatory)][int[]]$Box,
    [Parameter(Mandatory)][string]$Before,
    [Parameter(Mandatory)][string]$After,
    [ValidateSet("left","right","center")][string]$Align = "left",
    [string]$FontName = "",
    [string]$SaveAs
)
$ErrorActionPreference = 'Stop'
if(!$IsWindows){throw 'Windows PowerShell 7 required'}
if($Box.Length -ne 4){throw 'Use left,top,right,bottom (end exclusive)'}
if(-not ('FlatText' -as [type])) {
    $refs = @([System.Drawing.Bitmap].Assembly.Location,[System.Drawing.Color].Assembly.Location,
        [System.ComponentModel.TypeConverter].Assembly.Location,'System.Collections','System.Runtime.InteropServices')
    foreach($lib in 'System.Private.Windows.Core','System.Private.Windows.GdiPlus'){
        if(Test-Path (Join-Path $PSHOME "$lib.dll")){ $refs += $lib }
    }
    Add-Type -Path "$PSScriptRoot/FlatText.cs" -ReferencedAssemblies $refs
}
$rect = [System.Drawing.Rectangle]::FromLTRB($Box[0],$Box[1],$Box[2],$Box[3])
$img = [System.Drawing.Bitmap]::new((Get-Item -LiteralPath $Source).FullName)
try {
    if ($img.RawFormat.Guid -ne [System.Drawing.Imaging.ImageFormat]::Png.Guid -or
        $img.PixelFormat.ToString() -notin 'Format24bppRgb','Format32bppArgb','Format32bppRgb' -or
        274 -in $img.PropertyIdList -or 34675 -in $img.PropertyIdList) {
        throw 'Use a standard RGB/RGBA PNG without orientation tags or embedded ICC profile.'
    }
    $report = [FlatText]::Fit($img,$rect,$Before,$After,$Align,$FontName,[bool]$SaveAs)
    if($SaveAs){[FlatText]::SaveNew($img,$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($SaveAs))}
    $report | Select-Object FontName,Weight,Pixels,Ink,Background,Similarity,Fits,
        @{n='Original';e={$_.Original.ToString()}},@{n='Replacement';e={$_.Replacement.ToString()}} | ConvertTo-Json
} finally { $img.Dispose() }
