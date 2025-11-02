using UnityEngine;

namespace SpallDetection.Camera
{
    /// <summary>
    /// Preprocesses camera frames for model input
    /// Handles resizing, normalization, and format conversion
    /// </summary>
    public class FramePreprocessor : MonoBehaviour
    {
        [Header("Preprocessing Settings")]
        [SerializeField] private int targetWidth = 224;
        [SerializeField] private int targetHeight = 224;
        [SerializeField] private bool normalizePixels = true;
        [SerializeField] private FilterMode filterMode = FilterMode.Bilinear;

        /// <summary>
        /// Resizes texture to target dimensions for model input
        /// </summary>
        public Texture2D ResizeTexture(Texture2D source)
        {
            if (source == null)
            {
                Debug.LogError("Source texture is null!");
                return null;
            }

            // Create temporary RenderTexture
            RenderTexture rt = RenderTexture.GetTemporary(targetWidth, targetHeight, 0, RenderTextureFormat.ARGB32);
            rt.filterMode = filterMode;

            // Copy source to RenderTexture with resizing
            Graphics.Blit(source, rt);

            // Read pixels from RenderTexture
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = rt;

            Texture2D resized = new Texture2D(targetWidth, targetHeight, TextureFormat.RGB24, false);
            resized.ReadPixels(new Rect(0, 0, targetWidth, targetHeight), 0, 0);
            resized.Apply();

            // Cleanup
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);

            return resized;
        }

        /// <summary>
        /// Normalizes pixel values to [0, 1] range if needed
        /// </summary>
        public Texture2D NormalizeTexture(Texture2D source)
        {
            if (!normalizePixels || source == null)
                return source;

            // Note: Unity textures are already in [0, 1] range
            // This method is a placeholder for additional preprocessing if needed
            // (e.g., mean subtraction, std normalization based on training data)

            return source;
        }

        /// <summary>
        /// Full preprocessing pipeline
        /// </summary>
        public Texture2D PreprocessFrame(Texture2D source)
        {
            if (source == null)
                return null;

            // Resize to model input dimensions
            Texture2D resized = ResizeTexture(source);

            // Apply normalization if needed
            Texture2D normalized = NormalizeTexture(resized);

            return normalized;
        }

        /// <summary>
        /// Gets target dimensions
        /// </summary>
        public Vector2Int GetTargetDimensions()
        {
            return new Vector2Int(targetWidth, targetHeight);
        }
    }
}
