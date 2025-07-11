using LCS.Urbanify.Rides.API.Client.Vehicles.DTO;
using System.Text.Json;

namespace LCS.Urbanify.Rides.API.Client.Vehicles;

public class VehiclesApiClient(HttpClient httpClient, JsonSerializerOptions jsonOptions)
{
    public async Task<GetVehicleStatusDto?> GetVehicleStatusAsync(Guid vehicleId)
    {
        var response = await httpClient.GetAsync($"/vehicles/{vehicleId}/status");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GetVehicleStatusDto>(jsonOptions);
    }

    public async Task UpdateStatusAsync(Guid vehicleId, VehicleStatusDto newStatus)
    {
        var updateVehicleStatusDto = new UpdateVehicleStatusDto
        {
            Status = newStatus
        };
        var response = await httpClient.PatchAsJsonAsync($"/vehicles/{vehicleId}/status", updateVehicleStatusDto);
        response.EnsureSuccessStatusCode();
    }
}