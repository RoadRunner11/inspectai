namespace SpallDetection.Utils
{
    /// <summary>
    /// Application-wide constants and configuration
    /// </summary>
    public static class Constants
    {
        // Model Configuration
        public const string MODEL_PATH = "Models/spalling_seg";
        public const int MODEL_INPUT_WIDTH = 224;
        public const int MODEL_INPUT_HEIGHT = 224;

        // Camera Settings
        public const int CAMERA_CAPTURE_WIDTH = 1280;
        public const int CAMERA_CAPTURE_HEIGHT = 720;
        public const float CAMERA_CAPTURE_FPS = 30f;

        // Area Calculation
        public const float AREA_UNCERTAINTY_PERCENT = 6f;
        public const string AREA_UNIT = "cm²";

        // Voice Commands
        public static readonly string[] VOICE_COMMANDS = new[]
        {
            "Confirm Prediction",
            "Change Severity Mild",
            "Change Severity Moderate",
            "Change Severity Severe",
            "Rebar Visible Yes",
            "Rebar Visible No",
            "Add Note",
            "Generate Report"
        };

        // Severity Levels
        public const string SEVERITY_MILD = "Mild";
        public const string SEVERITY_MODERATE = "Moderate";
        public const string SEVERITY_SEVERE = "Severe";

        // File Paths
        public const string DATA_FOLDER = "InspectionData";
        public const string REPORTS_FOLDER = "Reports";
        public const string PHOTOS_FOLDER = "Photos";

        // AR Overlay Settings
        public const float OVERLAY_TRANSPARENCY = 0.5f;
        public static readonly UnityEngine.Color OVERLAY_COLOR = new UnityEngine.Color(1f, 0f, 0f, 0.5f);

        // Performance Settings
        public const int TARGET_FPS = 30;
        public const float INFERENCE_INTERVAL = 0.5f; // Seconds between inferences
    }
}
