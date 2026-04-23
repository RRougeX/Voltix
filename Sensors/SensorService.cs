using LibreHardwareMonitor.Hardware;
using System.Security.Principal;

namespace Voltix.Sensors;

internal sealed class SensorService : IDisposable
{
    private readonly Computer _computer;
    private readonly object _sync = new();

    public SensorService()
    {
        _computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMotherboardEnabled = true,
            IsControllerEnabled = true,
            IsPsuEnabled = true
        };
        _computer.Open();
    }

    public SensorSnapshot GetSnapshot()
    {
        lock (_sync)
        {
            var readings = new List<HardwareSensorReading>();

            foreach (var hardware in _computer.Hardware)
            {
                UpdateHardware(hardware, readings);
            }

            var rawCpuHardwareTemps = readings
                .Where(r => r.HardwareType == HardwareType.Cpu && r.SensorType == SensorType.Temperature)
                .ToList();

            var rawCpuFallbackTemps = readings
                .Where(r => r.SensorType == SensorType.Temperature)
                .Where(r => r.HardwareType is HardwareType.Motherboard or HardwareType.SuperIO or HardwareType.EmbeddedController)
                .Where(r => LooksLikeCpuTemperature(r.SensorName) || LooksLikeCpuTemperature(r.HardwareName))
                .ToList();

            var cpuHardwareTemps = rawCpuHardwareTemps
                .Where(r => r.HardwareType == HardwareType.Cpu && r.SensorType == SensorType.Temperature)
                .Where(IsPlausibleTemperature)
                .ToList();

            var cpuFallbackTemps = rawCpuFallbackTemps
                .Where(IsPlausibleTemperature)
                .ToList();

            var cpuTemps = cpuHardwareTemps.Count > 0 ? cpuHardwareTemps : cpuFallbackTemps;

            var cpuCores = cpuHardwareTemps
                .Where(r => IsCoreTemperature(r.SensorName))
                .Select(r => new SensorReading(CleanName(r.SensorName), r.Value, "C"))
                .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var cpuOverall = FindCpuOverallTemperature(cpuTemps);
            var cpuTemperatureSource = cpuOverall is null
                ? string.Empty
                : cpuHardwareTemps.Count > 0 ? "CPU sensor" : "board sensor";
            var cpuTemperatureStatus = GetCpuTemperatureStatus(cpuOverall, rawCpuHardwareTemps, rawCpuFallbackTemps);

            var gpuTemperature = readings
                .Where(r => IsGpu(r.HardwareType) && r.SensorType == SensorType.Temperature)
                .Where(IsPlausibleTemperature)
                .OrderByDescending(r => IsPreferredGpuTemperature(r.SensorName))
                .ThenByDescending(r => r.Value)
                .ThenBy(r => r.SensorName, StringComparer.OrdinalIgnoreCase)
                .Select(r => new SensorReading($"{r.HardwareName} {CleanName(r.SensorName)}", r.Value, "C"))
                .FirstOrDefault();

            var otherTemperatures = readings
                .Where(r => r.SensorType == SensorType.Temperature)
                .Where(r => r.HardwareType != HardwareType.Cpu && !IsGpu(r.HardwareType))
                .Where(IsPlausibleTemperature)
                .Select(r => new SensorReading($"{r.HardwareName} {CleanName(r.SensorName)}", r.Value, "C"))
                .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var voltages = readings
                .Where(r => r.SensorType == SensorType.Voltage)
                .Select(r => new SensorReading($"{r.HardwareName} {CleanName(r.SensorName)}", r.Value, "V"))
                .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var fanSpeeds = readings
                .Where(r => r.SensorType == SensorType.Fan)
                .Select(r => new SensorReading($"{r.HardwareName} {CleanName(r.SensorName)}", r.Value, "RPM"))
                .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var powerDraws = readings
                .Where(r => r.SensorType == SensorType.Power)
                .Select(r => new SensorReading($"{r.HardwareName} {CleanName(r.SensorName)}", r.Value, "W"))
                .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return new SensorSnapshot(
                DateTime.Now,
                cpuCores,
                cpuOverall,
                cpuTemperatureSource,
                cpuTemperatureStatus,
                gpuTemperature,
                otherTemperatures,
                voltages,
                fanSpeeds,
                powerDraws,
                BuildDebugSensors(readings),
                readings.Count,
                IsRunningElevated());
        }
    }

    private static void UpdateHardware(IHardware hardware, List<HardwareSensorReading> readings)
    {
        hardware.Update();

        foreach (var subHardware in hardware.SubHardware)
        {
            UpdateHardware(subHardware, readings);
        }

        foreach (var sensor in hardware.Sensors)
        {
            if (sensor.Value is not { } value)
            {
                continue;
            }

            readings.Add(new HardwareSensorReading(
                hardware.Name,
                hardware.HardwareType,
                sensor.Name,
                sensor.SensorType,
                value));
        }
    }

    private static SensorReading? FindCpuOverallTemperature(IReadOnlyList<HardwareSensorReading> cpuTemps)
    {
        if (cpuTemps.Count == 0)
        {
            return null;
        }

        var preferred = cpuTemps
            .OrderByDescending(r => IsPreferredCpuOverall(r.SensorName))
            .ThenByDescending(r => r.Value)
            .FirstOrDefault();

        return preferred is null
            ? null
            : new SensorReading(CleanName(preferred.SensorName), preferred.Value, "C");
    }

    private static bool IsCoreTemperature(string name)
    {
        return name.StartsWith("Core ", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Core #", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Core", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsPreferredCpuOverall(string name)
    {
        return name.Contains("Package", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Tctl", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Tdie", StringComparison.OrdinalIgnoreCase)
            || name.Contains("CPU", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Average", StringComparison.OrdinalIgnoreCase);
    }

    private static bool LooksLikeCpuTemperature(string name)
    {
        return name.Contains("CPU", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Processor", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Package", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Tctl", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Tdie", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Socket", StringComparison.OrdinalIgnoreCase)
            || name.Contains("CCD", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Core", StringComparison.OrdinalIgnoreCase);
    }

    private static string GetCpuTemperatureStatus(
        SensorReading? cpuOverall,
        IReadOnlyList<HardwareSensorReading> rawCpuHardwareTemps,
        IReadOnlyList<HardwareSensorReading> rawCpuFallbackTemps)
    {
        if (cpuOverall is not null)
        {
            return string.Empty;
        }

        var zeroSensor = rawCpuHardwareTemps
            .Concat(rawCpuFallbackTemps)
            .FirstOrDefault(r => Math.Abs(r.Value) < 0.01F);

        if (zeroSensor is not null)
        {
            return $"{CleanName(zeroSensor.SensorName)} returned 0 C";
        }

        return rawCpuHardwareTemps.Count == 0 && rawCpuFallbackTemps.Count == 0
            ? "no CPU temperature sensor found"
            : "CPU temperature unavailable";
    }

    private static bool IsPlausibleTemperature(HardwareSensorReading reading)
    {
        return reading.Value is > 1F and < 130F;
    }

    private static bool IsPreferredGpuTemperature(string name)
    {
        return name.Contains("Core", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Hot Spot", StringComparison.OrdinalIgnoreCase)
            || name.Contains("GPU", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsGpu(HardwareType type)
    {
        return type is HardwareType.GpuAmd or HardwareType.GpuIntel or HardwareType.GpuNvidia;
    }

    private static IReadOnlyList<string> BuildDebugSensors(IEnumerable<HardwareSensorReading> readings)
    {
        return readings
            .Where(r => r.SensorType is SensorType.Temperature or SensorType.Power or SensorType.Fan or SensorType.Voltage)
            .OrderBy(r => r.HardwareType)
            .ThenBy(r => r.HardwareName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.SensorType)
            .ThenBy(r => r.SensorName, StringComparer.OrdinalIgnoreCase)
            .Select(r => $"{r.HardwareType} | {r.HardwareName} | {r.SensorType} | {r.SensorName} | {r.Value:0.##}")
            .ToList();
    }

    private static string CleanName(string name)
    {
        return name.Replace("CPU ", "", StringComparison.OrdinalIgnoreCase).Trim();
    }

    private static bool IsRunningElevated()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    public void Dispose()
    {
        lock (_sync)
        {
            _computer.Close();
        }
    }

    private sealed record HardwareSensorReading(
        string HardwareName,
        HardwareType HardwareType,
        string SensorName,
        SensorType SensorType,
        float Value);
}
