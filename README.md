# Mémoire Job Portal

Ce projet est une plateforme de gestion d'offres d'emploi avec trois parties principales :
- **Backend ASP.NET Core** (API REST, MongoDB)
- **Frontend React+Vite** (Web)
- **Application mobile Expo/React Native**

## Fonctionnement des APIs

### Authentification
- `POST /api/auth/login`
   - Body : `{ "email": "user@mail.com", "password": "..." }`
   - Réponse : `{ "token": "...", "userId": "64f1a2b3c4d5e6f7a8b9c0d1" }`
- `POST /api/auth/register`
   - Body : `{ "email": "user@mail.com", "password": "...", "role": "candidat" }`
- `POST /api/auth/verify`
   - Body : `{ "email": "user@mail.com", "code": "123456" }`
- `POST /api/auth/twofactor`
   - Body : `{ "email": "user@mail.com", "code": "654321" }`

### Utilisateurs
- `GET /api/users/profile`
   - Header : `Authorization: Bearer <token>`
   - Réponse : `{ "id": "64f1a2b3c4d5e6f7a8b9c0d1", "nom": "John", "role": "candidat" }`
- `PUT /api/users/profile`
   - Body : `{ "nom": "John Doe", "profil": "Développeur" }`

### Offres d'emploi
- `GET /api/JobOffers`
   - Réponse : `[ { "id": "64f1a2b3c4d5e6f7a8b9c0d2", "titre": "Dev", ... }, ... ]`
- `GET /api/JobOffers/{id}`
   - Exemple : `/api/JobOffers/64f1a2b3c4d5e6f7a8b9c0d2`
- `POST /api/JobOffers`
   - Body : `{ "titre": "Dev", "description": "...", "company": "TechCorp", ... }`
   - Header : `Authorization: Bearer <token>`
- `PUT /api/JobOffers/{id}`
   - Body : `{ "titre": "Dev Senior", ... }`
- `DELETE /api/JobOffers/{id}`
- `GET /api/JobOffers/ministries`
- `GET /api/JobOffers/locations`
- `GET /api/JobOffers/recruiter/{recruiterId}`
   - Exemple : `/api/JobOffers/recruiter/64f1a2b3c4d5e6f7a8b9c0d3`

### Candidatures
- `POST /api/JobOffers/{id}/apply`
   - Body : `{ "cv": "base64...", "lettre": "base64..." }`
- `GET /api/applications/user/{userId}`
   - Exemple : `/api/applications/user/64f1a2b3c4d5e6f7a8b9c0d1`
- `GET /api/JobOffers/{id}/applications`
- `PUT /api/applications/{applicationId}/status`
   - Body : `{ "statut": "acceptée" }`

### Jobs sauvegardés
- `POST /api/JobOffers/{id}/save`
   - Body : `{ "notes": "Intéressant" }`
- `DELETE /api/JobOffers/{id}/save`
- `GET /api/jobs/saved`
   - Réponse : `[ { "jobId": "64f1a2b3c4d5e6f7a8b9c0d2", ... }, ... ]`

### Notifications & Messages
- `GET /api/notifications`
   - Réponse : `[ { "id": "...", "message": "..." }, ... ]`
- `GET /api/messages`
   - Réponse : `[ { "id": "...", "from": "...", "to": "...", "content": "..." }, ... ]`

## Fonctionnalités principales


## UML - Création d'une offre d'emploi par un recruteur

```mermaid
sequenceDiagram
   participant Recruteur
   participant Frontend
   participant AuthService
   participant JobOfferService
   participant Controller
   participant MongoDB

   Recruteur->>Frontend: Ouvre le formulaire "Créer une offre"
   Frontend->>Recruteur: Affiche le formulaire (champs: titre, description, etc.)
   Recruteur->>Frontend: Remplit et soumet le formulaire
   Frontend->>AuthService: Vérifie le token JWT (rôle = recruteur)
   AuthService-->>Frontend: Token valide
   Frontend->>Controller: POST /api/JobOffers (données + token)
   Controller->>AuthService: Vérifie l'authentification et le rôle
   AuthService-->>Controller: OK
   Controller->>JobOfferService: Valide et prépare les données
   JobOfferService->>MongoDB: Crée l'offre dans la base
   MongoDB-->>JobOfferService: Retourne l'offre créée
   JobOfferService-->>Controller: Offre créée (id, infos)
   Controller-->>Frontend: Réponse HTTP 201 + offre créée
   Frontend->>Recruteur: Affiche l'offre dans le dashboard
   Frontend->>JobOfferService: Rafraîchit la liste des offres
   JobOfferService->>MongoDB: Récupère toutes les offres du recruteur
   MongoDB-->>JobOfferService: Liste des offres
   JobOfferService-->>Frontend: Liste actualisée
   Frontend->>Recruteur: Affiche la nouvelle offre dans la liste
```

