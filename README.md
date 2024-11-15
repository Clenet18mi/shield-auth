# Shield-Auth

Serveur d'authentification sécurisé développé avec .NET 8.

## 🚀 Features

- ✅ Gestion des tokens OAuth2 avec refresh tokens
- ✅ Protection contre les attaques par force brute avec rate limiting
- ✅ Logs de connexion détaillés avec audit trail
- ✅ Système de permissions granulaires (RBAC)
- ✅ Rate limiting par IP et utilisateur
- ✅ Validation des tokens JWT
- ✅ Gestion des sessions
- ✅ API REST complète avec Swagger

## 📋 Prérequis

- .NET 8 SDK
- SQL Server ou PostgreSQL
- Visual Studio 2022 ou VS Code

## 🔧 Installation

```bash
dotnet restore
dotnet ef database update
```

## 🏃 Démarrage

```bash
dotnet run
```

API disponible sur `http://localhost:5000`
Swagger UI : `http://localhost:5000/swagger`

## 📦 Technologies

- .NET 8
- Entity Framework Core
- OAuth2 / JWT
- SQL Server/PostgreSQL
- Swagger
