# Core Principles

## CQRS

- Separate data modification (Commands) from data retrieval (Queries).
- Writes use the full Domain model to enforce business rules.
- Reads bypass the Domain model for performance, querying a data source directly and projecting to DTOs.

## Clean Architecture, Hexagonal Architecture

- Four main projects, one per Clean Architecture layer ('Domain', 'Application', 'Infrastructure', and 'Presentation')
- Adher to Clean Architecture dependency principles
- As we are using CQRS, our 'interactors' are called Query Handlers or Command Handlers
- External services, such as LLMs or email sending, are accessed trhough port interfaces, and the implementation of connecting to the services are done in adapter implementations.

## Domain-Driven Design

- Aggregate roots are stored to persistent stoarge through Repositories
- Strtategic DDD concepts, such as Value Objects, Aggregate Roots, Entities, etc. are used.

# Layer Implementations

## C# Project Structure & Dependencies
 
1.  `AICleanTemplate.Api` (Presentation)
    * References: `AICleanTemplate.Application`
2.  `AICleanTemplate.Infrastructure`
    * References: `AICleanTemplate.Application`
3.  `AICleanTemplate.Application` (Orchestration)
    * References: `AICleanTemplate.Domain`
4.  `AICleanTemplate.Domain` (Core Business Logic)
    * References: `AICleanTemplate.SharedKernel`
5.  `AICleanTemplate.SharedKernel`
    * References: None

Any project may refer to the `AICleanTemplate.SharedKernel` project.

## Layer Implementation Guidance

### 1. `AICleanTemplate.Domain`

* **Contents:**
    * Aggregate Roots, Entities, Value Objects.
    * Domain Events.
    * Domain Services.
    * Repository *interfaces* (e.g., `IOrderRepository`).
* **Rules:**
    * All business logic must be inside Aggregate Root methods or in Domain Services.
    * This project must have NO external dependencies (e.g., no EF Core packages).
    * Value objects must validate the data at construction time.
    * Entites' identifiers 

#### 2. `AICleanTemplate.Application`

* **Contents:**
    * Command and Query definitions (use C# `record`s for immutability).
    * Command and Query Handlers (e.g., using the MediatR library).
    * Data Transfer Objects (DTOs) for query results.
    * Port interfaces to external systems, 
* **Rules:**
    * **Command Handlers (Writes):**
        1.  Load the full Aggregate Root using a repository interface.
        2.  Execute the business operation by calling a method on the Aggregate.
        3.  Persist the Aggregate using the repository interface.
    * **Query Handlers (Reads):**
        1.  Bypass repositories and the domain model.
        2.  Query the data source (`DbContext` or Dapper) directly.
        3.  Project the results into a DTO and return it.

#### 3. `AICleanTemplate.Infrastructure`

* **Contents:**
    * EF Core `DbContext`.
    * Concrete implementations of repository interfaces (e.g., `class OrderRepository : IOrderRepository`).
    * Database migrations.
    * Adapters (port interface implementations): clients for any other external services (email, payments, etc.).
* **Rules:**
    * Implement the interfaces defined in the Domain and Application layers. This layer handles all I/O.

#### 4. `AICleanTemplate.Api`

* **Contents:**
    * ASP.NET Core REST controllers.
* **Rules:**
    * Controllers must be "thin."
    * An API endpoint's only responsibilities are:
        1.  Receive an HTTP request.
        2.  Create and send the corresponding Command or Query to the Application layer.
        3.  Return the result as an HTTP response.

#### 5. `AICleanTemplate.SharedKernel`
* **Contents:**
    * Base classes and utilities used by all other projets
    * Should include abstract classes for `Entity`, `AggregateRoot` etc

