namespace PreFoodTraceabilitySystem.Api.Utils;

public static class ShipmentVehicleFormatter
{
    public static string BuildVehicleInfo(string vehicleInfo, string driverName, string contactPhone)
    {
        return vehicleInfo.Trim();
    }

    public static string GetDisplayVehicleInfo(string? vehicleInfo)
    {
        var text = vehicleInfo?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        if (text.Contains("司机") || text.Contains("联系电话"))
        {
            var separatorIndex = text.IndexOf('，');
            if (separatorIndex > 0)
            {
                return text[..separatorIndex].Trim();
            }

            separatorIndex = text.IndexOf(',');
            if (separatorIndex > 0)
            {
                return text[..separatorIndex].Trim();
            }
        }

        return text;
    }
}
