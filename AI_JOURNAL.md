\# AI Working Journal



\## Entry 01 - Assessment Analysis



\### My Prompt

I provided the assessment requirements to ChatGPT and requested step-by-step guidance for developing a claims management platform. I explained that I am using Visual Studio 2026 and am new to C# and Angular.



\### AI Recommendations

\- Use C# and ASP.NET Core Web API for backend development.

\- Use Angular for frontend development.

\- Use SQLite and Entity Framework Core for database management.

\- Use a modular monolith instead of microservices.

\- Use REST API for synchronous operations.

\- Use Kafka for asynchronous claim events.

\- Prioritize backend development before frontend development.



\### My Decision

I decided to accept the proposed technology stack, which includes C#, ASP.NET Core, Angular, SQLite, Entity Framework Core and Kafka.



\### My Reasoning

* C# and Angular match the preferred technologies stated in the assessment.
* SQLite is easier to configure and does not require a separate database server.
* A modular monolith reduces development complexity within the limited assessment time.
* REST API allows users to perform operations and receive immediate responses.
* Kafka supports asynchronous event processing.
* Prioritizing the backend follows the assessment guidelines and allows me to focus on building reliable business logic first.



\## Entry 02 - Development Environment Preparation



\### My Prompt

I requested step-by-step assistance with installing and configuring the required development tools.



\### Challenges Encountered

Initially, only the .NET SDK was detected. Git, Node.js, npm, Angular CLI and Docker were unavailable through Command Prompt.



\### Actions Taken

\- Verified .NET SDK 11.0.100.

\- Installed Git 2.56.1.

\- Installed Node.js 26.14.0 and npm 11.21.3.

\- Installed Angular CLI 22.3.0.

\- Installed Docker Desktop and WSL.

\- Verified Docker by successfully running the hello-world container.

\- Verified the ASP.NET and Node.js development workloads in Visual Studio.



\### Outcome

The required development tools are installed. Project-level compatibility testing is still pending.



\## Entry 03 - Project Initialization and Git Configuration



\### My Prompt

I requested guidance on creating the project structure, initializing Git and configuring my Git identity.



\### AI Recommendations

\- Use ClaimsManagementSystem as a neutral project name.

\- Separate backend, frontend and documentation folders.

\- Use a GitHub no-reply email address for commit privacy.

\- Maintain meaningful Git commits throughout development.



\### Actions Taken

\- Created the ClaimsManagementSystem project folder.

\- Initialized a local Git repository.

\- Configured and verified my Git username and no-reply email.

\- Created backend, frontend and docs folders.

\- Opened AI\_JOURNAL.md to document the development process.



\### Next Step

Create the initial project documentation, make the first Git commit and initialize the ASP.NET Core Web API.

## Entry 04 - Backend Project Setup and Verification



\### My Prompt

I requested step-by-step guidance on creating, configuring and testing an ASP.NET Core Web API project using Visual Studio 2026.



\### AI Recommendations

\- Use .NET 10 LTS for backend development.

\- Use controller-based REST API endpoints.

\- Enable HTTPS and OpenAPI support.

\- Run the backend locally without containerizing it initially.

\- Use Docker for Kafka integration later.

\- Verify the generated API before implementing claims functionality.



\### My Decision

I accepted the recommended backend configuration and decided to verify the generated API before introducing database dependencies and business logic.



\### My Reasoning

* .NET 10 LTS provides a long-term supported framework for backend development. Controller-based APIs provide a structured approach to organizing endpoints.
* Testing the generated API first allows me to identify environment or configuration problems before implementing more complex functionality.
* Running the backend locally also reduces initial setup complexity.



\### Challenges and Overrides

The browser did not open automatically when the backend started. With AI guidance, I located the HTTPS and HTTP URLs through the Visual Studio Output window and manually tested the API endpoint.



No architecture overrides were made during this stage.



\### Actions Taken

\- Created the ClaimsManagement solution.

\- Created the Claims.Api ASP.NET Core Web API project.

\- Selected .NET 10 LTS.

\- Enabled HTTPS, OpenAPI and controllers.

\- Disabled initial container support and Aspire orchestration.

\- Built and launched the backend application.

\- Manually tested the WeatherForecast endpoint through the browser.



\### Outcome

* The backend application started successfully using the .NET 10 runtime.
* The local Git repository was successfully initialized and configured. The AI working journal, README.md and .gitignore files were created and committed to the main branch.
* The first commit was verified using git log --oneline, and git status confirmed a clean working tree.



Local backend URLs:

\- HTTPS: https://localhost:7230

\- HTTP: http://localhost:5043



The GET /weatherforecast endpoint successfully returned five sample records in JSON format.



This confirms that the backend can receive HTTP requests and return JSON responses. Claims functionality has not yet been implemented or tested.



\### Next Step

Commit the verified backend project to Git, design the claims domain model and configure SQLite with Entity Framework Core.

