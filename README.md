# White Day - Backend API

This repository contains the full backend architecture for the **White Day** wedding planning platform. It is designed to handle all core business logic, user management, and service coordination.

## 🚀 Technical Stack
* **Framework:** .NET 10 (C# Web API)
* **ORM:** Dapper (Micro-ORM for high-performance SQL execution)
* **Database:** SQL Server
* **Architecture:** Repository Pattern with Dependency Injection

## 🛠️ Key Features
* **Full CRUD Support:** Complete endpoints for Users, Services, Bookings, Payments, and Reviews.
* **Complex Data Mapping:** Utilizes Dapper for efficient mapping of SQL relationships to C# models.
* **API Documentation:** Integrated Swagger UI for real-time endpoint testing and documentation.

## 📂 Project Structure
* `/Controllers`: API endpoints and request handling logic.
* `/Repositories`: Database access layer using Dapper.
* `/Models`: C# classes representing the SQL database schema.
* `/Database`: Contains the `white_day_final.sql` script to recreate the database.

## 🚦 How to Run
1. Clone the repository.
2. Run the `white_day_final.sql` script in your local SQL Server instance.
3. Update the `ConnectionStrings` in `appsettings.json` to match your local server.
4. Run the project in Visual Studio to access the Swagger UI at `/swagger`.
