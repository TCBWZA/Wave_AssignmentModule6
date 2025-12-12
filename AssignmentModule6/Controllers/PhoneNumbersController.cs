using Microsoft.AspNetCore.Mvc;
using AssignmentModule6.Classes;
using AssignmentModule6;
using AssignmentModule6.Attributes;

namespace AssignmentModule6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PhoneNumbersController : ControllerBase
{
    private readonly ILogger<PhoneNumbersController> _logger;

    public PhoneNumbersController(ILogger<PhoneNumbersController> logger)
    {
        _logger = logger;
    }


    /// <summary>
    /// Get all phone numbers
    /// </summary>
    /// <returns>List of all phone numbers</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<PhoneNumber>> GetAllPhoneNumbers()
    {
        _logger.LogDebug("GetAllPhoneNumbers: Retrieving all phone numbers");
        var phoneNumbers = AppDB.GetPhoneNumbersList();
        _logger.LogDebug("GetAllPhoneNumbers: Returned {Count} phone numbers", phoneNumbers.Count);
        return Ok(phoneNumbers);
    }

    /// <summary>
    /// Get a specific phone number by ID
    /// </summary>
    /// <param name="id">Phone number ID</param>
    /// <returns>Phone number details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<PhoneNumber> GetPhoneNumber(int id)
    {
        _logger.LogDebug("GetPhoneNumber: Retrieving phone number with ID {PhoneNumberId}", id);
        var phoneNumber = AppDB.FindPhoneNumber(id);
        
        if (phoneNumber == null)
        {
            _logger.LogDebug("GetPhoneNumber: Phone number with ID {PhoneNumberId} not found", id);
            return NotFound(new { message = $"Phone number with ID {id} not found" });
        }

        _logger.LogDebug("GetPhoneNumber: Successfully retrieved phone number {PhoneNumberId} for customer {CustomerId}", id, phoneNumber.CustomerId);
        return Ok(phoneNumber);
    }

