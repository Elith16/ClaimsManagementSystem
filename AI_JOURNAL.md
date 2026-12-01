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

