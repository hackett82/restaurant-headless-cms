# Azure DevOps Pipeline Setup

## One-time setup steps before the pipeline will work

### 1. Create an Azure DevOps service connection
In Azure DevOps:
  Project Settings → Service connections → New service connection
  → Azure Resource Manager → Service Principal (automatic)
  → Select your subscription and resource group
  → Name it (e.g. pfchangs-azure-connection)
  → Grant access permission to all pipelines → Save

Update the azureServiceConnection variable in azure-pipelines.yml
with the name you chose.

### 2. Install the required pipeline extensions
In Azure DevOps Marketplace, install:
  - reportgenerator by danielpalme (free)
  - Build Quality Checks by mspremier (free)

### 3. Set the App Service names
Update these variables in azure-pipelines.yml:
  frontendAppServiceName: your-frontend-app-service-name
  apiAppServiceName: your-api-app-service-name
  resourceGroup: your-resource-group-name

### 4. Create the pipeline in Azure DevOps
  Pipelines → New pipeline → Azure Repos Git (or GitHub)
  → Select your repo → Existing Azure Pipelines YAML file
  → Select /azure-pipelines.yml → Run

### 5. App Service startup configuration
For the .NET API App Service, set these Application Settings in Azure Portal:
  ASPNETCORE_ENVIRONMENT = Production
  (All secrets come from Key Vault via Managed Identity — not set here)

For the SvelteKit App Service, set:
  PUBLIC_API_URL = https://your-api-app-service-name.azurewebsites.net
  WEBSITE_RUN_FROM_PACKAGE = 1

### 6. Key Vault access
Both App Services need a System-assigned Managed Identity enabled,
then granted 'Key Vault Secrets User' role on the Key Vault.
This allows the apps to read secrets at runtime without credentials
in the pipeline or App Service configuration.

## What the pipeline does

On every push to main:
1. Builds and tests the .NET API (zero warnings enforced)
2. Enforces ≥70% line coverage on PFChangs.Core
3. Type-checks and builds the SvelteKit frontend
4. Deploys the .NET API to the API App Service
5. Deploys the SvelteKit frontend to the Frontend App Service

On PRs targeting main:
1. Runs the build and test stage only (no deployment)

## Pipeline does NOT run when only these files change
- *.md files
- recon/** files
- specs/** files
