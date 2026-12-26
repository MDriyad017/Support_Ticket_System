# ER Diagram: Support Ticket System

```mermaid
erDiagram
    USER ||--o{ TICKET : creates
    USER |o--o{ TICKET : "is assigned"
    CATEGORY ||--o{ TICKET : groups
    TICKET ||--o{ TICKET_REPLY : has
    USER ||--o{ TICKET_REPLY : writes
    TICKET ||--o{ ATTACHMENT : has
    USER ||--o{ ATTACHMENT : uploads
    TICKET ||--o{ TICKET_ASSIGNMENT : "assignment history"
    USER ||--o{ TICKET_ASSIGNMENT : receives
    USER ||--o{ TICKET_ASSIGNMENT : "assigned by"
    TICKET ||--o| TICKET_RATING : "rated by"
    USER ||--o{ TICKET_RATING : gives
    USER ||--o{ NOTIFICATION : receives
    TICKET ||--o{ NOTIFICATION : about

    USER {
        guid Id PK
        string FirstName
        string LastName
        string Email UK
        string PhoneNumber "nullable"
        string PasswordHash
        int Role "Customer, SupportAgent, Admin"
        datetime CreatedAt
        datetime ModifiedAt "nullable"
    }
    CATEGORY {
        guid Id PK
        string Name UK
        string Description "nullable"
        datetime CreatedAt
        datetime ModifiedAt "nullable"
    }
    TICKET {
        guid Id PK
        guid CustomerId FK
        guid AssignedAgentId FK "nullable"
        guid CategoryId FK
        string Title
        string Description
        int Status "Open, InProgress, Resolved, Closed"
        int Priority "Low, Medium, High"
        datetime ResolvedAt "nullable"
        datetime ClosedAt "nullable"
        datetime CancelledAt "nullable"
        datetime CreatedAt
        datetime ModifiedAt "nullable"
    }
    TICKET_REPLY {
        guid Id PK
        guid TicketId FK
        guid UserId FK
        string Message
        datetime CreatedAt
        datetime ModifiedAt "nullable"
    }
    ATTACHMENT {
        guid Id PK
        guid TicketId FK
        guid UploadedById FK
        string FileName
        string FilePath
        string ContentType
        long FileSize
        datetime CreatedAt
        datetime ModifiedAt "nullable"
    }
    TICKET_ASSIGNMENT {
        guid Id PK
        guid TicketId FK
        guid AgentId FK
        guid AssignedById FK
        int Status "Pending, Accepted, Rejected, Reassigned"
        datetime RespondedAt "nullable"
        datetime CreatedAt
        datetime ModifiedAt "nullable"
    }
    TICKET_RATING {
        guid Id PK
        guid TicketId FK, UK
        guid CustomerId FK
        int Score "1 to 5"
        string Feedback "nullable"
        datetime CreatedAt
        datetime ModifiedAt "nullable"
    }
    NOTIFICATION {
        guid Id PK
        guid UserId FK
        guid TicketId FK
        string Type "discriminator"
        int NewStatus "nullable, status change only"
        bool IsRead
        datetime CreatedAt
        datetime ModifiedAt "nullable"
    }
```

## Design notes

- `Admin` is a third role: the requirements list two user types, but assignment, priority and history features need an Admin.
- A cancelled ticket has `Status = Closed` and `CancelledAt` set, because the required statuses do not include "Cancelled".
- `Ticket.AssignedAgentId` is the current agent. `TICKET_ASSIGNMENT` keeps the history, used for accept, reject, reassign and "previously handled tickets".
- `NOTIFICATION` is one table for three subclasses (table per hierarchy). The message text comes from `GetMessage()`, so it is not stored.
