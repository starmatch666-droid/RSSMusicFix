$ErrorActionPreference='Stop'
$path=Join-Path (Split-Path $PSScriptRoot) 'GameData\RSSMusicFix\Plugins\RSSMusicFix.dll'
$assembly=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes($path))
$type=$assembly.GetType('FlightMusic')
$method=$type.GetMethod('Select')
# Universal time, relative altitude, vertical speed and expected phase
$rows=@(
    '0 10 -5 keep','1 0 60 keep','11 600 60 keep','12 590 -10 keep',
    '13 500 20 keep','33 900 20 keep','34 900 0 keep','35 900 50 keep',
    '49.99 1500 40 keep','50 1501 40 exit','120 10 -20 keep',
    '121 0 35 keep','136 499 30 keep','137 500 1 exit','162 0 -20 keep',
    '163 1 2 orbit','164 0 -5 keep','165 0 0 landed'
)
foreach($case in @(
    'Moon|Moon landing|Moon space|19800',
    'Earth|Earth Reentry Peak|Earth Launch & Low Altitude Silence|69800',
    'Earth|Earth Reentry Glide|Earth Launch & Low Altitude Silence|29800',
    'Earth|Earth Reentry High|Earth Space|139800'
)){
    $body,$expected,$abort,$altitude=$case.Split('|')
    $state=[Activator]::CreateInstance($type,$true)
    foreach($row in $rows){
        $t,$h,$v,$outcome=$row.Split(' ')
        $actual=$method.Invoke($state,@($body,$false,($outcome -eq 'landed'),([double]$altitude+[double]$h),[double]$v,7500.0,($outcome -eq 'orbit'),[double]$t))
        $want=switch($outcome){
            keep {$expected}
            exit {$abort}
            orbit {if($body -eq 'Moon'){'Moon space'}else{'Earth Space'}}
            landed {if($body -eq 'Moon'){'Moon surface'}else{'Earth Surface Silence'}}
        }
        if($actual -cne $want){throw "$body $row $actual expected $want"}
    }
    "PASS $expected"
}
