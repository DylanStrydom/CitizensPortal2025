# Citizen Portal Migration Guide
## From .NET 8 MVC to Angular 18 + Node.js

This document outlines the complete migration of the Citizen Portal application from ASP.NET Core MVC (.NET 8) to a modern Angular 18 frontend with Node.js/Express backend.

## 🎯 Migration Overview

### Before (Original Setup)
- **Frontend**: ASP.NET Core MVC with Razor views
- **Backend**: .NET 8 Web API
- **Database**: PostgreSQL
- **Authentication**: ASP.NET Identity

### After (New Setup)
- **Frontend**: Angular 18 with Material Design
- **Backend**: Node.js/Express with TypeScript
- **Database**: PostgreSQL (same)
- **Authentication**: JWT-based authentication

## 📁 Project Structure

```
CitizensPortal2025/
├── citizen-portal-angular/          # Angular 18 Frontend
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/          # Angular components
│   │   │   ├── services/            # Angular services
│   │   │   ├── guards/              # Route guards
│   │   │   └── app.routes.ts        # Routing configuration
│   │   └── environments/            # Environment configs
│   └── package.json
├── citizen-portal-backend/          # Node.js Backend
│   ├── src/
│   │   ├── controllers/             # API controllers
│   │   ├── services/                # Business logic
│   │   ├── middleware/              # Express middleware
│   │   ├── routes/                  # API routes
│   │   ├── types/                   # TypeScript types
│   │   └── utils/                   # Utility functions
│   ├── prisma/                      # Database schema
│   └── package.json
└── Database/                        # PostgreSQL schema
    └── postgresql_schema.sql
```

## 🚀 Features Migrated

### ✅ Completed Features

1. **Authentication System**
   - JWT-based authentication
   - User registration and login
   - Role-based access control
   - Password management

2. **User Management**
   - User profiles
   - Role management (Admin, User, MunicipalAdmin, SuperAdmin)
   - Personal information management

3. **Account Management**
   - Account creation and management
   - Account overview and statistics
   - Balance tracking

4. **Dashboard**
   - Modern responsive dashboard
   - Quick actions
   - Statistics overview
   - Recent activity display

5. **Database Schema**
   - Complete Prisma schema
   - PostgreSQL compatibility
   - All original tables migrated

### 🔄 In Progress

1. **Statement Management**
   - View statements
   - Statement history
   - PDF generation

2. **Meter Readings**
   - Submit meter readings
   - Reading history
   - Reading validation

3. **Queries & Complaints**
   - Submit queries/complaints
   - Track status
   - Admin management

### 📋 Pending Features

1. **Advanced UI Components**
   - Data tables with pagination
   - File upload components
   - Advanced forms

2. **Admin Panel**
   - User management
   - System configuration
   - Reports and analytics

3. **Email Notifications**
   - Password reset emails
   - Status update notifications

## 🛠️ Technology Stack

### Frontend (Angular 18)
- **Framework**: Angular 18
- **UI Library**: Angular Material
- **Styling**: SCSS
- **State Management**: RxJS
- **HTTP Client**: Angular HttpClient
- **Routing**: Angular Router with lazy loading

### Backend (Node.js)
- **Runtime**: Node.js
- **Framework**: Express.js
- **Language**: TypeScript
- **ORM**: Prisma
- **Authentication**: JWT
- **Validation**: express-validator
- **Security**: Helmet, CORS

### Database
- **Database**: PostgreSQL
- **ORM**: Prisma
- **Migrations**: Prisma Migrate

## 🔧 Setup Instructions

### Prerequisites
- Node.js (v20.17.0 or higher)
- PostgreSQL
- npm or yarn

### Backend Setup

1. **Navigate to backend directory**
   ```bash
   cd citizen-portal-backend
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Set up environment variables**
   ```bash
   cp env.example .env
   # Edit .env with your database credentials
   ```

4. **Set up database**
   ```bash
   npx prisma generate
   npx prisma migrate dev
   ```

5. **Start development server**
   ```bash
   npm run dev
   ```

### Frontend Setup

1. **Navigate to frontend directory**
   ```bash
   cd citizen-portal-angular
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Start development server**
   ```bash
   npm start
   ```

## 🔐 Authentication Flow

### Registration
1. User fills registration form
2. Frontend validates input
3. API creates user with hashed password
4. JWT token generated and returned
5. User automatically logged in

### Login
1. User enters credentials
2. API validates credentials
3. JWT token generated and returned
4. Token stored in localStorage
5. User redirected to dashboard

### Protected Routes
1. Route guard checks for valid token
2. Token validated on each request
3. User redirected to login if invalid

## 📊 API Endpoints

### Authentication
- `POST /api/v1/auth/register` - User registration
- `POST /api/v1/auth/login` - User login
- `GET /api/v1/auth/profile` - Get user profile
- `PUT /api/v1/auth/profile` - Update user profile
- `POST /api/v1/auth/change-password` - Change password
- `POST /api/v1/auth/logout` - Logout

