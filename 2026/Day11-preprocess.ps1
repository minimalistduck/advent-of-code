$inputFile = Join-Path $PSScriptRoot "Day11-input.txt"
#$inputFile = Join-Path $PSScriptRoot "Day11-exampleinput.txt"
$content = Get-Content $inputFile

$content = $content | Foreach-Object { $_ -replace '\d+', '$&L' }
$p1content = $content | Foreach-Object { $_ -replace '^(.*) if (.*)$', 'if ($2) $1' }
$p1content = $p1content | Foreach-Object { $_ -replace '^.*$', '$&;' }

$programFile = Join-Path $PSScriptRoot "Day11-part1.cs"

"var acc = 2026L;" | Out-File $programFile
$p1content | Out-File $programFile -Append
'Console.WriteLine(acc);' | Out-File $programFile -Append

$p2content = $content | Foreach-Object { $_ -replace ' if acc ([\<\>]) (.*)$', ', new Condition("$1", $2)' }
$p2content = $p2content | Foreach-Object { $_ -replace 'acc = acc \+ (-?\d+L)', 'CreateRule(new AddRule($1)' }
$p2content = $p2content | Foreach-Object { $_ -replace 'acc = (-?\d+L) - acc', 'CreateRule(new SubtractRule($1)' }
$p2content = $p2content | Foreach-Object { $_ -replace '^.*$', '    $&);' }

$programFile = Join-Path $PSScriptRoot "Day11.g.cs"
'partial class DayElevenProgram' | Out-File $programFile
'{' | Out-File $programFile -Append
'  public static void MakeRules()' | Out-File $programFile -Append
'  {' | Out-File $programFile -Append
$p2content | Out-File $programFile -Append
'  }' | Out-File $programFile -Append
'}' | Out-File $programFile -Append