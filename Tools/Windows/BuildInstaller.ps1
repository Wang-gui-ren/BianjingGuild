$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot

$root = (Resolve-Path -LiteralPath '..\..\Build\Play').Path
if(!(Test-Path -LiteralPath "$root\Guild_Data\Managed\Assembly-CSharp.dll")){throw 'Missing release assembly'}
$tree=Get-ChildItem -LiteralPath $root -Force -Recurse
if($tree|Where-Object {$_.Attributes -band [IO.FileAttributes]::ReparsePoint -or $_.Name -match '[$"]'}){throw 'Unsafe input in payload'}
$dirs=@($tree|Where-Object {$_.PSIsContainer}|ForEach-Object {$_.FullName.Substring($root.Length+1)}|Sort-Object Length -Descending)
$files=@($tree|Where-Object {-not $_.PSIsContainer}|ForEach-Object {$_.FullName.Substring($root.Length+1)})
$delete=@(foreach($name in $files){'Delete "$INSTDIR\'+$name+'"'})
$delete+=@(foreach($name in $dirs){'RMDir "$INSTDIR\'+$name+'"'})
$delete|Set-Content -LiteralPath 'payload-remove.nsh' -Encoding utf8BOM
$size=[int][math]::Ceiling((($tree|Where-Object {-not $_.PSIsContainer}|Measure-Object Length -Sum).Sum+1500000)/1024)
('!define DISKSIZE '+$size)|Set-Content -LiteralPath 'size.nsh' -Encoding utf8BOM
$compiler = Get-Command 'makensis.exe' -ErrorAction Stop
& $compiler.Source /V2 'guild.nsi'
if ($LASTEXITCODE -ne 0) { throw 'NSIS compilation failed' }
