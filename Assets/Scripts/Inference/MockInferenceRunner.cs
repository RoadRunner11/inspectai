using UnityEngine;

namespace SpallDetection.Inference
{
    /// <summary>
    /// Mock inference runner for testing without ONNX model
    /// Generates fake segmentation masks for development
    /// </summary>
    public class MockInferenceRunner : MonoBehaviour
    {
        [Header("Mock Settings")]
        [SerializeField] private bool useMockInference = true;
        [SerializeField] private float mockConfidence = 0.85f;
        [SerializeField] private int mockDefectCount = 2;

        public bool IsMockMode => useMockInference;

        /// <summary>
        /// Generates a mock segmentation mask
        /// Creates random blob-like patterns to simulate spalling detection
        /// </summary>
        public Texture2D GenerateMockMask(int width, int height)
        {
            Texture2D mask = new Texture2D(width, height, TextureFormat.R8, false);
            Color[] pixels = new Color[width * height];

            // Initialize all pixels to black (no defect)
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.black;
            }

            // Generate random defect blobs
            for (int i = 0; i < mockDefectCount; i++)
            {
                int centerX = Random.Range(width / 4, 3 * width / 4);
                int centerY = Random.Range(height / 4, 3 * height / 4);
                int radius = Random.Range(20, 50);

                // Draw circular blob
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        float distance = Vector2.Distance(new Vector2(x, y), new Vector2(centerX, centerY));
                        if (distance < radius)
                        {
                            // Soft edges
                            float intensity = 1f - (distance / radius);
                            intensity = Mathf.Clamp01(intensity);
                            int index = y * width + x;
                            pixels[index] = new Color(intensity, intensity, intensity, 1f);
                        }
                    }
                }
            }

            mask.SetPixels(pixels);
            mask.Apply();
            return mask;
        }

        /// <summary>
        /// Returns mock confidence score
        /// </summary>
        public float GetMockConfidence()
        {
            return mockConfidence + Random.Range(-0.1f, 0.1f);
        }

        /// <summary>
        /// Simulates inference delay
        /// </summary>
        public float GetMockInferenceTime()
        {
            return Random.Range(0.05f, 0.15f);
        }
    }
}
