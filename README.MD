# Assignment & Submission Management System

**Project Type:** Full-stack web application  
**Submission Deadline:** 14 August, 2026



## Live URLs

| Service | URL |
|---------|-----|
| **Frontend** | https://assignment-submission-management-sy-xi.vercel.app |
| **Backend API (Swagger)** | https://assignment-submission-management-system-qcoj.onrender.com/swagger/index.html |
| **GitHub Repository** | https://github.com/Asif3359/Assignment_Submission_Management_System |



## Project Overview

The **Assignment & Submission Management System** is a role-based web application designed for schools and colleges. It enables teachers to create and manage assignments, students to submit answers and view grades, and administrators to oversee users, classes, subjects, and enrollment requests.

The system follows a clean, enterprise-grade architecture with a **Next.js** frontend, **ASP.NET Core** backend, **PostgreSQL** database, and full **Docker** support.



## Main Features

### Admin
- **User Management** – Create, update, delete, and view all users (Admin, Teacher, Student).
- **Class & Subject Management** – Full CRUD operations for classes and subjects.
- **Teacher Assignment** – Assign teachers to specific class–subject pairs.
- **View All Assignments & Submissions** – Monitor all activities across the system.
- **Enrollment Request Management** – Approve or reject student requests to join classes.
- **Application Settings** – Manage configuration where necessary.

### Teacher
- **Assignment Management** – Create, update, delete, and publish/unpublish assignments.
- **Assignment Details** – Define title, description, deadline, and maximum marks.
- **View Student Submissions** – See all submissions for their own assignments.
- **Grading** – Assign marks and provide feedback to students.
- **Submission Status** – Update status (Submitted, Graded, Resubmitted).

### Student
- **View Assignments** – See all published assignments for their enrolled classes.
- **Assignment Details** – View description, deadline, and maximum marks.
- **Submit Answers** – Submit text-based answers to assignments.
- **Update Submissions** – Modify submissions before the deadline (if allowed).
- **View Results** – See submission status, marks, and teacher feedback.
- **Enrollment Requests** – Request enrollment to additional classes (pending admin approval).



## Technology Stack

| Layer          | Technology |
|----------------|------------|
| **Frontend**   | Next.js 16 (App Router), React 19, TypeScript, Tailwind CSS, shadcn/ui |
| **Backend**    | ASP.NET Core 10 Web API, C#, Entity Framework Core 10 |
| **Database**   | PostgreSQL 15 (via Npgsql) |
| **Authentication** | JWT (JSON Web Tokens) + Role-based Authorization |
| **Testing**    | xUnit, Moq, FluentAssertions, TestContainers |
| **API Docs**   | Swagger / OpenAPI (Swashbuckle) |
| **Container**  | Docker & Docker Compose |
| **ORM**        | Entity Framework Core (Code-First Migrations) |



## Project Structure

```text
Assignment_Submission_Management_System/
├── Assignment_Submission_Management_System/          # Backend API
│   ├── Controllers/               # API endpoints (Admin, Teacher, Student, Auth, etc.)
│   ├── Models/                    # Entity models (User, Class, Subject, Assignment, etc.)
│   ├── Data/                      # DbContext, Migrations
│   ├── Services/                  # Business logic layer
│   ├── Interfaces/                # Service and Repository contracts
│   ├── Repositories/              # Generic and specific repositories
│   ├── DTOs/                      # Data Transfer Objects
│   ├── Mappings/                  # AutoMapper profiles
│   ├── Middleware/                # Custom middleware (Exception handling, etc.)
│   ├── Extensions/                # Service registration extensions
│   ├── Helpers/                   # Utility classes (JwtHelper, etc.)
│   ├── Validators/                # FluentValidation validators
│   ├── Filters/                   # Custom authorization filters
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   └── Dockerfile
│
├── Assignment_Submission_Management_System.Tests/   # xUnit Test Project
│   ├── UnitTests/                 # Unit tests for Services
│   ├── IntegrationTests/          # Integration tests for Controllers & Database
│   └── Helpers/                   # Test utilities (CustomWebApplicationFactory, TestDataSeeder)
│
├── assignment_submission_management_system_frontend/ # Next.js Frontend
│   ├── app/                       # App Router pages (admin, teacher, student, auth)
│   ├── components/                # Reusable UI components (shadcn/ui)
│   ├── hooks/                     # Custom React hooks (useAuth, useUsers, etc.)
│   ├── context/                   # React Context (AuthContext)
│   ├── lib/                       # API client, utilities, cookies helpers
│   ├── types/                     # TypeScript interfaces and types
│   ├── public/                    # Static assets
│   ├── Dockerfile
│   └── package.json
│
├── docker compose.yaml             # Docker orchestration for all services
├── .env.example                    # Environment variables template
├── .gitignore                      # Git ignore file
└── README.md                       # Project documentation
```



