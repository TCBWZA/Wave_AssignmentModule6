using Microsoft.AspNetCore.Mvc;
using AssignmentModule6.Classes;
using AssignmentModule6.Attributes;

namespace AssignmentModule6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ILogger<CustomersController> _logger;
    public CustomersController(ILogger<CustomersController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Get all customers
    /// </summary>
    /// <returns>List of all customers</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<Customer>> GetAllCustomers()
    {
        _logger.LogDebug("GetAllCustomers: Retrieving all customers");
        var customers = AppDB.GetCustomerList();
        _logger.LogDebug("GetAllCustomers: Returned {Count} customers", customers.Count);
        return Ok(customers);
    }

    /// <summary>
    /// Get a specific customer by ID
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>Customer details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Customer> GetCustomer(long id)
    {
        _logger.LogDebug("GetCustomer: Retrieving customer with ID {CustomerId}", id);
        var customer = AppDB.FindCustomer(id);

        if (customer == null)
        {
            _logger.LogDebug("GetCustomer: Customer with ID {CustomerId} not found", id);
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        // Populate phone numbers from _phones
        customer.PhoneNumbers = AppDB.GetPhoneNumbersByCustomer((int)id);
        customer.Invoices = AppDB.GetInvoicesByCustomer((int)id);

        _logger.LogDebug("GetCustomer: Successfully retrieved customer {CustomerId} with {PhoneCount} phone numbers and {InvoiceCount} invoices", 
            id, customer.PhoneNumbers?.Count ?? 0, customer.Invoices?.Count ?? 0);
        return Ok(customer);
    }

    /// <summary>
    /// Create a new customer
    /// </summary>
    /// <param name="customer">Customer object</param>
    /// <returns>Created customer</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Customer> CreateCustomer([FromBody] Customer customer)
    {
        _logger.LogDebug("CreateCustomer: Attempting to create customer with ID {CustomerId}", customer?.Id);

        if (customer == null)
        {
            _logger.LogDebug("CreateCustomer: Customer data is null");
            return BadRequest(new { message = "Customer data is required" });
        }

        if (customer.Id <= 0)
        {
            _logger.LogDebug("CreateCustomer: Invalid customer ID {CustomerId}", customer.Id);
            return BadRequest(new { message = "Customer ID must be greater than 0 (400)" });
        }

        var existingCustomer = AppDB.FindCustomer(customer.Id);
        if (existingCustomer != null)
        {
            _logger.LogDebug("CreateCustomer: Customer with ID {CustomerId} already exists", customer.Id);
            return Conflict(new { message = $"Customer with ID {customer.Id} already exists" });
        }

        var success = AppDB.AddCustomer(customer);
        
        if (!success)
        {
            _logger.LogDebug("CreateCustomer: Failed to create customer with ID {CustomerId}", customer.Id);
            return BadRequest(new { message = "Failed to create customer" });
        }

        _logger.LogDebug("CreateCustomer: Successfully created customer with ID {CustomerId}", customer.Id);
        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
    }

    /// <summary>
    /// Update an existing customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <param name="customer">Updated customer object</param>
    /// <returns>Updated customer</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Customer> UpdateCustomer(long id, [FromBody] Customer customer)
    {
        _logger.LogDebug("UpdateCustomer: Attempting to update customer with ID {CustomerId}", id);

        if (customer == null)
        {
            _logger.LogDebug("UpdateCustomer: Customer data is null");
            return BadRequest(new { message = "Customer data is required" });
        }

        if (id <= 0)
        {
            _logger.LogDebug("UpdateCustomer: Invalid customer ID {CustomerId}", id);
            return BadRequest(new { message = "Customer ID must be greater than 0" });
        }

        var existingCustomer = AppDB.FindCustomer(id);
        if (existingCustomer == null)
        {
            _logger.LogDebug("UpdateCustomer: Customer with ID {CustomerId} not found", id);
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        var success = AppDB.UpdateCustomer(id, customer);
        
        if (!success)
        {
            _logger.LogDebug("UpdateCustomer: Failed to update customer with ID {CustomerId}", id);
            return BadRequest(new { message = "Failed to update customer" });
        }

        // Retrieve the updated customer with all related data
        var updatedCustomer = AppDB.FindCustomer(id);
        if (updatedCustomer != null)
        {
            updatedCustomer.PhoneNumbers = AppDB.GetPhoneNumbersByCustomer((int)id);
            updatedCustomer.Invoices = AppDB.GetInvoicesByCustomer((int)id);
        }

        _logger.LogDebug("UpdateCustomer: Successfully updated customer with ID {CustomerId}", id);
        return Ok(updatedCustomer);
    }

    /// <summary>
    /// Delete a customer by ID (Requires API Key authentication)
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{id}")]
    [ApiKeyAuth]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult DeleteCustomer(long id)
    {
        _logger.LogDebug("DeleteCustomer: Attempting to delete customer with ID {CustomerId}", id);

        var customer = AppDB.FindCustomer(id);
        
        if (customer == null)
        {
            _logger.LogDebug("DeleteCustomer: Customer with ID {CustomerId} not found", id);
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        var success = AppDB.RemoveCustomer((int)id);
        
        if (!success)
        {
            _logger.LogDebug("DeleteCustomer: Failed to delete customer with ID {CustomerId}", id);
            return NotFound(new { message = $"Failed to delete customer with ID {id}" });
        }

        _logger.LogDebug("DeleteCustomer: Successfully deleted customer with ID {CustomerId}", id);
        return NoContent();
    }

    /// <summary>
    /// Get all Invoices for a specific customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>List of Invoices for the customer</returns>
    [HttpGet("{id}/Invoices")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<List<Invoice>> GetCustomerInvoices(long id)
    {
        _logger.LogDebug("GetCustomerInvoices: Retrieving invoices for customer {CustomerId}", id);

        var customer = AppDB.FindCustomer(id);
        
        if (customer == null)
        {
            _logger.LogDebug("GetCustomerInvoices: Customer with ID {CustomerId} not found", id);
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        var invoices = AppDB.GetInvoicesByCustomer((int)id);
        return Ok(invoices);
    }

}