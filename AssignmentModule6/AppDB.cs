using System.Xml.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using AssignmentModule6.Classes;
using AssignmentModule6;

namespace AssignmentModule6;

public class AppDB
{
    private static List<Customer> _customers = new List<Customer>();
    private static List<Invoice> _invoices = new List<Invoice>();
    private static List<PhoneNumber> _phones = new List<PhoneNumber>();

    public static Customer? FindCustomer(long Id)
    {
        if (Id > 0)
        {
            return _customers.Find(i => i.Id == Id);
        }

        return null;
    }

    public static bool CreateCustomers(bool bogus, int NoCust)
    {
        if (bogus)
        {
            _customers = Bogus.GenerateCustomers(NoCust);
            return true;
        }
        return false;
    }
    public static bool CreateInvoices(List<Customer> customers)
    {
        if (customers != null)
        {
            if (customers.Count > 0)
            {
                foreach (Customer cust in customers)
                {
                    // Create a random number of Invoices for the given customer ID
                    List<Invoice> invoices = Bogus.GenerateInvoices(cust.Id, Random.Shared.Next(1, 5));
                    foreach (Invoice inv in invoices)
                    {
                        _invoices.Add(inv);
                    }

                }
            }
        }
        return false;
    }
    public static bool CreatePhoneNumbers(List<Customer> customers)
    {
        if (customers != null)
        {
            if (customers.Count > 0)
            {
                foreach (Customer cust in customers)
                {
                    // Create a random number of Invoices for the given customer ID

                    List<PhoneNumber> Phones = Bogus.GeneratePhoneNumbers(cust.Id, Random.Shared.Next(1, 3));
                    foreach (PhoneNumber ph in Phones)
                    {
                        _phones.Add(ph);
                    }
                }
            }
        }
        return false;
    }

    public static bool AddCustomer(Customer customer)
    {
        if (customer.Id > 0)
        {
            if (FindCustomer(customer.Id) == null)
            {

                if (customer != null)
                {
                    _customers.Add(customer);

                    // Add the customer's invoices to the _invoices collection
                    if (customer.Invoices != null && customer.Invoices.Count > 0)
                    {
                        foreach (var invoice in customer.Invoices)
                        {
                            // Ensure the invoice has the correct CustomerId
                            invoice.CustomerId = customer.Id;
                            _invoices.Add(invoice);
                        }
                    }

                    // Add the customer's phone numbers to the _phones collection
                    if (customer.PhoneNumbers != null && customer.PhoneNumbers.Count > 0)
                    {
                        foreach (var phoneNumber in customer.PhoneNumbers)
                        {
                            // Ensure the phone number has the correct CustomerId
                            phoneNumber.CustomerId = (int)customer.Id;
                            _phones.Add(phoneNumber);
                        }
                    }

                    return true;
                }
            }
        }

        return false;
    }

    public static bool RemoveCustomer(int id)
    {
        if (id > 0)
        {
            Customer? customer = FindCustomer(id);

            if (customer != null)
            {
                _customers.Remove(customer);

                // Also remove any Invoices belonging to the deleted customer
                _invoices.RemoveAll(i => i.CustomerId == id);
                _phones.RemoveAll(p => p.CustomerId == id);

                return true;
            }
        }

        return false;
    }

