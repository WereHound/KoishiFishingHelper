public record AutomationResult(
    int ButtonIndex,
    double Target,
    double FinalProgress,
    double Error,
    double Tolerance,
    bool FineAdjustment
);