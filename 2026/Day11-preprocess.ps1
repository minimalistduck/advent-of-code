$inputFile = Join-Path $PSScriptRoot "Day11-input.txt"
$content = Get-Content $inputFile

$content = $content | Foreach-Object { $_ -replace '\d+', '$&L' }
$content = $content | Foreach-Object { $_ -replace '^(.*) if (.*)$', 'if ($2) $1' }
$content = $content | Foreach-Object { $_ -replace '^.*$', '$&;' }

$programFile = Join-Path $PSScriptRoot "Day11.cs"

"var acc = 2026L;" | Out-File $programFile
$content | Out-File $programFile -Append
'Console.WriteLine(acc);' | Out-File $programFile -Append