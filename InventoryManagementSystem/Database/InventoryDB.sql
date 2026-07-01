CREATE DATABASE InventoryDB;
GO
USE InventoryDB;
CREATE TABLE Categories(CategoryId INT IDENTITY PRIMARY KEY, CategoryName NVARCHAR(100));
INSERT INTO Categories(CategoryName) VALUES ('Electronics'),('Books'),('Groceries');
CREATE TABLE Products(ProductId INT IDENTITY PRIMARY KEY,ProductName NVARCHAR(100),Price DECIMAL(18,2),Quantity INT,CategoryId INT REFERENCES Categories(CategoryId));
