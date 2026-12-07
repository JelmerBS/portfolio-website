# Eenmalige Azure-inrichting – Portfolio Jelmer

Gebaseerd op `docs/AZURE_STAPPEN.md` van het lesvoorbeeld **MovieLab (les 11/12)**.
Verschil: ik gebruik **SQL Server** (lokaal) en **Azure SQL Database** (online) in plaats van PostgreSQL,
omdat ik mijn bestaande databasekeuze behoud.

Alle commando's zijn voor **PowerShell**. Een regel die eindigt op een backtick ` loopt door.
De workflow voert standaard alleen `verify` uit. Zet `ENABLE_AZURE_DEPLOYMENT` pas op `true` bij stap 5.

## 0 Voorbereiden

```powershell
winget install Microsoft.AzureCLI          # daarna VS Code opnieuw openen
az login                                   # schoolaccount, abonnement Azure for Students
az extension add --name containerapp --upgrade
az provider register --namespace Microsoft.App
az provider register --namespace Microsoft.OperationalInsights
az provider register --namespace Microsoft.ContainerRegistry
az provider register --namespace Microsoft.Sql
```

Namen (ACR- en SQL-servernaam moeten wereldwijd uniek zijn; pas aan als ze bezet zijn):

```powershell
$RG      = "rg-portfolio"
$LOC     = "westeurope"            # geweigerd door beleid? probeer "swedencentral" of "northeurope"
$ACR     = "acrportfoliojelmer"    # alleen kleine letters en cijfers
$ENVNAME = "cae-portfolio"
$API     = "portfolio-api"
$WEB     = "portfolio-web"
$SQLSRV  = "sql-portfolio-jelmer"
$SQLDB   = "portfoliodb"
$SQLUSER = "portfolioadmin"
$SQLPW   = "<sterk wachtwoord, zonder ; of aanhalingstekens>"
```

## 1 Resources

| Resource | Instellingen |
| --- | --- |
| Azure Container Registry | Basic, admin account uit |
| Container Apps environment | Consumption, één gezamenlijke omgeving |
| API Container App | interne ingress, maximaal één replica (workflow zet poort 8080) |
| Web Container App | publieke HTTPS-ingress, maximaal één replica (workflow zet poort 8080) |
| Azure SQL Database | serverless met het gratis aanbod, eigen lege database `portfoliodb` |

```powershell
az group create -n $RG -l $LOC
az acr create -g $RG -n $ACR --sku Basic --admin-enabled false
az containerapp env create -g $RG -n $ENVNAME -l $LOC

# Eerste creatie met een publieke quickstart-image (poort 80). De workflow vervangt image en poort.
az containerapp create -g $RG -n $API --environment $ENVNAME `
  --image mcr.microsoft.com/k8se/quickstart:latest `
  --ingress internal --target-port 80 --min-replicas 0 --max-replicas 1 --revisions-mode single
az containerapp create -g $RG -n $WEB --environment $ENVNAME `
  --image mcr.microsoft.com/k8se/quickstart:latest `
  --ingress external --target-port 80 --min-replicas 0 --max-replicas 1 --revisions-mode single

# Azure SQL Database (past bij SQL Server)
az sql server create -g $RG -n $SQLSRV -l $LOC -u $SQLUSER -p $SQLPW
az sql db create -g $RG -s $SQLSRV -n $SQLDB -e GeneralPurpose -f Gen5 -c 2 `
  --compute-model Serverless --use-free-limit --free-limit-exhaustion-behavior AutoPause
```

Minimaal **0 replicas** = goedkoop, maar de eerste aanvraag na een pauze duurt even (koude start).
Ook de serverless database pauzeert; het eerste verzoek kan daardoor ~1 minuut duren.

## 2 Databasebereik en applicatieconfiguratie

Firewall: alleen de uitgaande IP-adressen van de API (geen regel voor heel internet).

```powershell
$IPS = az containerapp show -g $RG -n $API --query "properties.outboundIpAddresses" -o tsv
$i = 0
foreach ($ip in ($IPS -split "\s+" | Where-Object { $_ })) {
  $i++
  az sql server firewall-rule create -g $RG -s $SQLSRV -n "api-uit-$i" --start-ip-address $ip --end-ip-address $ip --output none
}
```

> Lukt dit niet (bijv. te veel adressen), dan kan als terugvaloptie "Azure-diensten toestaan":
> `az sql server firewall-rule create -g $RG -s $SQLSRV -n AllowAzure --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0`

Connectionstring (geheim):

```powershell
$CONN = "Server=tcp:$SQLSRV.database.windows.net,1433;Initial Catalog=$SQLDB;User ID=$SQLUSER;Password=$SQLPW;Encrypt=True;TrustServerCertificate=False;Connection Timeout=60;"
```

Secrets en instellingen op de **API** (Editor/Admin via de seeder uit opdracht 4, wachtwoorden als secret):

```powershell
az containerapp secret set -g $RG -n $API --secrets `
  "portfolio-db=$CONN" "editor-pw=<wachtwoord Editor>" "admin-pw=<wachtwoord Admin>"

az containerapp update -g $RG -n $API --set-env-vars `
  "ASPNETCORE_ENVIRONMENT=Production" `
  "ConnectionStrings__PortfolioDb=secretref:portfolio-db" `
  "ASPNETCORE_FORWARDEDHEADERS_ENABLED=true" `
  "SeedUsers__Editor__Email=editor@portfolio.local" "SeedUsers__Editor__Password=secretref:editor-pw" `
  "SeedUsers__Admin__Email=admin@portfolio.local"   "SeedUsers__Admin__Password=secretref:admin-pw"
