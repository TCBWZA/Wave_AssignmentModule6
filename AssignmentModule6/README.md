# CRM System - RESTful API

RESTful API backend for the Customer Relationship Management (CRM) system.

## 📋 Overview

This is the backend API service for the CRM system, providing endpoints for managing customers, invoices, and phone numbers. Built with ASP.NET Core 8.0 Web API.

## ✨ Features

- 🌐 RESTful API design
- 📚 Swagger/OpenAPI documentation
- 💾 Thread-safe in-memory data storage
- 🔐 API key authentication for delete operations
- 🎲 Automatic sample data generation
- 📊 Comprehensive logging
- 🔄 CORS support
- ✅ Model validation
- ⚡ High-performance concurrent operations
- 🔒 Thread-safe ID generation

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 8.0 Web API
- **Language**: C# 12.0
- **Data Generation**: Bogus library (v35.6.5)
- **API Documentation**: Swashbuckle.AspNetCore (v10.0.1)
- **Data Storage**: Thread-safe in-memory collections (ConcurrentDictionary)
- **Concurrency**: Lock-free reads, fine-grained locking for writes

## 📦 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Port 5030 available (or configure a different port)

## ⚙️ Configuration

### Default Settings

**API URL**: `http://localhost:5030`  
**API URL (HTTPS)**: `https://localhost:7136`  
**API Key**: `ThisIsANewToken`  
**Sample Data**: 50 customers automatically generated on startup

### Configuration Files

#### appsettings.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ApiToken": {
    "StaticToken": "ThisIsANewToken"
  }
}
```

### Changing the API Port

Edit `Properties\launchSettings.json`:

```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "http://localhost:5030",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "https://localhost:7136;http://localhost:5030",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

### Changing the API Key

Update the `StaticToken` value in `appsettings.json`:

```json
{
  "ApiToken": {
    "StaticToken": "YourNewSecureTokenHere"
  }
}
```

**Important**: If you change the API key, also update it in any client applications consuming this API.

## 🚀 Getting Started

### Quick Start

```bash
cd AssignmentModule6
dotnet restore
dotnet run
```

The API will start at: `http://localhost:5030` (or `https://localhost:7136` for HTTPS)

### Verify Installation

Open your browser to: `http://localhost:5030/swagger`

You should see the Swagger UI with all available endpoints.

## 📡 API Endpoints

### Customers

#### Get All Customers
```http
GET /api/Customers
```
Returns a list of all customers with their phone numbers and invoices.

**Response**: 200 OK
```json
[
  {
    "id": 1,
    "name": "Acme Corporation",
    "email": "contact@acme.com",
    "invoices": [...],
    "balance": 15420.50,
    "phoneNumbers": [...]
  }
]
```

#### Get Customer by ID
```http
GET /api/Customers/{id}
```
Returns a specific customer with all related data.

**Parameters**:
- `id` (path, required): Customer ID

**Response**: 200 OK or 404 Not Found

#### Get Customer Invoices
```http
GET /api/Customers/{id}/Invoices
```
Returns all invoices for a specific customer.

**Parameters**:
- `id` (path, required): Customer ID

**Response**: 200 OK or 404 Not Found

#### Create Customer
```http
POST /api/Customers
```
Creates a new customer.

**Request Body**:
```json
{
  "id": 1001,
  "name": "New Customer",
  "email": "new@customer.com",
  "phoneNumbers": [
    {
      "id": 1,
      "customerId": 1001,
      "type": "Mobile",
      "number": "(555) 123-4567"
    }
  ],
  "invoices": []
}
```

**Validation Rules**:
- ID is required and must be > 0
- ID must be unique
- Name is optional (max 100 characters)
- Email is optional (must be valid email format)

**Response**: 201 Created or 400 Bad Request or 409 Conflict

#### Update Customer
```http
PUT /api/Customers/{id}
```
Updates an existing customer (Name and Email only).

**Parameters**:
- `id` (path, required): Customer ID

**Request Body**:
```json
{
  "id": 1001,
  "name": "Updated Name",
  "email": "updated@email.com"
}
```

**Response**: 200 OK or 400 Bad Request or 404 Not Found

#### Delete Customer
```http
DELETE /api/Customers/{id}
```
Deletes a customer and all associated phone numbers and invoices.

**Parameters**:
- `id` (path, required): Customer ID

**Headers**:
- `X-API-KEY`: Required authentication header

**Response**: 204 No Content or 401 Unauthorized or 404 Not Found

### Invoices

