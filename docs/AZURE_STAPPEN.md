# Azure inrichten (eenmalig) – Portfolio Jelmer

Deze stappen doe je **één keer**. Daarna publiceert GitHub Actions elke nieuwe versie.
Alle commando's zijn voor **PowerShell** (Windows). Een regel die eindigt op een backtick ` loopt door op de volgende regel.

> Kosten: gebruik je Azure for Students-tegoed. Container Apps schaalt naar 0 als niemand de site gebruikt,
> Azure SQL gebruikt het gratis aanbod. De registry (ACR Basic) kost een paar euro per maand.
> **Na de beoordeling:** `az group delete -n rg-portfolio` verwijdert alles in één keer.

## 0. Voorbereiden

```powershell
winget install Microsoft.AzureCLI          # daarna VS Code / terminal opnieuw openen
az login                                   # log in met je studentenaccount
az extension add --name containerapp --upgrade
az provider register --namespace Microsoft.App
az provider register --namespace Microsoft.OperationalInsights
```

Kies namen. **ACR- en SQL-servernamen moeten wereldwijd uniek zijn**; pas ze aan als ze bezet zijn.

```powershell
$RG      = "rg-portfolio"
$LOC     = "westeurope"            # werkt dit niet (beleid studentenaccount)? probeer "swedencentral"
$ACR     = "acrportfoliojelmer"    # alleen kleine letters en cijfers
$SQLSRV  = "sql-portfolio-jelmer"
$SQLDB   = "portfoliodb"
$SQLUSER = "portfolioadmin"
$SQLPW   = "<sterk wachtwoord, zonder ;>"
$ENVNAME = "cae-portfolio"
$API     = "portfolio-api"
$WEB     = "portfolio-web"
```

## 1. Resource group en registry

```powershell
az group create -n $RG -l $LOC
az acr create -g $RG -n $ACR --sku Basic --admin-enabled true
```

## 2. De eerste images bouwen en pushen (met Docker Desktop)

Vanuit de hoofdmap van de repository:

```powershell
az acr login -n $ACR
docker build -f PortfolioApi/Dockerfile -t "$ACR.azurecr.io/portfolio-api:v1" .
docker build -f frontend/Dockerfile     -t "$ACR.azurecr.io/portfolio-web:v1" .
docker push "$ACR.azurecr.io/portfolio-api:v1"
docker push "$ACR.azurecr.io/portfolio-web:v1"
```

## 3. Beheerde database: Azure SQL Database (past bij SQL Server)

```powershell
az sql server create -g $RG -n $SQLSRV -l $LOC -u $SQLUSER -p $SQLPW
# Azure-diensten (zoals Container Apps) toegang geven tot de database
az sql server firewall-rule create -g $RG -s $SQLSRV -n AllowAzure --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0
# Database met het gratis aanbod
az sql db create -g $RG -s $SQLSRV -n $SQLDB -e GeneralPurpose -f Gen5 -c 2 `
  --compute-model Serverless --use-free-limit --free-limit-exhaustion-behavior AutoPause

$CONN = "Server=tcp:$SQLSRV.database.windows.net,1433;Initial Catalog=$SQLDB;User ID=$SQLUSER;Password=$SQLPW;Encrypt=True;TrustServerCertificate=False;"
```

Het **schema** (de tabellen) hoef je niet handmatig te maken: de API voert bij het opstarten de
EF Core-migraties uit (`Database__MigrateOnStartup=true`). De database begint leeg.

## 4. Container Apps-omgeving

```powershell
az containerapp env create -g $RG -n $ENVNAME -l $LOC
$ACRPW = az acr credential show -n $ACR --query "passwords[0].value" -o tsv
```

## 5. De API (interne ingress: niet rechtstreeks vanaf internet bereikbaar)

Geheimen (connectionstring, wachtwoorden) gaan als **secret** in Azure, niet in de code.

```powershell
az containerapp create -g $RG -n $API --environment $ENVNAME `
  --image "$ACR.azurecr.io/portfolio-api:v1" `
  --registry-server "$ACR.azurecr.io" --registry-username $ACR --registry-password $ACRPW `
  --ingress internal --target-port 8080 --min-replicas 0 --max-replicas 1 `
  --secrets "db-conn=$CONN" "editor-pw=<wachtwoord Editor>" "admin-pw=<wachtwoord Admin>" `
  --env-vars "ConnectionStrings__PortfolioDb=secretref:db-conn" "Database__MigrateOnStartup=true" `
             "ASPNETCORE_FORWARDEDHEADERS_ENABLED=true" `
             "SeedUsers__Editor__Email=editor@portfolio.local" "SeedUsers__Editor__Password=secretref:editor-pw" `
             "SeedUsers__Admin__Email=admin@portfolio.local"   "SeedUsers__Admin__Password=secretref:admin-pw"

