$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$managed = Join-Path $root 'KSP_x64_Data\Managed'
$dest = Join-Path $root 'GameData\RSSMusicFix\Plugins'
New-Item -ItemType Directory -Force -Path $dest | Out-Null
$refs = 'Assembly-CSharp','UnityEngine','UnityEngine.CoreModule','UnityEngine.AudioModule' | ForEach-Object { "/reference:$managed\$_.dll" }
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:library /optimize+ $refs "/reference:$root\GameData\SoundtrackEditorForked\Plugins\SoundtrackEditorForked.dll" "/reference:$root\GameData\000_Harmony\0Harmony.dll" "/out:$dest\RSSMusicFix.dll" "$PSScriptRoot\RSSMusicFix.cs"
if ($LASTEXITCODE) { throw 'Compile failed' }
