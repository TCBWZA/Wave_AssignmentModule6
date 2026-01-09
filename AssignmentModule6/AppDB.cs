using System.Xml.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Collections.Concurrent;
using AssignmentModule6.Classes;
using AssignmentModule6;

namespace AssignmentModule6;

public class AppDB
{
    // Thread-safe collections using ConcurrentDictionary for better concurrency
    private static readonly ConcurrentDictionary<long, Customer> _customers = new();
    private static readonly ConcurrentDictionary<long, Invoice> _invoices = new();
    private static readonly ConcurrentDictionary<int, PhoneNumber> _phones = new();
    
    // Additional indexes for efficient lookups
    private static readonly ConcurrentDictionary<string, long> _invoiceNumberIndex = new();
    
    // Lock objects for operations that need multiple steps to be atomic
    private static readonly object _customerLock = new();
    private static readonly object _invoiceLock = new();
    private static readonly object _phoneLock = new();
    
    // Thread-safe ID generators for globally unique IDs
    private static long _nextCustomerId = 0;
    private static long _nextInvoiceId = 0;
    private static int _nextPhoneNumberId = 0;

    /// <summary>
    /// Generate a globally unique Customer ID in a thread-safe manner
    /// </summary>
    public static long GenerateCustomerId()
    {
        return Interlocked.Increment(ref _nextCustomerId);
    }

    /// <summary>
    /// Generate a globally unique Invoice ID in a thread-safe manner
    /// </summary>
    public static long GenerateInvoiceId()
    {
        return Interlocked.Increment(ref _nextInvoiceId);
    }

    /// <summary>
    /// Generate a globally unique Phone Number ID in a thread-safe manner
    /// </summary>
    public static int GeneratePhoneNumberId()
    {
        return Interlocked.Increment(ref _nextPhoneNumberId);
    }

    public static Customer? FindCustomer(long Id)
    {
        if (Id > 0 && _customers.TryGetValue(Id, out var customer))
        {
            return customer;
        }
        return null;
    }

    public static bool CreateCustomers(bool bogus, int NoCust)
    {
        if (bogus)
        {
            lock (_customerLock)
            {
                var customers = Bogus.GenerateCustomers(NoCust);
                foreach (var customer in customers)
                {
                    _customers.TryAdd(customer.Id, customer);
                }
                return true;
            }
        }
        return false;
    }
    
    public static bool CreateInvoices(List<Customer> customers)
    {
        if (customers != null && customers.Count > 0)
        {
            lock (_invoiceLock)
            {
                foreach (Customer cust in customers)
                {
                    List<Invoice> invoices = Bogus.GenerateInvoices(cust.Id, Random.Shared.Next(1, 5));
                    foreach (Invoice inv in invoices)
                    {
                        _invoices.TryAdd(inv.Id, inv);
                        _invoiceNumberIndex.TryAdd(inv.InvoiceNumber, inv.Id);
                    }
                }
                return true;
            }
        }
        return false;
    }
    
    public static bool CreatePhoneNumbers(List<Customer> customers)
    {
        if (customers != null && customers.Count > 0)
        {
            lock (_phoneLock)
            {
                foreach (Customer cust in customers)
                {
                    List<PhoneNumber> Phones = Bogus.GeneratePhoneNumbers(cust.Id, Random.Shared.Next(1, 3));
                    foreach (PhoneNumber ph in Phones)
                    {
                        _phones.TryAdd(ph.Id, ph);
                    }
                }
                return true;
            }
        }
        return false;
    }

    public static bool AddCustomer(Customer customer)
    {
        if (customer != null)
        {
            lock (_customerLock)
            {
                // Generate a new unique ID if not provided or if ID is 0
                if (customer.Id <= 0)
                {
                    customer.Id = GenerateCustomerId();
                }
                else
                {
                    // Check if the provided ID already exists
                    if (_customers.ContainsKey(customer.Id))
                    {
                        return false;
                    }
                    
                    // Update the ID counter if the provided ID is higher
                    long currentId = Interlocked.Read(ref _nextCustomerId);
                    if (customer.Id > currentId)
                    {
                        Interlocked.Exchange(ref _nextCustomerId, customer.Id);
                    }
                }

                // Add customer
                if (!_customers.TryAdd(customer.Id, customer))
                {
                    return false;
                }

                // Add the customer's invoices to the _invoices collection
                if (customer.Invoices != null && customer.Invoices.Count > 0)
                {
                    lock (_invoiceLock)
                    {
                        foreach (var invoice in customer.Invoices)
                        {
                            invoice.CustomerId = customer.Id;
                            
                            if (invoice.Id <= 0)
                            {
                                invoice.Id = GenerateInvoiceId();
                            }
                            else
                            {
                                long currentInvoiceId = Interlocked.Read(ref _nextInvoiceId);
                                if (invoice.Id > currentInvoiceId)
                                {
                                    Interlocked.Exchange(ref _nextInvoiceId, invoice.Id);
                                }
                            }
                            
                            _invoices.TryAdd(invoice.Id, invoice);
                            _invoiceNumberIndex.TryAdd(invoice.InvoiceNumber, invoice.Id);
                        }
                    }
                }

                // Add the customer's phone numbers to the _phones collection
                if (customer.PhoneNumbers != null && customer.PhoneNumbers.Count > 0)
                {
                    lock (_phoneLock)
                    {
                        foreach (var phoneNumber in customer.PhoneNumbers)
                        {
                            phoneNumber.CustomerId = customer.Id;
                            
                            if (phoneNumber.Id <= 0)
                            {
                                phoneNumber.Id = GeneratePhoneNumberId();
                            }
                            else
                            {
                                int currentPhoneId = Interlocked.CompareExchange(ref _nextPhoneNumberId, 0, 0);
                                if (phoneNumber.Id > currentPhoneId)
                                {
                                    Interlocked.Exchange(ref _nextPhoneNumberId, phoneNumber.Id);
                                }
                            }
                            
                            _phones.TryAdd(phoneNumber.Id, phoneNumber);
                        }
                    }
                }

                return true;
            }
        }

        return false;
    }

