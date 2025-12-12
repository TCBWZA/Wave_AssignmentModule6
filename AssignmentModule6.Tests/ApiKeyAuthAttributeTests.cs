using AssignmentModule6.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace AssignmentModule6.Tests;

[TestFixture]
public class ApiKeyAuthAttributeTests
{
    private const string ValidToken = "ThisIsANewToken";
    private const string ApiKeyHeaderName = "X-API-Key";

    private AuthorizationFilterContext CreateAuthorizationFilterContext(string? token)
    {
        var httpContext = new DefaultHttpContext();
        
        // Setup configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Development.json")
            .Build();

        // Setup services
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        httpContext.RequestServices = services.BuildServiceProvider();

        // Add API key header if provided
        if (token != null)
        {
            httpContext.Request.Headers[ApiKeyHeaderName] = token;
        }

        var actionContext = new ActionContext(
            httpContext,
            new RouteData(),
            new ActionDescriptor()
        );

        return new AuthorizationFilterContext(
            actionContext,
            new List<IFilterMetadata>()
        );
    }

    [Test]
    public void ApiKeyAuth_WithValidToken_ShouldAllowAccess()
    {
        // Arrange
        var context = CreateAuthorizationFilterContext(ValidToken);
        var attribute = new ApiKeyAuthAttribute();

        // Act
        attribute.OnAuthorization(context);

        // Assert
        Assert.That(context.Result, Is.Null);
    }

    [Test]
    public void ApiKeyAuth_WithInvalidToken_ShouldReturnUnauthorized()
    {
        // Arrange
        var context = CreateAuthorizationFilterContext("InvalidToken");
        var attribute = new ApiKeyAuthAttribute();

        // Act
        attribute.OnAuthorization(context);

        // Assert
        Assert.That(context.Result, Is.Not.Null);
        Assert.That(context.Result, Is.TypeOf<UnauthorizedObjectResult>());
    }

    [Test]
    public void ApiKeyAuth_WithMissingToken_ShouldReturnUnauthorized()
    {
        // Arrange
        var context = CreateAuthorizationFilterContext(null);
        var attribute = new ApiKeyAuthAttribute();

        // Act
        attribute.OnAuthorization(context);

        // Assert
        Assert.That(context.Result, Is.Not.Null);
        Assert.That(context.Result, Is.TypeOf<UnauthorizedObjectResult>());
    }

    [Test]
    public void ApiKeyAuth_WithEmptyToken_ShouldReturnUnauthorized()
    {
        // Arrange
        var context = CreateAuthorizationFilterContext(string.Empty);
        var attribute = new ApiKeyAuthAttribute();

        // Act
        attribute.OnAuthorization(context);

        // Assert
        Assert.That(context.Result, Is.Not.Null);
        Assert.That(context.Result, Is.TypeOf<UnauthorizedObjectResult>());
    }

    [TestCase("wrongtoken")]
    [TestCase("THISISANEWTOKEN")]
    [TestCase("thisisanewtoken")]
    [TestCase(" ThisIsANewToken")]
    [TestCase("ThisIsANewToken ")]
    public void ApiKeyAuth_WithIncorrectTokenVariations_ShouldReturnUnauthorized(string token)
    {
        // Arrange
        var context = CreateAuthorizationFilterContext(token);
        var attribute = new ApiKeyAuthAttribute();

        // Act
        attribute.OnAuthorization(context);

        // Assert
        Assert.That(context.Result, Is.Not.Null);
        Assert.That(context.Result, Is.TypeOf<UnauthorizedObjectResult>());
    }
}