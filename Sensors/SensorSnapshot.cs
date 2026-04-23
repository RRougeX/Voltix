namespace Voltix.Sensors;

internal sealed record SensorReading(string Name, float Value, string Unit);

internal sealed record SensorSnapshot(
    DateTime CapturedAt,
    IReadOnlyList<SensorReading> CpuCoreTemperatures,
    SensorReading? CpuOverallTemperature,
    string CpuTemperatureSource,
    string CpuTemperatureStatus,
    SensorReading? GpuTemperature,
    IReadOnlyList<SensorReading> OtherTemperatures,
    IReadOnlyList<SensorReading> Voltages,
    IReadOnlyList<SensorReading> FanSpeeds,
    IReadOnlyList<SensorReading> PowerDraws,
    IReadOnlyList<string> DebugSensors,
    int TotalSensorCount,
    bool IsElevated)
{
    public static SensorSnapshot Empty { get; } = new(
        DateTime.Now,
        Array.Empty<SensorReading>(),
        null,
        string.Empty,
        string.Empty,
        null,
        Array.Empty<SensorReading>(),
        Array.Empty<SensorReading>(),
        Array.Empty<SensorReading>(),
        Array.Empty<SensorReading>(),
        Array.Empty<string>(),
        0,
        false);
}
