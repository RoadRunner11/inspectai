# Inference Module

Unity Barracuda-based ONNX model execution for spalling segmentation.

## Key Scripts
- `ONNXModelRunner.cs` - Loads and executes ONNX model via Barracuda
- `SegmentationProcessor.cs` - Post-processes model output to binary mask
- `ModelConfig.cs` - Model paths, input/output tensor configurations
