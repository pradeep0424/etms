# ETMS – Enterprise Task Management System

## 📌 Project Overview

ETMS (Enterprise Task Management System) is a modern, enterprise-ready web application designed to manage, assign, track, and audit tasks within an organization.  
It is built using Clean Architecture principles to ensure scalability, maintainability, and testability.

---

## 🧾 High-Level Technology & Implementation Overview

| Item 			| Details 		
|---------------|--------------------------------------
| Architecture  | Clean Architecture 
| Frontend      | Angular 21 + Angular Material 
| Backend       | ASP.NET Core Web API (.NET 10) 
| ORM           | Entity Framework Core 10 (Code-First Approach) 
| Database      | Microsoft SQL Server 2025 / Azure SQL 
| Authentication| JWT-based login 
| Authorization | Role-based (Admin, Manager, User) 
| Caching       | In-memory API caching 
| Source Code   | https://github.com/pradeep0424/etms 

---

## 🎯 Purpose & Features

- Centralized task management system
- Role-based access control
- Secure authentication using JWT
- Task assignment and tracking
- Task audit and history tracking
- Optimized performance using API-level caching

---

## 🏗 Architecture Overview

The application follows Clean Architecture, separating responsibilities across multiple layers.

### Architecture Layers

- Presentation Layer
  - Angular 21 frontend
  - Angular Material UI components

- API Layer
  - ASP.NET Core Web API
  - Controllers, filters, middleware

- Application Layer
  - Business logic
  - Use cases
  - DTOs and validation

- Domain Layer
  - Core entities
  - Business rules
  - Domain models

- Infrastructure Layer
  - Entity Framework Core
  - Database access
  - External integrations

---

## 🔐 Security

### Authentication
- JWT (JSON Web Token) based authentication
- Secure login and token validation

### Authorization
Role-based authorization:
- Admin
  - Full system access
- Manager
  - Assign and manage tasks
- User
  - View and update assigned tasks only

Authorization is enforced using:
- ASP.NET Core authorization policies
- Role-based claims

---

## ⚡ Caching Strategy

- In-memory caching implemented at API level
- Used for:
  - Lookup data
  - Frequently accessed APIs
- Benefits:
  - Reduced database load
  - Faster API response times

---

## 📂 Project Folder Structure

- frontend → Angular app
- backend → .NET APIs

## 🚀 Setup Instructions

### Frontend (Angular)

cd frontend
npm install
npm start

UI will be available at: http://localhost:4200

### 🔹 Backend (ASP.NET Core Web API)

cd backend
dotnet restore
dotnet run

API will be available at: https://localhost:5101


## 👤 Author

Pradeep Pandhiri
Full-Stack Developer – Angular & ASP.NET Core


