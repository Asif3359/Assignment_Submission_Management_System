Below is a **complete README.md** template you can copy directly into your project. It includes all required sections, the Mermaid ER diagram, and placeholders for you to fill in your own details (demo credentials, repository URLs, etc.).

---

```markdown
# Assignment & Submission Management System

A role-based school/college application that allows teachers to create assignments, students to submit answers, and admins to manage users, classes, and subjects. Built with **ASP.NET Core Web API** (backend) and **Next.js** (frontend) – fully containerized with Docker.

---

## 📌 Features

### Admin
- Manage users (CRUD)
- Manage classes/courses and subjects
- Assign teachers to classes/subjects
- View all assignments and submissions
- Manage application settings (optional)

### Teacher
- Create, update, delete assignments
- Assign assignments to a specific class and subject
- Define title, description, deadline, maximum marks
- Publish assignments or keep as draft
- View student submissions
- Grade submissions (marks + feedback)
- Update submission status

### Student
- View assignments assigned to their class
- View assignment details and deadlines
- Submit answers
- Update submissions before the deadline (if allowed)
- View submission status, marks, and feedback

---

## 🧰 Technology Stack

| Layer          | Technology                           |
|----------------|--------------------------------------|
| **Frontend**   | Next.js, React, TypeScript           |
| **Backend**    | ASP.NET Core 8 Web API, C#           |
| **Database**   | PostgreSQL (or MongoDB)              |
| **Auth**       | JWT + Role-based Authorization       |
| **Testing**    | xUnit / NUnit (unit tests)           |
| **Docs**       | Swagger / OpenAPI                    |
| **Container**  | Docker & Docker Compose              |

---

## 🗄️ Database Schema (ER Diagram)

```mermaid
erDiagram
    USERS {
        int id PK
        string name
        string email
        string passwordHash
        enum role "Admin/Teacher/Student"
        int classId FK "nullable, for students"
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

    %% Relationships
    USERS ||--o{ TEACHERASSIGNMENTS : "assigned as teacher"
    USERS ||--o{ ASSIGNMENTS : "creates"
    USERS ||--o{ SUBMISSIONS : "submits"
    
    CLASSES ||--o{ USERS : "enrolls"
    CLASSES ||--o{ TEACHERASSIGNMENTS : "has"
    CLASSES ||--o{ ASSIGNMENTS : "targets"
    
    SUBJECTS ||--o{ TEACHERASSIGNMENTS : "taught in"
    SUBJECTS ||--o{ ASSIGNMENTS : "for"
    
    ASSIGNMENTS ||--o{ SUBMISSIONS : "receives"
```

---

## 📁 Project Structure

```
Assignment_Submission_Management_System/
├── backend/                          # ASP.NET Core Web API
│   ├── Controllers/
│   ├── Models/
│   ├── Data/
│   ├── Services/
│   ├── Migrations/
│   ├── Program.cs
│   ├── appsettings.json
│   └── Dockerfile
├── frontend/                         # Next.js application
│   ├── pages/
│   ├── components/
│   ├── services/
│   ├── styles/
│   └── Dockerfile
├── docker-compose.yaml               # Orchestrates all services
├── .env.example                      # Environment variables template
└── README.md
```

---

## 🚀 Setup Instructions

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [Docker & Docker Compose](https://www.docker.com/products/docker-desktop/) (optional, but recommended)
- [PostgreSQL](https://www.postgresql.org/download/) or [MongoDB](https://www.mongodb.com/try/download/community) (if running locally without Docker)

---

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/assignment-submission-system.git
cd assignment-submission-system
```

---

### 2. Environment Variables

Copy the `.env.example` file to `.env` and fill in your values:

```bash
cp .env.example .env
```

**Required variables (backend):**
```
# Database (PostgreSQL example)
DB_HOST=localhost
DB_PORT=5432
DB_NAME=assignment_db
DB_USER=postgres
DB_PASSWORD=your_password

# JWT Settings
JWT_SECRET=your_super_secret_key_here
JWT_ISSUER=your_issuer
JWT_AUDIENCE=your_audience

# Optional: SMTP for notifications
SMTP_HOST=smtp.gmail.com
SMTP_PORT=587
SMTP_USER=your_email
SMTP_PASS=your_app_password
```

**Required variables (frontend):**
```
NEXT_PUBLIC_API_URL=http://localhost:5000/api
```

---

### 3. Run with Docker (Recommended)

From the project root:

```bash
docker-compose up -d
```

This starts:
- PostgreSQL on port `5432`
- Backend API on port `5000` (Swagger at `/swagger`)
- Frontend on port `3000`

---

### 4. Run Without Docker (Local Development)

#### Backend (ASP.NET Core)
```bash
cd backend
dotnet restore
dotnet ef database update   # Apply migrations
dotnet run --urls="https://localhost:5001;http://localhost:5000"
```
The API will be available at `http://localhost:5000` and Swagger at `http://localhost:5000/swagger`.

#### Frontend (Next.js)
```bash
cd frontend
npm install
npm run dev
```
Open `http://localhost:3000` in your browser.

---

### 5. Seed Demo Data

The application includes a **data seeder** that runs on first start (if the database is empty). It creates:

- **Admin**: `admin@example.com` / `Admin@123`
- **Teacher**: `teacher@example.com` / `Teacher@123`
- **Student**: `student@example.com` / `Student@123`
- Sample classes, subjects, and assignments.

To manually run the seeder (if not automatically triggered):
```bash
cd backend
dotnet run --seed
```

---

## 🧪 Running Tests

Unit tests are located in the `backend/Tests` folder. To run them:

```bash
cd backend
dotnet test
```

This executes all tests covering business rules, authorization, and submission workflows.

---

## 🔐 Demo Credentials

| Role      | Email                      | Password    |
|-----------|----------------------------|-------------|
| **Admin** | `admin@example.com`        | `Admin@123` |
| **Teacher**| `teacher@example.com`      | `Teacher@123` |
| **Student**| `student@example.com`      | `Student@123` |

> ⚠️ These are for **testing purposes only**. Change them in production.

---

## 📝 Assumptions

- Each student belongs to exactly one class (enforced by `ClassId` in `Users`).
- A teacher can be assigned to multiple class-subject pairs (via `TeacherAssignments`).
- A submission is allowed **only once** per assignment per student (unique constraint on `(AssignmentId, StudentId)`).
- Submissions are text-based (no file uploads in this version; can be extended).
- The `Status` field in `Submissions` tracks whether the submission is pending, graded, or resubmitted.
- Role-based access is enforced at the API level using JWT claims.
- All timestamps are in UTC.

---

## ⚠️ Known Limitations

- **File uploads** are not supported – submissions are plain text. Future iterations could add file attachments.
- **Email notifications** are not implemented in the current version (SMTP config is present but unused).
- **Pagination & filtering** are partially implemented; not all endpoints support advanced querying.
- **Soft delete** is not used – records are permanently removed.
- **Draft assignments** are visible only to the creator teacher (other teachers/admins cannot see them).
- The frontend is not fully responsive on all mobile devices – UI is optimized for desktop.

---

## 🛠️ Future Improvements

- Add file uploads (PDF, images) for submissions.
- Implement real-time notifications (SignalR) for new assignments and grading.
- Add advanced filtering, sorting, and pagination on all list endpoints.
- Introduce a "Re-submission" feature with version history.
- Add unit tests for all controllers and services.

---

## 📄 License

This project is developed as part of a recruitment assignment for **OnnoRokom Projukti Limited**. All rights reserved.

---

## 👥 Contributors

- Your Name (https://github.com/yourusername)

---

## 📧 Contact

For any issues, please contact: hrd@onnorokom.com
```

---

### How to Use

1. Copy the entire block above into your `README.md`.
2. Replace placeholders:
   - `yourusername` in the clone URL.
   - `your_super_secret_key_here` with a real key.
   - `your_issuer`, `your_audience` with your own values.
   - Adjust database connection details if using MongoDB instead of PostgreSQL.
3. If you're not using Docker, adapt the "Run without Docker" sections accordingly.
4. Fill in your actual demo credentials if you change them.
5. Update the "Known Limitations" based on your implementation.

This README meets all the requirements listed in the project brief and includes the ER diagram you requested. Good luck with your submission!