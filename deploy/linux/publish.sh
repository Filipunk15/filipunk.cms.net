#!/bin/bash
# Publish pro Linux a nahrání na server z macOS/Linuxu (obdoba publish.ps1).
#
#   bash deploy/linux/publish.sh uzivatel@server [port]
#   bash deploy/linux/publish.sh --build-only        # jen sestaví a zabalí, nic nenahrává
#
# Server musí být připravený podle deploy/linux/README.md.
# Při nasazení se NEMAŽE wwwroot/uploads, wwwroot/files a Logs.
set -euo pipefail

SERVER="${1:-}"
PORT="${2:-22}"
REMOTE_DIR="/var/www/filipunk-cms"
SERVICE="filipunk-cms"

if [ -z "$SERVER" ]; then
  echo "Použití: bash deploy/linux/publish.sh uzivatel@server [port] | --build-only" >&2
  exit 1
fi
if ! command -v npm >/dev/null && [ -s "$HOME/.nvm/nvm.sh" ]; then
  . "$HOME/.nvm/nvm.sh" || true
fi
for tool in dotnet npm tar ssh scp; do
  command -v "$tool" >/dev/null || { echo "Chybí nástroj: $tool" >&2; exit 1; }
done

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
# Mimo externí disk: na exFAT by macOS do výstupu přidával soubory ._*
WORK="$(mktemp -d)"
OUT="$WORK/publish"
TGZ="$WORK/release.tgz"
[ "$SERVER" = "--build-only" ] || trap 'rm -rf "$WORK"' EXIT

echo "==> Publish (linux-x64)"
dotnet publish "$ROOT/Filipunk.Cms.Web/Filipunk.Cms.Web.csproj" -c Release -r linux-x64 --self-contained false -o "$OUT"

CSS="$OUT/wwwroot/app.css"
if [ ! -f "$CSS" ] || [ "$(wc -c < "$CSS")" -lt 20000 ]; then
  echo "wwwroot/app.css chybí nebo je podezřele malý. Nic nenahrávám." >&2
  exit 1
fi
if [ ! -d "$OUT/wwwroot/lib/fontawesome" ]; then
  echo "Chybí wwwroot/lib (písma a ikony). Nic nenahrávám." >&2
  exit 1
fi

echo "==> Balím"
COPYFILE_DISABLE=1 tar --exclude '._*' --exclude '.DS_Store' -czf "$TGZ" -C "$OUT" .

if [ "$SERVER" = "--build-only" ]; then
  echo "==> Hotovo, nic se nenahrávalo: $TGZ"
  exit 0
fi

echo "==> Nahrávám na $SERVER"
scp -P "$PORT" "$TGZ" "$SERVER:/tmp/filipunk-cms-release.tgz"

echo "==> Rozbaluji a restartuji službu"
# -t kvůli případnému dotazu na heslo pro sudo
ssh -t -p "$PORT" "$SERVER" "set -e
rm -rf /tmp/fb-release && mkdir /tmp/fb-release
tar -xzf /tmp/filipunk-cms-release.tgz -C /tmp/fb-release
sudo mkdir -p $REMOTE_DIR
sudo rsync -a --delete --exclude 'wwwroot/uploads/' --exclude 'wwwroot/files/' --exclude 'Logs/' /tmp/fb-release/ $REMOTE_DIR/
sudo mkdir -p $REMOTE_DIR/wwwroot/uploads $REMOTE_DIR/wwwroot/files $REMOTE_DIR/Logs
sudo chown -R www-data:www-data $REMOTE_DIR
sudo chmod -R g+rwX $REMOTE_DIR
sudo find $REMOTE_DIR -type d -exec chmod g+s {} +
rm -rf /tmp/fb-release /tmp/filipunk-cms-release.tgz
sudo systemctl restart $SERVICE
sleep 3
sudo systemctl --no-pager --lines=15 status $SERVICE"

echo "==> Hotovo. Zkontroluj web"
