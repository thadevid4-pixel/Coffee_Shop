# ☕ Coffee Shop Management System

A Windows desktop point-of-sale and management app for a coffee shop, built with **C# Windows Forms** and **SQL Server LocalDB**.

## Features

### Sales (Admin and Cashier)
- Product menu with name search
- Order cart: add, remove and clear items
- Customer selection (walk-in or registered)
- Percentage discount and automatic change calculation
- Stock is reduced on payment, inside a database transaction
- Printable receipt with shop logo
- Low-stock warnings

*The ordering screen is in the Cashier portal.*

### Management (Admin)
- Dashboard: active cashiers, customers, today's and total income
- Users: add, update and delete Admin and Cashier accounts
- Products: add, update and delete, with images
- Customers (also available to Cashiers) and Suppliers, with product–supplier linking

### Reports (Admin)
- Sales, daily, monthly and product reports with a sales chart
- Order history and order cancellation (restores stock)
- Expense tracking and net total (sales minus expenses)
- Export to PDF and CSV (opens in Excel)
- Database backup

### Security
- Passwords hashed with PBKDF2 (SHA-256, salted)
- Role-based portals; no public self-registration
- 5-minute lockout after 5 failed logins (resets when the app restarts)
- Default password must be changed at first login
- Admins cannot delete, demote or deactivate their own account

## Tech Stack
- C#, .NET Framework 4.7.2, Windows Forms
- SQL Server Express LocalDB, ADO.NET

## Getting Started

### Requirements
- Windows 10 or 11
- Visual Studio with the **.NET desktop development** workload
- SQL Server Express LocalDB
- SQL Server Management Studio (SSMS), for first-time database setup

### Setup
1. Clone the repository and open `Cafe Shop Management System.slnx`.
2. In SSMS, connect to `(LocalDB)\MSSQLLocalDB` and create the database inside the project folder (the folder containing the `.csproj`). Change the paths to match your computer:
   ```sql
   CREATE DATABASE COFFEE
   ON (NAME = Coffee, FILENAME = 'C:\path\to\project\Coffee.mdf')
   LOG ON (NAME = Coffee_log, FILENAME = 'C:\path\to\project\Coffee_log.ldf');
   ```
3. Run `SQLQuery1.sql`, then detach the database (right-click **COFFEE** → Tasks → Detach) so the app can attach it.
4. Build and run in Visual Studio. The app creates and upgrades the remaining tables automatically.

### First Login
Username `admin`, password `admin123`. You will be asked to change the password.

## Author
*Your name here* Tha devid
