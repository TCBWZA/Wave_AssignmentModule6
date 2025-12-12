using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace AssignmentModule6.Tests;

[TestFixture]
public class ConfigurationTests
{
    private IConfiguration BuildConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Development.json", optional: false)
            .Build();
    }

    [Test]
    public void Configuration_ShouldLoadApiTokenStaticToken()
    {
        // Arrange
        var configuration = BuildConfiguration();

        // Act
        var token = configuration["ApiToken:StaticToken"];

        // Assert
        Assert.That(token, Is.Not.Null);
        Assert.That(token, Is.EqualTo("ThisIsANewToken"));
    }

    [Test]
    public void Configuration_ShouldLoadLoggingSettings()
    {
        // Arrange
        var configuration = BuildConfiguration();

        // Act
        var defaultLogLevel = configuration["Logging:LogLevel:Default"];
        var aspNetCoreLogLevel = configuration["Logging:LogLevel:Microsoft.AspNetCore"];

        // Assert
        Assert.That(defaultLogLevel, Is.EqualTo("Debug"));
        Assert.That(aspNetCoreLogLevel, Is.EqualTo("None"));
    }

    [Test]
    public void Configuration_ShouldLoadAllowedHosts()
    {
        // Arrange
        var configuration = BuildConfiguration();

        // Act
        var allowedHosts = configuration["AllowedHosts"];

        // Assert
        Assert.That(allowedHosts, Is.EqualTo("*"));
    }

    [TestCase("ApiToken:StaticToken")]
    [TestCase("Logging:LogLevel:Default")]
    [TestCase("AllowedHosts")]
    public void Configuration_ShouldContainKey(string key)
    {
        // Arrange
        var configuration = BuildConfiguration();

        // Act
        var value = configuration[key];

        // Assert
        Assert.That(value, Is.Not.Null);
    }
}