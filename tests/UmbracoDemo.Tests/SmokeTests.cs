using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace UmbracoDemo.Tests;

public class SmokeTests
{
    // This test is a simple smoke test to ensure that the
    // application starts up and can respond to a request without throwing
    // an unhandled exception.
    [Fact]
    public async Task GetRoot_DoesNotReturnServerError()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        using var response = await client.GetAsync("/");

        Assert.NotEqual(HttpStatusCode.InternalServerError, response.StatusCode);
    }
}