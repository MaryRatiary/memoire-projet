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
