# Portail de gestion des projets étudiants

Application web permettant aux étudiants de documenter et soumettre leurs projets, aux professeurs de les évaluer, et aux employeurs de consulter les portfolios validés.

---

## Table des matières

1. [Avancement](#avancement)
2. [Fonctionnalités](#fonctionnalités)
3. [Architecture](#architecture)
4. [Technologies utilisées](#technologies-utilisées)
5. [Structure du projet](#structure-du-projet)
6. [Installation](#installation)
7. [Exécution](#exécution)
8. [Tests](#tests)
9. [Feuille de route](#feuille-de-route)
10. [Contribuer](#contribuer)

---

## Avancement

La logique métier déjà réalisée se trouve dans la couche **Application** :
`ProjetsEtudiants/src/ProjetsEtudiants.Application`

| Module | Epic | Couche | Statut |
|---|---|---|---|
| Connexion et scénarios d'authentification | Transversal | Application | ✅ Fait |
| Évaluation académique (consultation, filtres, validation / refus) | Epic 2 | Application | ✅ Fait |
| Modification d'un projet | Epic 1 (US 1.3) | Application | ✅ Fait |
| Création d'un projet | Epic 1 (US 1.1) | — | 🔲 À faire |
| Ajout de contenus et liens (captures, GitHub, démo) | Epic 1 (US 1.2) | — | 🔲 À faire |
| Soumission pour évaluation | Epic 1 (US 1.4) | — | 🔲 À faire |
| Suivi « Mes projets » | Epic 1 (US 1.5) | — | 🔲 À faire |
| Profil étudiant | Epic 1 (US 1.6) | — | 🔲 À faire |
| Portfolio public, filtrage, URL publique | Epic 3 | — | 🔲 À faire |

---

## Fonctionnalités

### Epic 1 — Gestion des projets étudiant

- [x] Modifier un projet (selon son statut)
- [ ] Créer un projet (titre, description, technologies, dates)
- [ ] Ajouter captures d'écran, lien GitHub et démo en ligne
- [ ] Soumettre un projet (Brouillon → Soumis → En révision → Validé / Refusé)
- [ ] Consulter la liste de ses projets avec statuts et commentaires du professeur
- [ ] Gérer son profil (bio, photo, compétences)

### Epic 2 — Évaluation académique

- [x] Consulter les détails d'un projet
- [x] Filtrer les projets (par étudiant, par statut)
- [x] Valider ou refuser un projet avec commentaire

### Epic 3 — Portfolio public

- [ ] Page portfolio (bio, compétences, projets validés)
- [ ] Filtrer les portfolios (technologie, programme, année), tri et recherche
- [ ] Accès par URL publique

### Transversal

- [x] Connexion et gestion des rôles (étudiant, professeur, employeur)
- [ ] Notifications par courriel

---

## Architecture

Le projet suit les principes de la **Clean Architecture** : le code métier est au centre et ne dépend d'aucun détail technique (base de données, framework web, bibliothèques externes). Les dépendances pointent toujours **vers l'intérieur**.

```mermaid
flowchart LR
    Api["Api (présentation)"] --> Application
    Infrastructure --> Application
    Application --> Domain
```

| Couche | Rôle | Dépend de |
|---|---|---|
| **Domain** | Entités (Projet, Utilisateur, Statut...), règles métier, interfaces du domaine | Rien |
| **Application** | Cas d'utilisation (connexion, évaluation, modification de projet), DTO, validation, interfaces (dépôts, services externes) | Domain |
| **Infrastructure** | Implémentations techniques : EF Core, dépôts, authentification JWT, envoi de courriels, stockage de fichiers | Application, Domain |
| **Api** | Contrôleurs, configuration, injection de dépendances, Swagger | Application, Infrastructure |

**Principes appliqués**

- **Règle de dépendance** : `Domain` et `Application` ne référencent jamais `Infrastructure` ni `Api`.
- **Inversion de dépendance** : `Application` définit des interfaces (ex. `IProjetRepository`), `Infrastructure` les implémente.
- **Cas d'utilisation isolés** : chaque fonctionnalité est testable sans base de données ni serveur web.

---

## Technologies utilisées

| Couche | Technologie |
|---|---|
| Langage | C# 12 |
| Plateforme | .NET 8 |
| API | ASP.NET Core Web API |
| Accès aux données | Entity Framework Core |
| Base de données | SQL Server |
| Versionnement | Git / GitHub |
| Frontend *(prévu)* | React + Vite + Tailwind CSS |

---

## Structure du projet

```text
gestion-projet-etudiants/
└── ProjetsEtudiants/
    ├── src/
    │   ├── ProjetsEtudiants.Domain/          # Entités et règles métier
    │   ├── ProjetsEtudiants.Application/     # Cas d'utilisation (déjà développés)
    │   ├── ProjetsEtudiants.Infrastructure/  # EF Core, dépôts, JWT
    │   └── ProjetsEtudiants.Web/             # Contrôleurs et point d'entrée
    ├── tests/
    │   └── ProjetsEtudiants.Application.Tests/
    ├── docker-compose.yml
    └── ProjetsEtudiants.sln
```

---

## Installation

### Prérequis

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Git](https://git-scm.com/)

### Étapes

**1. Cloner le dépôt**

```bash
git clone https://github.com/souopy/gestion-projet-etudiants.git
cd gestion-projet-etudiants/ProjetsEtudiants
```

**2. Lancer la base de données**

**3. Configurer les secrets**

Les informations sensibles ne doivent pas être dans le dépôt. Utilise les *user secrets* de .NET :

```bash
cd src/ProjetsEtudiants.Web
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=ProjetsEtudiants;User Id=sa;Password=<mot_de_passe>;TrustServerCertificate=True"
dotnet user-secrets set "Jwt:Key" "<cle_secrete_d_au_moins_32_caracteres>"
cd ../..
```

**4. Restaurer les dépendances et compiler**

```bash
dotnet restore
dotnet build
```

**5. Appliquer les migrations**

Les migrations vivent dans `Infrastructure`, le projet de démarrage est `Api` :

```bash
dotnet tool install --global dotnet-ef   # une seule fois
dotnet ef database update --project src/ProjetsEtudiants.Infrastructure --startup-project src/ProjetsEtudiants.Web
```

---

## Exécution

```bash
dotnet run --project src/ProjetsEtudiants.Web
```

L'API démarre par défaut sur :

- `https://localhost:7001`
- Documentation Swagger : `https://localhost:7001/swagger`

Mode rechargement automatique pendant le développement :

```bash
dotnet watch run --project src/ProjetsEtudiants.Web
```


## Feuille de route

1. Terminer l'Epic 1 dans `Application` : création, ajout de contenus, soumission, suivi
2. Compléter `Infrastructure` et `Api` pour exposer tous les cas d'utilisation
3. Développer le frontend (React)
4. Construire le portfolio public (Epic 3)
5. Ajouter les notifications par courriel
6. Mettre en place l'intégration continue (GitHub Actions) et le déploiement

---

## Contribuer

1. Crée une branche : `git checkout -b feature/nom-de-la-fonctionnalite`
2. Respecte la règle de dépendance (voir [Architecture](#architecture))
3. Commit tes changements : `git commit -m "feat: description"`
4. Pousse la branche : `git push origin feature/nom-de-la-fonctionnalite`
5. Ouvre une Pull Request

---

## Auteur

**Yves - Jacob - Osmane - Eliakim - Emmanuel - Marck** — [GitHub](https://github.com/souopy)
