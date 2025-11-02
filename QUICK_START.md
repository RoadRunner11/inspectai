# Quick Start Guide

Get the test environment running in 10 minutes.

## Prerequisites Check

Before starting, ensure you have:
- [ ] Unity 2022+ installed with UWP build support
- [ ] Visual Studio Code or Visual Studio 2022
- [ ] A working webcam
- [ ] This project folder on your computer

## 5-Step Setup

### Step 1: Open Project in Unity (2 min)
1. Launch Unity Hub
2. Click "Add" or "Open"
3. Navigate to this project folder (`inspectai`)
4. Click "Open"
5. Unity will import and compile (wait for this to complete)

### Step 2: Install Required Packages (2 min)
1. In Unity, go to Window > Package Manager
2. Click the "+" button > "Add package from git URL"
3. Add: `com.unity.barracuda` (press Add)
4. Wait for import to complete

### Step 3: Create Test Scene (3 min)
Follow the detailed guide in `Assets/Scenes/TEST_SCENE_SETUP.md`

**Quick version:**
1. File > New Scene
2. Create UI Canvas
3. Add 2 RawImages (for input/mask display)
4. Add Text (for stats)
5. Add 2 Buttons + 1 Toggle (for controls)
6. Create empty GameObject named "TestManager"
7. Add these components to TestManager:
   - TestManager
   - WebcamCaptureManager
   - FramePreprocessor
   - MockInferenceRunner
8. Wire up references in Inspector (drag & drop UI elements)
9. File > Save Scene as `TestScene.unity`

### Step 4: Configure Settings (1 min)
Select TestManager GameObject, verify settings:
- **Auto Start**: ✓ (checked)
- **Use Mock Inference**: ✓ (checked)
- **Capture Interval**: 0.5

### Step 5: Test! (2 min)
1. Press Play button ▶️
2. Grant webcam permission if prompted
3. Watch the magic happen!

## What You Should See

**Left Display**: Your webcam feed
**Right Display**: Mock segmentation mask (random blobs)
**Top Panel**: Live stats (FPS, inference time, confidence)
**Bottom Panel**: Start/Stop buttons + Mock Mode toggle

## It's Working! Now What?

### Test the Pipeline
- Click "Stop Capture" → frames stop updating
- Click "Start Capture" → resumes
- Toggle "Mock Mode" OFF → tests ONNX runner (will fail if no model)
- Toggle "Mock Mode" ON → back to mock inference

### Add Your ONNX Model (Optional)
1. Copy `spalling_seg.onnx` to `Assets/Models/`
2. Unity will import it automatically
3. Select TestManager GameObject
4. Add Component > ONNX Model Runner
5. In ONNX Model Runner Inspector:
   - Drag model from `Assets/Models/` to "Model Asset" field
   - Set Worker Type: ComputePrecompiled (for GPU)
6. In TestManager Inspector:
   - Drag ONNXModelRunner component to "Onnx Runner" field
7. Press Play
8. Toggle "Mock Mode" OFF
9. Real inference should now work!

### Adjust Performance
If running slow:
- Increase **Capture Interval** (e.g., 1.0 = capture every second)
- In FramePreprocessor, reduce **Target Width/Height** (e.g., 128×128)
- In WebcamCaptureManager, reduce **Target Width/Height** (e.g., 320×240)

## Troubleshooting

| Problem | Solution |
|---------|----------|
| Scripts won't compile | Wait for Unity to finish importing, check Console for errors |
| No webcam found | Check webcam is connected, check permissions, try different Webcam Index |
| Black displays | Wait a few seconds, check Console for errors, click Start manually |
| Poor performance | Increase capture interval, reduce resolution, close other apps |
| "TextMeshPro" errors | Let Unity import TMP essentials (popup will appear) |

See `TESTING.md` for detailed troubleshooting.

## Next Steps

Once the test scene works:

1. **Read the docs**:
   - `CLAUDE.md` - Development workflow
   - `PROJECT_SPEC.md` - Full requirements
   - `TESTING.md` - Comprehensive testing guide

2. **Add HoloLens support**:
   - See `SETUP_GUIDE.md` for MRTK installation
   - Configure project for UWP/ARM64
   - Deploy to device

3. **Implement remaining features**:
   - AR overlay with spatial mapping
   - Voice and gaze interaction
   - Data logging
   - Report generation

## Project Structure Reminder

```
Assets/
├── Models/          ← Put your .onnx model here
├── Scripts/
│   ├── Camera/      ← Webcam + preprocessing
│   ├── Inference/   ← ONNX + mock runners
│   ├── AR/          ← (To be implemented)
│   ├── Interaction/ ← (To be implemented)
│   ├── Data/        ← Defect models defined
│   └── Reports/     ← (To be implemented)
└── Scenes/          ← Your test scene lives here
```

## Success Checklist

- [ ] Unity project opens without errors
- [ ] Test scene created
- [ ] Press Play → webcam feed appears
- [ ] Mock mask displays on right side
- [ ] Stats update in real-time
- [ ] Buttons and toggle work
- [ ] Can start/stop capture
- [ ] Can switch between mock/ONNX modes

**All checked?** 🎉 You're ready to develop!

## Get Help

- **Console errors?** Read the error message carefully
- **Still stuck?** Check `TESTING.md` troubleshooting section
- **Architecture questions?** See `CLAUDE.md`
- **Feature requirements?** See `PROJECT_SPEC.md`