# Nginx praat binnen de omgeving via http met de API
az containerapp ingress update -g $RG -n $API --allow-insecure
```

## 6. De frontend (externe ingress = publieke HTTPS-URL)

```powershell
az containerapp create -g $RG -n $WEB --environment $ENVNAME `
  --image "$ACR.azurecr.io/portfolio-web:v1" `
  --registry-server "$ACR.azurecr.io" --registry-username $ACR --registry-password $ACRPW `
  --ingress external --target-port 8080 --min-replicas 0 --max-replicas 1 `
  --env-vars "API_URL=http://$API"

# De publieke URL van je website:
az containerapp show -g $RG -n $WEB --query properties.configuration.ingress.fqdn -o tsv
```

Open `https://<die-url>` en controleer: lijsten, details, registreren, inloggen als Editor/Admin, CRUD, uitloggen.
De eerste keer kan het even duren (de containers en de database starten op).

## 7. GitHub Actions toegang geven tot Azure (zonder wachtwoord: OIDC)

Vervang `<github-gebruiker>/<repo>` door je eigen repository, bijv. `JelmerBS/PortfolioApi`.

```powershell
$SUB    = az account show --query id -o tsv
$TENANT = az account show --query tenantId -o tsv
$APPID  = az ad app create --display-name "github-portfolio" --query appId -o tsv
az ad sp create --id $APPID

# Vertrouwensrelatie: alleen workflows op de main-branch van jouw repo mogen inloggen
az ad app federated-credential create --id $APPID --parameters '{\"name\":\"github-main\",\"issuer\":\"https://token.actions.githubusercontent.com\",\"subject\":\"repo:<github-gebruiker>/<repo>:ref:refs/heads/main\",\"audiences\":[\"api://AzureADTokenExchange\"]}'

# Rechten: images pushen naar de registry en de Container Apps bijwerken
$ACRID = az acr show -n $ACR --query id -o tsv
$RGID  = az group show -n $RG --query id -o tsv
az role assignment create --assignee $APPID --role AcrPush --scope $ACRID
az role assignment create --assignee $APPID --role Contributor --scope $RGID

"AZURE_CLIENT_ID=$APPID"; "AZURE_TENANT_ID=$TENANT"; "AZURE_SUBSCRIPTION_ID=$SUB"
```

Zet in GitHub bij **Settings → Secrets and variables → Actions → Variables** (dit zijn geen geheimen):

| Variable | Waarde |
|---|---|
| `AZURE_CLIENT_ID` | uitvoer hierboven |
| `AZURE_TENANT_ID` | uitvoer hierboven |
| `AZURE_SUBSCRIPTION_ID` | uitvoer hierboven |
| `ACR_NAME` | `acrportfoliojelmer` |
| `RESOURCE_GROUP` | `rg-portfolio` |
| `API_APP` | `portfolio-api` |
| `WEB_APP` | `portfolio-web` |
| `AZURE_DEPLOY` | `true` |

## 8. Publiceren

Push naar `main` (of start de workflow handmatig in het tabblad **Actions**). De workflow:
1. **verify**: `dotnet test` en `npm run build`. Faalt dit, dan stopt alles.
2. **publish**: bouwt de twee images en pusht ze met de commit-hash als tag naar de registry.
3. **deploy**: zet de Container Apps op de nieuwe images.

Na een publicatie moet je soms opnieuw inloggen (de sleutels van de inlogcookie zitten in de container). Dat is toegestaan.
