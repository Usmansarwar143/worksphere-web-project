# 💼 WorkSphere — AI-Powered Resume Screening & Job Matching Platform

<p align="center">
  <img src="https://img.shields.io/badge/Backend-ASP.NET%20Core%208-512BD4?style=for-the-badge&logo=dotnet" />
  <img src="https://img.shields.io/badge/Frontend-React%2019%20%2B%20Vite-61DAFB?style=for-the-badge&logo=react" />
  <img src="https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver" />
  <img src="https://img.shields.io/badge/Auth-JWT%20Bearer-black?style=for-the-badge&logo=jsonwebtokens" />
  <img src="https://img.shields.io/badge/Architecture-Clean%20Architecture-blueviolet?style=for-the-badge" />
</p>

---

## 📌 Overview

WorkSphere is a production-grade **AI-powered resume screening and job matching platform** that enables recruiters to post jobs and automatically rank candidates through intelligent resume analysis, skill extraction, and weighted job matching.

Built with a clean, scalable architecture — **ASP.NET Core 8 Web API** on the backend following Clean Architecture principles, and a modern **React 19 + Vite + TypeScript** frontend with smooth animations and a recruiter-focused dashboard.

> **Course:** Web Engineering — Semester Project  
> **Instructor:** Engr. Umair Ayaz Kamangar  
> **Developers:** Muhammad Usman & Asma Channa  
> **Institution:** Sukkur IBA University

---

## 🎯 Problem Statement

Manual resume screening is slow, inconsistent, and doesn't scale. Recruiters spend hours reading resumes that may not even match the job requirements. **WorkSphere** automates the entire process — upload resumes, define required skills and weights, and let the algorithm rank every candidate with a precise match score and breakdown.

---

## ✨ Features

- 📄 **PDF Resume Parsing** — extracts raw text and skills automatically from uploaded resumes
- 🧠 **Weighted Skill Matching** — each job skill has a configurable weight (1–5) for precise scoring
- 🏆 **Candidate Ranking** — all applicants ranked by final match score with missing skills highlighted
- 📊 **Recruiter Dashboard** — analytics and visualizations powered by Recharts
- 🔐 **JWT Authentication** — secure role-based access for Recruiters and Candidates
- 💼 **Job Posting** — recruiters can create and manage job listings with required skill sets
- 📁 **Resume Management** — candidates upload resumes; extracted skills stored for reuse
- 🔍 **Match Breakdown** — every score includes matched skills, missing skills, and experience assessment

---

## 🛠️ Tech Stack

### Backend
| Technology | Purpose |
|---|---|
| ASP.NET Core 8 Web API | REST API framework |
| Entity Framework Core 8 | ORM & database migrations |
| SQL Server / LocalDB | Database |
| PdfPig | PDF text extraction |
| JWT Bearer | Authentication & authorization |
| BCrypt.Net-Next | Password hashing |
| Serilog | Structured logging |
| Swashbuckle / Swagger | API documentation |

### Frontend
| Technology | Purpose |
|---|---|
| React 19 + Vite (TypeScript) | UI framework & build tool |
| Tailwind CSS | Utility-first styling |
| Framer Motion | Animations & transitions |
| Axios | HTTP client with JWT interceptors |
| React Router DOM | Client-side routing |
| Recharts | Dashboard analytics charts |
| React Dropzone | Drag-and-drop file uploads |

---

## 🗂️ Repository Structure

```
WorkSphere/
│
├── src/
│   ├── WorkSphere.Domain/         # Core entities, interfaces, enums (zero dependencies)
│   ├── WorkSphere.Application/    # Business logic, DTOs, service interfaces, matching algorithm
│   ├── WorkSphere.Infrastructure/ # EF Core, repositories, PDF parser, JWT service, DB seeding
│   └── WorkSphere.API/            # Controllers, middleware, DI config, Swagger, CORS
│
├── client/                             # React 19 + Vite frontend
│   ├── src/
│   │   ├── components/                 # Reusable UI components
│   │   ├── pages/                      # Route-level page components
│   │   ├── services/                   # Axios API call functions
│   │   ├── hooks/                      # Custom React hooks
│   │   └── context/                    # Auth state context
│   └── ...
│
├── tests/                              # Unit & integration tests
├── WorkSphere.slnx                # Visual Studio solution file
├── run_project.bat                     # One-click project runner (Windows)
└── README.md
```

---

## 🧠 Core Matching Algorithm

The heart of WorkSphere is a weighted scoring algorithm that ranks candidates fairly and transparently.

### Step 1 — Skill Extraction
PDF resumes are parsed using **PdfPig** to extract raw text. Skills are identified by matching against a curated skills dictionary stored in the database.

### Step 2 — Weighted Skill Score
Each job's required skills carry a weight from **1 to 5** (indicating importance).

