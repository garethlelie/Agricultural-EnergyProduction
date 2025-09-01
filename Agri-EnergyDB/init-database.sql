-- Switch to the 'master' database to perform high-level operations like database creation
USE master;
GO

-- Create the 'AgriEnergy' database if it doesn't already exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AgriEnergy')
BEGIN
	CREATE DATABASE AgriEnergy;
END
GO

-- Switch context to the newly created or existing 'AgriEnergy' database
USE AgriEnergy;
GO

-- =========================
-- Create Farmers Table
-- =========================
CREATE TABLE Farmers (
	FarmerID INT PRIMARY KEY IDENTITY (1,1),               -- Auto-incrementing primary key
	FarmerName VARCHAR(50) NOT NULL,                       -- Farmer's first name
	FarmerLastName VARCHAR(50) NOT NULL,                   -- Farmer's last name
	FarmerAge INT NOT NULL,                                -- Farmer's age
	FarmerEmail VARCHAR(50) NOT NULL,                      -- Farmer's email address
	FarmerAddress VARCHAR(50) NOT NULL,                    -- Farmer's physical address
	FarmerUsername VARCHAR(50) NOT NULL UNIQUE,            -- Unique username for login
	FarmerPassword VARCHAR(50) NOT NULL                    -- Password (should be hashed in production)
);
GO

-- Insert sample data into Farmers table
INSERT INTO Farmers (FarmerName, FarmerLastName, FarmerAge, FarmerEmail, FarmerAddress, FarmerUsername, FarmerPassword)
VALUES
('Zenen', 'Smith', 30, 'zman123@.com', '21 Neville Rd', 'Zedo', 'Zeetoman'),
('Quun', 'Bumso', 15, 'quunb195@gmail.com', '25 Govan Mbeki', 'Qman', 'AlsoQman'),
('Dukkie', 'Nefas', 91, 'neefasdukkie@gmail.com', '777 Clear Road Beetle', 'PookieDukkie', 'Dukstir');
GO

-- =========================
-- Create Employees Table
-- =========================
CREATE TABLE Employees (
	EmployeeID INT PRIMARY KEY IDENTITY (1,1),             -- Auto-incrementing primary key
	EmployeeName VARCHAR(50) NOT NULL,                     -- Employee's first name
	EmployeeLastName VARCHAR(50) NOT NULL,                 -- Employee's last name
	EmployeeAge INT NOT NULL,                              -- Employee's age
	EmployeeEmail VARCHAR(50) NOT NULL,                    -- Employee's email address
	EmployeeUsername VARCHAR(50) NOT NULL,                 -- Username for login
	EmployeePassword VARCHAR(50) NOT NULL                  -- Password (should be hashed in production)
);
GO

-- Insert sample data into Employees table
INSERT INTO Employees (EmployeeName, EmployeeLastName, EmployeeAge, EmployeeEmail, EmployeeUsername, EmployeePassword)
VALUES
('Jessica', 'Ngwenya', 41, 'jessica.ngwenya@gmail.com', 'jessNgw', 'Jes$41Secure'),
('Thabo', 'Mokoena', 37, 'thabo.mokoena@yahoo.com', 'thaboMo', 'Mokoena_2025!'),
('Maria', 'Fernandez', 33, 'maria.fernandez@hotmail.com', 'mfernandez', 'M@riF33pass');
GO

-- =========================
-- Create Products Table
-- =========================
CREATE TABLE Products (
	ProductID INT PRIMARY KEY IDENTITY (1,1),              -- Auto-incrementing product ID
	FarmerID INT NOT NULL,                                 -- Foreign key linking to Farmers table
	ProductName VARCHAR(50) NOT NULL,                      -- Name of the product
	ProductCategory VARCHAR(50) NOT NULL,                  -- Product type/category
	ProductDate DATE NOT NULL,                             -- Date when the product was added
	FOREIGN KEY (FarmerID) REFERENCES Farmers(FarmerID)    -- Foreign key constraint
);
GO

-- Insert sample data into Products table linked to FarmerID 1, 2, and 3
INSERT INTO Products (FarmerID, ProductName, ProductCategory, ProductDate)
VALUES
(1, 'Cherry Tomatoes', 'Vegetables', '2025-04-30'),
(2, 'Hard Red Winter Wheat', 'Grains', '2025-04-25'),
(3, 'Granny Smith Apples', 'Fruits', '2025-05-03'),
(3, 'Ford Ranger', 'Vehicle', '2025-05-07');
GO
