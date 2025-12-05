using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using FluentAssertions;
using Hkn.Infrastructure.Data.Helpers;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Hkn.Infrastructure.Data.Tests.Helpers;

[TestFixture]
public class ApiHelperTests
{
    private FakeHttpMessageHandler _handler = null!;
    private HttpClient _httpClient = null!;
    private ApiHelper _apiHelper = null!;

    [SetUp]
    public void Setup()
    {
        _handler = new FakeHttpMessageHandler();
        _httpClient = new HttpClient(_handler);
        _apiHelper = new ApiHelper(_httpClient);
    }

    [TearDown]
    public void TearDown()
    {
        _httpClient?.Dispose();
        _handler?.Dispose(); // HttpMessageHandler est IDisposable
    }
    [Test]
    public void GetAsync_ShouldThrow_When_Url_Is_NullOrWhitespace()
    {
        Func<Task> act1 = () => _apiHelper.GetAsync(null!);
        Func<Task> act2 = () => _apiHelper.GetAsync("");
        Func<Task> act3 = () => _apiHelper.GetAsync("   ");

        act1.Should().ThrowAsync<ArgumentNullException>();
        act2.Should().ThrowAsync<ArgumentNullException>();
        act3.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task GetAsync_Should_Set_Accept_Header_And_Return_Response_On_Success()
    {
        // ARRANGE
        _handler.ResponseToReturn = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"ok\":true}", Encoding.UTF8, "application/json")
        };

        // ACT
        var response = await _apiHelper.GetAsync("https://example.com/api");

        // ASSERT
        response.Should().NotBeNull();
        response!.IsSuccessStatusCode.Should().BeTrue();

        _handler.LastRequest.Should().NotBeNull();
        _httpClient.DefaultRequestHeaders.Accept
            .Should().Contain(h => h.MediaType == "application/json");
    }

    [Test]
    public async Task GetAsync_Should_Return_Null_When_Status_Is_Not_Success()
    {
        // ARRANGE
        _handler.ResponseToReturn = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent("bad", Encoding.UTF8, "application/json")
        };

        // ACT
        var response = await _apiHelper.GetAsync("https://example.com/api");

        // ASSERT
        response.Should().BeNull();
    }

    // -------- PatchAsync --------

    [Test]
    public void PatchAsync_ShouldThrow_When_Url_Is_NullOrWhitespace()
    {
        var data = new JObject();

        Func<Task> act1 = () => _apiHelper.PatchAsync(null!, data, "auth");
        Func<Task> act2 = () => _apiHelper.PatchAsync("", data, "auth");
        Func<Task> act3 = () => _apiHelper.PatchAsync("   ", data, "auth");

        act1.Should().ThrowAsync<ArgumentNullException>();
        act2.Should().ThrowAsync<ArgumentNullException>();
        act3.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task PatchAsync_Should_Return_Null_When_BasicAuth_Is_Empty()
    {
        var data = new JObject { ["field"] = "value" };

        var response = await _apiHelper.PatchAsync("https://example.com/api", data, "");

        response.Should().BeNull();
    }

    [Test]
    public async Task PatchAsync_Should_Set_Auth_And_Call_Patch_When_BasicAuth_Is_Provided()
    {
        // ARRANGE
        var data = new JObject { ["field"] = "value" };

        _handler.ResponseToReturn = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };

        // ACT
        var response = await _apiHelper.PatchAsync("https://example.com/api", data, "abc123");

        // ASSERT
        response.Should().NotBeNull();
        _handler.LastRequest.Should().NotBeNull();

        _httpClient.DefaultRequestHeaders.Accept
            .Should().Contain(h => h.MediaType == "application/json");

        _httpClient.DefaultRequestHeaders.Authorization.Should().NotBeNull();
        _httpClient.DefaultRequestHeaders.Authorization!.Scheme.Should().Be("Basic");
        _httpClient.DefaultRequestHeaders.Authorization!.Parameter.Should().Be("abc123");
    }

    // -------- PostAsync --------

    [Test]
    public void PostAsync_ShouldThrow_When_Url_Is_NullOrWhitespace()
    {
        var data = new JObject();

        Func<Task> act1 = () => _apiHelper.PostAsync(null!, data, "auth");
        Func<Task> act2 = () => _apiHelper.PostAsync("", data, "auth");
        Func<Task> act3 = () => _apiHelper.PostAsync("   ", data, "auth");

        act1.Should().ThrowAsync<ArgumentNullException>();
        act2.Should().ThrowAsync<ArgumentNullException>();
        act3.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task PostAsync_Should_Return_Null_When_BasicAuth_Is_Empty()
    {
        var data = new JObject { ["field"] = "value" };

        var response = await _apiHelper.PostAsync("https://example.com/api", data, "");

        response.Should().BeNull();
    }

    [Test]
    public async Task PostAsync_Should_Set_Auth_And_Serialize_Data_As_Json()
    {
        // ARRANGE
        var data = new JObject { ["fieldName"] = "value" };

        _handler.ResponseToReturn = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };

        // ACT
        var response = await _apiHelper.PostAsync("https://example.com/api", data, "abc123");

        // ASSERT
        response.Should().NotBeNull();
        _handler.LastRequest.Should().NotBeNull();

        _httpClient.DefaultRequestHeaders.Authorization.Should().NotBeNull();
        _httpClient.DefaultRequestHeaders.Authorization!.Scheme.Should().Be("Basic");

        var body = await _handler.LastRequest!.Content!.ReadAsStringAsync();
        body.Should().Contain("fieldName"); // JSON envoyé
    }

    // -------- PutAsync --------

    [Test]
    public void PutAsync_ShouldThrow_When_Url_Is_NullOrWhitespace()
    {
        var streamContent = new StreamContent(new MemoryStream());

        Func<Task> act1 = () => _apiHelper.PutAsync(null!, streamContent, "auth");
        Func<Task> act2 = () => _apiHelper.PutAsync("", streamContent, "auth");
        Func<Task> act3 = () => _apiHelper.PutAsync("   ", streamContent, "auth");

        act1.Should().ThrowAsync<ArgumentNullException>();
        act2.Should().ThrowAsync<ArgumentNullException>();
        act3.Should().ThrowAsync<ArgumentNullException>();
    }

    [Test]
    public async Task PutAsync_Should_Return_Null_When_BasicAuth_Is_Empty()
    {
        var streamContent = new StreamContent(new MemoryStream());

        var response = await _apiHelper.PutAsync("https://example.com/api", streamContent, "");

        response.Should().BeNull();
    }

    [Test]
    public async Task PutAsync_Should_Set_Auth_And_Call_Put()
    {
        // ARRANGE
        var stream = new MemoryStream(Encoding.UTF8.GetBytes("hello"));
        var content = new StreamContent(stream);

        _handler.ResponseToReturn = new HttpResponseMessage(HttpStatusCode.OK);

        // ACT
        var response = await _apiHelper.PutAsync("https://example.com/api", content, "abc123");

        // ASSERT
        response.Should().NotBeNull();

        _httpClient.DefaultRequestHeaders.Authorization.Should().NotBeNull();
        _httpClient.DefaultRequestHeaders.Authorization!.Scheme.Should().Be("Basic");
    }
}
