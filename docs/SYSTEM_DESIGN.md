\# Claims Management System — System Design



\## 1. Project Overview



The Claims Management System is a web-based application designed to support motor and property claims processing.



The system allows claimants to submit incidents, track claims, provide additional information and receive decisions. Claims officers can review, assess and process claims while monitoring their workload.



\## 2. Technology Stack



| Component | Technology |

|---|---|

| Frontend | Angular |

| Backend | C# and ASP.NET Core Web API (.NET 10) |

| Database | SQLite |

| ORM | Entity Framework Core |

| Synchronous Communication | REST API |

| Asynchronous Communication | Apache Kafka |

| Container Management | Docker |

| Version Control | Git |



\## 3. System Architecture



The proposed system uses a modular monolith architecture.



The backend is maintained as a single application with separate responsibilities for claims management, workflow processing and reporting.



This approach reduces development and deployment complexity within the limited assessment time.



\## 4. User Roles



\### 4.1 Claimant



\- Submit motor or property claims.

\- View their own claims.

\- Track claim progress.

\- Provide requested information.

\- View claim decisions.



\### 4.2 Claims Officer



\- View incoming claims.

\- Assign claims to themselves.

\- Review and assess claims.

\- Request additional information.

\- Approve, reject or settle claims.

\- Monitor team workload.



\## 5. Proposed Core Entities



| Entity | Responsibility |

|---|---|

| User | Stores claimant and claims officer information. |

| Claim | Stores incident details, claim type, status, assigned officer and financial information. |

| ClaimHistory | Records claim status changes and processing activities. |

| InformationRequest | Records requests for additional information and claimant responses. |



\### Entity Relationships



\- A claimant can submit multiple claims.

\- A claims officer can be assigned multiple claims.

\- A claim can have multiple history records.

\- A claim can have multiple information requests.



\## 6. Claims Lifecycle



The proposed claim statuses are:



\- Submitted

\- UnderReview

\- InformationRequired

\- Approved

\- Rejected

\- Settled



\### Allowed Status Transitions



| Current Status | Allowed Next Status |

|---|---|

| Submitted | UnderReview |

| UnderReview | InformationRequired, Approved, Rejected |

| InformationRequired | UnderReview |

| Approved | Settled |

| Rejected | None |

| Settled | None |



\## 7. Business Rules



\- A claimant should only access their own claims.

\- Only authorized claims officers should assess claims.

\- Invalid status transitions must be rejected.

\- Claim amounts must be positive.

\- Settlement amounts must not be negative.

\- Claim status changes should be recorded in the claim history.

\- Settled and rejected claims cannot be modified through the normal workflow.



\## 8. Communication Strategy



\### REST API



REST API is used for operations that require an immediate response, including:



\- Claim submission.

\- Claim retrieval.

\- Claim assignment.

\- Information requests and responses.

\- Claim assessment and status updates.

\- Dashboard data retrieval.



\### Apache Kafka



Kafka is used for asynchronous claim events.



Proposed events include:



\- ClaimSubmitted

\- ClaimStatusChanged



These events allow background processing without requiring the user to wait for downstream operations.



\## 9. Workload and Liability Reporting



The proposed dashboard will display:



\- Total claims.

\- Unassigned claims.

\- Claims under review.

\- Claims awaiting additional information.

\- Approved, rejected and settled claims.

\- Estimated outstanding liability.



Outstanding liability is provisionally calculated using the estimated unpaid amounts of active claims. Rejected and fully settled claims are excluded.



Amounts in different currencies must not be combined without currency conversion.



\## 10. Development Priorities



\### High Priority



\- Domain models and database configuration.

\- Claim submission and retrieval.

\- Claim assignment.

\- Claim lifecycle and validation.

\- Backend testing.



\### Medium Priority



\- Information requests and responses.

\- Workload and liability reporting.

\- Kafka event integration.

\- Basic Angular interface.



\### Deferred or Time-Permitting Features



\- Production-grade authentication and authorization.

\- Email and SMS notifications.

\- File attachment storage.

\- Advanced reporting.

\- Production deployment.



Any incomplete functionality or simplified security implementation will be documented clearly.



\## 11. Scope and Assumptions



The assessment is deliberately underspecified. The proposed entities, status transitions, business rules and reporting calculations are design decisions rather than explicit assessment requirements.



The implementation will prioritize a reliable backend and meaningful business logic within the assessment time limit.



The application is intended for local execution only and will not use proprietary company information or branding.

