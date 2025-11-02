# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**HoloLens 2 AR Spalling Detection Application**

This Unity application enables bridge inspectors to detect and visualize concrete spalling defects in real-time using AR. The system combines ONNX-based segmentation inference with HoloLens spatial mapping to overlay defect masks on real-world surfaces, allowing hands-free confirmation and logging via gaze and voice commands.

**Key Technologies**: Unity 2022+ (URP), MRTK3/MRTK2, Unity Barracuda (ONNX runtime), Microsoft Speech SDK, Spatial Mapping

See `PROJECT_SPEC.md` for detailed requirements and component specifications.

---

## Development Commands

### Build & Deploy
```bash
# Build for HoloLens 2 (from Unity Editor)
# File > Build Settings > Universal Windows Platform
# Target Device: HoloLens
# Architecture: ARM64
# Build Type: D3D Project
# Then build in Visual Studio with Release/ARM64 configuration

# Deploy to HoloLens via Visual Studio
# Set to "Remote Machine" and enter HoloLens IP address
# Debug > Start Without Debugging (Ctrl+F5)
```

### Testing
```bash
# Run Unity Test Runner (in Unity Editor)
# Window > General > Test Runner
# Select PlayMode or EditMode and click "Run All"

# For MRTK-specific tests, ensure MRTK Test Utilities are installed
```

### Model Management
```bash
# Place ONNX model at: Assets/Models/spalling_seg.onnx
# Unity Barracuda will automatically import .onnx files
# Check model settings in Inspector after import
```

---

## Architecture Overview

### Core Pipeline Flow
1. **Camera Capture** → Grab PV camera frames from HoloLens 2
2. **Preprocessing** → Resize/normalize to model input dimensions (e.g., 224×224)
3. **Inference** → Run ONNX model via Barracuda, get binary segmentation mask
4. **3D Projection** → Raycast mask pixels onto spatial mesh to create 3D polygon
5. **AR Overlay** → Render semi-transparent overlay aligned with real surface
6. **Interaction** → Gaze + voice commands to confirm/annotate defects
7. **Logging** → Save confirmed defects with metadata (area, severity, notes, photos)
8. **Report Generation** → Export as PDF, CSV, or GeoJSON

### Key Modules (See PROJECT_SPEC.md for details)
- **CameraCaptureModule**: Accesses PV camera, preprocesses frames
- **ONNXInferenceModule**: Barracuda-based model execution
- **AROverlayModule**: Spatial mapping + raycast-based projection
- **AreaComputationModule**: Converts 2D mask → 3D polygon → area in cm²
- **VoiceGazeModule**: MRTK eye tracking + Speech SDK integration
- **DataLoggingModule**: SQLite/JSON storage with session management
- **ReportGenerationModule**: Multi-format export (PDF/CSV/GeoJSON)

### Spatial Mapping Integration
- Use MRTK's `SpatialAwarenessMeshObserver` to get real-world mesh
- Raycast from camera through each mask pixel to find hit points on mesh
- Build 3D polygon from hit points for accurate surface-aligned overlay
- Handle edge cases: partial occlusion, mesh quality, depth uncertainty

### Voice Commands Architecture
Voice commands are processed through Microsoft Speech SDK:
- **"Confirm Prediction"**: Saves current detection to database
- **"Change Severity [Mild|Moderate|Severe]"**: Updates defect classification
- **"Rebar Visible [Yes|No]"**: Logs rebar exposure status
- **"Add Note"**: Opens speech-to-text for inspector comments
- **"Generate Report"**: Triggers export of session data

---

## Development Workflow

### Setting Up the Project
1. Install Unity 2022+ with UWP build support
2. Import MRTK3 (or MRTK2) via Mixed Reality Feature Tool or Package Manager
3. Configure project for HoloLens 2:
   - Build target: UWP, ARM64
   - Minimum version: Windows 10 SDK 10.0.18362.0+
   - Enable capabilities: Internet Client, Webcam, Microphone, Spatial Perception
4. Import Unity Barracuda package (com.unity.barracuda)
5. Place ONNX model in `Assets/Models/`

### Adding New Features
- Follow the modular architecture outlined in `PROJECT_SPEC.md`
- Each module should be a separate MonoBehaviour or service class
- Use Unity's coroutines for async camera/inference operations
- Test spatial mapping features in Unity Editor using MRTK simulation

### Data Storage Schema
Defects are stored with this structure:
```json
{
  "sessionId": "unique-session-id",
  "defects": [
    {
      "id": "defect-uuid",
      "timestamp": "ISO-8601",
      "aiConfidence": 0.92,
      "area": {"value": 245.3, "unit": "cm²", "uncertainty": 6},
      "severity": {"suggested": "Moderate", "final": "Severe"},
      "rebarVisible": true,
      "notes": "Inspector voice note text",
      "polygon3D": [...],
      "photoPath": "path/to/photo.jpg",
      "location": {"type": "spatial_anchor", "data": "..."}
    }
  ]
}
```

---

## Important Notes

### Performance Considerations
- Target 30+ FPS on HoloLens 2 (balance inference frequency with performance)
- Use GPU acceleration for Barracuda when available (ComputePrecompiled backend)
- Consider downsampling camera frames if inference is too slow
- Cache spatial mesh data to reduce raycasting overhead

### HoloLens 2 Specific
- PV camera access requires `Windows.Media.Capture` APIs
- Spatial mapping requires enabled `SpatialPerception` capability
- Voice commands need `Microphone` capability enabled
- Test on device regularly—editor simulation has limitations

### ONNX Model Requirements
- Model must output binary segmentation mask (1 channel)
- Expected input shape: [1, 3, H, W] or [1, H, W, 3] depending on format
- Verify input preprocessing matches AI team's training pipeline
- Coordinate with AI team on model updates and versioning

### Gaze vs Hand Tracking
- Current spec uses gaze-based selection (more reliable for distant objects)
- MRTK3 supports both—consider hand gestures for future iterations
- Voice commands are preferred for hands-free operation during inspections

---

## File Organization

When building this project, follow this structure:
```
Assets/
├── Models/               # ONNX models
├── Scripts/
│   ├── Camera/          # Camera capture module
│   ├── Inference/       # Barracuda integration
│   ├── AR/              # Overlay & spatial mapping
│   ├── Interaction/     # Voice & gaze handlers
│   ├── Data/            # Logging & storage
│   └── Reports/         # Export generation
├── Scenes/              # Unity scenes
├── Prefabs/             # UI elements, overlays
└── Resources/           # Runtime-loaded assets
```

---

## Next Steps for Development

1. **Initialize Unity project** with UWP and MRTK support
2. **Set up camera capture** using HoloLens 2 PV camera APIs
3. **Integrate ONNX model** with Barracuda (test with dummy input first)
4. **Implement spatial mapping** and raycast-based projection
5. **Build voice command handler** using Speech SDK
6. **Create data logging system** (SQLite or JSON)
7. **Develop report generation** module (start with CSV, then PDF/GeoJSON)
8. **Test on device** throughout development cycle
