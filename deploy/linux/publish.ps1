<#
.SYNOPSIS
  Publish pro Linux a nahrani na server (ssh + scp, ktere jsou soucasti Windows 10/11).

.EXAMPLE
  .\deploy\linux\publish.ps1 -Server uzivatel@server

.NOTES
  Na serveru musi existovat /var/www/filipunk-cms, sluzba filipunk-cms a nainstalovany rsync
  (viz deploy/linux/README.md). Pri nasazeni se NEMAZE wwwroot/uploads, wwwroot/files a Logs.
#>
param(
    [Parameter(Mandatory = $true)][string]$Server,
    [int]$Port = 22,
    [string]$RemoteDir = '/var/www/filipunk-cms',
    [string]$ServiceName = 'filipunk-cms'
)

$ErrorActionPreference = 'Stop'

$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$out  = Join-Path $root 'publish-linux'
$tgz  = Join-Path $root 'release.tgz'

Write-Host "==> Publish (linux-x64)" -ForegroundColor Cyan
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
dotnet publish (Join-Path $root 'Filipunk.Cms.Web\Filipunk.Cms.Web.csproj') -c Release -r linux-x64 --self-contained false -o $out
if ($LASTEXITCODE -ne 0) { throw "dotnet publish selhal ($LASTEXITCODE)" }

$appCss = Join-Path $out 'wwwroot\app.css'
if (-not (Test-Path $appCss) -or (Get-Item $appCss).Length -lt 20000) {
    throw "wwwroot\app.css chybi nebo je podezrele maly - Tailwind build neprobehl. Nic nenahravam."
}

Write-Host "==> Balim release.tgz" -ForegroundColor Cyan
if (Test-Path $tgz) { Remove-Item $tgz -Force }
tar -czf $tgz -C $out .
if ($LASTEXITCODE -ne 0) { throw "tar selhal ($LASTEXITCODE)" }

Write-Host "==> Nahravam na $Server" -ForegroundColor Cyan
scp -P $Port $tgz "${Server}:/tmp/filipunk-cms-release.tgz"
if ($LASTEXITCODE -ne 0) { throw "scp selhal ($LASTEXITCODE)" }

Write-Host "==> Rozbaluji a restartuji sluzbu" -ForegroundColor Cyan
$remote = @"
set -e
rm -rf /tmp/fb-release && mkdir /tmp/fb-release
tar -xzf /tmp/filipunk-cms-release.tgz -C /tmp/fb-release
sudo mkdir -p $RemoteDir
sudo rsync -a --delete --exclude 'wwwroot/uploads/' --exclude 'wwwroot/files/' --exclude 'Logs/' /tmp/fb-release/ $RemoteDir/
sudo mkdir -p $RemoteDir/wwwroot/uploads $RemoteDir/wwwroot/files $RemoteDir/Logs
sudo chown -R www-data:www-data $RemoteDir
sudo chmod -R g+rwX $RemoteDir
sudo find $RemoteDir -type d -exec chmod g+s {} +
rm -rf /tmp/fb-release /tmp/filipunk-cms-release.tgz
sudo systemctl restart $ServiceName
sleep 3
sudo systemctl --no-pager --lines=15 status $ServiceName
"@ -replace "`r", ""

# -t kvuli pripadnemu dotazu na heslo pro sudo
ssh -t -p $Port $Server $remote
if ($LASTEXITCODE -ne 0) { throw "Vzdalena cast selhala ($LASTEXITCODE)" }

Remove-Item $tgz -Force
Write-Host "==> Hotovo. Zkontroluj web a: ssh $Server 'sudo journalctl -u $ServiceName -n 50 --no-pager'" -ForegroundColor Green