    public static bool RemoveCustomer(int id)
    {
        if (id > 0)
        {
            lock (_customerLock)
            {
                if (_customers.TryRemove(id, out var customer))
                {
                    // Also remove any Invoices belonging to the deleted customer
                    lock (_invoiceLock)
                    {
                        var invoicesToRemove = _invoices.Values
                            .Where(i => i.CustomerId == id)
                            .Select(i => i.Id)
                            .ToList();
                        
                        foreach (var invoiceId in invoicesToRemove)
                        {
                            if (_invoices.TryRemove(invoiceId, out var invoice))
                            {
                                _invoiceNumberIndex.TryRemove(invoice.InvoiceNumber, out _);
                            }
                        }
                    }
                    
                    // Remove phone numbers
                    lock (_phoneLock)
                    {
                        var phonesToRemove = _phones.Values
                            .Where(p => p.CustomerId == id)
                            .Select(p => p.Id)
                            .ToList();
                        
                        foreach (var phoneId in phonesToRemove)
                        {
                            _phones.TryRemove(phoneId, out _);
                        }
                    }

                    return true;
                }
            }
        }

        return false;
    }

    public static List<Customer> GetCustomerList()
    {
        var customerList = _customers.Values.ToList();
        
        // Populate related data for each customer
        foreach (var customer in customerList)
        {
            customer.Invoices = GetInvoicesByCustomer((int)customer.Id);
            customer.PhoneNumbers = GetPhoneNumbersByCustomer((int)customer.Id);
        }

        return customerList;
    }
    
    public static Invoice? FindInvoice(string invoiceNumber)
    {
        if (!string.IsNullOrWhiteSpace(invoiceNumber) && 
            _invoiceNumberIndex.TryGetValue(invoiceNumber, out var invoiceId))
        {
            if (_invoices.TryGetValue(invoiceId, out var invoice))
            {
                return invoice;
            }
        }

        return null;
    }
    
    public static Invoice? FindInvoice(long invoiceId)
    {
        if (invoiceId > 0 && _invoices.TryGetValue(invoiceId, out var invoice))
        {
            return invoice;
        }

        return null;
    }

    public static bool AddInvoice(Invoice invoice)
    {
        if (invoice != null && invoice.CustomerId > 0 && !string.IsNullOrWhiteSpace(invoice.InvoiceNumber))
        {
            lock (_invoiceLock)
            {
                // Check if invoice number already exists
                if (_invoiceNumberIndex.ContainsKey(invoice.InvoiceNumber))
                {
                    return false;
                }
                
                // Generate a new unique ID if not provided or if ID is 0
                if (invoice.Id <= 0)
                {
                    invoice.Id = GenerateInvoiceId();
                }
                else
                {
                    // Check if the provided ID already exists
                    if (_invoices.ContainsKey(invoice.Id))
                    {
                        return false;
                    }
                    
                    // Update the ID counter if the provided ID is higher
                    long currentId = Interlocked.Read(ref _nextInvoiceId);
                    if (invoice.Id > currentId)
                    {
                        Interlocked.Exchange(ref _nextInvoiceId, invoice.Id);
                    }
                }
                
                if (_invoices.TryAdd(invoice.Id, invoice))
                {
                    _invoiceNumberIndex.TryAdd(invoice.InvoiceNumber, invoice.Id);
                    return true;
                }
            }
        }
        return false;
    }
    
    public static bool RemoveInvoicesbyCustomer(long customerId)
    {
        if (customerId > 0)
        {
            lock (_invoiceLock)
            {
                var invoicesToRemove = _invoices.Values
                    .Where(i => i.CustomerId == customerId)
                    .Select(i => i.Id)
                    .ToList();
                
                foreach (var invoiceId in invoicesToRemove)
                {
                    if (_invoices.TryRemove(invoiceId, out var invoice))
                    {
                        _invoiceNumberIndex.TryRemove(invoice.InvoiceNumber, out _);
                    }
                }
                
                return invoicesToRemove.Count > 0;
            }
        }
        return false;
    }
    
