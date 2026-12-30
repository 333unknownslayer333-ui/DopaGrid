$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
 $version = '1.0.3537.50'
 $sdk = "build\$version"
 New-Item -Type Directory -Force $sdk,dist | Out-Null
 if (!(Test-Path "build\sdk-$version.zip")) {
  Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -OutFile "build\sdk-$version.zip" -UseBasicParsing
 }
 if ((Get-FileHash "build\sdk-$version.zip").Hash -ne '5EA526BBD728ADDA0DA4D31219267E96460494A427E4894C4E09D9F320F4B9AA') { throw 'SDK checksum mismatch' }
 Expand-Archive "build\sdk-$version.zip" $sdk -Force
 $lib="$sdk\lib\net462\Microsoft.Web.WebView2"
 $resources=@("/resource:$lib.Core.dll,Core","/resource:$lib.WinForms.dll,Forms","/resource:$sdk\build\native\x64\WebView2Loader.dll,Loader","/resource:$sdk\LICENSE.txt,License","/resource:third-party\LiquidGlass-LICENSE.txt,GlassLicense")
 & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /win32icon:src/app.ico /out:dist/DopaGrid-Chaos.exe /r:System.Web.dll "/r:$lib.Core.dll" "/r:$lib.WinForms.dll" @resources src\chaos.cs src\hotkeys.cs src\overlay.cs src\party.cs
 if ($LASTEXITCODE) {throw 'Build failed'}
 Get-FileHash dist/DopaGrid-Chaos.exe
} finally {Pop-Location}
