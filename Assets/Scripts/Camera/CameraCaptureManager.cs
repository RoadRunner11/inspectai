using System;
using System.Collections;
using UnityEngine;

#if ENABLE_WINMD_SUPPORT
using Windows.Media.Capture;
using Windows.Media.Capture.Frames;
#endif

namespace SpallDetection.Camera
{
    /// <summary>
    /// Manages HoloLens 2 PV camera access and frame capture
    /// </summary>
    public class CameraCaptureManager : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private int targetWidth = 1280;
        [SerializeField] private int targetHeight = 720;
        [SerializeField] private float captureInterval = 0.5f; // Seconds between captures

        public event Action<Texture2D> OnFrameCaptured;

        private bool isCapturing = false;
        private Texture2D currentFrame;

        private void Start()
        {
            InitializeCamera();
        }

        private async void InitializeCamera()
        {
#if ENABLE_WINMD_SUPPORT
            // TODO: Initialize Windows.Media.Capture for HoloLens 2 PV camera
            // Reference: https://docs.microsoft.com/windows/mixed-reality/develop/unity/locatable-camera
            Debug.Log("Initializing HoloLens PV camera...");
#else
            Debug.LogWarning("Camera capture only works on HoloLens 2 device.");
#endif
        }

        public void StartCapture()
        {
            if (!isCapturing)
            {
                isCapturing = true;
                StartCoroutine(CaptureFramesCoroutine());
            }
        }

        public void StopCapture()
        {
            isCapturing = false;
        }

        private IEnumerator CaptureFramesCoroutine()
        {
            while (isCapturing)
            {
                CaptureFrame();
                yield return new WaitForSeconds(captureInterval);
            }
        }

        private void CaptureFrame()
        {
#if ENABLE_WINMD_SUPPORT
            // TODO: Capture frame from PV camera
            // Convert to Texture2D
            // Invoke OnFrameCaptured event
#else
            // Fallback for editor testing
            if (UnityEngine.Camera.main != null)
            {
                RenderTexture rt = new RenderTexture(targetWidth, targetHeight, 24);
                UnityEngine.Camera.main.targetTexture = rt;
                UnityEngine.Camera.main.Render();

                RenderTexture.active = rt;
                currentFrame = new Texture2D(targetWidth, targetHeight, TextureFormat.RGB24, false);
                currentFrame.ReadPixels(new Rect(0, 0, targetWidth, targetHeight), 0, 0);
                currentFrame.Apply();

                UnityEngine.Camera.main.targetTexture = null;
                RenderTexture.active = null;
                Destroy(rt);

                OnFrameCaptured?.Invoke(currentFrame);
            }
#endif
        }

        private void OnDestroy()
        {
            StopCapture();
            if (currentFrame != null)
            {
                Destroy(currentFrame);
            }
        }
    }
}