#### Get All Invoices
```http
GET /api/Invoices
```
Returns all invoices across all customers.

**Response**: 200 OK

#### Get Invoice by Customer ID and Invoice Number
```http
GET /api/Invoices/{customerId}/{invoiceNumber}
```
Returns a specific invoice.

**Parameters**:
- `customerId` (path, required): Customer ID
- `invoiceNumber` (path, required): Invoice number (e.g., "INV-001")

**Response**: 200 OK or 404 Not Found

#### Get Invoices by Customer
```http
GET /api/Invoices/customer/{customerId}
```
Returns all invoices for a specific customer.

**Parameters**:
- `customerId` (path, required): Customer ID

**Response**: 200 OK or 404 Not Found

#### Create Invoice
```http
POST /api/Invoices
```
Creates a new invoice.

**Request Body**:
```json
{
  "id": 1,
  "invoiceNumber": "INV-2025-001",
  "customerId": 1,
  "invoiceDate": "2025-01-15",
  "amount": 1500.00
}
```

**Validation Rules**:
- Invoice number must start with "INV"
- Customer must exist
- Amount must be greater than 0
- Invoice date cannot be in the future

**Response**: 201 Created or 400 Bad Request or 404 Not Found or 409 Conflict

#### Delete Invoice
```http
DELETE /api/Invoices/{invoiceNumber}
```
Deletes a specific invoice.

**Parameters**:
- `invoiceNumber` (path, required): Invoice number

**Headers**:
- `X-API-KEY`: Required authentication header

**Response**: 204 No Content or 401 Unauthorized or 404 Not Found

#### Delete All Invoices for Customer
```http
DELETE /api/Invoices/customer/{customerId}
```
Deletes all invoices for a specific customer.

**Parameters**:
- `customerId` (path, required): Customer ID

**Headers**:
- `X-API-KEY`: Required authentication header

**Response**: 204 No Content or 401 Unauthorized or 404 Not Found

### Phone Numbers

#### Get All Phone Numbers
```http
GET /api/PhoneNumbers
```
Returns all phone numbers across all customers.

**Response**: 200 OK

#### Get Phone Number by ID
```http
GET /api/PhoneNumbers/{id}
```
Returns a specific phone number.

**Parameters**:
- `id` (path, required): Phone number ID

**Response**: 200 OK or 404 Not Found

#### Get Phone Numbers by Customer
```http
GET /api/PhoneNumbers/customer/{customerId}
```
Returns all phone numbers for a specific customer.

**Parameters**:
- `customerId` (path, required): Customer ID

**Response**: 200 OK or 404 Not Found

#### Create Phone Number
```http
POST /api/PhoneNumbers
```
Creates a new phone number.

**Request Body**:
```json
{
  "id": 1,
  "customerId": 1,
  "type": "Mobile",
  "number": "(555) 123-4567"
}
```

**Validation Rules**:
- Type must be: "Mobile", "Work", or "DirectDial"
- Number must be 10-20 characters
- Customer must exist

**Response**: 201 Created or 400 Bad Request or 404 Not Found or 409 Conflict

#### Delete Phone Number
```http
DELETE /api/PhoneNumbers/{id}
```
Deletes a specific phone number.

**Parameters**:
- `id` (path, required): Phone number ID

**Headers**:
- `X-API-KEY`: Required authentication header

**Response**: 204 No Content or 401 Unauthorized or 404 Not Found

#### Delete All Phone Numbers for Customer
```http
DELETE /api/PhoneNumbers/customer/{customerId}
```
Deletes all phone numbers for a specific customer.

**Parameters**:
- `customerId` (path, required): Customer ID

**Headers**:
- `X-API-KEY`: Required authentication header

**Response**: 204 No Content or 401 Unauthorized or 404 Not Found

## 🔐 Authentication

Delete endpoints require API key authentication.

### Using the API Key

Include the API key in the request header:

```http
X-API-KEY: ThisIsANewToken
```

### Example with cURL

```bash
curl -X DELETE "http://localhost:5030/api/Customers/1" \
     -H "X-API-KEY: ThisIsANewToken"
```

### Example with Swagger UI

1. Open `http://localhost:5030/swagger`
2. Click the **Authorize** button (lock icon)
3. Enter the API key: `ThisIsANewToken`
4. Click **Authorize**
5. Now you can test delete endpoints

## 🎲 Sample Data

The API automatically generates sample data on startup:

- **50 Customers** with realistic names and emails
- **Multiple Invoices** per customer with random amounts
- **Multiple Phone Numbers** per customer of various types

