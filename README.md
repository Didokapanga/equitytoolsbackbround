# EquityToolsBackground

Service de traitement en arrière-plan pour EquityTools, gérant les jobs planifiés, le traitement de fichiers FTP, et l'intégration avec diverses APIs.

## 🚀 Fonctionnalités

- **AFB120 Job**: Traitement des fichiers AFB120 depuis le serveur FTP
- **Vodacom BTW Job**: Traitement des transactions Vodacom BTW
- **ATM Balance Job**: Vérification des balances ATM/Airtime
- **ATS Check Job**: Vérification de l'état des serveurs ATS
- **Services Job**: Traitement des notifications et services généraux

## 📋 Prérequis

- .NET 9.0 SDK
- SQL Server (ou SQL Server Express)
- Serveur FTP (pour les jobs AFB120 et Vodacom)
- Serveur SMTP (pour les notifications email)

## 🔧 Configuration

### 1. Base de données

Configurez la chaîne de connexion dans `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EquityToolsDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  }
}
```

### 2. FTP Settings

Configurez les paramètres FTP dans la section `AppSettings`:

```json
{
  "AppSettings": {
    "FTPHost": "ftp.example.com",
    "FTPUser": "ftpuser",
    "FTPPassword": "ftppassword",
    "FTPPort": 21,
    "AFB120FTPPath": "/afb120/incoming",
    "VodacomBTWFTPPath": "/vodacom/btw"
  }
}
```

### 3. Email Configuration

Configurez les paramètres SMTP pour les notifications:

```json
{
  "EmailConfiguration": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "your-email@gmail.com",
    "SmtpPassword": "your-password",
    "EnableSSL": true
  }
}
```

### 4. Job Intervals

Configurez les intervalles d'exécution des jobs (en minutes):

```json
{
  "AppSettings": {
    "AFB120JobIntervalMinutes": 60,
    "VodacomBTWJobIntervalMinutes": 30,
    "ATMBalanceJobIntervalMinutes": 15,
    "ATSCheckJobIntervalMinutes": 5,
    "ServicesJobIntervalMinutes": 10
  }
}
```

### 5. Activer/Désactiver les Jobs

Contrôlez quels jobs doivent s'exécuter:

```json
{
  "AppSettings": {
    "EnableAFB120Job": true,
    "EnableVodacomBTWJob": true,
    "EnableATMBalanceJob": true,
    "EnableATSCheckJob": true,
    "EnableServicesJob": true
  }
}
```

## 🏗️ Installation

### 1. Restaurer les packages NuGet

```bash
dotnet restore
```

### 2. Créer la base de données

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. Compiler le projet

```bash
dotnet build
```

### 4. Exécuter le service

```bash
dotnet run
```

## 📁 Structure du projet

```
EquityToolsBackground/
├── API/                    # Clients API (FTP, Broker, Airtime)
├── DbContexts/            # Entity Framework DbContext
├── Jobs/                  # Background jobs
├── Logger/                # Système de logging (log4net)
├── Middleware/            # Middleware pour extensions futures
├── Models/                # Modèles et entités
│   ├── Entities/         # Entités de base de données
│   ├── AppSettings.cs    # Configuration de l'application
│   └── EmailConfiguration.cs
├── Services/              # Services métier
├── Utils/                 # Fonctions utilitaires
├── Program.cs             # Point d'entrée de l'application
├── Worker.cs              # Worker de base (legacy)
├── appsettings.json       # Configuration production
├── appsettings.Development.json  # Configuration développement
└── log4net.config         # Configuration du logging
```

## 📊 Logging

Les logs sont enregistrés dans le dossier `logs/`:

- `EquityToolsBackground.log` - Tous les logs (INFO, WARNING, ERROR)
- `EquityToolsBackground_Error.log` - Uniquement les erreurs (ERROR, FATAL)

Configuration dans `log4net.config`.

## 🔒 Sécurité

- Les mots de passe et clés sensibles doivent être stockés dans User Secrets en développement
- Utilisez Azure Key Vault ou un gestionnaire de secrets en production
- La clé d'encryption (`EncryptKey`) doit être unique et sécurisée

### Utilisation de User Secrets (Développement)

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Password=..."
dotnet user-secrets set "AppSettings:FTPPassword" "your-ftp-password"
dotnet user-secrets set "EmailConfiguration:SmtpPassword" "your-smtp-password"
```

## 🐛 Dépannage

### Le service ne démarre pas

1. Vérifiez que la base de données est accessible
2. Vérifiez les logs dans le dossier `logs/`
3. Assurez-vous que les packages NuGet sont restaurés

### Les jobs ne s'exécutent pas

1. Vérifiez que les jobs sont activés dans `appsettings.json`
2. Vérifiez les intervalles configurés
3. Consultez les logs pour les erreurs

### Erreurs de connexion FTP

1. Vérifiez les credentials FTP
2. Testez la connexion avec un client FTP
3. Vérifiez les règles de firewall

## 📝 Développement

### Ajouter un nouveau job

1. Créer une nouvelle classe dans `Jobs/` héritant de `BackgroundService`
2. Enregistrer le job dans `Program.cs`
3. Ajouter les paramètres de configuration dans `AppSettings.cs`
4. Implémenter la logique dans `JobsService.cs`

### Ajouter une nouvelle entité

1. Créer la classe d'entité dans `Models/Entities/`
2. Ajouter le DbSet dans `EquityToolsDBContext.cs`
3. Créer une migration: `dotnet ef migrations add AddNewEntity`
4. Appliquer la migration: `dotnet ef database update`

## 🤝 Contribution

Ce projet fait partie de l'écosystème EquityTools.

## 📄 Licence

Propriétaire - Tous droits réservés
>>>>>>> 07feadd (Initial commit - EquityTools background jobs)
