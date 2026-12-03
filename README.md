\# EduTrack — EF Core Code-First



\## Project Overview



EduTrack is a full-stack Learning Management System developed using ASP.NET Core Web API, Entity Framework Core Code-First, SQL Server and React.



The application provides role-based learning workspaces for Teachers and Students. Teachers can manage courses and learning resources, while Students can browse educational content through a read-only interface.



\## Technology Stack



| Layer | Technology |

|---|---|

| Frontend | React, JavaScript, CSS |

| Build Tool | Vite |

| API Communication | Axios |

| Backend | ASP.NET Core Web API (.NET 9) |

| ORM | Entity Framework Core 9 |

| Database | Microsoft SQL Server |

| Authentication | JWT Bearer Authentication |

| API Documentation | Swagger / OpenAPI |

| Backend Testing | xUnit and Moq |

| Frontend Testing | Jest and React Testing Library |

| Browser Automation | Selenium WebDriver and xUnit |

| Hosting | Kestrel and IIS Express |

| Version Control | Git and GitHub |



\## Application Features



\### Teacher Portal



\- User registration and login

\- Role-based dashboard statistics

\- Course creation, retrieval, updating and deletion

\- Learning resource management

\- Course search and category filtering

\- User profile

\- Light and dark themes



\### Student Portal



\- User registration and login

\- Student dashboard

\- Course browsing and searching

\- Category filtering

\- Learning resource access

\- User profile

\- Read-only permissions



\## Architecture



React Frontend → Axios → REST API Controllers → Services → Repositories → Entity Framework Core → SQL Server



The application uses layered architecture, Dependency Injection, Repository Pattern, DTOs, asynchronous programming and centralized exception handling.



\## Code-First Database Implementation



The database schema is generated from C# entity models and Fluent API configuration.



The ApplicationDbContext manages the following entities:



\- Users

\- Categories

\- Courses

\- Resources



Entity Framework Core migrations manage database creation and schema evolution.



The application demonstrates LINQ queries, navigation properties, projection, change tracking, asynchronous CRUD operations, unique indexes, foreign keys, cascade deletion and seed data.



\## Project Structure



\- EduTrack.CodeFirst.API — ASP.NET Core REST API

\- EduTrack.CodeFirst.Tests — Backend unit tests

\- EduTrack.CodeFirst.SeleniumTests — Browser automation tests

\- FrontEnd — React frontend application

\- Database — Generated migration SQL and verification queries

\- Documentation — Screenshots and testing evidence



\## Prerequisites



\- Visual Studio 2022 with ASP.NET and web development workload

\- .NET 9 SDK

\- SQL Server

\- SQL Server Management Studio

\- Node.js and npm

\- Google Chrome

\- Git



\## Application Setup



1\. Clone the repository and open the Visual Studio solution.

2\. Restore the NuGet packages.

3\. Configure the ConnectionStrings:DefaultConnection value using .NET User Secrets.

4\. Configure Jwt:Key using a cryptographically random Base64-encoded signing key containing at least 32 bytes.

5\. Set EduTrack.CodeFirst.API as the startup project.

6\. Execute Update-Database in Package Manager Console using the Development environment.

7\. Navigate to the FrontEnd directory and execute npm install.

8\. Execute npm run build to build and copy the React frontend into the API project's wwwroot/edutrack directory.

9\. Launch the API using the HTTPS or IIS Express profile.

10\. Register demonstration Teacher and Student accounts.



\## Application URLs



\### HTTPS Profile



\- Website: https://localhost:7162/edutrack/

\- Swagger: https://localhost:7162/swagger

\- Database Health: https://localhost:7162/api/health/database



\### IIS Express Profile



\- Website: https://localhost:44362/edutrack/

\- Swagger: https://localhost:44362/swagger



Local ports may vary according to launch configuration.



\## REST API Modules



| Module | Operations |

|---|---|

| Authentication | Registration, login and profile |

| Categories | Category retrieval |

| Courses | GET, POST, PUT and DELETE |

| Resources | GET, POST, PUT and DELETE |

| Dashboard | Role-based statistics |

| Health | Database connectivity |



\## Automated Testing



| Framework | Test Cases | Passed |

|---|---:|---:|

| xUnit and Moq | 20 | 20 |

| Jest and React Testing Library | 7 | 7 |

| Selenium and xUnit | 6 | 6 |

| \*\*Total\*\* | \*\*33\*\* | \*\*33\*\* |



Selenium covers registration, login, dashboard verification, Teacher CRUD operations, Student authorization restrictions, logout and protected routes.



Run backend tests from the solution directory using dotnet test followed by the backend test project path.



Run frontend tests using npm test from the FrontEnd directory.



Run Selenium tests with the application running and configure EDUTRACK\_URL if the application URL differs from the default. Create demonstration Teacher and Student accounts and at least one course and resource before executing the Selenium suite.



\## Security



\- Password hashing

\- JWT signature and expiry validation

\- Role-based authorization

\- Input validation using Data Annotations

\- Safe DTO-based API responses

\- Parameterized EF Core queries

\- Centralized exception handling

\- Local configuration using .NET User Secrets



This application is an educational implementation. Self-registration as Teacher and browser session storage of JWT tokens are demonstration design choices that require additional security controls for production deployment.



\## Learning Outcomes



This project demonstrates full-stack web development, REST API architecture, ORM-based database operations, EF Core migrations, LINQ, object-oriented programming, React component architecture, Axios integration, authentication, authorization and automated software testing.



\## Project Status



Core application development and automated testing completed. Local deployment and repository verification are performed during final submission.

