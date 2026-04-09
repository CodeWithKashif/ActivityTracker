# Activity Tracker

An ASP.NET Core 8 MVC app to log daily activities across categories (Teaching, Yoga, Gym, Study, Other) with productivity ratings, reasons, notes, links, and image URLs. Supports Day / Week / Month views with aggregated summaries.

---

## Tech Stack

- ASP.NET Core 8 MVC
- Entity Framework Core 8 with SQL Server
- Vanilla HTML/CSS/JS (no frontend framework)

---

## Run Locally

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- SQL Server LocalDB (ships with Visual Studio) **or** SQL Server Express

### Steps

```bash
# 1. Clone / download the project
cd ActivityTracker

# 2. Restore packages
dotnet restore

# 3. Update connection string if needed (appsettings.json)
#    Default uses LocalDB — works out of the box with Visual Studio
#    "Server=(localdb)\mssqllocaldb;Database=ActivityTracker;Trusted_Connection=True"

# 4. Run (migrations applied automatically on first start)
dotnet run

# 5. Open browser at https://localhost:5001 or http://localhost:5000
```

### Using SQL Server Express instead of LocalDB
Change the connection string in `appsettings.json`:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=ActivityTracker;Trusted_Connection=True;TrustServerCertificate=True"
```

---

## Deploy to Azure

### What you need
- Azure account
- Azure SQL Database (free tier: Basic, 5 DTU, 250 MB — sufficient for personal use)
- Azure App Service (free F1 tier works for personal use)

---

### Step 1 — Create Azure SQL Database (Free Tier)

```bash
# Login
az login

# Create resource group
az group create --name activity-tracker-rg --location eastus

# Create SQL Server (logical server)
az sql server create \
  --name activitytracker-sqlsrv \
  --resource-group activity-tracker-rg \
  --location eastus \
  --admin-user sqladmin \
  --admin-password "YourStr0ngP@ssword!"

# Allow Azure services to access the SQL server
az sql server firewall-rule create \
  --resource-group activity-tracker-rg \
  --server activitytracker-sqlsrv \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0

# Create database (Basic tier = free-ish at ~$5/mo; use --edition Basic)
az sql db create \
  --resource-group activity-tracker-rg \
  --server activitytracker-sqlsrv \
  --name ActivityTrackerDb \
  --edition Basic \
  --capacity 5
```

Get the connection string:
```bash
az sql db show-connection-string \
  --server activitytracker-sqlsrv \
  --name ActivityTrackerDb \
  --client ado.net
# Replace <username> and <password> with your credentials
```

---

### Step 2 — Create Azure App Service

```bash
# Create App Service Plan (free F1 tier)
az appservice plan create \
  --name activity-tracker-plan \
  --resource-group activity-tracker-rg \
  --sku F1 \
  --is-linux

# Create Web App
az webapp create \
  --resource-group activity-tracker-rg \
  --plan activity-tracker-plan \
  --name activity-tracker-app \
  --runtime "DOTNETCORE:8.0"

# Set the production connection string as an App Setting (this overrides appsettings.json)
az webapp config connection-string set \
  --resource-group activity-tracker-rg \
  --name activity-tracker-app \
  --settings DefaultConnection="Server=activitytracker-sqlsrv.database.windows.net;Database=ActivityTrackerDb;User Id=sqladmin;Password=YourStr0ngP@ssword!;TrustServerCertificate=False;Encrypt=True" \
  --connection-string-type SQLAzure
```

---

### Step 3 — Deploy (choose one method)

#### Option A: Deploy via ZIP (simplest, one-off)
```bash
dotnet publish -c Release -o ./publish
cd publish
zip -r ../deploy.zip .
cd ..

az webapp deploy \
  --resource-group activity-tracker-rg \
  --name activity-tracker-app \
  --src-path deploy.zip \
  --type zip
```

#### Option B: GitHub Actions (automated CI/CD)

1. Push your code to GitHub
2. Get the publish profile:
   ```bash
   az webapp deployment list-publishing-profiles \
     --resource-group activity-tracker-rg \
     --name activity-tracker-app \
     --xml
   ```
3. In your GitHub repo → Settings → Secrets and variables → Actions, add:
   - `AZURE_WEBAPP_NAME` = `activity-tracker-app`
   - `AZURE_WEBAPP_PUBLISH_PROFILE` = (paste the full XML from step 2)
4. Push to `main` — GitHub Actions deploys automatically

---

### Database migrations on Azure

The app calls `db.Database.Migrate()` on startup in `Program.cs`, so migrations run automatically when the app first starts on Azure. No manual steps needed.

---

## Project Structure

```
ActivityTracker/
├── Controllers/
│   └── HomeController.cs       # Day, Week, Month, SaveEntry, DeleteEntry
├── Data/
│   └── AppDbContext.cs         # EF Core DbContext
├── Migrations/                 # EF Core migrations
├── Models/
│   ├── Entry.cs                # Data model
│   └── ViewModels.cs           # Day/Week/Month view models
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml        # Day view
│   │   ├── Week.cshtml         # Week view
│   │   └── Month.cshtml        # Month view
│   └── Shared/
│       ├── _Layout.cshtml
│       └── _EntryForm.cshtml   # Add/edit entry form partial
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── appsettings.json            # Local connection string (LocalDB)
├── appsettings.Production.json # Production overrides
├── Dockerfile                  # Container deployment option
├── .github/workflows/
│   └── azure-deploy.yml        # GitHub Actions CI/CD
└── ActivityTracker.csproj
```

---

## Features

- **Day view** — log entries per day; each entry has category, productivity (Poor / Fair / Good), reason checkboxes, note, links, image URLs
- **Week view** — 7-column grid + sidebar productivity & reason bar charts
- **Month view** — full calendar grid with mini entry chips + same sidebar summaries
- **Category filter** — sidebar checkboxes filter all views
- **Calendar dots** — coloured dots on calendar days that have entries
- **Auto-migration** — database schema created/migrated on first run
