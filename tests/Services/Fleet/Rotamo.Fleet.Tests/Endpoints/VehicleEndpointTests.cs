using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Rotamo.Fleet.Tests.Fixtures;
using Shouldly;

namespace Rotamo.Fleet.Tests.Endpoints;

public sealed class VehicleEndpointTests(FleetApiFactory fleetApiFactory) : IClassFixture<FleetApiFactory>
{
    private readonly HttpClient _httpClient = fleetApiFactory.CreateClient();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task CreateVehicle_WhenTheRequestIsValid_ShouldReturnCreatedAndBeReadable()
    {
        var response = await CreateAsync(NewPlate());

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        var id = created.GetProperty("id").GetGuid();
        response.Headers.Location!.ToString().ShouldBe($"/vehicles/{id}");

        var read = await _httpClient.GetFromJsonAsync<JsonElement>($"/vehicles/{id}", Cancellation);
        read.GetProperty("plate").GetString().ShouldBe(created.GetProperty("plate").GetString());
        read.GetProperty("model").GetString().ShouldBe("Compact");
        read.GetProperty("category").GetString().ShouldBe("Economy");
        read.GetProperty("energyType").GetString().ShouldBe("Electric");
        read.GetProperty("status").GetString().ShouldBe("Available");

        var status = await _httpClient.GetFromJsonAsync<JsonElement>($"/vehicles/{id}/status", Cancellation);
        status.GetProperty("status").GetString().ShouldBe("Available");

        var list = await _httpClient.GetFromJsonAsync<JsonElement>("/vehicles", Cancellation);
        list.EnumerateArray().ShouldContain(vehicle => vehicle.GetProperty("id").GetGuid() == id);
    }

    [Fact]
    public async Task CreateVehicle_WhenThePlateIsRegistered_ShouldReturnConflict()
    {
        var plate = NewPlate();
        (await CreateAsync(plate)).EnsureSuccessStatusCode();

        var response = await CreateAsync(plate);

        await ShouldBeProblemAsync(response, HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ABCDEFGHIJKLMNOP")]
    public async Task CreateVehicle_WhenThePlateIsInvalid_ShouldReturnBadRequest(string? plate)
    {
        var response = await CreateAsync(plate);

        await ShouldBeInvalidAsync(response, "plate");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("This model name is one character longer than the one hundred that the database column accepts today.X")]
    public async Task CreateVehicle_WhenTheModelIsInvalid_ShouldReturnBadRequest(string? model)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/vehicles",
            new { plate = NewPlate(), model, category = "Economy", energyType = "Electric" },
            Cancellation);

        await ShouldBeInvalidAsync(response, "model");
    }

    [Fact]
    public async Task CreateVehicle_WhenTheCategoryAndEnergyTypeAreUnknown_ShouldReturnBadRequest()
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/vehicles",
            new { plate = NewPlate(), model = "Compact", category = 99, energyType = 99 },
            Cancellation);

        await ShouldBeInvalidAsync(response, "category", "energyType");
    }

    [Fact]
    public async Task CreateVehicle_WhenTheCategoryAndEnergyTypeAreLeftOut_ShouldReturnBadRequest()
    {
        var response = await _httpClient.PostAsJsonAsync("/vehicles", new { plate = NewPlate(), model = "Compact" }, Cancellation);

        await ShouldBeInvalidAsync(response, "category", "energyType");
    }

    [Fact]
    public async Task GetVehicleById_WhenTheVehicleDoesNotExist_ShouldReturnNotFound()
    {
        var response = await _httpClient.GetAsync($"/vehicles/{Guid.NewGuid()}", Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetVehicleStatus_WhenTheVehicleDoesNotExist_ShouldReturnNotFound()
    {
        var response = await _httpClient.GetAsync($"/vehicles/{Guid.NewGuid()}/status", Cancellation);

        await ShouldBeProblemAsync(response, HttpStatusCode.NotFound);
    }

    private static string NewPlate() => Guid.NewGuid().ToString("N")[..10];

    private Task<HttpResponseMessage> CreateAsync(string? plate) =>
        _httpClient.PostAsJsonAsync(
            "/vehicles",
            new { plate, model = "Compact", category = "Economy", energyType = "Electric" },
            Cancellation);

    private static async Task ShouldBeInvalidAsync(
        HttpResponseMessage response,
        params string[] fields)
    {
        var problem = await ShouldBeProblemAsync(response, HttpStatusCode.BadRequest);
        foreach (var field in fields)
        {
            problem.GetProperty("errors").TryGetProperty(field, out _).ShouldBeTrue();
        }
    }

    private static async Task<JsonElement> ShouldBeProblemAsync(
        HttpResponseMessage response,
        HttpStatusCode status)
    {
        response.StatusCode.ShouldBe(status);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        problem.GetProperty("status").GetInt32().ShouldBe((int)status);
        return problem;
    }
}
