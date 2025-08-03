# DDD class implementations

## Value Objects

- Value Objects must validate data at construction time.
- Consider making simple value objects `struct`.
- Consider using `record`.

## Entities

### Entity Identifiers

Do not use primitive types or common library types such ad `Guid` as entity IDs. Instead, create a new value type 
or reference type that wraps the common data type. The aim is to strongly type the Ids.

Example of a `Guid`-valued Entity ID:

```csharp
public readonly record struct UserId(Guid Value)
{
    public static implicit operator Guid(UserId userId) => UserId.Value;
    public static implicit operator UserId(Guid value) => new(value);
    public static UserId UserId() => new(UserId.NewGuid());
    public override string ToString() => Value.ToString();
}
```

If the value type is not `Guid`, then the `NewId()` method should be left out.

# Error Handling

- Default: use result pattern
- Validation errors: throw a validation exception
- Methods that may return 0 or 1 values: return a nullable value. Example: `public User? GetById(UserId userId)`

# Data mapping between Entities, DTOs, etc.

- Use manual mapping, e.g. extension methods or static methods. Do not use AutoMapper or similar.

# General Coding Guidelines

- Keep it simple, above all else.
- Aim to keep methods small, preferrably under 10 lines of code.
  - Methods should be on a single abstraction level
  - Use private methods to break down to smaller abstraction levels
