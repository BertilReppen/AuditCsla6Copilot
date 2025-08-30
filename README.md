# Audit Library

The Audit library provides functionality for logging and tracking audit entries within applications. It is designed to help developers maintain a record of actions performed by users, along with relevant details such as timestamps and actions taken.

## Features

- Create and manage audit entries
- Store details about user actions
- Easy integration with existing applications

## Getting Started

To get started with the Audit library, follow these steps:

1. **Clone the repository**:
   ```
   git clone <repository-url>
   ```

2. **Navigate to the project directory**:
   ```
   cd Audit/src/Audit
   ```

3. **Restore dependencies**:
   ```
   dotnet restore
   ```

4. **Build the project**:
   ```
   dotnet build
   ```

## Usage

To use the Audit library in your application, add a reference to the Audit project and create instances of the `AuditEntry` class to log actions.

### Example

```csharp
var auditEntry = new AuditEntry
{
    Timestamp = DateTime.Now,
    Action = "UserLogin",
    User = "JohnDoe"
};

// Log the audit entry
```

## Contributing

Contributions are welcome! Please feel free to submit a pull request or open an issue for any enhancements or bug fixes.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.