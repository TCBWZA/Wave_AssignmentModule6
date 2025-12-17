using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using AssignmentModule6.Classes;
using NUnit.Framework;

namespace AssignmentModule6.Tests;

[TestFixture]
public class ControllersIntegrationTests
{
    private HttpClient _httpClient = null!;
    private readonly string _validApiToken = "ThisIsANewToken";
    private const string BaseUrl = "http://localhost:5030/";

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _httpClient?.Dispose();
    }

    private HttpClient CreateClient()
    {
        var client = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };
        return client;
    }

    [Test]
    public async Task GetAllCustomers_WithoutToken_ShouldReturnSuccess()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("api/customers");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task GetCustomer_WithValidId_ShouldReturnCustomer()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("api/customers/5");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var customer = await response.Content.ReadFromJsonAsync<Customer>();
        Assert.That(customer, Is.Not.Null);
        Assert.That(customer!.Id, Is.EqualTo(5));
    }

    [Test]
    public async Task GetCustomer_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("api/customers/99999");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task DeleteCustomer_WithoutToken_ShouldReturnUnauthorized()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.DeleteAsync("api/customers/1");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task DeleteCustomer_WithValidToken_ShouldReturnNoContent()
    {
        // Arrange
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("X-API-Key", _validApiToken);

        // Act
        var response = await client.DeleteAsync("api/customers/1");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
    }

    [Test]
    public async Task GetCustomerInvoices_WithValidId_ShouldReturnInvoices()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("api/customers/2/Invoices");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var invoices = await response.Content.ReadFromJsonAsync<List<Invoice>>();
        Assert.That(invoices, Is.Not.Null);
    }

    [Test]
    public async Task GetAllPhoneNumbers_ShouldReturnSuccess()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("api/phonenumbers");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var phoneNumbers = await response.Content.ReadFromJsonAsync<List<PhoneNumber>>();
        Assert.That(phoneNumbers, Is.Not.Null);
    }

    [Test]
    public async Task GetPhoneNumbersByCustomer_WithValidId_ShouldReturnPhoneNumbers()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("api/phonenumbers/customer/3");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var phoneNumbers = await response.Content.ReadFromJsonAsync<List<PhoneNumber>>();
        Assert.That(phoneNumbers, Is.Not.Null);
    }

    [Test]
    public async Task DeletePhoneNumber_WithoutToken_ShouldReturnUnauthorized()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.DeleteAsync("api/phonenumbers/1");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task DeletePhoneNumbersByCustomer_WithValidToken_ShouldReturnNoContent()
    {
        // Arrange
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("X-API-Key", _validApiToken);

        // Act
        var response = await client.DeleteAsync("api/phonenumbers/customer/4");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
    }

    [Test]
    public async Task CreateCustomer_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var client = CreateClient();
        var newCustomer = new Customer
        {
            Id = 999,
            Name = "Test Customer",
            Email = "test@example.com"
        };
        var content = new StringContent(
            JsonSerializer.Serialize(newCustomer),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await client.PostAsync("api/customers", content);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var customer = await response.Content.ReadFromJsonAsync<Customer>();
        Assert.That(customer, Is.Not.Null);
        Assert.That(customer!.Id, Is.EqualTo(999));
    }

    [Test]
    public async Task CreatePhoneNumber_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var client = CreateClient();
        var newPhoneNumber = new PhoneNumber
        {
            Id = 9999,
            CustomerId = 5,
            Number = "555-1234",
            Type = "Mobile"
        };
        var content = new StringContent(
            JsonSerializer.Serialize(newPhoneNumber),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await client.PostAsync("api/phonenumbers", content);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var phoneNumber = await response.Content.ReadFromJsonAsync<PhoneNumber>();
        Assert.That(phoneNumber, Is.Not.Null);
        Assert.That(phoneNumber!.Id, Is.EqualTo(9999));
    }
}