```

| Naam | Waarde |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` (cookies Secure) |
| `ConnectionStrings__PortfolioDb` | secretref naar `portfolio-db` |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true`, alleen omdat de API uitsluitend via de interne ingress bereikbaar is |

Laat bij beide ingresses **Allow insecure connections uit**. Nginx roept de interne API via HTTPS aan;
Azure beëindigt TLS vóór Kestrel, en met de forwarded-headers-instelling herkent ASP.NET Core het
HTTPS-schema (ook voor de CSRF-tokens).

## 3 Images kunnen ophalen (managed identity + AcrPull)

```powershell
az containerapp registry set -g $RG -n $API --server "$ACR.azurecr.io" --identity system
az containerapp registry set -g $RG -n $WEB --server "$ACR.azurecr.io" --identity system
```

Dit zet per app een managed identity aan en geeft die de rol **AcrPull** op de registry.

## 4 GitHub kan publiceren (OIDC, zonder wachtwoord)

1. GitHub → repository **Settings → Environments → New environment** → naam **`azure`**.
   Beperk de deployment branch tot `main`.
2. Appregistratie, service principal en federated credential voor environment `azure`:

```powershell
$SUB    = az account show --query id -o tsv
$TENANT = az account show --query tenantId -o tsv
$APPID  = az ad app create --display-name "github-portfolio" --query appId -o tsv
az ad sp create --id $APPID

az ad app federated-credential create --id $APPID --parameters '{\"name\":\"github-azure-env\",\"issuer\":\"https://token.actions.githubusercontent.com\",\"subject\":\"repo:JelmerBS/portfolio-website:environment:azure\",\"audiences\":[\"api://AzureADTokenExchange\"]}'

$ACRID = az acr show -n $ACR --query id -o tsv
$RGID  = az group show -n $RG --query id -o tsv
az role assignment create --assignee $APPID --role Contributor --scope $RGID
az role assignment create --assignee $APPID --role AcrPush --scope $ACRID

"AZURE_CLIENT_ID=$APPID"; "AZURE_TENANT_ID=$TENANT"; "AZURE_SUBSCRIPTION_ID=$SUB"
```

3. Voeg aan environment **`azure`** toe:

| Variable | Waarde |
| --- | --- |
| `AZURE_CLIENT_ID` | uitvoer hierboven |
| `AZURE_TENANT_ID` | uitvoer hierboven |
| `AZURE_SUBSCRIPTION_ID` | uitvoer hierboven |
| `RESOURCE_GROUP` | `rg-portfolio` |
| `ACR_NAME` | `acrportfoliojelmer` |
| `ACR_LOGIN_SERVER` | `acrportfoliojelmer.azurecr.io` |
| `API_APP` | `portfolio-api` |
| `WEB_APP` | `portfolio-web` |
| `SQL_SERVER` | `sql-portfolio-jelmer` (zonder `.database.windows.net`) |

| Secret | Waarde |
| --- | --- |
| `DB_CONNECTION` | de connectionstring `$CONN` (voor de migraties) |

## 5 Eerste publicatie

1. Controleer dat `verify` slaagt.
2. Repository **Settings → Secrets and variables → Actions → Variables** → **`ENABLE_AZURE_DEPLOYMENT`** = **`true`**.
3. **Actions → Portfolio CI en CD → Run workflow** (branch `main`), of push naar `main`.

De workflow:
- **verify**: xUnit-tests en React-build
- **publish**: twee images met de commit-SHA als tag naar ACR
- **deploy**: tijdelijke firewallregel voor de runner → **EF Core-migratiebundle** (maakt de tabellen,
  inclusief Identity) → regel weer weg → API en frontend bijwerken (poort 8080, frontend krijgt `API_ORIGIN`)

De publieke URL staat in de samenvatting van de workflowrun.
Bij de eerste start maakt de seeder de rollen en de Editor en Admin aan.

## 6 Een volgende versie

Wijzig een zichtbare tekst (bijv. de footer in `frontend/src/components/Layout.jsx`), commit en push naar `main`.
De workflow publiceert nieuwe images en voert alleen nieuwe migraties uit. De database blijft staan,
dus eerder aangemaakte projecten en blogposts blijven bestaan. Opnieuw inloggen kan nodig zijn.

## 7 Controle na publicatie

Op het publieke HTTPS-adres: lijsten, details, registratie (Gast), login als Editor/Admin, CRUD,
uitloggen, een rechtstreeks geopende detailpagina verversen, en geweigerde schrijfacties (401/403).

## 8 Kosten

Houd de omgeving aan tot het feedbackgesprek. Controleer je verbruik in de Azure-portal.
Daarna alles in één keer verwijderen: `az group delete -n rg-portfolio`.
