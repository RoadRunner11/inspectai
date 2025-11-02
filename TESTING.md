# Testing Guide

How to test the HoloLens Spalling Detection application in Unity Editor and on device.

## Quick Start Testing (Unity Editor)

### Prerequisites
1. Unity 2022+ installed
2. This project opened in Unity
3. Webcam connected to your computer
4. TextMeshPro package imported (Unity will prompt on first use)

### Immediate Test (5 minutes)
1. Open Unity project
2. Let scripts compile (watch bottom-right corner)
3. Follow `Assets/Scenes/TEST_SCENE_SETUP.md` to create test scene
4. Press Play
5. Grant webcam permission if prompted
6. Watch the pipeline work in real-time!

**What You'll See:**
- **Left Display**: Live webcam feed (your camera input)
- **Right Display**: Segmentation mask (mock defects or real ONNX output)
- **Top Panel**: Performance statistics (FPS, inference time, confidence)
- **Bottom Panel**: Controls (Start/Stop/Mock Mode toggle)

## Testing Modes

### 1. Mock Inference Mode (Default)
**Purpose**: Test pipeline without ONNX model
**Setup**: Mock Mode toggle = ON

**What it does:**
- Captures webcam frames
- Generates fake segmentation masks with random blobs
- Simulates inference timing
- Validates entire pipeline flow

**Use this to:**
- ✓ Verify webcam capture works
- ✓ Test UI responsiveness
- ✓ Check preprocessing pipeline
- ✓ Validate performance metrics
- ✓ Develop without waiting for AI model

### 2. Real ONNX Inference Mode
**Purpose**: Test with actual segmentation model
**Setup**:
1. Place `spalling_seg.onnx` in `Assets/Models/`
2. Assign model to ONNXModelRunner in Inspector
3. Mock Mode toggle = OFF

**What it does:**
- Runs real ONNX inference via Barracuda
- Outputs actual segmentation predictions
- Shows true inference performance

**Use this to:**
- ✓ Validate model integration
- ✓ Test real inference speed
- ✓ Verify preprocessing matches training
- ✓ Check model output quality

## Performance Expectations

### Unity Editor (Windows/Mac)
| Metric | Mock Mode | ONNX Mode (CPU) | ONNX Mode (GPU) |
|--------|-----------|----------------|----------------|
| Inference Time | ~50-150ms | ~200-500ms | ~50-150ms |
| FPS | ~30-60 | ~10-30 | ~30-60 |
| Confidence | Random | Model output | Model output |

### HoloLens 2 Device
| Metric | Expected Performance |
|--------|---------------------|
| Inference Time | 100-300ms (GPU) |
| Target FPS | 30+ |
| Camera Resolution | 640×480 (captured), 224×224 (inference) |

## Testing Checklist

### Phase 1: Basic Pipeline ✓
- [ ] Scripts compile without errors
- [ ] Test scene created per setup guide
- [ ] Webcam initializes successfully
- [ ] Frame capture works (see input display update)
- [ ] Mock inference generates masks
- [ ] Stats display updates in real-time
- [ ] Start/Stop buttons functional
- [ ] Mock mode toggle works

### Phase 2: ONNX Integration
- [ ] ONNX model imported to Assets/Models/
- [ ] Model assigned to ONNXModelRunner
- [ ] Barracuda package installed
- [ ] Model runs without errors
- [ ] Output mask looks reasonable
- [ ] Performance acceptable (check inference time)
- [ ] Can toggle between mock and real inference

### Phase 3: Preprocessing Validation
- [ ] Input frames resize correctly to 224×224
- [ ] Preprocessing matches model training pipeline
- [ ] Test with various lighting conditions
- [ ] Test with different input resolutions
- [ ] Verify color space (RGB vs BGR)

### Phase 4: Performance Optimization
- [ ] Inference runs at target FPS (30+)
- [ ] Memory usage stable (no leaks)
- [ ] No frame drops during capture
- [ ] GPU acceleration working (if available)
- [ ] Adjust capture interval if needed

