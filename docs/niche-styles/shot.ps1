$e="C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";$d=$PSScriptRoot
$a="--headless=new","--user-data-dir=$env:TEMP\niche-shot","--force-device-scale-factor=2","--hide-scrollbars","--window-size=1500,1444","--screenshot=`"$d\board.png`"","`"file:///$($d.Replace('\','/'))/board.html`""
Start-Process $e $a -Wait
