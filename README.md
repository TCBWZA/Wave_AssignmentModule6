# Wave Assignment Module 6 - API Client Library

.NET 8 RESTful API Client library implementation with comprehensive error handling, asynchronous operations, and authentication support.

## Project Overview

This was created to allow locked down workstations to have access to a sample API for students to work against as part of their learning for Module 6.

This repository contains a complete API Client library project that demonstrates:
- RESTful API client implementation using `HttpClient`
- Asynchronous programming patterns with `async`/`await`
- Robust error handling for network and HTTP errors
- API authentication with custom headers
- JSON serialization/deserialization with `System.Text.Json`
- Thread-safe operations and concurrent request handling
- Comprehensive example usage scenarios

## Repository Structure

```
Wave_AssignmentModule6/
├── AssignmentModule6/              # Main API project
│   ├── Controllers/                # API controllers
│   ├── Classes/                    # Domain models
│   ├── Attributes/                 # Custom attributes
│   ├── Docs/                       # Project documentation
│   └── README.md                   # API documentation
├── AssignmentModule6.Tests/        # Unit tests
├── Wave_AssignmentModule6.sln      # Solution file
├── README.md                       # This file
└── .gitignore                      # Git ignore rules
```

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Visual Studio 2022 (or later) / VS Code / Rider
- Git

### Clone the Repository

```bash
git clone https://github.com/TCBWZA/Wave_AssignmentModule6.git
cd Wave_AssignmentModule6
```

### Build the Project

```bash
dotnet restore
dotnet build
```

### Run the API

```bash
cd AssignmentModule6
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5030`
- HTTPS: `https://localhost:7136`
- Swagger UI: `http://localhost:5030/swagger`

### Run Tests

```bash
cd AssignmentModule6.Tests
dotnet test
```

## Documentation

For detailed API documentation, see [AssignmentModule6/README.md](AssignmentModule6/README.md)

### Key Documentation Files

- **[Requirements.md](AssignmentModule6/Docs/Requirements.md)** - Project requirements and specifications
- **[assessment.md](AssignmentModule6/Docs/assessment.md)** - Assessment checklist
- **[ThreadSafetyImplementation.md](AssignmentModule6/Docs/ThreadSafetyImplementation.md)** - Thread safety details
- **[API README](AssignmentModule6/README.md)** - Complete API documentation

## Features

### API Client Functionality
- `GetAsync` - Retrieve resources  
- `PostAsync` - Create new resources  
- `DeleteAsync` - Remove resources  
- `GetFromJSON` - Deserialize responses  

### Error Handling
- Network error handling  
- HTTP error handling (4xx, 5xx)  
- Meaningful error messages  
- Exception logging  

### Configuration
- Configurable base URL  
- Custom header support  
- API key authentication (`X-API-Key`)  
- Token-based authentication  

### Async Programming
- All operations use `async`/`await`  
- No blocking calls  
- Proper `Task`/`Task<T>` returns  

### Data Management
- Thread-safe in-memory storage  
- Concurrent operations support  
- Automatic sample data generation  

## Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Language**: C# 12.0
- **Serialization**: System.Text.Json
- **Testing**: NUnit
- **API Documentation**: Swagger/OpenAPI (Swashbuckle)
- **Data Generation**: Bogus library
- **Concurrency**: ConcurrentDictionary, lock-free reads

## API Endpoints

### Customers
- `GET /api/Customers` - Get all customers
- `GET /api/Customers/{id}` - Get customer by ID
- `GET /api/Customers/{id}/Invoices` - Get customer invoices
- `POST /api/Customers` - Create new customer
- `PUT /api/Customers/{id}` - Update customer
- `DELETE /api/Customers/{id}` - Delete customer (requires API key)

### Invoices
- `GET /api/Invoices` - Get all invoices
- `GET /api/Invoices/{customerId}/{invoiceNumber}` - Get specific invoice
- `GET /api/Invoices/customer/{customerId}` - Get invoices by customer
- `POST /api/Invoices` - Create new invoice
- `DELETE /api/Invoices/{invoiceNumber}` - Delete invoice (requires API key)

### Phone Numbers
- `GET /api/PhoneNumbers` - Get all phone numbers
- `GET /api/PhoneNumbers/{id}` - Get phone number by ID
- `GET /api/PhoneNumbers/customer/{customerId}` - Get phone numbers by customer
- `POST /api/PhoneNumbers` - Create phone number
- `DELETE /api/PhoneNumbers/{id}` - Delete phone number (requires API key)

## Authentication

Delete operations require API key authentication:

```http
X-API-KEY: ThisIsANewToken
```

## Example Usage

### Get All Customers

```csharp
var customers = await apiClient.GetAsync<List<Customer>>("/api/Customers");
foreach (var customer in customers)
{
    Console.WriteLine($"{customer.Id}: {customer.Name}");
    foreach (var invoice in customer.Invoices)
    {
        Console.WriteLine($"  Invoice: {invoice.InvoiceNumber} - ${invoice.Amount}");
    }
}
```

### Create New Customer

```csharp
var newCustomer = new Customer
{
    Id = 1001,
    Name = "New Customer",
    Email = "new@customer.com",
    PhoneNumbers = new List<PhoneNumber>
    {
        new() { Type = "Mobile", Number = "(555) 123-4567" },
        new() { Type = "Work", Number = "(555) 987-6543" },
        new() { Type = "DirectDial", Number = "(555) 456-7890" }
    },
    Invoices = new List<Invoice>()
};

var response = await apiClient.PostAsync("/api/Customers", newCustomer);
```

### Delete Customer with Error Handling

```csharp
try
{
    await apiClient.DeleteAsync($"/api/Customers/{customerId}");
    Console.WriteLine("Customer deleted successfully");
}
catch (HttpRequestException ex)
{
    if (ex.StatusCode == HttpStatusCode.NotFound)
    {
        Console.WriteLine("Customer not found");
    }
    else if (ex.StatusCode == HttpStatusCode.Unauthorized)
    {
        Console.WriteLine("API key required");
    }
}
```

## Project Statistics

- **Lines of Code**: ~2,500+
- **Number of Tests**: 15+
- **API Endpoints**: 20+
- **Supported HTTP Methods**: GET, POST, PUT, DELETE
- **Sample Data**: 50 customers, 150+ invoices, 100+ phone numbers

## Assessment Compliance

This project meets all requirements specified in [assessment.md](AssignmentModule6/Docs/assessment.md):

- Project targets .NET 8 and C# 12  
- ApiClient class implemented with all required methods  
- Comprehensive error handling  
- Flexible configuration support  
- Full async/await implementation  
- API key authentication support  
- System.Text.Json for serialization  
- All example scenarios implemented  
- Thread-safe operations  

## Deployment

### Local Development

```bash
dotnet run --project AssignmentModule6
```

### Production Considerations

- Replace in-memory storage with a database (SQL Server, PostgreSQL)
- Implement proper JWT/OAuth authentication
- Enable HTTPS with valid certificates
- Add rate limiting and caching
- Implement health checks and monitoring
- Use environment variables for secrets

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This is an educational project created for Module 6 assignment purposes.

## Author

**TCBWZA**

## Acknowledgments

- ASP.NET Core team for excellent framework
- Bogus library for realistic test data generation
- Swashbuckle team for OpenAPI integration

---

**Built with .NET 8.0** | **Last Updated: January 2026**
