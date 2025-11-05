Template used to create clean architecture C# applications

## Domain
Contains all business rules and persistence interfaces

## Application
Implements use cases using CQRS. For simplicity, the usage of MediatR is allowed even though it violates the dependency rule.

## Infrastructure
Implements persistence interfaces using SQLite.