##  Database Schema (ER Diagram)

The database is designed with the following entities and relationships:

```mermaid
erDiagram
    USERS {
        int id PK
        string name
        string email
        string passwordHash
        enum role "Admin/Teacher/Student"
        datetime createdAt
        datetime updatedAt
    }

    CLASSES {
        int id PK
        string name
        string description
        datetime createdAt
        datetime updatedAt
    }

    SUBJECTS {
        int id PK
        string name
        string description
        datetime createdAt
        datetime updatedAt
    }

    TEACHERASSIGNMENTS {
        int id PK
        int teacherId FK
        int classId FK
        int subjectId FK
        datetime assignedDate
    }

    ASSIGNMENTS {
        int id PK
        string title
        string description
        datetime deadline
        decimal maxMarks
        bool isPublished
        int teacherId FK
        int classId FK
        int subjectId FK
        datetime createdAt
        datetime updatedAt
    }

    SUBMISSIONS {
        int id PK
        int assignmentId FK
        int studentId FK
        string answer
        datetime submittedAt
        datetime updatedAt
        decimal marks "nullable"
        string feedback "nullable"
        enum status "Submitted/Graded/Resubmitted"
    }

    STUDENTCLASSES {
        int id PK
        int studentId FK
        int classId FK
        datetime enrolledAt
    }

    ENROLLMENTREQUESTS {
        int id PK
        int studentId FK
        int classId FK
        datetime requestedAt
        bool isApproved
        datetime approvedAt "nullable"
    }

    %% Relationships
    USERS ||--o{ TEACHERASSIGNMENTS : "assigned as teacher"
    USERS ||--o{ ASSIGNMENTS : "creates"
    USERS ||--o{ SUBMISSIONS : "submits"
    USERS ||--o{ STUDENTCLASSES : "enrolled in"
    USERS ||--o{ ENROLLMENTREQUESTS : "requests enrollment"

    CLASSES ||--o{ TEACHERASSIGNMENTS : "has"
    CLASSES ||--o{ ASSIGNMENTS : "targets"
    CLASSES ||--o{ STUDENTCLASSES : "has students"
    CLASSES ||--o{ ENROLLMENTREQUESTS : "receives"

    SUBJECTS ||--o{ TEACHERASSIGNMENTS : "taught in"
    SUBJECTS ||--o{ ASSIGNMENTS : "for"

    ASSIGNMENTS ||--o{ SUBMISSIONS : "receives"
```

### Key Relationships

| Relationship | Type | Description |
|--------------|------|-------------|
| Student ↔ Class | Many‑to‑Many | Via `StudentClass` junction table |
| Teacher ↔ Class ↔ Subject | Many‑to‑Many | Via `TeacherAssignment` junction table |
| Assignment ↔ Class | Many‑to‑One | An assignment belongs to one class |
| Submission ↔ Assignment | Many‑to‑One | An assignment has many submissions |
| Student ↔ Assignment | Unique | One submission per student per assignment |



