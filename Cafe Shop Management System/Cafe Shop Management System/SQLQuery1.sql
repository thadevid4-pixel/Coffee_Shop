 -- ប្រើប្រាស់ Database COFFEE របស់អ្នក
USE COFFEE;
GO

IF OBJECT_ID('users','U') IS NULL
CREATE TABLE users(
    id INT PRIMARY KEY IDENTITY(1,1),
    username VARCHAR(MAX) NULL,
    password VARCHAR(MAX) NULL,
    profile_image  VARCHAR(MAX) NULL,
    role  VARCHAR(MAX) NULL,
    status  VARCHAR(MAX) NULL,
    date_register DATE NULL
);

IF NOT EXISTS (SELECT 1 FROM users WHERE role = 'Admin')
INSERT INTO users(username, password, profile_image, role, status, date_register) 
VALUES('admin', 'admin123', '', 'Admin', 'active', '2026-09-13');

SELECT * FROM users;

IF OBJECT_ID('products','U') IS NULL
CREATE TABLE products(
id INT PRIMARY KEY IDENTITY(1,1),
prod_id VARCHAR (MAX) NULL,
prod_name VARCHAR(MAX) NULL,
prod_type VARCHAR(MAX) NULL,
prod_stock INT NULL,
prod_price FLOAT NULL,
prod_status VARCHAR(MAX) NULL,
prod_image VARCHAR(MAX) NULL,
date_insert DATE NULL,
date_update DATE NULL,
date_delete DATE NULL
);
-- SELECT * FROM users;
SELECT * FROM products;