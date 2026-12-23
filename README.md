# Filipunk CMS

Jednoduchý redakční systém v .NETu: blog a projekty v češtině a angličtině, s administrací v prohlížeči.

## Co umí

- **Blog:** články v Markdownu, kategorie, tagy, komentáře se schvalováním, vyhledávání, RSS (`/rss`, `/en/rss`)
- **Projekty:** s galerií obrázků, tagy a odkazy
- **Dva jazyky:** čeština bez prefixu, angličtina pod `/en`, volitelný překlad přes DeepL
- **Administrace** na `/admin`: obsah, komentáře, nahrávání obrázků, stav dostupnosti
- **Kontaktní formulář** s doručením na e-mail nebo Discord
- `sitemap.xml`, `robots.txt`, bezpečnostní hlavičky, veřejné stránky bez cookies

Postavené na .NET 10, Blazoru, Entity Frameworku, SQL Serveru a Tailwindu.

## Spuštění

Potřebuješ .NET 10 SDK, Node.js (styly a ikony se sestaví při buildu) a SQL Server.

Přístupy se do repozitáře neukládají, patří do user-secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>" --project Filipunk.Cms.Web
```

```bash
dotnet user-secrets set "AdminUser:Email" "<e-mail>" --project Filipunk.Cms.Web
```

```bash
dotnet user-secrets set "AdminUser:Password" "<heslo>" --project Filipunk.Cms.Web
```

```bash
dotnet run --project Filipunk.Cms.Web
```

Při startu se samy spustí migrace databáze a vytvoří se účet správce. Heslo musí mít aspoň 8 znaků,
velké i malé písmeno, číslici a speciální znak.

## Nastavení webu

Sekce `Site` v `Filipunk.Cms.Web/appsettings.json`:

| Klíč | Význam |
|---|---|
| `Name` | název webu v menu, titulcích a RSS |
| `DescriptionCs`, `DescriptionEn` | popis na úvodní stránce a pro vyhledávače |
| `BaseUrl` | veřejná adresa; prázdná = podle adresy požadavku |
| `Owner` | provozovatel (patička, ochrana osobních údajů); prázdný = `Name` |
| `ContactEmail` | e-mail v kontaktech |
| `Links` | odkazy v kontaktech: `Label`, `Url`, `Icon` (Font Awesome, např. `fa-brands fa-github`) |

Kontaktní formulář potřebuje sekci `Smtp` nebo `Discord`, překlady `DeepL:AuthKey`. Všechny klíče jsou
v [ukázkové konfiguraci](deploy/linux/filipunk-cms.env.example).

Texty stránek jsou v `Filipunk.Cms.Web/Resources`. Stránku o ochraně osobních údajů (`Privacy.razor`) si před
spuštěním uprav podle toho, jak web opravdu provozuješ.

## Struktura

| Projekt | Obsah |
|---|---|
| `Filipunk.Cms.Domain` | entity |
| `Filipunk.Cms.Application` | rozhraní služeb a modely |
| `Filipunk.Cms.Infrastructure` | databáze, migrace, služby |
| `Filipunk.Cms.Web` | Blazor web a administrace |

Nasazení na Linux: [deploy/linux/README.md](deploy/linux/README.md)
