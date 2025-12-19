using Microsoft.AspNetCore.Mvc;
using AssignmentModule6.Classes;
using AssignmentModule6.Attributes;

namespace AssignmentModule6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly ILogger<InvoicesController> _logger;

    public InvoicesController(ILogger<InvoicesController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Get all Invoices
    /// </summary>
    /// <returns>List of all Invoices</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<Invoice>> GetAllInvoices()
    {
        _logger.LogDebug("GetAllInvoices: Retrieving all invoices");
        var invoices = AppDB.GetInvoiceList();
        _logger.LogDebug("GetAllInvoices: Returned {Count} invoices", invoices.Count);
        return Ok(invoices);
    }

    /// <summary>
    /// Get a specific invoice by customer ID and invoice number
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <param name="invoiceNumber">Invoice number</param>
    /// <returns>Invoice details</returns>
    [HttpGet("{customerId}/{invoiceNumber}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Invoice> GetInvoice(int customerId, string invoiceNumber)
    {
        _logger.LogDebug("GetInvoice: Retrieving invoice {InvoiceNumber} for customer {CustomerId}", invoiceNumber, customerId);
        var invoice = AppDB.FindInvoice(invoiceNumber);
        
        if (invoice == null)
        {
            _logger.LogDebug("GetInvoice: Invoice {InvoiceNumber} for customer {CustomerId} not found", invoiceNumber, customerId);
            return NotFound(new { message = $"Invoice {invoiceNumber} for customer {customerId} not found" });
        }

        _logger.LogDebug("GetInvoice: Successfully retrieved invoice {InvoiceNumber}", invoiceNumber);
        return Ok(invoice);
    }

    /// <summary>
    /// Get all Invoices for a specific customer
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>List of Invoices for the customer</returns>
    [HttpGet("customer/{customerId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<List<Invoice>> GetInvoicesByCustomer(int customerId)
    {
        _logger.LogDebug("GetInvoicesByCustomer: Retrieving invoices for customer {CustomerId}", customerId);
        var customer = AppDB.FindCustomer(customerId);
        
        if (customer == null)
        {
            _logger.LogDebug("GetInvoicesByCustomer: Customer with ID {CustomerId} not found", customerId);
            return NotFound(new { message = $"Customer with ID {customerId} not found" });
        }

        var invoices = AppDB.GetInvoicesByCustomer(customerId);
        _logger.LogDebug("GetInvoicesByCustomer: Retrieved {Count} invoices for customer {CustomerId}", invoices.Count, customerId);
        return Ok(invoices);
    }

    /// <summary>
    /// Create a new invoice
    /// </summary>
    /// <param name="invoice">Invoice object</param>
    /// <returns>Created invoice</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Invoice> CreateInvoice([FromBody] Invoice invoice)
    {
        _logger.LogDebug("CreateInvoice: Attempting to create invoice {InvoiceNumber} for customer {CustomerId}", 
            invoice?.InvoiceNumber, invoice?.CustomerId);

        if (invoice == null)
        {
            _logger.LogDebug("CreateInvoice: Invoice data is null");
            return BadRequest(new { message = "Invoice data is required" });
        }

        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
                );
            _logger.LogDebug("CreateInvoice: Model state is invalid. Errors: {Errors}", System.Text.Json.JsonSerializer.Serialize(errors));
            return BadRequest(ModelState);
        }

        if (invoice.CustomerId <= 0)
        {
            _logger.LogDebug("CreateInvoice: Invalid customer ID {CustomerId}", invoice.CustomerId);
            return BadRequest(new { message = "Customer ID must be greater than 0" });
        }

        var customer = AppDB.FindCustomer(invoice.CustomerId);
        if (customer == null)
        {
            _logger.LogDebug("CreateInvoice: Customer with ID {CustomerId} not found", invoice.CustomerId);
            return NotFound(new { message = $"Customer with ID {invoice.CustomerId} not found" });
        }

        var existingInvoice = AppDB.FindInvoice(invoice.InvoiceNumber);
        if (existingInvoice != null)
        {
            _logger.LogDebug("CreateInvoice: Invoice {invoicenumber} already exists", invoice.InvoiceNumber);
            return Conflict(new { message = $"Invoice {invoice.InvoiceNumber} for customer {invoice.CustomerId} already exists" });
        }
        existingInvoice = AppDB.FindInvoice(invoice.Id);
        if (existingInvoice != null)
        {
            _logger.LogDebug("CreateInvoice: Invoice {invoice.Id} already exists", invoice.Id);
            return Conflict(new { message = $"Invoice {invoice.Id} already exists" });
        }

        var success = AppDB.AddInvoice(invoice);
        
        if (!success)
        {
            _logger.LogDebug("CreateInvoice: Failed to create invoice {InvoiceNumber}", invoice.InvoiceNumber);
            return BadRequest(new { message = "Failed to create invoice" });
        }

        _logger.LogDebug("CreateInvoice: Successfully created invoice {InvoiceNumber} for customer {CustomerId} with amount {Amount}", 
            invoice.InvoiceNumber, invoice.CustomerId, invoice.Amount);
        return CreatedAtAction(nameof(GetInvoice), new { customerId = invoice.CustomerId, invoiceNumber = invoice.InvoiceNumber }, invoice);
    }

    /// <summary>
    /// Delete a specific invoice by invoice number (Requires API Key authentication)
    /// </summary>
    /// <param name="invoiceNumber">Invoice number</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{invoiceNumber}")]
    [ApiKeyAuth]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult DeleteInvoice(string invoiceNumber)
    {
        _logger.LogDebug("DeleteInvoice: Attempting to delete invoice {InvoiceNumber}", invoiceNumber);

        if (string.IsNullOrWhiteSpace(invoiceNumber))
        {
            _logger.LogDebug("DeleteInvoice: Invoice number is null or empty");
            return BadRequest(new { message = $"Invoice number is required." });
        }

        var invoice = AppDB.FindInvoice(invoiceNumber);
        if (invoice == null)
        {
            _logger.LogDebug("DeleteInvoice: Invoice {InvoiceNumber} not found", invoiceNumber);
            return NotFound(new { message = $"Invoice {invoiceNumber} not found" });
        }

        var success = AppDB.RemoveInvoice(invoiceNumber);
        
        if (!success)
        {
            _logger.LogDebug("DeleteInvoice: Failed to delete invoice {InvoiceNumber}", invoiceNumber);
            return NotFound(new { message = $"Failed to delete invoice {invoiceNumber}" });
        }

        _logger.LogDebug("DeleteInvoice: Successfully deleted invoice {InvoiceNumber}", invoiceNumber);
        return NoContent();
    }

    /// <summary>
    /// Delete all invoices for a specific customer (Requires API Key authentication)
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("customer/{customerId}")]
    [ApiKeyAuth]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult DeleteInvoicebyCustomer(int customerId)
    {
        _logger.LogDebug("DeleteInvoicebyCustomer: Attempting to delete all invoices for customer {CustomerId}", customerId);

        if (customerId <= 0)
        {
            _logger.LogDebug("DeleteInvoicebyCustomer: Invalid customer ID {CustomerId}", customerId);
            return BadRequest(new { message = $"Customer ID must be greater than 0." });
        }

        var success = AppDB.RemoveInvoicesbyCustomer(customerId);
        
        if (!success)
        {
            _logger.LogDebug("DeleteInvoicebyCustomer: Failed to delete invoices for customer {CustomerId}", customerId);
            return NotFound(new { message = $"Failed to delete invoices for customer {customerId}" });
        }

        _logger.LogDebug("DeleteInvoicebyCustomer: Successfully deleted all invoices for customer {CustomerId}", customerId);
        return NoContent();
    }
}