### Customizing Sample Data

Edit `Program.cs` to change the number of generated customers:

```csharp
bool customersCreated = AppDB.CreateCustomers(true, 50); // Change 50 to desired number
```

### Disabling Sample Data

Set the first parameter to `false`:

```csharp
bool customersCreated = AppDB.CreateCustomers(false, 50);
```

## 📁 Project Structure

```
AssignmentModule6/
├── Controllers/
│   ├── CustomersController.cs     # Customer endpoints
│   ├── InvoicesController.cs      # Invoice endpoints
│   └── PhoneNumbersController.cs  # Phone number endpoints
├── Classes/
│   ├── Customer.cs                # Customer model
│   ├── Invoice.cs                 # Invoice model
│   └── PhoneNumber.cs             # Phone number model
├── Attributes/
│   └── ApiKeyAuthAttribute.cs     # API key authentication
├── Properties/
│   └── launchSettings.json        # Launch configuration
├── AppDB.cs                       # In-memory database
├── Bogus.cs                       # Sample data generator
├── Program.cs                     # Application entry point
├── appsettings.json              # Configuration
└── AssignmentModule6.csproj      # Project file
```

## 🧪 Testing

### Using Swagger UI (Recommended)

1. Start the API: `dotnet run`
2. Open browser to: `http://localhost:5030/swagger`
3. Explore and test all endpoints interactively

### Using Postman

Import the OpenAPI specification from:
```
http://localhost:5030/swagger/v1/swagger.json
```

### Using cURL

**Get all customers:**
```bash
curl -X GET "http://localhost:5030/api/Customers"
```

**Get a specific customer:**
```bash
curl -X GET "http://localhost:5030/api/Customers/1"
```

**Create a customer:**
```bash
curl -X POST "http://localhost:5030/api/Customers" \
     -H "Content-Type: application/json" \
     -d '{
       "id": 1001,
       "name": "Test Customer",
       "email": "test@example.com",
       "phoneNumbers": [],
       "invoices": []
     }'
```

**Update a customer:**
```bash
curl -X PUT "http://localhost:5030/api/Customers/1001" \
     -H "Content-Type: application/json" \
     -d '{
       "id": 1001,
       "name": "Updated Customer",
       "email": "updated@example.com"
     }'
```

**Delete a customer:**
```bash
curl -X DELETE "http://localhost:5030/api/Customers/1001" \
     -H "X-API-KEY: ThisIsANewToken"
```

## 🔍 Troubleshooting

### Port Already in Use

**Error**: `Address already in use`

**Solution**:
1. Check what's using port 5030:
   ```bash
   netstat -ano | findstr :5030
   ```
2. Change the port in `launchSettings.json`
3. Update any client applications to use the new port

### API Key Not Working

**Error**: 401 Unauthorized on delete operations

**Solution**:
1. Verify API key in `appsettings.json`
2. Ensure header name is `X-API-KEY` (case-sensitive)
3. Check that the value matches exactly: `ThisIsANewToken`
4. Verify the ApiKeyAuthAttribute is properly configured

### Sample Data Not Generated

**Problem**: No customers appear on startup

**Solution**:
1. Check console logs for errors
2. Verify `CreateCustomers(true, 50)` is called in `Program.cs`
3. Look for the log message: "AppDB initialized: X customers..."
4. Ensure the Bogus package is properly installed

### Swagger Not Loading

**Problem**: Cannot access Swagger UI

**Solution**:
1. Ensure you're in Development mode
2. Check `ASPNETCORE_ENVIRONMENT` is set to `Development`
3. Verify Swashbuckle.AspNetCore package is installed
4. Check the console for any startup errors

### Build Errors

**Problem**: Project won't compile

**Solution**:
1. Restore NuGet packages:
   ```bash
   dotnet restore
   ```
2. Clean and rebuild:
   ```bash
   dotnet clean
   dotnet build
   ```
3. Ensure .NET 8.0 SDK is installed

## ✅ Validation Rules

### Customer
- **ID**: Required, must be > 0, must be unique
- **Name**: Optional, max 100 characters
- **Email**: Optional, must be valid email format

### Invoice
- **Invoice Number**: Required, must start with "INV", must be unique
- **Customer ID**: Required, customer must exist
- **Invoice Date**: Required, cannot be in the future
- **Amount**: Required, must be > 0

