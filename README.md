# Fakturovator

Invoices. Simply.

## Project Structure

```
Fakturovator/
├── backend/
│   ├── Fakturovator.API/              # Main API project
│   │   ├── Controllers/               # API controllers (Auth, Companies, Clients, Invoices)
│   │   ├── Data/                      # DbContext & EF Core configuration
│   │   │   └── DTOs/                  # Data Transfer Objects
│   │   ├── Migrations/                # EF Core Code-First migrations
│   │   ├── Models/                    # Domain entities
│   │   ├── AuthorizedControllerBase.cs # Base class with auth helpers
│   │   ├── appsettings.json           # Configuration
│   │   └── Program.cs                 # App bootstrap & DI configuration
│   └── Fakturovator.API.Tests/        # Unit tests (41 tests)
├── frontend/
│   ├── src/
│   │   ├── api/                       # Axios client with auth interceptors
│   │   ├── components/                # Reusable UI components
│   │   │   ├── ConfirmDialog.tsx      # Delete confirmation dialog
│   │   │   ├── CrudDialog.tsx         # Generic CRUD dialog form
│   │   │   ├── CrudTable.tsx          # Generic data table
│   │   │   ├── InvoiceForm.tsx        # Invoice creation/editing form
│   │   │   ├── ProtectedRoute.tsx     # Auth-protected route wrapper
│   │   │   └── ...
│   │   ├── context/                   # React Context providers
│   │   │   ├── AuthContext.tsx        # Authentication state & methods
│   │   │   └── NotificationContext.tsx # Toast notifications
│   │   ├── layout/                    # Layout components
│   │   │   ├── Header.jsx             # Navigation header with logout
│   │   │   ├── Footer.jsx             # Page footer
│   │   │   └── Layout.jsx             # Main layout wrapper
│   │   ├── pages/                      # Page components
│   │   │   ├── LoginPage.tsx          # Login form
│   │   │   ├── RegisterPage.tsx       # Registration form
│   │   │   ├── CompaniesPage.tsx       # Company management
│   │   │   ├── ClientsPage.tsx         # Client management
│   │   │   ├── InvoicesPage.tsx        # Invoice management
│   │   │   └── SettingsPage.jsx        # Settings page
│   │   ├── theme/                      # Theme configuration
│   │   │   └── colors.js              # Color palette
│   │   ├── types/                      # TypeScript type definitions
│   │   │   └── index.ts               # All entity types
│   │   ├── test/                       # Test setup
│   │   │   └── setup.ts
│   │   ├── App.tsx                     # Main application component
│   │   └── index.tsx                   # App entry with providers
│   ├── package.json
│   ├── tsconfig.json                   # TypeScript configuration
│   └── vitest.config.ts                # Test configuration
└── Fakturovator.sln                   # Solution file
```

## Current Features

### Backend (.NET 8)

- **Entity Framework Core** - PostgreSQL with Code-First migrations
- **JWT Authentication** - Secure httpOnly cookie-based auth (no localStorage/XSS risk)
  - Token stored in httpOnly cookie - never accessible to JavaScript
  - Every request automatically includes the cookie (browser handles this)
  - `/api/auth/register` - User registration
  - `/api/auth/login` - User login
  - `/api/auth/logout` - User logout
  - `/api/auth/refresh` - Token refresh (automatic on 401)
  - `/api/auth/me` - Get current user
- **Companies API** - Full CRUD for company (supplier) management
- **Clients API** - Full CRUD for client (customer) management
- **Invoices API** - Full CRUD with line items and calculations
- **Invoice Calculations** - Automatic subtotal, VAT, total, and due amount
- **User Data Isolation** - Each user sees only their own data
- **CORS** - Configured for local development
- **Swagger/OpenAPI** - Auto-generated API docs
- **Unit Tests** - 41 tests for all controllers

### Frontend (React 18 + TypeScript)

- **TypeScript** - Full type safety
- **Fetch API** - Native HTTP client with auto-refresh on 401
- **Material-UI** - Professional component library
- **Authentication Flow** - Login/Register pages, protected routes
- **Token Storage** - httpOnly cookies (server-side, secure from XSS)
- **Token Flow** - Cookie automatically sent with every request via `credentials: include`
- **Auto Token Refresh** - Expired tokens automatically refreshed
- **Companies Page** - List, create, edit, delete companies
- **Clients Page** - List, create, edit, delete clients
- **Invoices Page** - List, create, edit, delete invoices with line items
- **Reusable Components** - CrudTable, CrudDialog, ConfirmDialog, InvoiceForm
- **Notification System** - Toast notifications for actions
- **Unit Tests** - 29 tests for components and pages

### Database (PostgreSQL)

- **Users table** - Authentication (email, password hash)
- **Companies table** - Business info, tax IDs, bank account, notes (linked to User)
- **Clients table** - Business info, delivery address, defaults, notes (linked to User)
- **Invoices table** - Invoice header, payment details, references (linked to User)
- **InvoiceItems table** - Line items with quantity, price, VAT

---

## API Endpoints

### Authentication

| Method | Endpoint         | Description          |
| ------ | ---------------- | -------------------- |
| POST   | `/api/auth/register` | Register new user   |
| POST   | `/api/auth/login`    | Login user          |
| POST   | `/api/auth/logout`   | Logout user         |
| POST   | `/api/auth/refresh`  | Refresh token       |
| GET    | `/api/auth/me`       | Get current user    |

### Companies

| Method | Endpoint              | Description        |
| ------ | --------------------- | ------------------ |
| GET    | `/api/companies`      | Get all companies  |
| GET    | `/api/companies/{id}` | Get company by ID  |
| POST   | `/api/companies`      | Create new company |
| PUT    | `/api/companies/{id}` | Update company     |
| DELETE | `/api/companies/{id}` | Delete company     |

