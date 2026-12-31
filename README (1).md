# School Transfer Project

A C# and Blazor web application that helps prospective transfer students compare their academic background with university admission requirements.

**Project status:** Working educational prototype | MSSA Cloud Application Development mini-project | Active development

> **Important:** All university requirements, dates, fees and credit thresholds in this prototype are fictional mock data. Results demonstrate application logic, not official admissions eligibility or a guarantee of acceptance.

## Table of contents

- **[Chapter 1: Project overview](#chapter-1-project-overview)**
  - [1.1 Motivation](#11-motivation)
  - [1.2 Constraints](#12-constraints)
  - [1.3 Assumptions](#13-assumptions)
- **[Chapter 2: Current application](#chapter-2-current-application)**
  - [2.1 Current state](#21-current-state)
    - [2.1.1 Current application screenshots](#211-current-application-screenshots)
  - [2.2 Current features](#22-current-features)
  - [2.3 Conceptual diagram](#23-conceptual-diagram)
  - [2.4 How it works](#24-how-it-works)
- **[Chapter 3: Solution architecture](#chapter-3-solution-architecture)**
  - [3.1 Technology stack](#31-technology-stack)
  - [3.2 Architecture](#32-architecture)
    - [3.2.1 Key project files](#321-key-project-files)
  - [3.3 Architectural decisions](#33-architectural-decisions)
- **[Chapter 4: Eligibility engine and data](#chapter-4-eligibility-engine-and-data)**
  - [4.1 Eligibility rules](#41-eligibility-rules)
  - [4.2 Mock dataset](#42-mock-dataset)
- **[Chapter 5: Getting started and network](#chapter-5-getting-started-and-network)**
  - [5.1 Getting started](#51-getting-started)
    - [5.1.1 Prerequisites](#511-prerequisites)
    - [5.1.2 Run locally](#512-run-locally)
  - [5.2 Network requirements](#52-network-requirements)
- **[Chapter 6: Testing and quality](#chapter-6-testing-and-quality)**
  - [6.1 Manual testing](#61-manual-testing)
  - [6.2 Known limitations](#62-known-limitations)
  - [6.3 Risks](#63-risks)
- **[Chapter 7: Target state and roadmap](#chapter-7-target-state-and-roadmap)**
  - [7.1 Target state](#71-target-state)
  - [7.2 Transition states](#72-transition-states)
  - [7.3 Development roadmap](#73-development-roadmap)
    - [7.3.1 Next iteration](#731-next-iteration)
    - [7.3.2 Longer-term vision](#732-longer-term-vision)
- **[Chapter 8: Lessons learned and author](#chapter-8-lessons-learned-and-author)**
  - [8.1 Lessons learned](#81-lessons-learned)
  - [8.2 Author](#82-author)
- **[Chapter 9: Glossary and topic index](#chapter-9-glossary-and-topic-index)**
  - [9.1 Glossary](#91-glossary)
  - [9.2 Topic index](#92-topic-index)

---

## Chapter 1: Project overview

### 1.1 Motivation

While researching computer science transfer programs, I found that comparing GPA thresholds, prerequisite courses, transfer credits and application deadlines across multiple universities was time-consuming. I wanted to develop a centralized tool that allows a student to enter academic information once and evaluate it against multiple programs.

The current prototype focuses on proving the eligibility workflow before expanding into verified university data, transcript processing and personalized school recommendations.

### 1.2 Constraints

- The MSSA mini-project timebox limits the initial scope to a working eligibility workflow.
- The prototype uses a small, fictional dataset and a single mock major: Computer Science.
- Academic information is entered manually; transcript processing and live admissions data are out of scope for the current version.
- Course names and credit units are standardized for development; institutional equivalencies are not evaluated.
- The application runs locally using Blazor Interactive Server; production hosting and multi-user capacity are unverified.
- Input validation, accessibility review, automated testing and production security controls are incomplete or unverified.

### 1.3 Assumptions

- The applicant provides accurate academic information for the prototype.
- GPA is intended to use a 0.0–4.0 scale, although the current implementation does not fully enforce it.
- Applicant and university credits use the same unit for comparison.
- Standardized course names represent equivalent courses for mock-data testing only.
- The program's application deadline includes the date itself; the current check uses the server's local date.
- A student meets the simulated eligibility criteria only when all six checks pass; this does not guarantee admission.
- The user has a compatible browser and access to the running application server.

## Chapter 2: Current application

### 2.1 Current state

The current state is a functional, locally demonstrated prototype. It uses a manual applicant form, five fictional university programs, six eligibility checks and a basic results display. Applicant and university data are held in memory.

#### 2.1.1 Current application screenshots

- **Applicant form:** Screenshot to be added.
- **University results dashboard:** Screenshot to be added.

### 2.2 Current features

- Home page with navigation to an applicant information form.
- Manual entry of first name, last name, cumulative GPA, intended major and completed transfer credits.
- Dynamically generated prerequisite checkboxes that add or remove courses from the applicant's completed-course list.
- Submission feedback displaying applicant information.
- In-memory collection of five mock university programs.
- Reusable eligibility engine that checks six admission conditions.
- University listings that display an **Eligible** or **Not Eligible** status after submission.

### 2.3 Conceptual diagram

The student enters academic information once. The application compares that information with university requirements and displays a result for each program.

```mermaid
flowchart LR
    A["Applicant form"] --> B["Eligibility engine"]
    C["University requirements"] --> B
    B --> D["Results dashboard"]
```

### 2.4 How it works

1. Open the applicant page using the **Get Started** button.
2. Enter academic information and select completed courses.
3. Click **Submit**.
4. The application evaluates each university against the applicant's information.
5. Review the mock eligibility status for each program.

## Chapter 3: Solution architecture

### 3.1 Technology stack

| Technology | Role |
|---|---|
| C# | Data models, application state and eligibility logic |
| .NET / ASP.NET Core | Application platform and server runtime |
| Blazor | Interactive, component-based web UI |
| Razor and HTML | Page markup, data binding, event handling and dynamic rendering |
| Visual Studio | Development, compilation and local debugging |

The applicant component uses Interactive Server rendering. Verify the exact target framework in the project file (`<TargetFramework>`) before installing the corresponding .NET SDK.

### 3.2 Architecture

The application separates the user interface, data models, mock data and business rules.

```mermaid
flowchart TD
    UI["Applicant.razor — form and results"]
    A["Applicant.cs — student data"]
    D["UniversityData.cs — mock collection"]
    U["University.cs — program requirements"]
    S["EligibilityService.cs — six checks"]
    R["Eligibility status for each program"]
    UI -->|Data binding| A
    D -->|University objects| U
    A --> S
    U --> S
    S -->|Boolean result| R
    R --> UI
```

#### 3.2.1 Key project files

```text
SchoolTransferProject/
├── Components/
│   └── Pages/
│       ├── Home.razor
│       └── Applicant.razor
├── Models/
│   ├── Applicant.cs
│   └── University.cs
├── Data/
│   └── UniversityData.cs
├── Services/
│   └── EligibilityService.cs
└── Program.cs
```

The tree shows the relevant application files, not every generated project file.

- **Applicant:** Stores personal information, nullable GPA, major, completed credits and a list of completed courses.
- **University:** Stores program information, GPA and credit thresholds, required courses, deadlines, transfer availability, application fee and enrollment term.
- **UniversityData:** Provides an in-memory `List<University>`.
- **EligibilityService:** Encapsulates reusable admission-rule checks.
- **Applicant.razor:** Binds user input to the applicant model, handles submission and renders results.

### 3.3 Architectural decisions

The following decisions were made during the design and implementation of the prototype.

| Decision | Rationale | Trade-off |
|---|---|---|
| Use C# and Blazor rather than a desktop UI | Practice web development while applying C# knowledge to an interactive browser-based app | Requires a running application server |
| Use Interactive Server rendering | Enable data binding, checkbox events and submit behavior | Interactive UI depends on a live server connection |
| Separate UI, models, data and services | Keep each part focused on its responsibility and simplify future changes | Requires more files and references than a single-component implementation |
| Store mock university data in memory | Make the prototype feasible without database setup or external integrations | Data is not durable and updates require code changes |
| Use a separate Applicant model | Store applicant information in one object and avoid duplicated properties | Requires updating bindings when the model changes |
| Use generic lists and standardized course names | Simplify course selection, membership checks and university iteration | Exact matching does not resolve real course equivalencies |
| Use six reusable Boolean checks | Isolate and test each eligibility rule before combining them | Overall status does not yet explain every failed rule |
| Instantiate the eligibility service directly | Keep initial integration straightforward for the mini-project | Dependency injection and service abstractions are deferred |

## Chapter 4: Eligibility engine and data

### 4.1 Eligibility rules

| Check | Condition |
|---|---|
| GPA | Applicant GPA is at least the minimum |
| Major | Intended major matches the offered major |
| Transfer credits | Completed credits are at least the minimum |
| Prerequisites | Every required course exists in the applicant's completed-course list |
| Deadline | Application deadline is today or later |
| Transfer availability | Program accepts transfer students |

All six checks must return true for the overall result to be eligible. Application fees and enrollment terms are stored as informational data, not additional eligibility rules.

The master method combines the individual checks with logical AND:

```csharp
public bool CheckEligibility(Applicant applicant, University university)
{
    return CheckGPA(applicant, university) &&
           CheckMajor(applicant, university) &&
           CheckTransferCredit(applicant, university) &&
           CheckPrerequisites(applicant, university) &&
           CheckApplicationDeadline(university) &&
           CheckTransferAvailability(university);
}
```

The prerequisite check iterates through the university's required courses, uses `Contains()` to look for each one in the applicant's list, and returns false as soon as a required course is missing. Additional completed courses do not prevent eligibility.

### 4.2 Mock dataset

The initial dataset covers computer science programs for Fall 2027:

| Program | Minimum GPA | Minimum credits |
|---|---:|---:|
| University of Washington — Seattle | 3.50 | 60 |
| University of Washington — Bothell | 3.00 | 45 |
| Bellevue College | 2.75 | 45 |
| Washington State University | 2.50 | 30 |
| University of Texas at Dallas | 3.25 | 42 |

These are **fictional development values**, not researched admissions requirements. Course names and credit units are standardized solely to simplify the prototype.

## Chapter 5: Getting started and network

### 5.1 Getting started

#### 5.1.1 Prerequisites

- Visual Studio with the ASP.NET and web development workload, or a compatible .NET SDK.
- The SDK matching the target framework specified in the project's `.csproj`.
- A modern web browser.

#### 5.1.2 Run locally

1. Clone or download this repository.
2. Open the solution or project in Visual Studio.
3. Restore dependencies and build the solution.
4. Start the application using the Run button or **F5**.
5. Open the local URL displayed by Visual Studio and select **Get Started**.

Alternatively, from the folder containing the application project file, run:

```bash
dotnet restore
dotnet build
dotnet run
```

Use the local URL printed by the application. These are standard local launch instructions; the exact SDK, repository URL and launch profile should be checked against the final repository.

### 5.2 Network requirements

| Context | Requirement |
|---|---|
| Local development | The browser must be able to reach the local ASP.NET Core server at the URL shown by Visual Studio or `dotnet run`. |
| Interactive functionality | Blazor Interactive Server requires an active client-server connection for UI events and state updates. SignalR typically uses WebSockets when available, with supported fallback transports depending on configuration. |
| Dependency setup | Internet access may be needed to install SDKs or restore dependencies that are not already cached. |
| Current data access | Mock data is stored locally in memory; there is no external university API or database connection in the current workflow. |
| Future hosted application | Plan for HTTPS, correct server and proxy configuration, support for interactive connections, secure access to data services, and appropriate timeout and reconnect behavior. |

Exact local ports, transport configuration, bandwidth requirements, hosted infrastructure and concurrency limits have not been verified. The current application is not documented as a production network deployment.

## Chapter 6: Testing and quality

### 6.1 Manual testing

The following scenarios were exercised through the application's UI during development. This is a manual test record, not an automated unit-test suite.

| Scenario | Observed result |
|---|---|
| 4.0 GPA, 90 credits, matching major, all courses | All five mock programs eligible |
| 3.13 GPA, otherwise qualified | Three eligible and two not eligible |
| 45 transfer credits, otherwise qualified | Four eligible and one not eligible |
| Physics I missing, otherwise qualified | Two eligible and three not eligible |
| Incorrect major | All five not eligible |
| Temporarily expired deadline and closed transfer program | Both affected programs rejected |
| GPA above 4.0 | Accepted by the prototype; validation defect identified |

Exact GPA boundary, empty GPA and no-course cases are recommended for a documented final regression pass; separate outcomes were not recorded. Restore normal mock data after temporary deadline or availability tests.

### 6.2 Known limitations

- The dataset is hardcoded and fictional; real admissions requirements and course equivalencies are not verified.
- GPA validation is incomplete: a value above 4.0 can currently be accepted.
- Major matching is case-sensitive; standardized course names are compared exactly.
- Results are a simple binary status rather than a detailed explanation of failed requirements.
- Data resides in memory; there is no implemented database or transcript import workflow.
- Deadline comparisons use the server's local date.
- No automated test suite, load testing, production deployment or custom security controls have been verified.

### 6.3 Risks

| Risk | Potential impact | Proposed mitigation |
|---|---|---|
| Invalid or incomplete applicant input | Incorrect eligibility result | Enforce server-side validation and show clear error messages |
| Outdated or inaccurate university data | Misleading transfer guidance | Use verified sources, effective dates and a periodic update process |
| Course-equivalency and credit-system differences | Incorrect prerequisite or credit comparisons | Normalize course mappings and credit units; flag uncertain matches for review |
| Applicant data exposure | Privacy or security concerns | Use fictional data for demos; add access controls, data minimization and secure storage before real records are handled |
| Connection interruption | Interactive session or unsaved input may be lost | Plan reconnect handling, user feedback and appropriate persistence |
| Growing datasets and user traffic | Slower evaluation or increased resource use | Measure performance, consider efficient lookup structures and test realistic workloads |
| Expanding scope too early | Delays delivery of working features | Complete and test each transition state before expanding scope |

These mitigations are proposed development work unless already described as implemented.

## Chapter 7: Target state and roadmap

### 7.1 Target state

The target is a centralized school-transfer planning application that can help students identify suitable programs using reliable, up-to-date academic requirements.

- Support multiple majors, universities and enrollment terms nationwide.
- Accept manual academic information and, eventually, securely processed transcript uploads.
- Use verified university requirements and course-equivalency information.
- Display overall eligibility, individual requirement results and missing prerequisites.
- Store applicant and program data persistently, with appropriate privacy and access controls.
- Support optional school-fit comparisons, including cost, location, career opportunities and veteran resources.

The target state describes planned functionality, not features already implemented.

### 7.2 Transition states

| State | Purpose | Exit criteria | Status |
|---|---|---|---|
| 1. Proof of concept | Establish the manual form, mock university dataset and eligibility logic | Demonstrate eligible and ineligible outcomes across the mock programs | Implemented; manual tests performed |
| 2. Validated prototype | Improve input validation and explain eligibility results | Reject invalid inputs, show failed requirements and test boundary cases | Planned |
| 3. Data integration | Replace fictional requirements with verified, structured program information | Track data sources, update dates and course equivalencies; verify sample comparisons | Planned |
| 4. Expanded application | Introduce persistence, safe transcript processing and nationwide coverage | Demonstrate secure data handling, broader program search and reliable results | Planned |
| 5. Personalized planning | Add school-fit criteria and refine the experience | Students can compare eligible programs against their preferences | Future vision |

Each transition builds on the existing application rather than requiring all future features to be developed at once.

### 7.3 Development roadmap

#### 7.3.1 Next iteration

- Validate GPA, credits and required fields and display useful error messages.
- Normalize major input or replace it with a selection list.
- Display individual requirements, missing courses and reasons for ineligibility.
- Improve results layout and accessibility.
- Add automated tests for eligibility rules and edge cases.

#### 7.3.2 Longer-term vision

- Integrate verified, dated university and program requirements.
- Support course equivalencies, credit-system conversions and multiple admission terms.
- Add persistent storage and safe transcript upload/processing.
- Expand nationwide program coverage.
- Compare university fit using tuition, location, career opportunities, veteran resources and other student preferences.

## Chapter 8: Lessons learned and author

### 8.1 Lessons learned

This project provided hands-on experience with object-oriented programming, properties and access modifiers, generic collections, object initialization, Razor data binding, event handling, conditional rendering, reusable methods and early returns.

I also practiced debugging syntax and logical errors, refactoring duplicated state into a model, separating application responsibilities and manually testing each eligibility condition before expanding the scope.

### 8.2 Author

**Dorian Maize**  
MSSA — Cloud Application Development

## Chapter 9: Glossary and topic index

### 9.1 Glossary

| Term | Definition |
|---|---|
| API (Application Programming Interface) | A defined way for software systems to exchange information. External university APIs are not currently integrated. |
| Applicant | The C# model storing a student’s academic information and completed courses. |
| Architecture | The organization of application components and the relationships between them. |
| ASP.NET Core | The .NET web framework supporting the Blazor application. |
| Assumption | A condition treated as true for the purposes of design or testing. |
| Blazor | A .NET framework for building interactive web user interfaces using C# and Razor components. |
| Boolean (bool) | A true or false value used by each eligibility check. |
| Business logic | Rules that determine how an application makes decisions, such as minimum GPA or prerequisite checks. |
| C# | The programming language used to define models, collections and eligibility rules. |
| Constraint | A limit on project scope, available resources, technology or implementation. |
| Course equivalency | A determination that a course from one institution satisfies a requirement at another. Not implemented in this prototype. |
| Data binding (@bind) | Connecting a Razor input element to a C# value so user input and application state stay synchronized. |
| Dependency injection (DI) | Supplying a service to a component rather than creating it directly. Deferred for the eligibility service. |
| Eligibility | Meeting all six simulated admission checks. This is not a guarantee of admission. |
| Encapsulation | Controlling access to information and behavior using classes, fields, properties and access modifiers. |
| Event handler | A method invoked in response to an interaction, such as clicking Submit or changing a checkbox. |
| GPA (Grade Point Average) | A numerical summary of academic performance. The prototype assumes a 0.0–4.0 scale. |
| In-memory storage | Information held in application memory rather than saved durably to a database or file. |
| Input validation | Checking whether information is present, correctly formatted and within acceptable limits. |
| Interactive Server | Blazor rendering mode that processes interactive component events on the server. |
| List<T> | A generic C# collection of items of a specified type, such as universities or course names. |
| Mock data | Fictional information used to develop and test application behavior. |
| MVP (Minimum Viable Product) | The smallest functional version that demonstrates the core workflow. |
| Nullable type | A type that can represent a value or null, such as decimal? for an unanswered GPA. |
| Persistence | Storing data so it can be retrieved across sessions or restarts. |
| Prerequisite | A course or academic requirement that must be satisfied before entering a program. |
| Razor | Syntax combining HTML and C# in Blazor components, such as Applicant.razor. |
| Regression testing | Repeating tests after changes to confirm existing behavior still works. |
| Risk | A potential problem that could affect accuracy, reliability, privacy or delivery. |
| SDK (Software Development Kit) | Development tools needed to build and run applications for a particular platform or framework. |
| Separation of concerns | Dividing the application into distinct responsibilities, such as presentation, data and business logic. |
| SignalR | Technology supporting real-time communication between the application server and interactive browser clients. |
| Target state | The intended future version of the application. |
| Transition state | An intermediate development stage between the current and target states. |
| Transfer credits | Academic credits completed previously that may count toward a new degree program. Actual acceptance must be verified. |
| UI (User Interface) | The screens and controls through which a user interacts with the application. |
| WebSocket | A network protocol that supports an ongoing two-way connection between a browser and a server. |

### 9.2 Topic index

| Topic | Section |
|---|---|
| Admissions rules | [4.1 Eligibility rules](#41-eligibility-rules) |
| Architecture decisions | [3.3 Architectural decisions](#33-architectural-decisions) |
| Architecture diagram | [3.2 Architecture](#32-architecture) |
| Assumptions | [1.3 Assumptions](#13-assumptions) |
| Constraints | [1.2 Constraints](#12-constraints) |
| Course comparisons | [4.1 Eligibility rules](#41-eligibility-rules) |
| Current status | [2.1 Current state](#21-current-state) |
| Demo screenshots | [2.1 Current state](#21-current-state) |
| Development phases | [7.2 Transition states](#72-transition-states) |
| Future features | [7.1 Target state](#71-target-state) |
| Installation and launch | [5.1 Getting started](#51-getting-started) |
| Mock university requirements | [4.2 Mock dataset](#42-mock-dataset) |
| Network and server connectivity | [5.2 Network requirements](#52-network-requirements) |
| Project files | [3.2 Architecture](#32-architecture) |
| Risks and mitigation | [6.3 Risks](#63-risks) |
| Technical limitations | [6.2 Known limitations](#62-known-limitations) |
| Technology choices | [3.1 Technology stack](#31-technology-stack) |
| Testing results | [6.1 Manual testing](#61-manual-testing) |
| User workflow | [2.4 How it works](#24-how-it-works) |
| Validation improvements | [7.3 Development roadmap](#73-development-roadmap) |

