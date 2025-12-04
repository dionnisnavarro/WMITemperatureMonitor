// See https://aka.ms/new-console-template for more information
using System.Management;

Console.WriteLine("#### Dionnis Navarro WMI Temperature Monitor. (WMI can get any hardware data, most driver and hardware third party developers commonly includes WMI modules)");

GetCPUTemperature();

void GetCPUTemperature()
{
    try
    {
        ManagementObjectSearcher searcher = new (
            "root\\WMI",
            "SELECT * FROM MSAcpi_ThermalZoneTemperature");

        foreach (ManagementObject obj in searcher.Get())
        {
            double temperature = Convert.ToDouble(obj["CurrentTemperature"]);
            // Temperature is in 10th of Kelvin, convert to Celsius
            double tempCelsius = (temperature / 10) - 273.15;
            Console.WriteLine($"CPU Temperature: {tempCelsius:F1}°C");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error getting CPU temperature: {ex.Message}");
    }

    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
}
