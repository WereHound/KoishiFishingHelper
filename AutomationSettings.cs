using System.Text.Json;

public class AutomationSettings
{
    // Repetition
    public int RepeatCount { get; set; } = 1;
    public int RepeatDelay { get; set; } = 500;

    // Progress detection
    public int RedThreshold { get; set; } = 150;
    public double Offset { get; set; } = 0.08;
    public double Tolerance { get; set; } = 0.3;

    // Mouse control
    public double FineThreshold { get; set; } = 5.0;

    // Timing (milliseconds)
    public int CursorDelay { get; set; } = 50;
    public int ButtonDelay { get; set; } = 200;
    public int PollingDelay { get; set; } = 1;
    public int FinalHoldDelay { get; set; } = 200;
    public int Timeout { get; set; } = 15000;

    // Fine adjustment
    public int LargePulse { get; set; } = 500;
    public int MediumPulse { get; set; } = 400;
    public int SmallPulse { get; set; } = 300;
    public int MinimumPulse { get; set; } = 150;
    public int PulseDelay { get; set; } = 100;

    // Mouse reliability
    public int StallTimeout { get; set; } = 750;
    public int MaxMouseRetries { get; set; } = 3;
    public int MouseRetryDelay { get; set; } = 100;

    // OCR
    public int OcrScale { get; set; } = 4;

    public AutomationSettings Clone()
    {
        return (AutomationSettings)MemberwiseClone();
    }

    public void Save(string path)
    {
        string json = JsonSerializer.Serialize(
            this,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }
        );

        File.WriteAllText(path, json);
    }

    public static AutomationSettings Load(string path)
    {
        if (!File.Exists(path))
            return new AutomationSettings();

        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<AutomationSettings>(json)
            ?? new AutomationSettings();
    }
}