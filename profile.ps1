$dotnetupPath = Join-Path $env:USERPROFILE '.vscode\extensions\ms-dotnettools.csdevkit-11.12.6-win32-x64\out\dotnetup\dotnetup.exe'
if (Test-Path -LiteralPath $dotnetupPath -PathType Leaf)
{
    $dotnetupScript = & $dotnetupPath env script --shell pwsh --dotnetup | Out-String
    if (-not [string]::IsNullOrWhiteSpace($dotnetupScript))
    {
        Invoke-Expression $dotnetupScript
    }
}
