# Agri-Energy Production 

A web application that connects farmers with sustainable energy production, allowing farmers to register their agricultural products while providing employees with management capabilities.

## Overview

The Agri-Energy Production Platform is a dual-interface system designed for:

1. **Farmers**: Register and manage agricultural products that contribute to renewable energy
2. **Employees**: Oversee farmers, products, and monitor energy production metrics

The application consists of an ASP.NET Core Web API backend for data management and an ASP.NET Core MVC frontend for user interaction.

## Technology Stack

- **Backend**: ASP.NET Core Web API (.NET 6.0)
- **Frontend**: ASP.NET Core MVC (.NET 6.0)
- **Database**: SQL Server
- **Authentication**: Cookie-based authentication
- **UI Framework**: Bootstrap 5

## Project Structure

The solution contains two projects:

1. **Agri-EnergyAPI**: RESTful API service that handles data operations
2. **Agri-EnergyMVC**: MVC application that provides the user interface

## Prerequisites

- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express edition is fine for testing)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) or [Visual Studio Code](https://code.visualstudio.com/)

## Getting Started

### Database Setup

1. Open SQL Server Management Studio
2. Create a new database named `AgriEnergyDB`
3. Note your SQL Server connection string for the next step

### API Setup

1. Open the solution in Visual Studio
2. In the `Agri-EnergyAPI` project, locate the `appsettings.json` file
3. Update the connection string to match your SQL Server:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=AgriEnergyDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

4. In the Package Manager Console, ensure the `Agri-EnergyAPI` project is selected, then run:

```
Add-Migration InitialCreate
Update-Database
```

5. Right-click on the `Agri-EnergyAPI` project and select "Set as Startup Project"
6. Press F5 to run the API project - it should launch at `http://localhost:8080`

### MVC Setup

1. In the `Agri-EnergyMVC` project, locate the service classes in the `Services` folder
2. Ensure the API base URL is set correctly in each service (by default, it's `http://api-agrienergy-service:8080` or `http://localhost:8080`)
3. Right-click on the `Agri-EnergyMVC` project and select "Set as Startup Project"
4. Press F5 to run the MVC project

### Running Both Projects Simultaneously

1. Right-click on the solution in Solution Explorer
2. Select "Properties"
3. Under "Startup Project," select "Multiple startup projects"
4. Set both projects to "Start"
5. Click "Apply" and "OK"
6. Press F5 to run both projects

## Features

### Authentication

- Login functionality with role-based access
- Protected routes for authenticated users
- Role-specific user interfaces

### Farmer Features

- Personalized dashboard with sustainability metrics
- Add, edit, and delete agricultural products
- View personal contribution to energy production

### Employee Features

- System overview dashboard with key metrics
- Manage farmers (add, edit, delete)
- View all products across the system
- Filter products by category, date range, or farmer

## Test Credentials

### Farmer Login

- **Username**: johndoe
- **Password**: secure123

### Employee Login

(saved into the database)
- **Username**: employee1
- **Password**: secure123

## API Endpoints

### Farmer API

- `GET /api/Farmer` - Get all farmers
- `GET /api/Farmer/{id}` - Get a specific farmer
- `POST /api/Farmer` - Create a new farmer
- `PUT /api/Farmer/{id}` - Update a farmer
- `DELETE /api/Farmer/{id}` - Delete a farmer

### Product API

- `GET /api/Product` - Get all products
- `GET /api/Product/{id}` - Get a specific product
- `POST /api/Product` - Create a new product
- `PUT /api/Product/{id}` - Update a product
- `DELETE /api/Product/{id}` - Delete a product

### Employee API

- `GET /api/Employee` - Get all employees
- `GET /api/Employee/{id}` - Get a specific employee
- `POST /api/Employee` - Create a new employee
- `PUT /api/Employee/{id}` - Update an employee
- `DELETE /api/Employee/{id}` - Delete an employee

## Screenshots

![Login Screen](screenshots/login.png)
![Farmer Dashboard](screenshots/farmer-dashboard.png)
![Employee Dashboard](screenshots/employee-dashboard.png)
![Product Management](screenshots/product-management.png)

## Development Notes

### Adding a New Entity

1. Create the model class in the `Agri-EnergyAPI.Model` namespace
2. Add a DbSet to the `AgriEnergyDBContext` class
3. Create a controller in the `Agri-EnergyAPI.Controllers` namespace
4. Add the corresponding service in the MVC project's `Services` folder
5. Create the necessary views and controllers in the MVC project

### Authentication Flow

1. User credentials are validated against the database
2. Upon successful validation, a claims-based identity is created
3. Authentication cookie is issued to maintain the user's session
4. Role-based authorization controls access to different parts of the application

## Troubleshooting

### API Connection Issues

If the MVC application cannot connect to the API:

1. Ensure the API project is running
2. Check the URL in the service classes
3. Verify there are no firewall or network issues
4. Check for CORS configuration if running on different domains

### Database Issues

If you encounter database-related errors:

1. Verify your connection string
2. Ensure SQL Server is running
3. Check that the migrations have been applied correctly
4. Verify the appropriate tables have been created

## License

[MIT License](LICENSE)


## Acknowledgements
- Microsoft for ASP.NET Core
