# Test Scene Setup Guide

This guide explains how to set up the test scene in Unity Editor for immediate testing.

## Scene Structure

Create a scene with the following hierarchy:

```
TestScene
├── Main Camera
├── Canvas (UI)
│   ├── InputDisplay (RawImage)
│   ├── MaskDisplay (RawImage)
│   ├── StatsPanel (Panel)
│   │   └── StatsText (TextMeshProUGUI)
│   └── ControlPanel (Panel)
│       ├── StartButton (Button)
│       ├── StopButton (Button)
│       └── MockModeToggle (Toggle)
└── TestManager (Empty GameObject)
    ├── WebcamCaptureManager
    ├── FramePreprocessor
    ├── ONNXModelRunner (optional if using mock)
    └── MockInferenceRunner
```

## Step-by-Step Setup

### 1. Create New Scene
1. File > New Scene
2. Save as `Assets/Scenes/TestScene.unity`

### 2. Set Up Main Camera
- Position: (0, 0, -10)
- Clear Flags: Solid Color
- Background: Black
- Projection: Orthographic (optional)

### 3. Create Canvas
1. GameObject > UI > Canvas
2. Canvas settings:
   - Render Mode: Screen Space - Overlay
   - UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920x1080

### 4. Create Input Display
1. Right-click Canvas > UI > Raw Image
2. Rename to "InputDisplay"
3. RectTransform:
   - Anchor Preset: Left (alt+shift+click)
   - Pos X: 320, Pos Y: 0
   - Width: 640, Height: 480
4. Add a background panel behind it (optional, for visibility)

### 5. Create Mask Display
1. Right-click Canvas > UI > Raw Image
2. Rename to "MaskDisplay"
3. RectTransform:
   - Anchor Preset: Right (alt+shift+click)
   - Pos X: -320, Pos Y: 0
   - Width: 640, Height: 480

### 6. Create Stats Panel
1. Right-click Canvas > UI > Panel
2. Rename to "StatsPanel"
3. RectTransform:
   - Anchor Preset: Top (alt+shift+click)
   - Pos X: 0, Pos Y: -100
   - Width: 400, Height: 180
4. Add TextMeshProUGUI as child:
   - Rename to "StatsText"
   - Set to fill parent
   - Font Size: 16
   - Color: White
   - Alignment: Top Left
   - Text: "Waiting for capture..."

### 7. Create Control Panel
   1. Right-click Canvas > UI > Panel
   2. Rename to "ControlPanel"
   3. RectTransform:
      - Anchor Preset: Bottom (alt+shift+click)
      - Pos X: 0, Pos Y: 50
      - Width: 500, Height: 80

#### Add Start Button
1. Right-click ControlPanel > UI > Button - TextMeshPro
2. Rename to "StartButton"
3. Position: Left side of panel
4. Button Text: "Start Capture"

#### Add Stop Button
1. Right-click ControlPanel > UI > Button - TextMeshPro
2. Rename to "StopButton"
3. Position: Center of panel
4. Button Text: "Stop Capture"

#### Add Mock Mode Toggle
1. Right-click ControlPanel > UI > Toggle - TextMeshPro
2. Rename to "MockModeToggle"
3. Position: Right side of panel
4. Label Text: "Mock Mode"
5. Toggle: Check "Is On" by default

### 8. Create TestManager GameObject
1. GameObject > Create Empty
2. Rename to "TestManager"
3. Add Component > Test Manager (script)
4. Add Component > Webcam Capture Manager
5. Add Component > Frame Preprocessor
6. Add Component > Mock Inference Runner
7. (Optional) Add Component > ONNX Model Runner

### 9. Wire Up TestManager References
Select TestManager GameObject and in the Inspector:

**TestManager Component:**
- Webcam Capture: Drag WebcamCaptureManager component
- Preprocessor: Drag FramePreprocessor component
- Onnx Runner: Drag ONNXModelRunner (if added)
- Mock Runner: Drag MockInferenceRunner component
- Input Display: Drag Canvas/InputDisplay
- Mask Display: Drag Canvas/MaskDisplay
- Stats Text: Drag Canvas/StatsPanel/StatsText
- Start Button: Drag Canvas/ControlPanel/StartButton
- Stop Button: Drag Canvas/ControlPanel/StopButton
- Mock Mode Toggle: Drag Canvas/ControlPanel/MockModeToggle
- Use Mock Inference: ✓ (checked)
- Auto Start: ✓ (checked for immediate testing)

**WebcamCaptureManager Component:**
- Target Width: 640
- Target Height: 480
- Target FPS: 30
- Capture Interval: 0.5 (captures every 0.5 seconds)
- Webcam Index: 0 (first webcam)

**FramePreprocessor Component:**
- Target Width: 224
- Target Height: 224
- Normalize Pixels: ✓
- Filter Mode: Bilinear

**MockInferenceRunner Component:**
- Use Mock Inference: ✓
- Mock Confidence: 0.85
- Mock Defect Count: 2

### 10. Save and Test
1. File > Save
2. Press Play
3. You should see:
   - Webcam feed on the left (InputDisplay)
   - Mock segmentation mask on the right (MaskDisplay)
   - Stats updating in real-time at the top
   - Control buttons at the bottom

## Troubleshooting

### "No webcam devices found"
- Check that your computer has a webcam
- Check webcam permissions in System Preferences (macOS) or Settings (Windows)
- Try a different Webcam Index if you have multiple cameras

### Nothing appears in displays
- Verify all references are wired up in TestManager
- Check Console for errors
- Make sure "Auto Start" is checked
- Try clicking "Start Capture" button manually

### Black mask display
- This is normal for mock inference initially
- Mock defects are randomly generated each capture
- Try adjusting Mock Defect Count in MockInferenceRunner

### UI elements not visible
- Check Canvas Scaler settings
- Verify UI elements are children of Canvas
- Check Camera is rendering UI layer

### Scripts missing/can't be added
- Unity hasn't compiled the scripts yet
- Wait for compilation to finish (bottom right of Unity)
- Check Console for compilation errors

## Next Steps

Once the test scene is working:
1. Add your ONNX model to `Assets/Models/`
2. Assign model to ONNXModelRunner component
3. Uncheck "Mock Mode" toggle to test real inference
4. Adjust preprocessing settings to match model requirements
5. Begin implementing AR overlay features

## Quick Test Checklist

- [ ] Scene created and saved
- [ ] Canvas and UI elements created
- [ ] TestManager GameObject with all components
- [ ] All references wired up in Inspector
- [ ] Press Play
- [ ] Webcam feed appears on left
- [ ] Mock mask appears on right
- [ ] Stats update in real-time
- [ ] Start/Stop buttons work
- [ ] Mock Mode toggle works
