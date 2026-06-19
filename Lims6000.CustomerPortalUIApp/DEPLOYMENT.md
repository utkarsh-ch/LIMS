# Customer Portal Deployment Configuration

## Overview
The Customer Portal is configured to deploy automatically to a separate Azure Web App when you publish NCLims.App from Visual Studio. This document explains how to set up this automatic deployment.

## Integration Changes Made

### Files Created/Modified for Integration:

1. **`Lims6000.CustomerPortalUIApp.csproj`** (Created)
   - .NET project wrapper for the React app
   - Configures build targets for npm install and build
   - Enables Visual Studio integration

2. **`NCLims.sln`** (Modified)
   - Added CustomerPortalUIApp project reference
   - Configured build configurations (Debug, Release, DebugAzure)

3. **`NCLims.App/NCLims.App.csproj`** (Modified)
   - Added `BuildCustomerPortal` target for local development
   - Added `BuildCustomerPortalForPublish` target for production builds
   - Added `DeployCustomerPortal` target for automatic Azure deployment
   - Integrated with existing ClientUIApp build pipeline

4. **`vite.config.ts`** (Ready for modification)
   - Base path set to `/` (root) since it deploys to separate URL
   - Configured build output and chunking strategy

## Architecture
- **NCLims.App**: Main application deployed at `https://your-main-app.azurewebsites.net`
  - ClientUIApp is served from `/client` route on the same URL
- **Customer Portal**: Separate React app deployed at `https://your-portal-app.azurewebsites.net`
  - Completely independent URL and Azure Web App

## Setup Instructions

### Step 1: Create Azure Web App for Customer Portal

1. Log into Azure Portal
2. Create a new Web App:
   - **Name**: `lims6000-customerportal` (or your preferred name)
   - **Runtime Stack**: Node 18 LTS (for Static Web Apps) or .NET 8 (if using IIS rewrite rules)
   - **Region**: Same as your main app
   - **App Service Plan**: Can use existing or create new

3. Configure the Web App:
   - Go to **Configuration** > **General settings**
   - Set **Platform** to 64-bit
   - Set **HTTP version** to 2.0
   - Set **Always On** to On (if using paid tier)

4. Add URL Rewrite rules (for SPA routing):
   - Go to **Configuration** > **Default documents**
   - Ensure `index.html` is listed
   - Create a `web.config` in the Customer Portal's public folder (see below)

### Step 2: Configure Visual Studio Publish Profile