### Phone Number
- **Customer ID**: Required, customer must exist
- **Type**: Required, must be "Mobile", "Work", or "DirectDial" (case-sensitive)
- **Number**: Required, 10-20 characters
- **ID**: Required, must be unique

## 📊 Logging

The API includes comprehensive logging:

### Log Levels
- **Debug**: Detailed endpoint execution information
- **Information**: Application lifecycle events (startup, configuration)
- **Warning**: Validation failures, potential issues
- **Error**: Exceptions and errors

### Viewing Logs

Logs appear in the console when running the application. Look for:

- Startup messages with customer count
- Request/response logging for each endpoint
- Validation errors
- API key authentication attempts
- Unhandled exceptions

### Log Configuration

Configure logging in `Program.cs`:

```csharp
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);
```

## 🔒 Thread Safety

The API is fully thread-safe and optimized for concurrent operations:

### Thread-Safe Features
✅ **Lock-free reads** - Multiple threads can read simultaneously without blocking  
✅ **Fine-grained locking** - Separate locks for customers, invoices, and phone numbers  
✅ **Atomic ID generation** - Thread-safe unique ID generation using `Interlocked` operations  
✅ **ConcurrentDictionary** - High-performance thread-safe collections  
✅ **Deadlock-free** - Consistent lock ordering prevents deadlocks  

### Performance Characteristics
- **Read Operations**: O(1) lookup, lock-free, unlimited concurrent readers
- **Write Operations**: O(1) with fine-grained locking, minimal contention
- **ID Generation**: Atomic operations, no locking overhead

### Concurrent Usage Example
```csharp
// Safe to call from multiple threads simultaneously
Parallel.For(0, 1000, i =>
{
    var customer = new Customer { Name = $"Customer {i}" };
    AppDB.AddCustomer(customer); // Thread-safe
    
    var found = AppDB.FindCustomer(customer.Id); // Lock-free read
});
```

### Documentation
For detailed thread-safety documentation, see:
- `Docs/ThreadSafetyImplementation.md` - Complete technical details
- `Docs/ThreadSafetyQuickReference.md` - Quick reference guide

## 🚀 Production Deployment

### Recommendations for Production

1. **Use a real database** instead of in-memory storage (SQL Server, PostgreSQL, etc.)
2. **Implement proper authentication** (JWT, OAuth 2.0, Azure AD, etc.)
3. **Enable HTTPS** with valid SSL/TLS certificates
4. **Add rate limiting** to prevent abuse and DDoS attacks
5. **Implement caching** for frequently accessed data (Redis, Memory Cache)
6. **Add health check endpoints** for monitoring
7. **Use environment variables** for sensitive configuration
8. **Enable detailed error logging** to a file or logging service
9. **Add monitoring and alerting** (Application Insights, Serilog, etc.)
10. **Implement API versioning** for backward compatibility
11. **Add request/response compression** for better performance
12. **Implement pagination** for large data sets
13. **Add CORS policies** specific to your domains
14. **Use a reverse proxy** (IIS, Nginx, Azure App Service)
15. **Implement data backup and recovery** strategies

### Configuration for Production

Create `appsettings.Production.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "yourdomain.com",
  "ApiToken": {
    "StaticToken": "Use-Environment-Variables-Instead"
  }
}
```

### Environment Variables

For production, use environment variables:

```bash
export ASPNETCORE_ENVIRONMENT=Production
export ApiToken__StaticToken=YourSecureProductionToken
```

## 📚 API Response Codes

- **200 OK**: Request succeeded
- **201 Created**: Resource successfully created
- **204 No Content**: Request succeeded, no content to return
- **400 Bad Request**: Invalid request data or validation failure
- **401 Unauthorized**: Missing or invalid API key
- **404 Not Found**: Resource not found
- **409 Conflict**: Resource already exists (duplicate ID)
- **500 Internal Server Error**: Unhandled server error

## 💡 Tips and Best Practices

1. **Use Swagger UI** for testing during development
2. **Check logs** for detailed debugging information
3. **Validate API responses** before integrating with clients
4. **Test authentication** before implementing delete operations
5. **Back up data** before performing bulk delete operations
6. **Use HTTPS** in production environments
7. **Monitor API performance** regularly
8. **Document API changes** for your team

## 📝 Contributing

This is an educational project. Improvements and suggestions are welcome!

## 📄 License

Educational project - see main repository for license information.

---

**API Version**: 1.0  
**Built with**: ASP.NET Core 8.0  
**Last Updated**: December 2025  
**Default Port**: 5030 (HTTP), 7136 (HTTPS)