    /// <summary>
    /// Get all phone numbers for a specific customer
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>List of phone numbers for the customer</returns>
    [HttpGet("customer/{customerId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<List<PhoneNumber>> GetPhoneNumbersByCustomer(int customerId)
    {
        _logger.LogDebug("GetPhoneNumbersByCustomer: Retrieving phone numbers for customer {CustomerId}", customerId);
        var customer = AppDB.FindCustomer(customerId);
        
        if (customer == null)
        {
            _logger.LogDebug("GetPhoneNumbersByCustomer: Customer with ID {CustomerId} not found", customerId);
            return NotFound(new { message = $"Customer with ID {customerId} not found" });
        }

        var phoneNumbers = AppDB.GetPhoneNumbersByCustomer(customerId);
        _logger.LogDebug("GetPhoneNumbersByCustomer: Retrieved {Count} phone numbers for customer {CustomerId}", phoneNumbers.Count, customerId);
        return Ok(phoneNumbers);
    }

    /// <summary>
    /// Create a new phone number
    /// </summary>
    /// <param name="phoneNumber">Phone number object</param>
    /// <returns>Created phone number</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<PhoneNumber> CreatePhoneNumber([FromBody] PhoneNumber phoneNumber)
    {
        _logger.LogDebug("CreatePhoneNumber: Attempting to create phone number with ID {PhoneNumberId} for customer {CustomerId}", 
            phoneNumber?.Id, phoneNumber?.CustomerId);

        if (phoneNumber == null)
        {
            _logger.LogDebug("CreatePhoneNumber: Phone number data is null");
            return BadRequest(new { message = "Phone number data is required" });
        }

        if (!ModelState.IsValid)
        {
            _logger.LogDebug("CreatePhoneNumber: Model state is invalid");
            return BadRequest(ModelState);
        }

        if (phoneNumber.CustomerId <= 0)
        {
            _logger.LogDebug("CreatePhoneNumber: Invalid customer ID {CustomerId}", phoneNumber.CustomerId);
            return BadRequest(new { message = "Customer ID must be greater than 0" });
        }

        var customer = AppDB.FindCustomer(phoneNumber.CustomerId);
        if (customer == null)
        {
            _logger.LogDebug("CreatePhoneNumber: Customer with ID {CustomerId} not found", phoneNumber.CustomerId);
            return NotFound(new { message = $"Customer with ID {phoneNumber.CustomerId} not found" });
        }

        var existingPhoneNumber = AppDB.FindPhoneNumber(phoneNumber.Id);
        if (existingPhoneNumber != null)
        {
            _logger.LogDebug("CreatePhoneNumber: Phone number with ID {PhoneNumberId} already exists", phoneNumber.Id);
            return Conflict(new { message = $"Phone number with ID {phoneNumber.Id} already exists" });
        }

        var success = AppDB.AddPhoneNumber(phoneNumber);
        
        if (!success)
        {
            _logger.LogDebug("CreatePhoneNumber: Failed to create phone number with ID {PhoneNumberId}", phoneNumber.Id);
            return BadRequest(new { message = "Failed to create phone number" });
        }

        _logger.LogDebug("CreatePhoneNumber: Successfully created phone number {PhoneNumberId} (Type: {Type}, Number: {Number}) for customer {CustomerId}", 
            phoneNumber.Id, phoneNumber.Type, phoneNumber.Number, phoneNumber.CustomerId);
        return CreatedAtAction(nameof(GetPhoneNumber), new { id = phoneNumber.Id }, phoneNumber);
    }

    /// <summary>
    /// Delete all phone numbers for a specific customer (Requires API Key authentication)
    /// </summary>
    /// <param name="customerId">Customer ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("customer/{customerId}")]
    [ApiKeyAuth]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult DeletePhoneNumbersByCustomer(int customerId)
    {
        _logger.LogDebug("DeletePhoneNumbersByCustomer: Attempting to delete all phone numbers for customer {CustomerId}", customerId);

        if (customerId <= 0)
        {
            _logger.LogDebug("DeletePhoneNumbersByCustomer: Invalid customer ID {CustomerId}", customerId);
            return BadRequest(new { message = $"Customer ID must be greater than 0." });
        }

        var success = AppDB.RemovePhonesbyCustomer(customerId);
        
        if (!success)
        {
            _logger.LogDebug("DeletePhoneNumbersByCustomer: Failed to delete phone numbers for customer {CustomerId}", customerId);
            return NotFound(new { message = $"Failed to delete phone numbers for customer {customerId}" });
        }

        _logger.LogDebug("DeletePhoneNumbersByCustomer: Successfully deleted all phone numbers for customer {CustomerId}", customerId);
        return NoContent();
    }

    /// <summary>
    /// Delete a specific phone number by ID (Requires API Key authentication)
    /// </summary>
    /// <param name="id">Phone number ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{id}")]
    [ApiKeyAuth]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult DeletePhoneNumber(int id)
    {
        _logger.LogDebug("DeletePhoneNumber: Attempting to delete phone number with ID {PhoneNumberId}", id);

        if (id <= 0)
        {
            _logger.LogDebug("DeletePhoneNumber: Invalid phone number ID {PhoneNumberId}", id);
            return BadRequest(new { message = $"Phone number ID must be greater than 0." });
        }

        var phoneNumber = AppDB.FindPhoneNumber(id);
        if (phoneNumber == null)
        {
            _logger.LogDebug("DeletePhoneNumber: Phone number with ID {PhoneNumberId} not found", id);
            return NotFound(new { message = $"Phone number with ID {id} not found" });
        }

        var success = AppDB.RemovePhoneNumber(id);
        
        if (!success)
        {
            _logger.LogDebug("DeletePhoneNumber: Failed to delete phone number with ID {PhoneNumberId}", id);
            return NotFound(new { message = $"Failed to delete phone number with ID {id}" });
        }

        _logger.LogDebug("DeletePhoneNumber: Successfully deleted phone number with ID {PhoneNumberId}", id);
        return NoContent();
    }
}