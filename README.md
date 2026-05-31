# Account Management System

## Project Description

This project is a web-based Account Management System developed for the Web Project Skills Assessment.

The system allows users to manage persons, accounts, and transactions. It includes login functionality, person management, account management, transaction management, validation rules, and SQL Server database integration.

The application uses an Angular frontend and an ASP.NET Core Web API backend.

---

## Technologies Used

- Angular
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server / SQL Server Express
- Bootstrap
- HTML
- CSS
- TypeScript
- C#

---

## Main Features

- Login page
- Home, About, and Contact pages
- Persons list page
- Search persons by ID Number, Surname, or Account Number
- Create, edit, and delete persons
- Prevent duplicate ID Numbers
- Create and edit accounts
- Prevent duplicate account numbers
- Add debit and credit transactions
- Prevent future transaction dates
- Prevent zero transaction amounts
- Automatically update account balances after transactions
- Display validation and error messages
- Styled responsive user interface

---

## Project Structure

```text
AccountManagementProject
│
├── AccountManagementAPI
│   └── ASP.NET Core Web API backend
│
├── account-management-ui
│   └── Angular frontend
│
├── .gitignore
│
└── README.md
```

---

## Login Details

Use the following login details to access the Persons section:

```text
Username: admin
Password: admin123
```

---

## Database Setup

This project uses SQL Server / SQL Server Express.

The database connection string can be found in the API project inside:

```text
AccountManagementAPI/appsettings.json
```

Example connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=AccountManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Before running the application, make sure SQL Server Express is installed and running.

To create the database using Entity Framework migrations:

1. Open the API project in Visual Studio.
2. Open Package Manager Console.
3. Run the following command:

```powershell
Update-Database
```

This will create the database and required tables.

---

## How to Run the Project

This application has two parts:

1. ASP.NET Core Web API backend
2. Angular frontend

Both must be running at the same time.

---

## Step 1: Run the API

Open a terminal in the API folder:

```bash
cd AccountManagementAPI
dotnet run
```

The API should run on:

```text
https://localhost:7097
```

You can also test the API using Swagger:

```text
https://localhost:7097/swagger
```

---

## Step 2: Run the Angular Frontend

Open another terminal in the Angular folder:

```bash
cd account-management-ui
npm install
ng serve
```

The Angular application should run on:

```text
http://localhost:4200
```

Open the browser and go to:

```text
http://localhost:4200
```

---

## Important Notes

- The API must be running before using the Angular application.
- The Angular app communicates with the API at `https://localhost:7097`.
- If the API port changes, update the API URLs inside the Angular service files.
- If Angular packages are missing, run `npm install` inside the Angular folder.
- The `node_modules`, `bin`, `obj`, and `.vs` folders are not included in GitHub because they are ignored by `.gitignore`.
- SQL Server / SQL Server Express must be installed before running the database.

---

## Contact

Developer: Kavir Bermal

Email: kavirbermal2003@gmail.com