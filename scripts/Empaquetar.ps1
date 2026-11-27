param([string]$Version = '3.1.0')
$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$salida = Join-Path $raiz 'bin\Release\net48'
$destino = Join-Path $raiz 'release'
$carpeta = Join-Path $destino 'VisorDualTapo'
$zip = Join-Path $destino "VisorDualTapo-$Version-Windows-x64.zip"
if (!(Test-Path (Join-Path $salida 'VisorDualTapo.exe'))) { throw 'Falta VisorDualTapo.exe. Compila primero.' }
if (!(Test-Path $destino)) { New-Item $destino -ItemType Directory | Out-Null }
if (Test-Path $carpeta) { Remove-Item $carpeta -Recurse -Force }
if (Test-Path $zip) { Remove-Item $zip -Force }
New-Item $carpeta -ItemType Directory | Out-Null
Get-ChildItem -LiteralPath $salida -Force | Copy-Item -Destination $carpeta -Recurse -Force
# La distribucion se compila solo para x64. Se eliminan otras arquitecturas.
$libvlcRaiz = Join-Path $carpeta 'libvlc'
if (!(Test-Path (Join-Path $libvlcRaiz 'win-x64'))) { throw 'Falta libvlc/win-x64 en la salida.' }
foreach ($arquitectura in @('win-x86', 'win-arm64')) {
    $rutaOpcional = Join-Path $libvlcRaiz $arquitectura
    if (Test-Path $rutaOpcional) { Remove-Item -LiteralPath $rutaOpcional -Recurse -Force }
}
# Los simbolos de depuracion y las bibliotecas de enlace no se usan en tiempo de ejecucion.
Get-ChildItem -LiteralPath $carpeta -Filter '*.pdb' -File -Recurse | Remove-Item -Force
Get-ChildItem -LiteralPath $libvlcRaiz -Filter '*.lib' -File -Recurse | Remove-Item -Force
# El paquete NuGet ubica las bibliotecas nativas en libvlc/win-x64.
# No asumir que con copiar solo el .exe VLC funcionara.
$dllVlc = Get-ChildItem -Path $carpeta -Filter 'libvlc.dll' -Recurse -File
$dllCore = Get-ChildItem -Path $carpeta -Filter 'libvlccore.dll' -Recurse -File
$plugins = Get-ChildItem -Path $carpeta -Directory -Recurse -Filter plugins
if (!$dllVlc -or !$dllCore -or !$plugins) { throw 'No se encontraron libvlc.dll, libvlccore.dll y/o plugins. El paquete no es portable.' }
# Exigir bibliotecas x64: no basta que solo exista la arquitectura x86.
$vlcX64 = @($dllVlc | Where-Object { $_.FullName -match '[\\/]win-x64[\\/]' })
$coreX64 = @($dllCore | Where-Object { $_.FullName -match '[\\/]win-x64[\\/]' })
if ($vlcX64.Count -eq 0 -or $coreX64.Count -eq 0) { throw 'Falta LibVLC de 64 bits en la ruta win-x64. Revisar salida NuGet antes de distribuir.' }
if (!(Test-Path (Join-Path $carpeta 'VideosDemo\Camara1_Demo.mp4'))) { throw 'Falta VideoDemo 1.' }
if (!(Test-Path (Join-Path $carpeta 'VideosDemo\Camara2_Demo.mp4'))) { throw 'Falta VideoDemo 2.' }
Copy-Item (Join-Path $raiz 'LEEME_INSTALACION.txt') -Destination $carpeta
Copy-Item (Join-Path $raiz 'AVISOS_TERCEROS.md') -Destination $carpeta
if ((Get-ChildItem -Path $carpeta -Recurse -File | Where-Object { $_.Name -in @('configuracion.json','.env') -or $_.Name -match '^credenciales' }).Count -gt 0) {
  throw 'Se detecto un archivo de configuracion o secreto inesperado en la distribucion.'
}
Compress-Archive -Path $carpeta -DestinationPath $zip -CompressionLevel Optimal
$hash = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant()
"$hash  $(Split-Path -Leaf $zip)" | Set-Content -Path "$zip.sha256" -Encoding ascii
Write-Host "OK: $zip"
Write-Host "SHA256: $hash"
