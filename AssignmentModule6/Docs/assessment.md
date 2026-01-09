# API Client Library Assessment Checklist

## 1. Project Setup
- [ ] Project targets .NET 8
- [ ] Uses C# 12.0

## 2. API Client Functionality
- [ ] `ApiClient` class is implemented
- [ ] Uses `HttpClient` (or RestSharp) for HTTP requests
- [ ] `GetAsync` method implemented
- [ ] `PostAsync` method implemented
- [ ] `DeleteAsync` method implemented
- [ ] `GetfromJSON` method implemented (if using HttpClient)

## 3. Error Handling
- [ ] Network issues are handled gracefully
- [ ] HTTP errors (4xx, 5xx) are caught and handled
- [ ] Error messages are meaningful and informative
- [ ] Exceptions are properly caught and logged

## 4. Configuration
- [ ] Base URL can be configured
- [ ] Token can be configured
- [ ] Custom headers can be set (for authentication)
- [ ] Configuration is flexible and easy to modify

## 5. Asynchronous Programming
- [ ] All network operations use `async`/`await`
- [ ] No blocking calls (no `.Result` or `.Wait()`)
- [ ] Async methods return `Task` or `Task<T>`

## 6. Authentication
- [ ] `X-API-Key` header support implemented
- [ ] Token value is properly set in the header
- [ ] Authentication works for DELETE endpoints

## 7. Serialization
- [ ] Uses `System.Text.Json` for JSON serialization
- [ ] Uses `System.Text.Json` for JSON deserialization
- [ ] No other JSON libraries used (e.g., Newtonsoft.Json)

## 8. Documentation (Not Required)
- [ ] Basic comments explain method functionality
- [ ] Basic comments explain class purposes
- [ ] Code is self-documenting where possible

## 9. Testing (Suggested, Not Required)
- [ ] Unit tests written
- [ ] Tests verify API client methods work correctly

## 10. Dependencies
- [ ] All NuGet packages are publicly available
- [ ] No private or custom packages used

## 11. Code Quality
- [ ] Code is readable and well-formatted
- [ ] Follows naming conventions (PascalCase for classes/methods, camelCase for parameters)
- [ ] Methods have single responsibilities
- [ ] No code duplication
- [ ] Proper use of access modifiers

## 12. Example Usage - Required Demonstrations

### 12.1 GetCustomerDetails Example
- [ ] Creates instance to get customer details
- [ ] Loops through each customer
- [ ] Loops through each invoice per customer
- [ ] Loops through each phone number per customer
- [ ] Displays all retrieved data

### 12.2 PostNewCustomer Example
- [ ] Creates a new customer successfully
- [ ] Customer includes **at least 3 phone numbers**
- [ ] Customer includes **at least 3 invoices**
- [ ] Response is handled correctly

### 12.3 Duplicate Customer Error Handling
- [ ] Attempts to create the same customer again
- [ ] Catches and handles the duplicate entry error
- [ ] Displays appropriate error message (409 Conflict expected)

### 12.4 DeleteCustomer Example (Customer ID 10)
- [ ] First DELETE call successfully removes customer ID 10
- [ ] Response is handled correctly (204 No Content expected)

### 12.5 Delete Non-Existing Customer Error Handling
- [ ] Second DELETE call attempts to delete customer ID 10 again
- [ ] Catches and handles the not found error (404 Not Found expected)
- [ ] Displays appropriate error message

### 12.6 Add Invoice to Existing Customer (ID 5)
- [ ] Creates and posts a new invoice for customer ID 5
- [ ] Invoice is successfully added
- [ ] Response is handled correctly

### 12.7 Add Invoice to Non-Existing Customer Error Handling (ID 99)
- [ ] Attempts to add invoice to customer ID 99
- [ ] Catches and handles the not found error (404 Not Found expected)
- [ ] Displays appropriate error message

## Additional Verification
- [ ] All example scenarios run without crashing
- [ ] Console output is clear and informative
- [ ] Base URL configuration is demonstrated
- [ ] Custom headers configuration is demonstrated
- [ ] Success and error responses are differentiated

---

**Total Items:** 50+

**Completion Status:** _____ / 50+

**Assessment Date:** _____________

**Reviewer:** _____________

**Notes:**