# WilCvBuilder

I’m building this web app to help ICT diploma graduates turn their school projects and GitHub repositories into clean, ready-to-send CVs and simple public portfolio pages without having to format everything from scratch. WilCvBuilder is for South African Work Integrated Learning (WIL) students and graduates.

## Features
- Register, log in, and log out with ASP.NET Core Identity. Accounts lock after 5 failed login attempts.
- Manage your name, institution, qualification, target role, and phone number.
- Create, view, update, and delete projects. Each user only sees their own projects.
- Manage work experience, hackathon, and certification entries. Each user's entries are private to that user.
- Import projects from public GitHub repositories by username, with GitHub API failure logging and a unique per-user repository index to prevent duplicate imports.
- Share a public portfolio at `/p/{slug}`. Portfolios are private by default, supporting POPIA.
- View an ATS-friendly, one-column CV at `/cv` with Work Experience, Certifications, a QR code linking to a public portfolio when available, and a printable layout.
- Format same-month date ranges with day-level detail, such as `2-5 Oct 2026`.
- Run xUnit unit tests for skill parsing, slug validation, and date formatting.
- Get projects from `GET /api/projects`. Login is required; logged-out requests return 401.
- Use the React project filter widget at `/Projects/Widget`.

## Screenshots

![Landing page](docs/landing-page.webp)

The landing page introduces WilCvBuilder and its main actions.

![Projects page](docs/projects-page.webp)

The projects page lists the projects for the logged-in user.

![Project filter](docs/project-filter.webp)

The project filter helps users find projects quickly.

![CV page](docs/cv-page.webp)

The CV page shows an ATS-friendly, one-column CV that can be printed to PDF.

![Public portfolio page](docs/slug-page.webp)

The public portfolio page shares a graduate's profile and projects at a private-by-default portfolio URL.

## Tech stack
ASP.NET Core MVC (.NET 8), EF Core 8, SQL Server LocalDB, ASP.NET Core Identity, GitHub REST API, React with Vite, and Bootstrap.

## Security notes
- POST requests use anti-forgery tokens.
- The logged-in user's identity comes from the login cookie, preventing access to another user's projects.
- View models and DTOs separate application data from database entities.
- EF Core uses parameterised queries.
- Secrets are stored in User Secrets.
- Public pages show only minimum data.

## Getting started
Run these commands from the repository root:

```powershell
git clone https://github.com/Nandi288/WilCvBuilder.git
cd WilCvBuilder\WilCvBuilder.Web
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your LocalDB connection string>"
dotnet ef database update
cd ClientApp
npm install
npm run build
cd ..
dotnet run
```

Then open http://localhost:5154.

## Roadmap
Planned for later, not built yet:
- Paid plans
- Multiple CV templates
- AI bullet-point polisher
- QR code on the CV

## Copyright

© 2026 Nandi. All rights reserved.
This project is published for portfolio review. You may view it, but you may not copy, modify, redistribute or use it commercially without written permission.