Ce diagramme de séquence détaille le processus de création d'une nouvelle offre d'emploi par un recruteur, illustrant les interactions entre les différentes composantes du système, du frontend au backend.

Le flux commence lorsque le **Recruteur** interagit avec l'interface utilisateur (**Frontend**).

1.  **Initiation par le Recruteur** : Le processus est déclenché lorsque le recruteur décide de créer une nouvelle offre et accède au formulaire dédié sur l'application web ou mobile.

2.  **Interaction avec le Frontend** : Le frontend affiche un formulaire demandant les informations nécessaires (titre, description, localisation, etc.). Une fois que le recruteur a rempli et soumis ce formulaire, le frontend prend le relais.

3.  **Validation Côté Client et Authentification** : Avant d'envoyer la requête au backend, le frontend effectue une première validation des données. Il s'assure également que le recruteur est bien authentifié en vérifiant la présence et la validité d'un token JWT. Cette étape est cruciale pour garantir que seul un utilisateur avec le rôle "recruteur" puisse accéder à cette fonctionnalité.

4.  **Appel à l'API Backend** : Une fois l'authentification confirmée côté client, le frontend envoie une requête `POST` à l'endpoint `/api/JobOffers` du **Controller** backend. Cette requête contient les données de l'offre et le token JWT dans les en-têtes pour l'autorisation.

5.  **Vérification et Logique Métier au Backend** :
    *   Le **Controller** reçoit la requête et délègue la vérification de l'authentification et des autorisations (rôle recruteur) à l'**AuthService**.
    *   Une fois l'autorisation validée, le Controller transmet les données au **JobOfferService**, qui est responsable de la logique métier. Ce service valide les données de manière plus approfondie (par exemple, vérifier que les champs obligatoires ne sont pas vides) et les prépare pour l'enregistrement.

6.  **Persistance des Données** : Le **JobOfferService** communique avec la base de données **MongoDB** pour y insérer un nouveau document représentant l'offre d'emploi.

7.  **Retour et Confirmation** :
    *   **MongoDB** confirme la création de l'enregistrement et retourne l'objet de l'offre nouvellement créée (avec son identifiant unique) au **JobOfferService**.
    *   Le service renvoie cet objet au **Controller**.
    *   Le **Controller** formule une réponse HTTP `201 Created` contenant les données de l'offre et la renvoie au **Frontend**.

8.  **Mise à Jour de l'Interface Utilisateur** : Le **Frontend** reçoit la confirmation et met à jour l'interface. Il peut afficher une notification de succès et, surtout, rafraîchir la liste des offres publiées par le recruteur pour y inclure la nouvelle. Ce rafraîchissement implique un nouvel appel à l'API pour récupérer la liste actualisée, garantissant que le **Recruteur** voit immédiatement le résultat de son action.

Ce processus complet assure la sécurité, la validation des données et une expérience utilisateur fluide, de la saisie initiale à la confirmation visuelle.
- Authentification sécurisée (JWT, 2FA)
- Gestion des rôles (candidat, recruteur)
- Création, modification, suppression d'offres (recruteur)
- Recherche, filtrage, sauvegarde d'offres (candidat)
- Postuler à une offre, suivi des candidatures
- Dashboard statistiques (recruteur, candidat)
- Notifications et messagerie

## Diagramme de Classes Simplifié

