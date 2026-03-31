# Fakturovator

Invoices. Simply.

## Project Structure

```
Fakturovator/
├── backend/
│   ├── Fakturovator.API/              # Main API project
│   │   ├── Controllers/               # API controllers (Companies, Clients, Invoices)
│   │   ├── Data/                      # DbContext & EF Core configuration
│   │   │   └── DTOs/                  # Data Transfer Objects
│   │   ├── Migrations/                # EF Core Code-First migrations
│   │   ├── Models/                    # Domain entities
│   │   ├── appsettings.json           # Configuration
│   │   └── Program.cs                 # App bootstrap & DI configuration
│   └── Fakturovator.API.Tests/        # Unit tests (35 tests)
├── frontend/
│   ├── src/
│   │   ├── api/                       # TanStack Query hooks & API client
│   │   ├── components/                # Reusable UI components
│   │   │   ├── ConfirmDialog.tsx      # Delete confirmation dialog
│   │   │   ├── CrudDialog.tsx         # Generic CRUD dialog form
│   │   │   ├── CrudTable.tsx          # Generic data table
│   │   │   ├── InvoiceForm.tsx        # Invoice creation/editing form
│   │   │   └── ...
│   │   ├── context/                   # React Context providers
│   │   │   └── NotificationContext.tsx # Toast notifications
│   │   ├── layout/                    # Layout components
│   │   │   ├── Header.jsx             # Navigation header
│   │   │   ├── Footer.jsx             # Page footer
│   │   │   └── Layout.jsx             # Main layout wrapper
│   │   ├── pages/                      # Page components
│   │   │   ├── CompaniesPage.tsx       # Company management
│   │   │   ├── ClientsPage.tsx         # Client management
│   │   │   ├── InvoicesPage.tsx       # Invoice management
│   │   │   └── SettingsPage.jsx        # Settings page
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
- **Companies API** - Full CRUD for company (supplier) management
- **Clients API** - Full CRUD for client (customer) management
- **Invoices API** - Full CRUD with line items and calculations
- **Invoice Calculations** - Automatic subtotal, VAT, total, and due amount
- **CORS** - Configured for local development
- **Swagger/OpenAPI** - Auto-generated API docs
- **Unit Tests** - 35 tests for all controllers

### Frontend (React 18 + TypeScript)

- **TypeScript** - Full type safety
- **TanStack Query** - Server state management with caching
- **Material-UI** - Professional component library
- **Companies Page** - List, create, edit, delete companies
- **Clients Page** - List, create, edit, delete clients
- **Invoices Page** - List, create, edit, delete invoices with line items
- **Reusable Components** - CrudTable, CrudDialog, ConfirmDialog, InvoiceForm
- **Notification System** - Toast notifications for actions
- **Unit Tests** - 29 tests for components and pages

### Database (PostgreSQL)

- **Companies table** - Business info, tax IDs, bank account, notes
- **Clients table** - Business info, delivery address, defaults, notes
- **Invoices table** - Invoice header, payment details, references
- **InvoiceItems table** - Line items with quantity, price, VAT

---

## API Endpoints

### Companies

| Method | Endpoint              | Description                |
|--------|----------------------|----------------------------|
| GET    | `/api/companies`     | Get all companies         |
| GET    | `/api/companies/{id}`| Get company by ID         |
| POST   | `/api/companies`    | Create new company        |
| PUT    | `/api/companies/{id}`| Update company            |
| DELETE | `/api/companies/{id}`| Delete company           |

### Clients

| Method | Endpoint           | Description            |
|--------|-------------------|------------------------|
| GET    | `/api/clients`    | Get all clients       |
| GET    | `/api/clients/{id}`| Get client by ID     |
| POST   | `/api/clients`   | Create new client     |
| PUT    | `/api/clients/{id}`| Update client        |
| DELETE | `/api/clients/{id}`| Delete client        |

### Invoices

| Method | Endpoint           | Description            |
|--------|-------------------|------------------------|
| GET    | `/api/invoices`   | Get all invoices       |
| GET    | `/api/invoices/{id}`| Get invoice by ID    |
| POST   | `/api/invoices`  | Create new invoice     |
| PUT    | `/api/invoices/{id}`| Update invoice       |
| DELETE | `/api/invoices/{id}`| Delete invoice       |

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

### Company (Supplier)

| Field | Type | Description |
|-------|------|-------------|
| BusinessName | string | Company name (required) |
| Street, City, ZIP, State | string | Address |
| CompanyIdICO | string | IČO (Slovak company ID) |
| TaxNumberDIC | string | DIČ (Tax ID) |
| VatIdICDPH | string | IČ DPH (VAT ID) |
| VatPayer | boolean | VAT payer status |
| Phone, Email, Website | string | Contact info |
| DefaultBankAccount | string | IBAN |
| NoteAboveItems, NoteBelowItems | string | Notes for invoices |
| IssuedBy | string | Default issuer name |
| Details | string | Free text notes |

### Client (Customer)

| Field | Type | Description |
|-------|------|-------------|
| BusinessName | string | Client name (required) |
| Street, City, ZIP, State | string | Address |
| CompanyIdICO, TaxNumberDIC, VatIdICDPH | string | IDs |
| Email | string | Contact |
| DeliveryBusinessName, DeliveryStreet, etc. | string | Delivery address |
| TotalDiscountPercent | decimal | Default discount (0-100) |
| DueDateDays | int | Default payment terms |
| DefaultPriceLevel, DefaultPaymentMethod, DefaultLanguage, DefaultCurrency | string | Defaults |
| NoteAboveItems, NoteBelowItems | string | Notes for invoices |

### Invoice

| Field | Type | Description |
|-------|------|-------------|
| SupplierCompanyId | int | FK to Company |
| CustomerClientId | int | FK to Client |
| InvoiceNumber | string | Unique invoice number |
| InvoiceType | string | Invoice/Proforma/Credit note |
| DateOfIssue | date | Invoice date |
| DateOfDelivery | date | Delivery date (optional) |
| DueDate | date | Payment due date |
| OrderNumber, ServiceOrSymbol | string | References |
| Currency | string | EUR default |
| PaymentMethod | string | bank transfer/cash/card |
| AlreadyPaid | decimal | Advance payment |
| DiscountPercent | decimal | Total discount % |
| NoteAboveItems, NoteBeforeItems, InternalNote | string | Notes |
| IssuedBy | string | Who issued |
| Labels, InvoiceStyle | string | Tags and template |
| Items | InvoiceItem[] | Line items |

### InvoiceItem

| Field | Type | Description |
|-------|------|-------------|
| ItemDescription | string | Line description |
| Unit | string | ks/hod/m² etc. |
| Quantity | decimal | Count |
| PricePerUnit | decimal | Price excl. VAT |
| VatRate | decimal | 0%/10%/20% |

---

## Next Steps (Future Phases)

1. **PDF Generation** - Generate invoice PDFs with react-pdf
2. **QR Code Payment** - SEPA/IBAN QR codes with qrcode.react
3. **Sequential Numbering** - Auto-increment with prefix/year
4. **Statistics Dashboard** - Total issued, unpaid, per client
5. **Invoice Templates** - Multiple styles (classic, modern, D-style)
6. **Authentication** - JWT or OAuth2
7. **Multi-language** - Slovak, English support

---

## License

MIT License
