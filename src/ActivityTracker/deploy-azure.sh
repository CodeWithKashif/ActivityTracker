#!/bin/bash
# ════════════════════════════════════════════════════════════════
#  Activity Tracker — Azure Deployment Script
#  Run once to provision all resources, then re-run to redeploy.
# ════════════════════════════════════════════════════════════════

set -e

# ── EDIT THESE ───────────────────────────────────────────────────
RG="activity-tracker-rg"
LOCATION="eastus"            # change to your preferred region
APP_NAME="activity-tracker-app"   # must be globally unique
SQL_SERVER="activitytrackerdb"    # must be globally unique
SQL_DB="ActivityTrackerDB"
SQL_ADMIN="dbadmin"
SQL_PASSWORD="YourStr0ngP@ssword!"   # change this!
APP_PLAN="activity-tracker-plan"
# ─────────────────────────────────────────────────────────────────

echo "▶ Logging in to Azure..."
az login

echo "▶ Creating resource group..."
az group create --name $RG --location $LOCATION

echo "▶ Creating Azure SQL Server (Free tier)..."
az sql server create \
  --name $SQL_SERVER \
  --resource-group $RG \
  --location $LOCATION \
  --admin-user $SQL_ADMIN \
  --admin-password "$SQL_PASSWORD"

echo "▶ Allowing Azure services to access SQL Server..."
az sql server firewall-rule create \
  --resource-group $RG \
  --server $SQL_SERVER \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0

echo "▶ Creating database (Free tier — 32 GB limit)..."
az sql db create \
  --resource-group $RG \
  --server $SQL_SERVER \
  --name $SQL_DB \
  --edition GeneralPurpose \
  --family Gen5 \
  --capacity 2 \
  --free-limit true \
  --auto-pause-delay 60

echo "▶ Creating App Service Plan (Free F1)..."
az appservice plan create \
  --name $APP_PLAN \
  --resource-group $RG \
  --sku F1 \
  --is-linux

echo "▶ Creating Web App..."
az webapp create \
  --resource-group $RG \
  --plan $APP_PLAN \
  --name $APP_NAME \
  --runtime "DOTNETCORE:8.0"

echo "▶ Setting connection string on Web App..."
CONN="Server=tcp:${SQL_SERVER}.database.windows.net,1433;Initial Catalog=${SQL_DB};Persist Security Info=False;User ID=${SQL_ADMIN};Password=${SQL_PASSWORD};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
az webapp config connection-string set \
  --resource-group $RG \
  --name $APP_NAME \
  --settings DefaultConnection="$CONN" \
  --connection-string-type SQLAzure

echo "▶ Publishing app..."
dotnet publish -c Release -o ./publish
cd publish && zip -r ../deploy.zip . && cd ..
az webapp deployment source config-zip \
  --resource-group $RG \
  --name $APP_NAME \
  --src deploy.zip

echo ""
echo "✅  Done! App is live at: https://${APP_NAME}.azurewebsites.net"