#### Option A: Update Existing Publish Profile
Edit your `.pubxml` file (found in `NCLims.App\Properties\PublishProfiles\`) and add:

```xml
<PropertyGroup>
  <!-- Existing properties... -->
  
  <!-- Customer Portal Deployment Settings -->
  <CustomerPortalWebAppName>lims6000-customerportal</CustomerPortalWebAppName>
  <CustomerPortalResourceGroup>your-resource-group-name</CustomerPortalResourceGroup>
  
  <!-- Choose one method: -->
  <!-- Method 1: Use Azure CLI (recommended) -->
  <UseAzureCLI>true</UseAzureCLI>
  
  <!-- Method 2: Use Deployment Credentials -->
  <CustomerPortalDeploymentUser>$lims6000-customerportal</CustomerPortalDeploymentUser>
  <CustomerPortalDeploymentPassword>your-deployment-password</CustomerPortalDeploymentPassword>
</PropertyGroup>
```

#### Option B: Use Environment Variables
Set these as system environment variables or in Visual Studio's launch settings:
- `CustomerPortalWebAppName`
- `CustomerPortalResourceGroup`
- `CustomerPortalDeploymentUser` (if not using Azure CLI)
- `CustomerPortalDeploymentPassword` (if not using Azure CLI)

### Step 3: Get Deployment Credentials (if not using Azure CLI)

1. In Azure Portal, go to your Customer Portal Web App
2. Navigate to **Deployment Center** > **FTPS credentials**
3. Copy the **Application scope** username and password
4. Use these in your publish profile

### Step 4: Create web.config for SPA Routing

Create this file at `Lims6000.CustomerPortalUIApp/public/web.config`:

```xml
<?xml version="1.0" encoding="UTF-8"?>
<configuration>
  <system.webServer>
    <rewrite>
      <rules>
        <rule name="React Routes" stopProcessing="true">
          <match url=".*" />
          <conditions logicalGrouping="MatchAll">
            <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
            <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
            <add input="{REQUEST_URI}" pattern="^/(api)" negate="true" />
          </conditions>
          <action type="Rewrite" url="/" />
        </rule>
      </rules>
    </rewrite>
    <staticContent>
      <mimeMap fileExtension=".json" mimeType="application/json" />
      <mimeMap fileExtension=".js" mimeType="application/javascript" />
      <mimeMap fileExtension=".jsx" mimeType="text/jsx" />
    </staticContent>
  </system.webServer>
</configuration>
```

## How It Works

When you publish NCLims.App from Visual Studio:

1. **Build Phase**:
   - Builds NCLims.App
   - Builds ClientUIApp and copies to `wwwroot/client`
   - Builds CustomerPortalUIApp to its `dist` folder

2. **Publish Phase**:
   - Publishes NCLims.App with ClientUIApp to main Azure Web App
   - After main publish completes, triggers `DeployCustomerPortal` target

3. **Customer Portal Deployment**:
   - Zips the CustomerPortalUIApp `dist` folder
   - Deploys to separate Azure Web App using configured method
   - Cleans up temporary files

## Testing the Deployment

1. Make a change in Customer Portal
2. Right-click NCLims.App in Visual Studio
3. Click **Publish**
4. Watch the Output window for deployment messages
5. Visit both URLs to verify:
   - Main app: `https://your-main-app.azurewebsites.net/client`
   - Customer Portal: `https://lims6000-customerportal.azurewebsites.net`

## Troubleshooting

### Portal Not Deploying
- Check that `CustomerPortalWebAppName` is set in publish profile
- Verify the Azure Web App exists and is running
- Check Visual Studio Output window for error messages

### 404 Errors on Routes
- Ensure web.config is present in Customer Portal
- Verify URL rewrite module is installed on Azure Web App

### Build Failures
- Run `npm ci` in CustomerPortalUIApp folder manually
- Check for TypeScript or ESLint errors

### Azure CLI Method Not Working
- Install Azure CLI: https://docs.microsoft.com/en-us/cli/azure/install-azure-cli
- Run `az login` to authenticate
- Ensure you have permissions on the resource group

## Alternative: Azure DevOps Pipeline

For production environments, consider setting up an Azure DevOps pipeline that:
1. Builds both applications
2. Publishes NCLims.App to primary Web App
3. Publishes Customer Portal to separate Web App
4. Manages different environments (Dev, QA, Production)

## Environment-Specific API URLs

Update `Lims6000.CustomerPortalUIApp/vite.config.ts` to use environment-specific API URLs:

```typescript
export default defineConfig({
  // ... other config
  define: {
    'import.meta.env.VITE_API_URL': JSON.stringify(
      process.env.NODE_ENV === 'production' 
        ? 'https://your-main-app.azurewebsites.net'
        : 'http://localhost:5051'
    )
  }
})
```

Then in your API client, use: `import.meta.env.VITE_API_URL`

## Next Steps - TODO

Here's what you need to do now, in order:

### 1. ✅ Test Local Build First

**Status: COMPLETED**

Before setting up Azure, verify everything builds correctly:
```bash
# In Visual Studio:
1. Open NCLims.sln
2. Right-click on Solution → Rebuild Solution
3. Check Output window for any errors
```
This should build both ClientUIApp and CustomerPortalUIApp.

### 2. 🌐 Create Azure Web App for Customer Portal

1. Log into https://portal.azure.com
2. Click **Create a resource** → **Web App**
3. Configure:
   - **Name**: `lims6000-customerportal` (or your preferred name)
   - **Publish**: Code
   - **Runtime stack**: Node 18 LTS or .NET 8
   - **Region**: Same as your main NCLims.App
   - **App Service Plan**: Use existing or create new
4. Click **Review + Create** → **Create**

### 3. 📄 Create web.config for React Router

Create file at `Lims6000.CustomerPortalUIApp/public/web.config`:
```xml
<?xml version="1.0" encoding="UTF-8"?>
<configuration>
  <system.webServer>
    <rewrite>
      <rules>
        <rule name="React Routes" stopProcessing="true">
          <match url=".*" />
          <conditions logicalGrouping="MatchAll">
            <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
            <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
            <add input="{REQUEST_URI}" pattern="^/(api)" negate="true" />
          </conditions>
          <action type="Rewrite" url="/" />
        </rule>
      </rules>
    </rewrite>
  </system.webServer>
</configuration>
```

### 4. 📁 Find Your Publish Profile

Navigate to: `NCLims.App\Properties\PublishProfiles\`

You'll see files like:
- `lims5000-QA - Web Deploy.pubxml`
- `lims5000-Feature - Web Deploy.pubxml`

Open the one you use for publishing.

### 5. ✏️ Update Publish Profile

Add these lines inside the `<PropertyGroup>` section:
```xml
<!-- Customer Portal Deployment Settings -->
<CustomerPortalWebAppName>lims6000-customerportal</CustomerPortalWebAppName>
<CustomerPortalResourceGroup>your-resource-group-name</CustomerPortalResourceGroup>
<UseAzureCLI>true</UseAzureCLI>
```
Replace `your-resource-group-name` with your actual Azure resource group.

### 6. 💻 Install Azure CLI (if not installed)

- Download from: https://docs.microsoft.com/en-us/cli/azure/install-azure-cli-windows
- After installation, open Command Prompt and run:
  ```bash
  az login
  ```
- Sign in with your Azure account

### 7. 🚀 Test the Deployment

1. Make a small test change in CustomerPortalUIApp (like changing a title)
2. In Visual Studio:
   - Right-click **NCLims.App**
   - Click **Publish**
   - Select your publish profile
   - Click **Publish**
3. Watch the Output window for:
   - "Building Customer Portal application..."
   - "Customer Portal deployed successfully to: https://..."

### 8. ✔️ Verify Both Apps

Open these URLs in your browser:
- **Admin App**: `https://your-main-app.azurewebsites.net/client`
- **Customer Portal**: `https://lims6000-customerportal.azurewebsites.net`

### 9. 🔗 Update API URL in Customer Portal

Edit `Lims6000.CustomerPortalUIApp/src/api/agent.ts`:
```typescript
// Update the baseURL to point to your production API
const baseURL = process.env.NODE_ENV === 'production'
  ? 'https://your-main-app.azurewebsites.net'  // Your actual main app URL
  : 'http://localhost:5051';
```

### 10. 🔧 If Something Goes Wrong

Check:
- Visual Studio Output window for error messages
- Azure Portal → Your Web App → Log stream for deployment logs
- Ensure Azure CLI is logged in: `az account show`
- Verify resource group name is correct
- Check that the Customer Portal Web App is running in Azure

## Quick Checklist

- [x] Local build works
- [ ] Azure Web App created
- [ ] web.config added
- [ ] Publish profile updated
- [ ] Azure CLI installed and logged in
- [ ] First deployment successful
- [ ] Both apps accessible
- [ ] API URLs updated

Once you complete these steps, every time you publish NCLims.App from Visual Studio, both apps will deploy automatically - ClientUIApp to `/client` on the main URL, and CustomerPortalUIApp to its own separate URL! 🎉