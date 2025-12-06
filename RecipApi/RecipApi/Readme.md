README – Recipe Management System (Clean Architecture + .NET 8)
Overview

This project is a simplified implementation of a Recipe Management System designed using Clean Architecture principles and implemented with .NET 8.
It includes:

Recipe API (GET/POST)

Basic domain models

In-memory repository

Simplified CQRS (Query + Command Handlers)

Layered Clean Architecture structure

هدف پروژه ارائه‌ی یک نمونه‌ی تمیز و قابل توسعه است، با تمرکز بر تفکیک مسئولیت‌ها، سادگی و قابلیت تست‌پذیری.
******************Architecture – Clean Architecture  :****************************************************************************************

src/
 ├── Core (Domain)
 ├── Application (CQRS + Business Logic)
 ├── Infrastructure (Repositories)
 └── Api (Web API)
 *********************************************************************************************************
 1. Core

شامل مدل‌ها و موجودیت‌های دامنه

فاقد هرگونه وابستگی به لایه‌های دیگر

2. Application

Contains CQRS:

Queries

Commands

Handlers

Interfaces for repositories

3. Infrastructure

Implements repository interfaces

In-memory implementation

قابل تعویض با EF Core / SQL Server

4. API

Minimal API (.NET 8)

Dependency Injection

Endpoints:

GET /recipes

POST /recipes
************Database Design (Conceptual)  :************************************************
Users
| Column            | Type     |
| ----------------- | -------- |
| Id (PK)           | int      |             
| Name              | nvarchar |
| DietaryPreference | nvarchar |
| HealthGoal        | nvarchar |
Recipes
| Column   | Type     |
| -------- | -------- |
| Id (PK)  | int      |
| Title    | nvarchar |
| Calories | int      |
| Protein  | float    |
| Carbs    | float    |
| Fat      | float    |

UserRecipeInteractions
| Column        | Type     |
| ------------- | -------- |
| Id (PK)       | int      |
| UserId (FK)   | int      |
| RecipeId (FK) | int      |
| IsLiked       | bit      |
| Description   | nvarchar |
| SavedAt       | datetime |
*********How to Run :*****************************************
 
1. Clone  == > git clone <your-repo-url>
cd recipe-clean-arch
2. Run API  == > cd src/Api
dotnet run
3. Test Endpoints  = > GET http://localhost:5000/recipes
POST http://localhost:5000/recipes
Content-Type: application/json

{
  "title": "Chicken Salad"
}
********CQRS Implementation********************************************************

Query

GetRecipesQuery
Handled by: GetRecipesQueryHandler

Command

UpdateUserPreferencesCommand
Handled by: UpdateUserPreferencesHandler

DI injects handlers and repositories through the API layer.
********Future Improvements**************************************************
Replace in-memory repository with EF Core + SQL Server

Add authentication (JWT)

Add Recommendation Engine service (microservice)

Add Scalability

Implement MediatR properly

Add unit tests
  *Folder Structure**********************************************************************************
  src/
 ├── Core/
 │    └── Models/
 ├── Application/
 │    ├── Commands/
 │    └── Queries/
 ├── Infrastructure/
 │    └── Repositories/
 └── Api/
      ├── Program.cs
      └── appsettings.json
