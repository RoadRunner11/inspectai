using UnityEngine;
using Unity.Barracuda;

namespace SpallDetection.Inference
{
    /// <summary>
    /// Runs ONNX segmentation model using Unity Barracuda
    /// </summary>
    public class ONNXModelRunner : MonoBehaviour
    {
        [Header("Model Configuration")]
        [SerializeField] private NNModel modelAsset;
        [SerializeField] private int inputWidth = 224;
        [SerializeField] private int inputHeight = 224;
        [SerializeField] private WorkerFactory.Type workerType = WorkerFactory.Type.ComputePrecompiled;

        private Model model;
        private IWorker worker;

        private void Start()
        {
            LoadModel();
        }

        private void LoadModel()
        {
            if (modelAsset == null)
            {
                Debug.LogError("ONNX model asset not assigned!");
                return;
            }

            model = ModelLoader.Load(modelAsset);
            worker = WorkerFactory.CreateWorker(workerType, model);
            Debug.Log($"ONNX model loaded: {modelAsset.name}");
        }

        /// <summary>
        /// Runs inference on preprocessed input texture
        /// </summary>
        /// <param name="inputTexture">Preprocessed texture (normalized, resized)</param>
        /// <returns>Segmentation mask as Texture2D</returns>
        public Texture2D RunInference(Texture2D inputTexture)
        {
            if (worker == null)
            {
                Debug.LogError("Model worker not initialized!");
                return null;
            }

            // Convert texture to tensor
            Tensor inputTensor = new Tensor(inputTexture, channels: 3);

            // Execute model
            worker.Execute(inputTensor);

            // Get output (assuming single output tensor with segmentation mask)
            Tensor outputTensor = worker.PeekOutput();

            // Convert output tensor to texture
            Texture2D maskTexture = ConvertTensorToTexture(outputTensor);

            // Cleanup
            inputTensor.Dispose();
            outputTensor.Dispose();

            return maskTexture;
        }

        private Texture2D ConvertTensorToTexture(Tensor tensor)
        {
            // TODO: Convert tensor output to binary mask texture
            // This depends on model output format (e.g., [1, H, W, 1] or [1, 1, H, W])
            int height = tensor.height;
            int width = tensor.width;

            Texture2D texture = new Texture2D(width, height, TextureFormat.R8, false);

            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float value = tensor[0, y, x, 0]; // Adjust indexing based on model output
                    pixels[y * width + x] = new Color(value, value, value, 1f);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        private void OnDestroy()
        {
            worker?.Dispose();
        }
    }
}