    public static bool RemovePhonesbyCustomer(long customerId)
    {
        if (customerId > 0)
        {
            lock (_phoneLock)
            {
                var phonesToRemove = _phones.Values
                    .Where(p => p.CustomerId == customerId)
                    .Select(p => p.Id)
                    .ToList();
                
                foreach (var phoneId in phonesToRemove)
                {
                    _phones.TryRemove(phoneId, out _);
                }
                
                return phonesToRemove.Count > 0;
            }
        }
        return false;
    }

    public static bool RemoveInvoice(string invoiceNumber)
    {
        if (!string.IsNullOrWhiteSpace(invoiceNumber))
        {
            lock (_invoiceLock)
            {
                if (_invoiceNumberIndex.TryRemove(invoiceNumber, out var invoiceId))
                {
                    return _invoices.TryRemove(invoiceId, out _);
                }
            }
        }
        return false;
    }
    
    public static List<Invoice> GetInvoicesByCustomer(int customerId)
    {
        if (customerId > 0)
        {
            return _invoices.Values
                .Where(i => i.CustomerId == customerId)
                .ToList();
        }
        return new List<Invoice>();
    }

    public static List<Invoice> GetInvoiceList()
    {
        return _invoices.Values.ToList();
    }
    
    public static void ClearDatabase()
    {
        lock (_customerLock)
        {
            lock (_invoiceLock)
            {
                lock (_phoneLock)
                {
                    _customers.Clear();
                    _invoices.Clear();
                    _phones.Clear();
                    _invoiceNumberIndex.Clear();
                    
                    // Reset ID counters
                    Interlocked.Exchange(ref _nextCustomerId, 0);
                    Interlocked.Exchange(ref _nextInvoiceId, 0);
                    Interlocked.Exchange(ref _nextPhoneNumberId, 0);
                }
            }
        }
    }
    
    public static int GetCustomerCount()
    {
        return _customers.Count;
    }
    
    public static int GetInvoiceCount()
    {
        return _invoices.Count;
    }
    
    public static int GetPhoneNumberCount()
    {
        return _phones.Count;
    }

    public static string SerializeCustomersToJson(List<Customer>? customers)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        if (customers == null || customers.Count == 0)
            return "[]";

        return JsonSerializer.Serialize(customers, options);
    }
    
    public static string SerializeInvoicesToJson(List<Invoice>? invoices)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        if (invoices == null || invoices.Count == 0)
            return "[]";

        return JsonSerializer.Serialize(invoices, options);
    }
    
    public static string SerializeCustomerToJson(Customer? customer)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        if (customer == null)
            return "[]";

        return JsonSerializer.Serialize(customer, options);
    }
    
    public static string SerializeInvoiceToJson(Invoice? invoice)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        if (invoice == null)
            return "[]";

        return JsonSerializer.Serialize(invoice, options);
    }
    
    public static List<PhoneNumber> GetPhoneNumbersByCustomer(int customerId)
    {
        if (customerId > 0)
        {
            return _phones.Values
                .Where(p => p.CustomerId == customerId)
                .ToList();
        }
        return new List<PhoneNumber>();
    }
    
    public static List<PhoneNumber> GetPhoneNumbersList()
    {
        return _phones.Values.ToList();
    }

    public static PhoneNumber? FindPhoneNumber(int id)
    {
        if (id > 0 && _phones.TryGetValue(id, out var phoneNumber))
        {
            return phoneNumber;
        }

        return null;
    }

    public static bool AddPhoneNumber(PhoneNumber phoneNumber)
    {
        if (phoneNumber != null && phoneNumber.CustomerId > 0)
        {
            lock (_phoneLock)
            {
                // Generate a new unique ID if not provided or if ID is 0
                if (phoneNumber.Id <= 0)
                {
                    phoneNumber.Id = GeneratePhoneNumberId();
                }
                else
                {
                    // Check if the provided ID already exists
                    if (_phones.ContainsKey(phoneNumber.Id))
                    {
                        return false;
                    }
                    
                    // Update the ID counter if the provided ID is higher
                    int currentId = Interlocked.CompareExchange(ref _nextPhoneNumberId, 0, 0);
                    if (phoneNumber.Id > currentId)
                    {
                        Interlocked.Exchange(ref _nextPhoneNumberId, phoneNumber.Id);
                    }
                }
                
                return _phones.TryAdd(phoneNumber.Id, phoneNumber);
            }
        }
        return false;
    }

    public static bool RemovePhoneNumber(int id)
    {
        if (id > 0)
        {
            lock (_phoneLock)
            {
                return _phones.TryRemove(id, out _);
            }
        }
        return false;
    }

    public static bool UpdateCustomer(long id, Customer updatedCustomer)
    {
        if (id <= 0 || updatedCustomer == null)
        {
            return false;
        }

        lock (_customerLock)
        {
            if (_customers.TryGetValue(id, out var existingCustomer))
            {
                // Update only the basic properties (Name and Email)
                existingCustomer.Name = updatedCustomer.Name;
                existingCustomer.Email = updatedCustomer.Email;
                return true;
            }
        }

        return false;
    }
}