### Clients

| Method | Endpoint            | Description       |
| ------ | ------------------- | ------------------ |
| GET    | `/api/clients`      | Get all clients   |
| GET    | `/api/clients/{id}` | Get client by ID  |
| POST   | `/api/clients`      | Create new client |
| PUT    | `/api/clients/{id}` | Update client     |
| DELETE | `/api/clients/{id}` | Delete client     |

### Invoices

| Method | Endpoint             | Description        |
| ------ | -------------------- | ------------------ |
| GET    | `/api/invoices`      | Get all invoices   |
| GET    | `/api/invoices/{id}` | Get invoice by ID  |
| POST   | `/api/invoices`      | Create new invoice |
| PUT    | `/api/invoices/{id}` | Update invoice     |
| DELETE | `/api/invoices/{id}` | Delete invoice     |

---

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (v18 or later)
- [PostgreSQL](https://www.postgresql.org/download/) (v14 or later)

## Quick Start

### 1. Database Setup

```bash
# Ensure PostgreSQL is running and create the database
psql -U postgres -c "CREATE DATABASE fakturovator;"

# Apply migrations
cd backend/Fakturovator.API
dotnet tool restore
dotnet ef database update
```

### 2. Backend

```bash
cd backend/Fakturovator.API
dotnet restore
dotnet run
```

**API:** `http://localhost:5000`  
**Swagger:** `http://localhost:5000/swagger`

### 3. Frontend

```bash
cd frontend
npm install
npm run dev
```

**Frontend:** `http://localhost:5173`

---

## Environment Variables

### Backend (.env)

```env
DB_CONNECTION_STRING=Host=localhost;Database=fakturovator;Username=your_user;Password=your_password
JWT_SECRET_KEY=YourSuperSecretKeyHereMin32Chars!
JWT_EXPIRY_HOURS=24
```

---

## Testing

### Backend Tests

```bash
dotnet test
```

### Frontend Tests

```bash
cd frontend
npm run test:run
```

---

## Data Model

### User

| Field       | Type   | Description                |
| ----------- | ------ | -------------------------- |
| Id          | int    | Primary key                |
| Email       | string | Unique email (required)    |
| PasswordHash| string | BCrypt hashed password     |
| CreatedAt   | date   | Account creation timestamp |

### Company (Supplier)

| Field                          | Type    | Description             |
| ------------------------------ | ------- | ----------------------- |
| BusinessName                   | string  | Company name (required) |
| Street, City, ZIP, State       | string  | Address                 |
| CompanyIdICO                   | string  | IČO (Slovak company ID) |
| TaxNumberDIC                   | string  | DIČ (Tax ID)            |
| VatIdICDPH                     | string  | IČ DPH (VAT ID)         |
| VatPayer                       | boolean | VAT payer status        |
| Phone, Email, Website          | string  | Contact info            |
| DefaultBankAccount             | string  | IBAN                    |
| NoteAboveItems, NoteBelowItems | string  | Notes for invoices      |
| IssuedBy                       | string  | Default issuer name     |
| Details                        | string  | Free text notes         |
| UserId                         | int     | Foreign key to User     |

### Client (Customer)

| Field                                                                     | Type    | Description              |
| ------------------------------------------------------------------------- | ------- | ------------------------ |
| BusinessName                                                              | string  | Client name (required)   |
| Street, City, ZIP, State                                                  | string  | Address                  |
| CompanyIdICO, TaxNumberDIC, VatIdICDPH                                    | string  | IDs                      |
| Email                                                                     | string  | Contact                  |
| DeliveryBusinessName, DeliveryStreet, etc.                                | string  | Delivery address         |
| TotalDiscountPercent                                                      | decimal | Default discount (0-100) |
| DueDateDays                                                               | int     | Default payment terms    |
| DefaultPriceLevel, DefaultPaymentMethod, DefaultLanguage, DefaultCurrency | string  | Defaults                 |
| NoteAboveItems, NoteBelowItems                                            | string  | Notes for invoices       |
| UserId                                                                    | int     | Foreign key to User      |

### Invoice

| Field                                         | Type          | Description                  |
| --------------------------------------------- | ------------- | ---------------------------- |
| SupplierCompanyId                             | int           | FK to Company                |
| CustomerClientId                              | int           | FK to Client                 |
| InvoiceNumber                                 | string        | Unique invoice number        |
| InvoiceType                                   | string        | Invoice/Proforma/Credit note |
| DateOfIssue                                   | date          | Invoice date                 |
| DateOfDelivery                                | date          | Delivery date (optional)     |
| DueDate                                       | date          | Payment due date             |
| OrderNumber, ServiceOrSymbol                  | string        | References                   |
| Currency                                      | string        | EUR default                  |
| PaymentMethod                                 | string        | bank transfer/cash/card      |
| AlreadyPaid                                   | decimal       | Advance payment              |
| DiscountPercent                               | decimal       | Total discount %             |
| NoteAboveItems, NoteBeforeItems, InternalNote | string        | Notes                        |
| IssuedBy                                      | string        | Who issued                   |
| Labels, InvoiceStyle                          | string        | Tags and template            |
| Items                                         | InvoiceItem[] | Line items                   |
| UserId                                        | int           | Foreign key to User           |

### InvoiceItem

| Field           | Type    | Description      |
| --------------- | ------- | ---------------- |
| ItemDescription | string  | Line description |
| Unit            | string  | ks/hod/m² etc.   |
| Quantity        | decimal | Count            |
| PricePerUnit    | decimal | Price excl. VAT  |
| VatRate         | decimal | 0%/10%/20%       |

---

## License

MIT License