```
weightedMatched = Σ weight(skill)  for each skill the candidate has
totalWeight     = Σ weight(skill)  for all required skills

skillScore = (weightedMatched / totalWeight) × 100
```

### Step 3 — Experience Bonus
```
candidate experience >= required     →  bonus = 1.0  (full bonus)
candidate experience == required - 1 →  bonus = 0.5  (partial bonus)
otherwise                            →  bonus = 0.0  (no bonus)
```

### Step 4 — Final Score
```
finalScore = (skillScore × 0.80) + (bonus × 20)
```
Score is capped at **100**.

### Output per Candidate
- ✅ Final Match Score
- ✅ Matched Skills list
- ❌ Missing Skills list
- 📋 Experience Match assessment

---

## 🏛️ Clean Architecture

The backend is structured into **four strictly separated layers**:

```
┌─────────────────────────────────────────┐
│         WorkSphere.API             │  ← Controllers, Middleware, DI, Swagger
├─────────────────────────────────────────┤
│     WorkSphere.Infrastructure      │  ← EF Core, Repositories, PDF Parser, JWT
├─────────────────────────────────────────┤
│      WorkSphere.Application        │  ← DTOs, Service Interfaces, Matching Algorithm
├─────────────────────────────────────────┤
│        WorkSphere.Domain           │  ← Entities, Enums, Repository Interfaces (no dependencies)
└─────────────────────────────────────────┘
```

- **Domain** has zero external dependencies — pure C# entities and interfaces
- **Application** contains all business logic and the matching algorithm
- **Infrastructure** implements domain interfaces — databases, file parsing, tokens
- **API** is just the entry point — wires everything up, exposes endpoints

---

## 🗃️ Database Schema

| Entity | Description |
|---|---|
| `Users` | Recruiter or Candidate accounts |
| `Resumes` | Linked to users; stores extracted text and parsed skills |
| `Jobs` | Posted by recruiters with required skills and weights |
| `Applications` | Links Candidate + Job + Resume; stores Match Score and Missing Skills |
| `Skills` | Dictionary of tech and soft skills, categorized for matching |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [Node.js 18+](https://nodejs.org/)
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or VS Code

---

### Option 1 — One-Click Run (Windows)

```bash
run_project.bat
```

This batch file starts both the backend API and the frontend dev server together.

---

### Option 2 — Manual Setup

#### Backend

```bash
cd src/WorkSphere.API
dotnet restore
dotnet ef database update      # applies EF Core migrations
dotnet run
```

Swagger UI will be available at: `https://localhost:{PORT}/swagger`

#### Frontend

```bash
cd client
npm install
npm run dev
```

Frontend will run at: `http://localhost:5173`

---

## 🔐 Authentication & Roles

The platform uses **JWT Bearer tokens** with two user roles:

| Role | Permissions |
|---|---|
| **Recruiter** | Post jobs, view all applicants, see ranked candidates, manage skill weights |
| **Candidate** | Upload resume, apply to jobs, view application status and match score |

---

## 📡 API Endpoints (Key)

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/auth/register` | Register as Recruiter or Candidate |
| `POST` | `/api/auth/login` | Login and receive JWT token |
| `POST` | `/api/resume/upload` | Upload PDF resume (Candidate) |
| `GET` | `/api/resume` | Get parsed resume with extracted skills |
| `POST` | `/api/job` | Create a job posting (Recruiter) |
| `GET` | `/api/job` | List all available jobs |
| `POST` | `/api/job/{id}/apply` | Apply to a job with a resume |
| `GET` | `/api/job/{id}/rankings` | Get ranked candidates for a job (Recruiter) |

> Full API documentation available at `/swagger` when the backend is running.

---

## 👥 Team

| Name | Role | GitHub |
|------|------|--------|
| **Muhammad Usman** | Backend Architecture, Matching Algorithm, API, Database Design, Integration | [@Usmansarwar143](https://github.com/Usmansarwar143) |
| **Asma Channa** | Frontend Development, UI/UX, Dashboard Analytics, Testing | [@asma-13](https://github.com/asma-13) |

> **Instructor:** Engr. Umair Ayaz Kamangar  
> **Course:** Web Engineering  
> **Institution:** Sukkur IBA University

---

## 📜 License

Developed as an academic semester project at Sukkur IBA University. Feel free to reference or build on this work with proper attribution.

---

## 🙏 Acknowledgments

- [PdfPig](https://github.com/UglyToad/PdfPig) — PDF text extraction for .NET
- [Ultralytics](https://github.com/ultralytics) — inspiration for clean ML pipeline design
- [Recharts](https://recharts.org/) — dashboard visualizations
- [Framer Motion](https://www.framer.com/motion/) — frontend animations

---

<p align="center">WorkSphere · Built with ASP.NET Core 8 · React 19 · Clean Architecture · SQL Server &nbsp;|&nbsp; Sukkur IBA University &nbsp;|&nbsp; 2026</p>