## Setup Instructions

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 18+](https://nodejs.org/)
- [Docker & Docker Compose](https://www.docker.com/products/docker-desktop/) (recommended)
- [PostgreSQL](https://www.postgresql.org/download/) (if running locally without Docker)



### 1. Clone the Repository

```bash
git clone https://github.com/Asif3359/Assignment_Submission_Management_System.git
cd Assignment_Submission_Management_System
```



### 2. Environment Configuration

Copy the `.env.example` file to `.env` and fill in your values:

```bash
cp .env.example .env
```

```bash
# Inside Frontend Frontend Folder
cd assignment_submission_management_system_frontend
cp .env.local.example .env
```

#### Backend Environment Variables

```env
# Database (PostgreSQL)
DB_HOST=localhost
DB_PORT=5432
DB_NAME=assignment_db
DB_USER=postgres
DB_PASSWORD=your_password

# JWT Settings
JWT_SECRET=your_super_secret_key_here
JWT_ISSUER=localhost
JWT_AUDIENCE=localhost
```

#### Frontend Environment Variables

Create `.env.local` inside the frontend folder:

```env
NEXT_PUBLIC_API_URL=http://localhost:5000/api
```



### 3. Run with Docker (Recommended)

From the project root:

```bash
cd Assignment_Submission_Management_System
# Uncomment Development , and comment Production
docker compose up -d --build
```

```bash
cd assignment_submission_management_system_frontend
npm run dev 
```

This starts:
- **PostgreSQL** on port `5432`
- **Backend API** on port `5000` (Swagger: `http://localhost:5000/swagger`)
- **Frontend** on port `3000` (`http://localhost:3000`)



### 4. Run Without Docker (Local Development)

#### Backend (ASP.NET Core)

```bash
cd Assignment_Submission_Management_System
dotnet restore
dotnet ef database update
dotnet run --urls="https://localhost:5001;http://localhost:5000"
```

The API will be available at `http://localhost:5000`  
Swagger UI: `http://localhost:5000/swagger`

#### Frontend (Next.js)

```bash
cd assignment_submission_management_system_frontend
npm install
npm run dev
```

The frontend will be available at `http://localhost:3000`



### 5. Database Migrations

Migrations are applied automatically when the backend starts.  
If you need to apply them manually:

```bash
cd Assignment_Submission_Management_System
dotnet ef migrations add InitialCreate   # First time only
dotnet ef database update
```



### 6. Seeding Demo Data

The system includes a **data seeder** that runs automatically on first startup when the database is empty. It creates:

- **Admin**: `admin@example.com` / `Admin@123`
- **Teacher**: `teacher@example.com` / `Teacher@123`
- **Student**: `student@example.com` / `Student@123`
- Sample classes, subjects, assignments, and submissions

> **Note:** In the production deployment, the database was seeded using the `TestDataSeeder` (or `DbInitializer`) to provide these demo accounts.



##  Running Tests

The test project (`Assignment_Submission_Management_System.Tests`) contains both unit and integration tests.

### Run all tests

```bash
dotnet test
```

### Run specific test categories

```bash
# Unit tests only
dotnet test --filter "FullyQualifiedName~UnitTests"

# Integration tests only
dotnet test --filter "FullyQualifiedName~IntegrationTests"
```

### Test Coverage

The test suite covers:
- **Unit tests** – Service layer logic (business rules, edge cases, validation)
- **Integration tests** – API endpoints, authentication, authorization, database operations
- **Mocking** – Used for external dependencies
- **In‑memory database** – Used for fast, isolated integration tests



## Demo Credentials

| Role      | Email                      | Password    |
|-----------|----------------------------|-------------|
| **Admin** | `admin@example.com`        | `Admin@123` |
| **Teacher**| `teacher@example.com`      | `Teacher@123` |
| **Student**| `student@example.com`      | `Student@123` |

> These credentials are for **testing and evaluation purposes only**. Change them in production.



##  Assumptions

The following assumptions were made during development to meet the project requirements:

- Students can be enrolled in **multiple classes** (many‑to‑many via the `StudentClass` junction table).
- Students can request enrollment to a class via an **EnrollmentRequest**; admins approve or reject the request.
- Teachers are assigned to **class‑subject pairs** via `TeacherAssignment` (a teacher can teach multiple subjects in multiple classes).
- A student can submit **only once** per assignment (enforced by a unique constraint on `(AssignmentId, StudentId)`).
- Submissions are **text‑based**; file uploads are not supported in this version.
- The `SubmissionStatus` enum tracks workflow: `Submitted`, `Graded`, `Resubmitted`.
- Role‑based authorization is enforced at the API level using **JWT claims**.
- All timestamps are stored in **UTC**.
- When an enrollment request is approved, a record is automatically added to `StudentClass`.
- Admin can approve/reject requests via the dedicated admin panel.



## Known Limitations

- **File uploads** are not supported – submissions are plain text. Can be extended in future.
- **Email notifications** are not implemented (SMTP config is present but unused).
- **Pagination & filtering** are not fully implemented on all list endpoints.
- **Soft delete** is not used – records are permanently removed.
- The frontend is **not fully responsive** on all mobile devices (optimized for desktop/tablet).
- No **real‑time notifications** (SignalR not implemented).



## Future Improvements

- **File uploads** – Allow students to attach PDFs, images, or documents.
- **Email notifications** – Notify students when assignments are published or graded.
- **Pagination & sorting** – Full pagination and filtering on all list endpoints.
- **Soft delete** – Implement soft delete for better data retention.
- **Responsive design** – Improve mobile responsiveness.
- **Real‑time notifications** – Use SignalR for live updates.
- **Re‑submission** – Allow multiple submissions with version history.
- **API versioning** – Support multiple API versions.



## Final Checklist

- [x] Repository link is accessible
- [x] Frontend and backend are both included
- [x] Database can be created using migrations (Code-First)
- [x] Demo accounts for all three roles are available
- [x] README explains how to run the project and its tests
- [x] Role-based access is enforced by the backend API
- [x] Important business rules are implemented and tested
- [x] No real secrets or credentials are committed to the repository



## Live Deployment

| Service | URL |
|---------|-----|
| **Frontend** | https://assignment-submission-management-sy-xi.vercel.app |
| **Backend API (Swagger)** | https://assignment-submission-management-system-qcoj.onrender.com/swagger/index.html |
| **GitHub Repository** | https://github.com/Asif3359/Assignment_Submission_Management_System |



## License

This project is developed as part of a recruitment assignment for **OnnoRokom Projukti Limited**. All rights reserved.



## Contributors

- [Asif Ahammed](https://github.com/Asif3359)



## Contact

For any issues regarding the submission, please contact:

**Email:** asifahammednishst@gmail.com