    public static List<Customer> GetCustomerList()
    {
        foreach (var customer in _customers)
        {
            customer.Invoices = GetInvoicesByCustomer((int)customer.Id);
            customer.PhoneNumbers = GetPhoneNumbersByCustomer((int)customer.Id);
        }

        return _customers;
    }
    public static Invoice? FindInvoice(string invoiceNumber)
    {
        if (!String.IsNullOrWhiteSpace(invoiceNumber) && _invoices != null && _invoices.Count > 0)
        {
            Invoice? invoice = _invoices.Where(i => i.InvoiceNumber == invoiceNumber).FirstOrDefault();

            if (invoice != null)
            {
                return (invoice);
            }
        }

        return null;
    }
    public static Invoice? FindInvoice(long invoiceId)
    {
        if (invoiceId>0 && _invoices != null && _invoices.Count > 0)
        {
            Invoice? invoice = _invoices.Where(i => i.Id == invoiceId).FirstOrDefault();

            if (invoice != null)
            {
                return (invoice);
            }
        }

        return null;
    }
    //public static bool AddInvoice(int customerId, DateTime invoiceDate, string invoiceNumber, decimal amount)
    //{
    //    if (customerId > 0 && !String.IsNullOrWhiteSpace(invoiceNumber))
    //    {
    //        Invoice invoice = new Invoice();
    //        invoice.InvoiceNumber = invoiceNumber;
    //        invoice.CustomerId = customerId;
    //        invoice.InvoiceDate = invoiceDate;
    //        invoice.Amount = amount;
    //        _invoices.Add(invoice);
    //        return true;
    //    }
    //    return false;
    //}
    public static bool AddInvoice(Invoice invoice)
    {
        if (invoice != null &&  invoice.CustomerId > 0 && !String.IsNullOrWhiteSpace(invoice.InvoiceNumber))
        {
            _invoices.Add(invoice);
            return true;
        }
        return false;
    }
    public static bool RemoveInvoicesbyCustomer(long customerId)
    {
        if (customerId > 0)
        {

            _invoices.RemoveAll(i => i.CustomerId == customerId);
            return true;
        }
        return false;
    }
    public static bool RemovePhonesbyCustomer(long customerId)
    {
        if (customerId > 0)
        {

            _phones.RemoveAll(i => i.CustomerId == customerId);
            return true;
        }
        return false;
    }

    public static bool RemoveInvoice(string invoiceNumber)
    {
        if (!String.IsNullOrWhiteSpace(invoiceNumber))
        {
            Invoice? invoice = FindInvoice(invoiceNumber);
            if (invoice != null)
            {
                _invoices.Remove(invoice);
                return true;
            }
        }
        return false;
    }
    public static List<Invoice> GetInvoicesByCustomer(int customerId)
    {
        if (customerId > 0)
        {
            return _invoices.Where(i => i.CustomerId == customerId).ToList();
        }
        return new List<Invoice>();
    }

    public static List<Invoice> GetInvoiceList()
    {
        return _invoices;
    }
    public static void ClearDatabase()
    {
        _customers.Clear();
        _invoices.Clear();
        _phones.Clear();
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

    // Added: serialize a provided list of Customer to a JSON string.
    // Returns an empty JSON array "[]" when the input is null or empty.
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
            return _phones.Where(p => p.CustomerId == customerId).ToList();
        }
        return new List<PhoneNumber>();
    }
    public static List<PhoneNumber> GetPhoneNumbersList()
    {
        return _phones;
    }

    public static PhoneNumber? FindPhoneNumber(int id)
    {
        if (id > 0 && _phones != null && _phones.Count > 0)
        {
            PhoneNumber? phoneNumber = _phones.Where(p => p.Id == id).FirstOrDefault();

            if (phoneNumber != null)
            {
                return phoneNumber;
            }
        }

        return null;
    }

    public static bool AddPhoneNumber(PhoneNumber phoneNumber)
    {
        if (phoneNumber != null && phoneNumber.CustomerId > 0)
        {
            _phones.Add(phoneNumber);
            return true;
        }
        return false;
    }

    public static bool RemovePhoneNumber(int id)
    {
        if (id > 0)
        {
            PhoneNumber? phoneNumber = FindPhoneNumber(id);
            if (phoneNumber != null)
            {
                _phones.Remove(phoneNumber);
                return true;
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

        var existingCustomer = FindCustomer(id);
        if (existingCustomer == null)
        {
            return false;
        }

        // Update only the basic properties (Name and Email)
        // Do not update Id, Invoices, or PhoneNumbers through this method
        existingCustomer.Name = updatedCustomer.Name;
        existingCustomer.Email = updatedCustomer.Email;

        return true;
    }
}
