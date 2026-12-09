namespace FireDrill
{
    /// <summary>Centralized English UI string constants for easy localization later.</summary>
    public static class UiText
    {
        public const string AppTitle = "Fire & Emergency Safety Drill";
        public const string StartButton = "Start";
        public const string ClearAreaNote = "Clear a free area of about 4 x 6 m";
        public const string SelectScenarioTitle = "Select Scenario";
        public const string ComingSoon = "Coming soon";
        public const string BackButton = "Back";

        public const string ScanFloorTitle = "Scan the Floor";
        public const string ScanFloorHint = "Move your phone slowly to scan the floor surface.";
        public const string ContinueReadyHint = "Floor detected! Tap anywhere to begin calibration.";

        public const string CalibrateStartInstruction = "Stand at the start point and tap the floor (S).";
        public const string CalibrateEndInstruction = "Walk to the far end (Door B) and tap the floor (E).";
        public const string CalibrationNoFloor = "No floor detected there. Please tap on a scanned floor plane.";
        public const string CalibrationLengthInvalid = "Distance between S and E must be 3.0 to 8.0 m. Tap E again.";

        public const string CountdownPrefix = "Get ready: ";
        public const string DrillStartedHint = "Alarm active! Evacuate safely through Door B.";
        public const string QuitButton = "Quit";
    }
}
