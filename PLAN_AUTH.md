# Plan: JWT Authentication

## Scope
- Add JWT authentication to secure all existing API endpoints
- Users can register themselves and access only their own data

## Backend Implementation

### 1. User Model & Database
- Create `User.cs` model:
  - `Id` (int, PK)
  - `Email` (string, unique, required)
  - `PasswordHash` (string, required)
  - `CreatedAt` (DateTime)
- Add `Users` table to DbContext
- Create EF Core migration

### 2. Auth DTOs
- `RegisterRequestDto`: Email, Password
- `LoginRequestDto`: Email, Password
- `LoginResponseDto`: Token, UserId, Email

### 3. Auth Controller
- `POST /api/auth/register` - Create new user
- `POST /api/auth/login` - Return JWT token
- `GET /api/auth/me` - Get current user info

### 4. JWT Configuration
- Add to `appsettings.json` or `.env`:
  - `JWT_SECRET_KEY` (min 32 chars)
  - `JWT_EXPIRY_HOURS` (default 24)
- Install `Microsoft.AspNetCore.Authentication.JwtBearer`
- Configure JWT Bearer in Program.cs

### 5. Secure Existing Controllers
- Add `[Authorize]` attribute to Companies, Clients, Invoices controllers
- Filter queries by `User.Identity.Name` (userId)

## Frontend Implementation

### 1. Auth Context
- Create `AuthContext.tsx`:
  - `user`, `token`, `login()`, `register()`, `logout()`
  - Persist token to localStorage

### 2. Auth API Client
- Update `apiClient.ts`:
  - Add Authorization header with Bearer token
  - Handle 401 responses -> redirect to login

### 3. Login/Register Pages
- Create `LoginPage.tsx` and `RegisterPage.tsx`
- Add to routing ( unprotected routes)

### 4. Protected Routes
- Create `ProtectedRoute.tsx` wrapper
- Redirect unauthenticated users to login

### 5. Logout
- Add logout button to Header
- Clear auth state and redirect

## Data Isolation
- Each user's companies/clients/invoices linked via `UserId` foreign key
- All GET/PUT/DELETE queries filter by current userId

## Files to Create/Modify

### Backend
| File | Action |
|------|--------|
| `Models/User.cs` | Create |
| `DTOs/AuthDto.cs` | Create |
| `Controllers/AuthController.cs` | Create |
| `Data/ApplicationDbContext.cs` | Modify - add User DbSet |
| `Program.cs` | Modify - add JWT config |

### Frontend
| File | Action |
|------|--------|
| `context/AuthContext.tsx` | Create |
| `components/ProtectedRoute.tsx` | Create |
| `pages/LoginPage.tsx` | Create |
| `pages/RegisterPage.tsx` | Create |
| `api/apiClient.ts` | Modify - add interceptors |
| `layout/Header.tsx` | Modify - add logout |
| `App.tsx` | Modify - add routes |

## Environment Variables
```
JWT_SECRET_KEY=<generate-32-char-key>
JWT_EXPIRY_HOURS=24
```

## Testing
- Test registration flow
- Test login and token receiving
- Test authenticated API calls
- Test data isolation between users
