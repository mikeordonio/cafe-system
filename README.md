Cafe Management System

A desktop-based Point of Sale (POS) and Cafe Management System built using C# Windows Forms (.NET Framework) and a local SQL Server Database (.mdf) in Microsoft Visual Studio 2022.

Features

Based on the project structure, this application supports the following core functionalities:

Authentication (Form1.cs): Secure login portal for staff/administrators, with quick access to Guest Ordering.

User Order Processing (UserOrder.cs): Allows logged-in staff/cashiers to take customer orders, select items, calculate totals, and generate bills.

Guest Ordering (GuestOrder.cs): A streamlined interface allowing walk-in guests to place orders directly without requiring a staff login.

Menu & Inventory Management (Items.cs): Add, update, delete, and categorize cafe menu items (e.g., beverages, pastries, meals) and set their prices.

User/Staff Management (Users.cs): Manage staff accounts, credentials, and access roles.

Order History & Reporting (ViewOrders.cs): View past transactions, track sales, and review order details.

Technologies Used

IDE: Microsoft Visual Studio 2022

Language: C#

Framework: .NET Framework (Windows Forms)

Database: Microsoft SQL Server LocalDB (CafeCafe1.mdf)

Data Access: ADO.NET / Typed DataSets (CafeCafeDataSet.xsd)

Project Structure

cafe/
├── Properties/              # Project assembly info and settings
├── References/              # .NET Framework libraries and dependencies
├── App.config               # Application configuration and database connection strings
├── CafeCafe1.mdf            # Local SQL Server database file
├── CafeCafeDataSet.xsd      # Strongly-typed dataset schema for database interaction
├── Form1.cs                 # Main entry / Login screen
├── GuestOrder.cs            # Self-service / Guest ordering interface
├── Items.cs                 # Menu items CRUD management form
├── Program.cs               # Application entry point
├── README.md                # Project documentation
├── UserOrder.cs             # Staff/Cashier order processing form
├── Users.cs                 # Staff/User account management form
└── ViewOrders.cs            # Transaction and order history viewer


Getting Started

Prerequisites

Visual Studio 2022 with the .NET desktop development workload installed.

SQL Server Express LocalDB (typically installed automatically with Visual Studio's desktop/data workloads).

Installation & Setup

Clone or Download the repository to your local machine.

Open the Solution: Double-click the cafe.sln file to open it in Visual Studio 2022.

Verify Database Connection:

In Solution Explorer, double-click CafeCafe1.mdf to ensure it opens cleanly in the Server Explorer (if there is a red icon on CafeCafe1.mdf, right-click and select Refresh or verify your LocalDB instance is running).

Check App.config to ensure the connection string points correctly to |DataDirectory|\CafeCafe1.mdf.

Build the Project: Press Ctrl + Shift + B or go to Build > Build Solution to restore references and compile the code.

Run the Application: Press F5 or click the Start button in the Visual Studio toolbar.

Usage

Launch the application (Form1).

For Staff/Admin: Log in using valid credentials stored in the database. From there, navigate between taking orders (UserOrder), managing menu items (Items), managing staff (Users), or viewing sales history (ViewOrders).

For Guests: Click the guest option on the login screen to launch GuestOrder and place an order directly.

Contributing

Contributions, issues, and feature requests are welcome. Feel free to fork the repository and submit a pull request.

License

This project is open-source and available for educational and personal use.
