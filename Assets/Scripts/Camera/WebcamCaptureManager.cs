using System;
using System.Collections;
using UnityEngine;

namespace SpallDetection.Camera
{
    /// <summary>
    /// Webcam-based camera capture for Unity Editor testing
    /// Simulates HoloLens camera behavior using computer webcam
    /// </summary>
    public class WebcamCaptureManager : MonoBehaviour
    {
        [Header("Webcam Settings")]
        [SerializeField] private int targetWidth = 640;
        [SerializeField] private int targetHeight = 480;
        [SerializeField] private int targetFPS = 30;
        [SerializeField] private float captureInterval = 0.5f;

        [Header("Device Selection")]
        [SerializeField] private int webcamIndex = 0;

        public event Action<Texture2D> OnFrameCaptured;
        public bool IsCapturing { get; private set; }

        private WebCamTexture webcamTexture;
        private Texture2D currentFrame;
        private Coroutine captureCoroutine;

        private void Start()
        {
            InitializeWebcam();
        }

        private void InitializeWebcam()
        {
            WebCamDevice[] devices = WebCamTexture.devices;

            if (devices.Length == 0)
            {
                Debug.LogError("No webcam devices found!");
                return;
            }

            // Log available devices
            Debug.Log($"Found {devices.Length} webcam device(s):");
            for (int i = 0; i < devices.Length; i++)
            {
                Debug.Log($"  [{i}] {devices[i].name}");
            }

            // Select webcam
            if (webcamIndex < devices.Length)
            {
                string deviceName = devices[webcamIndex].name;
                webcamTexture = new WebCamTexture(deviceName, targetWidth, targetHeight, targetFPS);
                Debug.Log($"Initialized webcam: {deviceName}");
            }
            else
            {
                Debug.LogError($"Invalid webcam index {webcamIndex}. Using default.");
                webcamTexture = new WebCamTexture(targetWidth, targetHeight, targetFPS);
            }

            webcamTexture.Play();
            Debug.Log("Webcam started successfully.");
        }

        public void StartCapture()
        {
            if (webcamTexture == null)
            {
                Debug.LogError("Webcam not initialized!");
                return;
            }

            if (!IsCapturing)
            {
                IsCapturing = true;
                captureCoroutine = StartCoroutine(CaptureFramesCoroutine());
                Debug.Log("Started frame capture.");
            }
        }

        public void StopCapture()
        {
            if (IsCapturing)
            {
                IsCapturing = false;
                if (captureCoroutine != null)
                {
                    StopCoroutine(captureCoroutine);
                }
                Debug.Log("Stopped frame capture.");
            }
        }

        private IEnumerator CaptureFramesCoroutine()
        {
            while (IsCapturing)
            {
                if (webcamTexture.isPlaying && webcamTexture.didUpdateThisFrame)
                {
                    CaptureFrame();
                }
                yield return new WaitForSeconds(captureInterval);
            }
        }

        private void CaptureFrame()
        {
            if (webcamTexture == null || !webcamTexture.isPlaying)
                return;

            // Create or reuse texture
            if (currentFrame == null ||
                currentFrame.width != webcamTexture.width ||
                currentFrame.height != webcamTexture.height)
            {
                if (currentFrame != null)
                    Destroy(currentFrame);

                currentFrame = new Texture2D(webcamTexture.width, webcamTexture.height, TextureFormat.RGB24, false);
            }

            // Copy webcam texture to Texture2D
            currentFrame.SetPixels(webcamTexture.GetPixels());
            currentFrame.Apply();

            // Invoke event
            OnFrameCaptured?.Invoke(currentFrame);
        }

        public Texture2D GetCurrentFrame()
        {
            return currentFrame;
        }

        public WebCamTexture GetWebcamTexture()
        {
            return webcamTexture;
        }

        private void OnDestroy()
        {
            StopCapture();

            if (webcamTexture != null)
            {
                webcamTexture.Stop();
                Destroy(webcamTexture);
            }

            if (currentFrame != null)
            {
                Destroy(currentFrame);
            }
        }
    }
}
