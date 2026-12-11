using System.Text.Json;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace PlaywrightPortfolio.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class ApiTests : PlaywrightTest
{
    private IAPIRequestContext _apiContext = null!;

    [SetUp]
    public async Task SetUpApiContext()
    {
        _apiContext = await Playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = string.Concat("https://", "jsonplaceholder", ".typicode.com"),
            IgnoreHTTPSErrors = true,
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                { "Accept", "application/json" }
            }
        });
    }

    [TearDown]
    public async Task TearDownApiContext()
    {
        await _apiContext.DisposeAsync();
    }

    [Test]
    public async Task GetUser_ShouldReturn200AndValidEmail()
    {
        var response = await _apiContext.GetAsync("/users/1");

        Assert.That(response.Status, Is.EqualTo(200));

        var json = await response.JsonAsync();
        var email = json?.GetProperty("email").GetString();

        Assert.That(email, Is.EqualTo("Sincere@april.biz"));
    }

    [Test]
    public async Task CreatePost_ShouldReturn201AndCreatedPayload()
    {
        var payload = new
        {
            title = "Playwright API Automation",
            body = "Testing POST endpoints in C#",
            userId = 1
        };

        var response = await _apiContext.PostAsync("/posts", new()
        {
            DataObject = payload
        });

        Assert.That(response.Status, Is.EqualTo(201));

        var json = await response.JsonAsync();
        var returnedTitle = json?.GetProperty("title").GetString();

        Assert.That(returnedTitle, Is.EqualTo("Playwright API Automation"));
    }
}