Ce diagramme de classes illustre les entités principales du système et leurs relations. Il met en évidence les modèles de données clés : `Candidat` et `Recruteur` comme utilisateurs principaux, et comment ils interagissent avec les entités `Offre d'emploi` et `Candidature`. Chaque classe montre ses attributs essentiels, donnant un aperçu de la structure de la base de données.

```
+-------------------+        +-------------------+
|     Candidat      |        |    Recruteur      |
+-------------------+        +-------------------+
| - id              |        | - id              |
| - nom             |        | - nom             |
| - email           |        | - email           |
| - profil          |        | - profil          |
| - candidatures[]  |        | - offres[]        |
| - jobsSauvegardés[]|       |                   |
+-------------------+        +-------------------+
   |                            |
   | postule à                  |
   v                            v
+-------------------+        +-------------------+
|   Candidature     |        |   Offre d'emploi  |
+-------------------+        +-------------------+
| - id              |        | - id              |
| - jobId           |        | - titre           |
| - userId          |        | - description     |
| - statut          |        | - recruteurId     |
| - date            |        | - localisation    |
+-------------------+        +-------------------+
```

## Démarrage rapide

- Backend : `cd backend && dotnet run`
- Frontend : `cd frontend && npm install && npm run dev`
- Mobile : `cd my-expo-app && npm install && npx expo start`

## Cas d'utilisation

### Descriptions des Acteurs

*   **Recruteur** : L'objectif principal du recruteur est de trouver des candidats qualifiés. Dans le système, il peut créer, publier et gérer des offres d'emploi. Il a la capacité de consulter la liste des candidats qui ont postulé à ses offres, d'examiner leurs profils et CV, et de mettre à jour le statut de leurs candidatures (par exemple, "Acceptée", "En attente", "Rejetée"). Le recruteur dispose également d'un tableau de bord pour suivre les statistiques de ses publications.

*   **Candidat** : L'objectif du candidat est de trouver un emploi qui correspond à ses compétences. Il peut parcourir, rechercher et filtrer les offres d'emploi disponibles sur la plateforme. Il peut consulter les détails d'une offre, la sauvegarder pour plus tard, et y postuler en soumettant son CV et d'autres informations requises. Le candidat peut également suivre l'état de ses candidatures et communiquer avec les recruteurs.

*   **Cas Global** : Le système fonctionne comme une plateforme de mise en relation entre les recruteurs et les candidats. Il gère des comptes utilisateurs avec des rôles distincts et des permissions spécifiques à chaque rôle. Les recruteurs publient des opportunités, et les candidats y répondent. La plateforme centralise le processus de recrutement en gérant les offres, les candidatures, les profils utilisateurs et la communication, créant ainsi un écosystème unifié pour l'embauche.

### Diagramme de cas d'utilisation - Recruteur

```plantuml
@startuml
left to right direction
actor Recruteur

rectangle "Frontend (Web/Mobile)" {
  usecase "Gérer son profil" as UC1
  usecase "Créer une offre d'emploi" as UC2
  usecase "Modifier une offre" as UC3
  usecase "Supprimer une offre" as UC4
  usecase "Voir ses offres publiées" as UC5
  usecase "Consulter les candidatures" as UC6
  usecase "Changer le statut d'une candidature" as UC7
  usecase "Voir le dashboard" as UC8
}

rectangle "Backend API" {
  usecase "PUT /api/users/profile" as API1
  usecase "POST /api/JobOffers" as API2
  usecase "PUT /api/JobOffers/{id}" as API3
  usecase "DELETE /api/JobOffers/{id}" as API4
  usecase "GET /api/JobOffers/recruiter/{id}" as API5
  usecase "GET /api/JobOffers/{id}/applications" as API6
  usecase "PUT /api/applications/{id}/status" as API7
  usecase "GET /api/stats/recruiter" as API8
}

Recruteur -- UC1
Recruteur -- UC2
Recruteur -- UC3
Recruteur -- UC4
Recruteur -- UC5
Recruteur -- UC6
Recruteur -- UC7
Recruteur -- UC8

UC1 ..> API1 : <<appelle>>
UC2 ..> API2 : <<appelle>>
UC3 ..> API3 : <<appelle>>
UC4 ..> API4 : <<appelle>>
UC5 ..> API5 : <<appelle>>
UC6 ..> API6 : <<appelle>>
UC7 ..> API7 : <<appelle>>
UC8 ..> API8 : <<appelle>>
@enduml
```