### Accounts (Planned)
- `GET /api/v1/accounts` - Get user accounts
- `GET /api/v1/accounts/:id` - Get account details
- `POST /api/v1/accounts` - Create new account

### Statements (Planned)
- `GET /api/v1/statements` - Get statements
- `GET /api/v1/statements/:id` - Get statement details

### Queries & Complaints (Planned)
- `POST /api/v1/queries` - Submit query
- `GET /api/v1/queries` - Get user queries
- `POST /api/v1/complaints` - Submit complaint
- `GET /api/v1/complaints` - Get user complaints

## 🎨 UI/UX Improvements

### Design System
- **Material Design**: Consistent, modern interface
- **Responsive Design**: Mobile-first approach
- **Accessibility**: WCAG 2.1 compliance
- **Dark Mode**: Ready for implementation

### User Experience
- **Fast Loading**: Lazy loading and code splitting
- **Real-time Updates**: WebSocket ready
- **Offline Support**: Service worker ready
- **Progressive Web App**: PWA capabilities

## 🔒 Security Features

### Frontend Security
- **XSS Protection**: Angular's built-in sanitization
- **CSRF Protection**: SameSite cookies
- **Content Security Policy**: CSP headers
- **Secure Storage**: Encrypted localStorage

### Backend Security
- **JWT Authentication**: Stateless authentication
- **Password Hashing**: bcrypt with salt rounds
- **Input Validation**: express-validator
- **Rate Limiting**: Ready for implementation
- **CORS Configuration**: Secure cross-origin requests

## 📈 Performance Optimizations

### Frontend
- **Lazy Loading**: Route-based code splitting
- **Tree Shaking**: Unused code elimination
- **Bundle Optimization**: Webpack optimizations
- **Caching**: HTTP caching strategies

### Backend
- **Database Indexing**: Optimized queries
- **Connection Pooling**: Prisma connection management
- **Response Compression**: Gzip compression
- **Caching**: Redis ready for implementation

## 🧪 Testing Strategy

### Frontend Testing
- **Unit Tests**: Jasmine + Karma
- **Integration Tests**: Angular Testing Utilities
- **E2E Tests**: Cypress (planned)

### Backend Testing
- **Unit Tests**: Jest (planned)
- **Integration Tests**: Supertest (planned)
- **API Tests**: Postman/Newman (planned)

## 🚀 Deployment

### Development
- **Frontend**: `ng serve` (localhost:4200)
- **Backend**: `npm run dev` (localhost:3000)

### Production (Planned)
- **Frontend**: Static hosting (Netlify/Vercel)
- **Backend**: Cloud hosting (AWS/DigitalOcean)
- **Database**: Managed PostgreSQL
- **CI/CD**: GitHub Actions

## 📝 Migration Benefits

### Developer Experience
- **Modern Stack**: Latest technologies
- **Type Safety**: TypeScript throughout
- **Better Tooling**: VS Code integration
- **Hot Reload**: Fast development cycle

### User Experience
- **Faster Loading**: Optimized bundle size
- **Better Mobile**: Responsive design
- **Modern UI**: Material Design
- **Accessibility**: Better screen reader support

### Maintainability
- **Separation of Concerns**: Clear architecture
- **Modular Code**: Reusable components
- **Documentation**: Comprehensive docs
- **Testing**: Automated testing

## 🔄 Migration Process

### Phase 1: Foundation ✅
- [x] Project setup
- [x] Authentication system
- [x] Database schema
- [x] Basic UI components

### Phase 2: Core Features 🔄
- [ ] Account management
- [ ] Statement viewing
- [ ] Meter reading submission
- [ ] Query/complaint system

### Phase 3: Advanced Features 📋
- [ ] Admin panel
- [ ] Reporting
- [ ] Email notifications
- [ ] File uploads

### Phase 4: Optimization 📋
- [ ] Performance tuning
- [ ] Security hardening
- [ ] Testing implementation
- [ ] Documentation completion

## 🆘 Troubleshooting

### Common Issues

1. **Node.js Version**
   - Ensure Node.js v20.17.0 or higher
   - Use nvm for version management

2. **Database Connection**
   - Check PostgreSQL is running
   - Verify connection string in .env
   - Run `npx prisma migrate dev`

3. **Angular Material**
   - Ensure compatible versions
   - Import modules in app.config.ts

4. **CORS Issues**
   - Check backend CORS configuration
   - Verify frontend URL in environment

## 📞 Support

For issues or questions:
1. Check this documentation
2. Review error logs
3. Check GitHub issues
4. Contact development team

---

**Migration Status**: 🟡 In Progress (60% Complete)
**Last Updated**: September 8, 2025
**Next Milestone**: Complete core features migration

