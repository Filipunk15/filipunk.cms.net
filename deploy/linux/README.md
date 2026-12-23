# Nasazení Filipunk CMS na Linux (Ubuntu 22.04/24.04)

Architektura: **nginx** (HTTPS, port 80/443) → **Kestrel** (`127.0.0.1:5000`, služba `systemd`) → SQL Server.
Publish děláš na svém PC, na serveru není potřeba SDK ani Node.js – jen ASP.NET Core Runtime.

Soubory v této složce:

| Soubor | Kam na server |
|---|---|
| `filipunk-cms.service` | `/etc/systemd/system/filipunk-cms.service` |
| `filipunk-cms.env.example` | `/etc/filipunk-cms.env` (vyplněný, `chmod 600`) |
| `nginx.conf.example` | `/etc/nginx/sites-available/example.com` |
| `publish.sh` (Mac, Linux), `publish.ps1` (Windows) | zůstává u tebe – publish + nahrání jedním příkazem |

## 1. Jednorázová příprava serveru

Přihlas se (`ssh uzivatel@server`). Uživatel musí mít `sudo`.

```bash
sudo apt update && sudo apt install -y nginx rsync libicu-dev certbot python3-certbot-nginx
```

ASP.NET Core Runtime 10 (zkus nejdřív balík z Ubuntu):

```bash
sudo apt install -y aspnetcore-runtime-10.0
```

Když balík není k dispozici, použij oficiální skript od Microsoftu:

```bash
curl -sSL https://dot.net/v1/dotnet-install.sh | sudo bash -s -- --channel 10.0 --runtime aspnetcore --install-dir /usr/share/dotnet && sudo ln -sf /usr/share/dotnet/dotnet /usr/bin/dotnet
```

Složky a práva (aplikace běží pod uživatelem `www-data`):

```bash
sudo mkdir -p /var/www/filipunk-cms/wwwroot/uploads /var/www/filipunk-cms/wwwroot/files /var/www/filipunk-cms/Logs /var/lib/filipunk-cms/keys && sudo chown -R www-data:www-data /var/www/filipunk-cms /var/lib/filipunk-cms
```

### Přístup z WinSCP (volitelné)

Aby tvůj uživatel mohl přes WinSCP zapisovat do složky webu (soubory, uploady) bez `sudo`, přidej ho do skupiny `www-data` a dej složce skupinový zápis. Pak se ve WinSCP znovu připoj. `publish.ps1` toto nastavení při každém nasazení obnovuje.

```bash
sudo usermod -aG www-data uzivatel && sudo chmod -R g+rwX /var/www/filipunk-cms && sudo find /var/www/filipunk-cms -type d -exec chmod g+s {} +
```

## 2. Konfigurace (tajemství)

Z tvého PC zkopíruj vzory na server:

```bash
scp deploy/linux/filipunk-cms.env.example deploy/linux/filipunk-cms.service deploy/linux/nginx.conf.example uzivatel@server:/tmp/
```

Na serveru:

```bash
sudo mv /tmp/filipunk-cms.env.example /etc/filipunk-cms.env && sudo chmod 600 /etc/filipunk-cms.env && sudo chown root:root /etc/filipunk-cms.env && sudo nano /etc/filipunk-cms.env
```

Vyplň connection string (**SQL přihlášení**, ne Windows autentizace), admin účet, SMTP, Discord. Hodnoty jsou v souboru okomentované.

```bash
sudo mv /tmp/filipunk-cms.service /etc/systemd/system/filipunk-cms.service && sudo systemctl daemon-reload && sudo systemctl enable filipunk-cms
```

```bash
sudo mv /tmp/nginx.conf.example /etc/nginx/sites-available/example.com && sudo ln -s /etc/nginx/sites-available/example.com /etc/nginx/sites-enabled/example.com && sudo nginx -t && sudo systemctl reload nginx
```

## 3. První nahrání webu

Na svém PC (ve složce repozitáře):

Mac a Linux:

```bash
bash deploy/linux/publish.sh uzivatel@server
```

Windows:

```powershell
.\deploy\linux\publish.ps1 -Server uzivatel@server
```

Skript: publishne pro `linux-x64` (včetně Tailwindu), zkontroluje, že `app.css` není prázdný, zabalí, nahraje přes `scp`, na serveru rozbalí do `/var/www/filipunk-cms` (**uploady, `wwwroot/files` a logy nemaže**) a restartuje službu.
Nejlépe si předtím nastav přihlášení klíčem (`ssh-copy-id` / `ssh-keygen`), ať nezadáváš heslo třikrát.

Při přesunu ze starého serveru zkopíruj i obrázky z článků: obsah `wwwroot/uploads` ze staré instalace do `/var/www/filipunk-cms/wwwroot/uploads/` (odkazy v databázi na ně míří).

## 4. HTTPS

DNS záznamy `A` (a `AAAA`) pro `example.com` a `www` musí mířit na nový server. Potom:

```bash
sudo certbot --nginx -d example.com -d www.example.com
```

Certbot doplní do nginx konfigurace port 443 a certifikáty a sám je obnovuje.

## 5. Kontrola

```bash
sudo systemctl status filipunk-cms
```

```bash
sudo journalctl -u filipunk-cms -n 100 --no-pager
```

```bash
curl -I https://example.com
```

V odpovědi hledej `200`, `strict-transport-security` a `content-security-policy`. V prohlížeči projdi: úvodní stránku, `/en/`, kontaktní formulář (odeslat testovací zprávu), přihlášení do `/admin`, nahrání obrázku k článku.

## 6. Další nasazení (aktualizace)

Pokaždé stačí:

Mac a Linux:

```bash
bash deploy/linux/publish.sh uzivatel@server
```

Windows:

```powershell
.\deploy\linux\publish.ps1 -Server uzivatel@server
```

## Řešení problémů

| Příznak | Příčina / řešení |
|---|---|
| **502 Bad Gateway** | Služba neběží → `journalctl -u filipunk-cms -n 100`. Nejčastěji špatný connection string nebo chybějící proměnná. |
| Stránka se zobrazí, ale nic neklikne (formulář, přihlášení) | WebSocket neprochází proxy → v nginx musí být `Upgrade` / `Connection` hlavičky a `map` ze vzorové konfigurace. |
| Přihlášení se hned ztratí / smyčka | Chybí `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` nebo `proxy_set_header X-Forwarded-Proto $scheme`; po restartu odhlásí → chybí/nemá práva `DataProtection__KeysPath`. |
| `CultureNotFoundException` / padá čeština | Chybí `libicu` (`sudo apt install libicu-dev`). |
| `Login failed for user` / `Cannot open database` | Connection string – SQL login, firewall SQL serveru musí pustit IP nového serveru. |
| Web bez stylů | `publish.ps1` to hlídá; ručně zkontroluj velikost `wwwroot/app.css` (~45 kB), v prohlížeči F12 → Network. |
| Obrázky z článků 404 | Nezkopírovaná složka `wwwroot/uploads` ze starého serveru. |
| Při startu padá na migraci | Účet z connection stringu nesmí měnit schéma (DDL). |

Aplikace při každém startu spustí migrace databáze (`MigrateAsync`) a vytvoří admin účet z `AdminUser__*`, pokud neexistuje.
