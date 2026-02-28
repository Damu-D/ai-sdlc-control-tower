param location string = resourceGroup().location
param environmentName string = 'env-aegis-prod'
param containerRegistryName string = 'craegisprod'

// 1. Container Apps Environment
resource env 'Microsoft.App/managedEnvironments@2022-03-01' = {
  name: environmentName
  location: location
  properties: {
    appLogsConfiguration: {
      destination: 'log-analytics'
      logAnalyticsConfiguration: {
        customerId: logAnalyticsWorkspace.properties.customerId
        sharedKey: logAnalyticsWorkspace.listKeys().primarySharedKey
      }
    }
  }
}

// 2. Log Analytics
resource logAnalyticsWorkspace 'Microsoft.OperationalInsights/workspaces@2021-06-01' = {
  name: 'log-${environmentName}'
  location: location
  properties: {
    sku: {
      name: 'PerGB2018'
    }
    retentionInDays: 30
  }
}

// 3. PostgreSQL Flexible Server
resource postgres 'Microsoft.DBforPostgreSQL/flexibleServers@2022-12-01' = {
  name: 'psql-aegis-prod'
  location: location
  sku: {
    name: 'Standard_B1ms'
    tier: 'Burstable'
  }
  properties: {
    version: '15'
    storage: {
      storageSizeGB: 32
    }
    administratorLogin: 'aegis_admin'
    administratorLoginPassword: 'YourStrongPassword123!' // Use Key Vault in real life
  }
}

// 4. Redis Cache
resource redis 'Microsoft.Cache/Redis@2023-08-01' = {
  name: 'redis-aegis-prod'
  location: location
  properties: {
    sku: {
      name: 'Basic'
      family: 'C'
      capacity: 0
    }
  }
}

// 5. API Container App
resource apiApp 'Microsoft.App/containerApps@2022-03-01' = {
  name: 'aegis-api'
  location: location
  properties: {
    managedEnvironmentId: env.id
    configuration: {
      ingress: {
        external: true
        targetPort: 8080
      }
      secrets: [
        { name: 'db-conn', value: 'Host=${postgres.properties.fullyQualifiedDomainName};Database=aegis_db;Username=aegis_admin;Password=YourStrongPassword123!' }
        { name: 'redis-conn', value: '${redis.properties.hostName}:${redis.properties.sslPort},password=${redis.listKeys().primaryKey},ssl=True,abortConnect=False' }
        { name: 'github-secret', value: 'your-github-secret-here' }
      ]
    }
    template: {
      containers: [
        {
          name: 'aegis-api'
          image: '${containerRegistryName}.azurecr.io/aegis-api:latest'
          env: [
            { name: 'ConnectionStrings__DefaultConnection', secretRef: 'db-conn' }
            { name: 'ConnectionStrings__Redis', secretRef: 'redis-conn' }
            { name: 'GitHub__WebhookSecret', secretRef: 'github-secret' }
          ]
        }
      ]
      scale: {
        minReplicas: 0
        maxReplicas: 5
      }
    }
  }
}

// 6. Worker Container App
resource workerApp 'Microsoft.App/containerApps@2022-03-01' = {
  name: 'aegis-worker'
  location: location
  properties: {
    managedEnvironmentId: env.id
    configuration: {
      secrets: [
        { name: 'db-conn', value: 'Host=${postgres.properties.fullyQualifiedDomainName};Database=aegis_db;Username=aegis_admin;Password=YourStrongPassword123!' }
        { name: 'redis-conn', value: '${redis.properties.hostName}:${redis.properties.sslPort},password=${redis.listKeys().primaryKey},ssl=True,abortConnect=False' }
      ]
    }
    template: {
      containers: [
        {
          name: 'aegis-worker'
          image: '${containerRegistryName}.azurecr.io/aegis-worker:latest'
          env: [
            { name: 'ConnectionStrings__DefaultConnection', secretRef: 'db-conn' }
            { name: 'ConnectionStrings__Redis', secretRef: 'redis-conn' }
          ]
        }
      ]
      scale: {
        minReplicas: 1
        maxReplicas: 5
        rules: [
          {
            name: 'redis-queue-scale'
            custom: {
              type: 'redis'
              metadata: {
                address: '${redis.properties.hostName}:${redis.properties.sslPort}'
                listName: 'pr-analysis'
                listLength: '10'
              }
              auth: [
                { secretRef: 'redis-conn', triggerParameter: 'password' }
              ]
            }
          }
        ]
      }
    }
  }
}