### Diagramme de cas d'utilisation - Candidat

```plantuml
@startuml
left to right direction
actor Candidat

rectangle "Frontend (Web/Mobile)" {
  usecase "Gérer son profil" as UC1
  usecase "Rechercher des offres" as UC2
  usecase "Consulter une offre" as UC3
  usecase "Sauvegarder une offre" as UC4
  usecase "Voir ses offres sauvegardées" as UC5
  usecase "Postuler à une offre" as UC6
  usecase "Suivre ses candidatures" as UC7
}

rectangle "Backend API" {
  usecase "PUT /api/users/profile" as API1
  usecase "GET /api/JobOffers" as API2
  usecase "GET /api/JobOffers/{id}" as API3
  usecase "POST /api/JobOffers/{id}/save" as API4
  usecase "GET /api/jobs/saved" as API5
  usecase "POST /api/JobOffers/{id}/apply" as API6
  usecase "GET /api/applications/user/{id}" as API7
}

Candidat -- UC1
Candidat -- UC2
Candidat -- UC3
Candidat -- UC4
Candidat -- UC5
Candidat -- UC6
Candidat -- UC7

UC1 ..> API1 : <<appelle>>
UC2 ..> API2 : <<appelle>>
UC3 ..> API3 : <<appellee>>
UC4 ..> API4 : <<appelle>>
UC5 ..> API5 : <<appelle>>
UC6 ..> API6 : <<appelle>>
UC7 ..> API7 : <<appelle>>
@enduml
```

---
Pour toute question, voir le code source ou demander à l'auteur.
# AI Agent Instructions for Memoire Project

## Project Architecture

This is a full-stack job application platform with the following major components:

### Backend (.NET Core 8.0 + MongoDB)
- RESTful API built with ASP.NET Core
- MongoDB for data persistence
- JWT-based authentication with 2FA support
- File handling for user profiles and job-related documents
- Services layer for business logic separation

Key services:
- `AuthService`: Handles authentication, registration, and 2FA
- `JobOfferService`: Manages job postings and related operations
- `ApplicationService`: Handles job applications
- `UserService`: User profile management
- `NotificationService`: Real-time notifications

### Frontend (React + Vite)
- Modern React application using functional components and hooks
- Role-based routing (Admin, Recruiter, Candidate)
- Form-heavy interfaces with multi-step workflows
- Real-time notifications and messaging

## Development Workflows

### Backend Development
1. MongoDB connection settings in `backend/appsettings.json`
2. Services follow Repository pattern - new features should be implemented in appropriate service classes
3. DTOs in `backend/DTOs` handle data transfer between layers
4. Controllers use dependency injection for services

### Frontend Development
1. Components are organized by feature in `frontend/src/components`
2. Pages represent full routes in `frontend/src/pages`
3. Authentication state managed through `useAuth` hook
4. Form handling uses multi-step pattern (see `FormSteps` component)

## Key Patterns

### Authentication Flow
- JWT tokens with refresh token mechanism
- Two-factor authentication support
- Role-based access control (Admin, Recruiter, Candidate)

### Data Models
- MongoDB models in `backend/Models`
- DTOs for API communication in `backend/DTOs`
- Frontend state management using React Context

### Error Handling
- Global exception filter in backend (`GlobalExceptionFilter`)
- Frontend toast notifications for user feedback

## Integration Points
- Backend API endpoints in `Controllers/`
- Frontend API services in `frontend/src/services/`
- File uploads handled through `wwwroot/uploads/`

## Development Commands
Backend:
```bash
cd backend
dotnet run
```

Frontend:
```bash
cd frontend
npm install
npm run dev
```

## Common Workflows
1. Adding new API endpoint:
   - Create DTO if needed in `backend/DTOs`
   - Implement service method in appropriate service
   - Add controller endpoint
   - Create corresponding frontend service method

2. Adding new feature:
   - Consider authentication requirements
   - Update models if needed
   - Implement backend service + controller
   - Create frontend components + wire up routing
