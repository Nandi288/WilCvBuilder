# WilCvBuilder.Web

I’m building this web app to help ICT diploma graduates turn their school projects and GitHub repositories into clean, ready-to-send CVs and simple public portfolio pages without having to format everything from scratch.

**Status:** Still in progress — the core parts are working, and I’m still cleaning things up and adding features.

## What’s built so far
- **Accounts & login:** Users can register, log in, and only see or edit their own projects.
- **Projects:** You can add, edit, and delete your projects.
- **GitHub import:** You can enter a GitHub username to pull in public repos and choose which ones to import.
- **Profiles:** Basic profile editing with a custom link slug and an option to make your portfolio public or private.
- **CV page:** A `/cv` page that puts your saved details into a simple, printable layout.

## What I’m still working on
- Fixing a few layout and data-mapping details on the printable CV page
- Testing edge cases and cleaning up error handling
- Getting it deployed so people can try it online

## Built with
C#, ASP.NET Core MVC (.NET 8), SQL Server, Entity Framework Core, HTML/CSS/JavaScript, and the GitHub API.

## How to run it locally
1. Clone this repo:
   ```bash
   git clone [https://github.com/](https://github.com/)Nandi288/WilCvBuilder.Web.git
   cd WilCvBuilder.Web