### Phase 5: HoloLens Deployment
- [ ] Build for UWP ARM64
- [ ] Deploy to HoloLens 2
- [ ] Camera permission granted
- [ ] Spatial perception enabled
- [ ] App runs smoothly on device
- [ ] Performance meets targets

## Common Issues & Solutions

### Issue: "No webcam devices found"
**Solutions:**
- Check webcam is connected and working in other apps
- Check webcam permissions (System Preferences > Security > Camera)
- Try different USB port
- Restart Unity
- Check WebcamCaptureManager webcamIndex setting

### Issue: Black screen in Input Display
**Solutions:**
- Wait a few seconds for webcam to initialize
- Check Console for errors
- Verify RawImage component has correct reference
- Try manually clicking "Start Capture"
- Check webcam isn't being used by another app

### Issue: Mock mask not appearing
**Solutions:**
- Verify Mock Mode toggle is ON
- Check MockInferenceRunner component is attached
- Check Mask Display has correct reference
- Look for errors in Console
- Try adjusting Mock Defect Count

### Issue: ONNX inference fails
**Solutions:**
- Verify Barracuda package is installed
- Check model file is in correct location
- Verify model format is supported by Barracuda
- Check model input/output tensor shapes
- Look for errors in Console
- Try different Barracuda backend (GPU vs CPU)

### Issue: Poor performance / low FPS
**Solutions:**
- Increase capture interval (e.g., 1.0 second instead of 0.5)
- Reduce input resolution
- Use GPU backend for Barracuda
- Close other applications
- Check Unity Profiler for bottlenecks
- Consider async inference

### Issue: Scripts won't compile
**Solutions:**
- Check for syntax errors in Console
- Verify all script files are in correct folders
- Wait for Unity to finish importing
- Try Assets > Reimport All
- Check Unity version compatibility

## Testing Tips

### Simulating Real-World Conditions
- **Point webcam at concrete**: Test with actual concrete surfaces
- **Vary lighting**: Test in bright/dark conditions
- **Move camera**: Test with motion blur and different angles
- **Different distances**: Test near and far from surface

### Performance Profiling
1. Window > Analysis > Profiler
2. Press Play
3. Watch CPU, GPU, Memory usage
4. Identify bottlenecks
5. Optimize accordingly

### Debug Visualization
Add these to TestManager for debugging:
- Log frame timestamps
- Display preprocessing output
- Show model input tensor values
- Visualize confidence heatmaps

### Automated Testing
Consider adding:
- Unit tests for preprocessing logic
- Integration tests for inference pipeline
- Performance benchmarks
- Regression tests for model output

## What to Test Next

After basic testing works:

1. **AR Overlay Module**
   - Spatial mapping integration
   - Mask projection onto 3D mesh
   - Overlay rendering

2. **Interaction Module**
   - MRTK eye tracking
   - Voice commands
   - Gaze selection

3. **Data Logging**
   - Save defect records
   - Session management
   - Export functionality

4. **End-to-End Testing**
   - Complete workflow on device
   - Real bridge inspection scenarios
   - User acceptance testing

## Getting Help

If you encounter issues:
1. Check Console for errors
2. Review this guide's troubleshooting section
3. Check CLAUDE.md for architecture details
4. Review PROJECT_SPEC.md for requirements
5. Check Unity/MRTK documentation
6. Look for similar issues in MRTK GitHub

## Testing Metrics to Track

Document these for each test:
- **Date/Time**: When tested
- **Mode**: Mock or ONNX
- **Platform**: Editor (OS) or HoloLens 2
- **Inference Time**: Average ms per inference
- **FPS**: Achieved frames per second
- **Accuracy**: Visual quality of segmentation
- **Issues**: Any problems encountered
- **Notes**: Observations and improvements

Keep a testing log to track progress and identify patterns!
