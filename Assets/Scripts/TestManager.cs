using UnityEngine;
using UnityEngine.UI;
using SpallDetection.Camera;
using SpallDetection.Inference;
using TMPro;

namespace SpallDetection
{
    /// <summary>
    /// Main test manager that orchestrates the camera → inference → display pipeline
    /// Provides a simple test environment for validating the core functionality
    /// </summary>
    public class TestManager : MonoBehaviour
    {
        [Header("Component References")]
        [SerializeField] private WebcamCaptureManager webcamCapture;
        [SerializeField] private FramePreprocessor preprocessor;
        [SerializeField] private ONNXModelRunner onnxRunner;
        [SerializeField] private MockInferenceRunner mockRunner;

        [Header("UI References")]
        [SerializeField] private RawImage inputDisplay;
        [SerializeField] private RawImage maskDisplay;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private Button startButton;
        [SerializeField] private Button stopButton;
        [SerializeField] private Toggle mockModeToggle;

        [Header("Settings")]
        [SerializeField] private bool useMockInference = true;
        [SerializeField] private bool autoStart = true;

        private Texture2D lastInputFrame;
        private Texture2D lastMaskFrame;
        private float lastInferenceTime;
        private float lastConfidence;
        private int frameCount;

        private void Start()
        {
            InitializeComponents();
            SetupUI();

            if (autoStart)
            {
                StartPipeline();
            }
        }

        private void InitializeComponents()
        {
            // Auto-find components if not assigned
            if (webcamCapture == null)
                webcamCapture = GetComponent<WebcamCaptureManager>();

            if (preprocessor == null)
                preprocessor = GetComponent<FramePreprocessor>();

            if (onnxRunner == null)
                onnxRunner = GetComponent<ONNXModelRunner>();

            if (mockRunner == null)
                mockRunner = GetComponent<MockInferenceRunner>();

            // Subscribe to frame capture events
            if (webcamCapture != null)
            {
                webcamCapture.OnFrameCaptured += OnFrameCaptured;
            }

            Debug.Log("TestManager initialized.");
        }

        private void SetupUI()
        {
            if (startButton != null)
            {
                startButton.onClick.AddListener(StartPipeline);
            }

            if (stopButton != null)
            {
                stopButton.onClick.AddListener(StopPipeline);
                stopButton.interactable = false;
            }

            if (mockModeToggle != null)
            {
                mockModeToggle.isOn = useMockInference;
                mockModeToggle.onValueChanged.AddListener(OnMockModeToggled);
            }

            UpdateStatsUI();
        }

        public void StartPipeline()
        {
            if (webcamCapture != null)
            {
                webcamCapture.StartCapture();
                Debug.Log("Pipeline started.");

                if (startButton != null) startButton.interactable = false;
                if (stopButton != null) stopButton.interactable = true;
            }
        }

        public void StopPipeline()
        {
            if (webcamCapture != null)
            {
                webcamCapture.StopCapture();
                Debug.Log("Pipeline stopped.");

                if (startButton != null) startButton.interactable = true;
                if (stopButton != null) stopButton.interactable = false;
            }
        }

        private void OnFrameCaptured(Texture2D frame)
        {
            frameCount++;

            // Store original frame for display
            lastInputFrame = frame;

            // Preprocess frame
            Texture2D preprocessedFrame = preprocessor != null ? preprocessor.PreprocessFrame(frame) : frame;

            // Run inference
            float startTime = Time.realtimeSinceStartup;
            Texture2D mask = RunInference(preprocessedFrame);
            lastInferenceTime = Time.realtimeSinceStartup - startTime;

            if (mask != null)
            {
                lastMaskFrame = mask;
            }

            // Update displays
            UpdateDisplays();
            UpdateStatsUI();
        }

        private Texture2D RunInference(Texture2D inputFrame)
        {
            if (useMockInference)
            {
                // Use mock inference
                if (mockRunner != null)
                {
                    lastConfidence = mockRunner.GetMockConfidence();
                    return mockRunner.GenerateMockMask(inputFrame.width, inputFrame.height);
                }
            }
            else
            {
                // Use real ONNX inference
                if (onnxRunner != null)
                {
                    try
                    {
                        Texture2D result = onnxRunner.RunInference(inputFrame);
                        lastConfidence = 0.92f; // TODO: Get actual confidence from model output
                        return result;
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"ONNX inference failed: {e.Message}");
                        Debug.LogWarning("Falling back to mock inference.");
                        useMockInference = true;
                        if (mockModeToggle != null) mockModeToggle.isOn = true;
                    }
                }
            }

            return null;
        }

        private void UpdateDisplays()
        {
            // Update input display
            if (inputDisplay != null && lastInputFrame != null)
            {
                inputDisplay.texture = lastInputFrame;
            }

            // Update mask display
            if (maskDisplay != null && lastMaskFrame != null)
            {
                maskDisplay.texture = lastMaskFrame;
            }
        }

        private void UpdateStatsUI()
        {
            if (statsText != null)
            {
                string mode = useMockInference ? "MOCK" : "ONNX";
                string status = webcamCapture != null && webcamCapture.IsCapturing ? "RUNNING" : "STOPPED";

                statsText.text = $"<b>Status:</b> {status}\n" +
                                $"<b>Mode:</b> {mode}\n" +
                                $"<b>Frames:</b> {frameCount}\n" +
                                $"<b>Inference Time:</b> {lastInferenceTime * 1000:F1}ms\n" +
                                $"<b>Confidence:</b> {lastConfidence:P1}\n" +
                                $"<b>FPS:</b> {(lastInferenceTime > 0 ? 1f / lastInferenceTime : 0):F1}";
            }
        }

        private void OnMockModeToggled(bool isOn)
        {
            useMockInference = isOn;
            Debug.Log($"Mock mode: {(isOn ? "ON" : "OFF")}");
        }

        private void OnDestroy()
        {
            if (webcamCapture != null)
            {
                webcamCapture.OnFrameCaptured -= OnFrameCaptured;
            }
        }
    }
}
