namespace FireDrill
{
    /// <summary>Centralized English UI string constants for easy localization later.</summary>
    public static class UiText
    {
        public const string AppTitle = "Fire & Emergency Safety Drill";
        public const string StartButton = "Start";
        public const string ClearAreaNote = "Clear a free area of about 4 x 6 m";
        public const string SafetyNote = "Training simulation only. Use in a clear, supervised area. Never use during a real emergency.";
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

        public const string WarningNearFire = "Do not go near the fire";
        public const string WarningBagTrap = "Do not waste time on belongings";
        public const string HintGoToAssembly = "Go to the assembly point";
        public const string HintHoldAssembly = "Hold position at the assembly point...";

        public const string FailBurned = "Burned";
        public const string FailSmoke = "Smoke inhalation";
        public const string FailTimeout = "Time is up";
        public const string FailLowScore = "Score below 70";
        public const string FailMissedExit = "Did not evacuate through Door B";
        public const string FailNotReachedAssemblyPoint = "Did not reach the assembly point";
        public const string HintStayLow = "Stay low under the smoke";
        public const string PerformanceModeNotice = "Performance mode";
        public const string AirLabel = "AIR";
        public const string PlayAgainButton = "Play again";
        public const string QuizCompleteTitle = "Debrief Complete";

        public const string PassTitle = "PASS";
        public const string FailTitle = "FAIL";
        public const string DebriefButton = "Debrief";
        public const string TryAgainButton = "Try again";
        public const string HomeButton = "Home";

        public const string ActionAvoidedBag = "Did not pick up the bag";
        public const string ActionTouchedBag = "Stopped near personal belongings";
        public const string ActionAvoidedFire = "Avoided the fire hazard at Door A";
        public const string ActionTouchedFire = "Entered the fire hazard zone";
        public const string ActionUsedDoorB = "Went to exit B, the clear exit";
        public const string ActionMissedDoorB = "Did not reach exit B";
        public const string ActionAvoidedSmoke = "Avoided breathing smoke";
        public const string ActionBreathedSmoke = "Breathed smoke above the safe layer";
    }
}
