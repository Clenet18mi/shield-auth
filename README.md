# Shield-Auth

Serveur d'authentification sécurisé développé avec .NET 8.

## 🚀 Démarrage Rapide (Docker)

```bash
# Démarrer tous les services
docker-compose up -d

# Les migrations EF Core s'exécutent automatiquement

# Accéder à l'API
# http://localhost:5000
# Documentation Swagger: http://localhost:5000/swagger
```

## 📋 Prérequis

- Docker & Docker Compose

## 🔧 Commandes Utiles

```bash
# Voir les logs
docker-compose logs -f app

# Arrêter les services
docker-compose down

# Redémarrer
docker-compose restart

# Reconstruire l'image
docker-compose build --no-cache
docker-compose up -d
```

## 📦 Technologies

- .NET 8
- SQL Server 2022
- Entity Framework Core
- OAuth2 / JWT
- Swagger

## 🌐 Ports

- API : http://localhost:5000
- Swagger : http://localhost:5000/swagger
- SQL Server : localhost:1433
