# HoloLens 2 Spalling Detection AR App

Real-time concrete spalling detection and visualization for bridge inspection using HoloLens 2, Unity, and ONNX segmentation models.

## 🚀 Quick Start (10 minutes)

**Want to test immediately?** → See **[QUICK_START.md](QUICK_START.md)**

### Minimal Test Setup
1. Open project in Unity 2022+
2. Install Barracuda package (`com.unity.barracuda`)
3. Create test scene following `Assets/Scenes/TEST_SCENE_SETUP.md`
4. Press Play ▶️
5. Watch webcam → inference → display pipeline work!

**No HoloLens or ONNX model needed for initial testing!**

### For Full HoloLens Development
1. Follow **[SETUP_GUIDE.md](SETUP_GUIDE.md)** for complete setup
2. Install MRTK3 via Mixed Reality Feature Tool
3. Place ONNX model in `Assets/Models/spalling_seg.onnx`
4. Configure for UWP ARM64
5. Build and deploy to HoloLens 2

## 📚 Documentation

**Start Here:**
- **[QUICK_START.md](QUICK_START.md)** - Get testing in 10 minutes
- **[TESTING.md](TESTING.md)** - Comprehensive testing guide

**Development:**
- **[CLAUDE.md](CLAUDE.md)** - Development workflow and architecture
- **[PROJECT_SPEC.md](PROJECT_SPEC.md)** - Complete requirements
- **[SETUP_GUIDE.md](SETUP_GUIDE.md)** - Full Unity/MRTK/HoloLens setup

**Reference:**
- **[Assets/Scripts/[Module]/README.md](Assets/Scripts/)** - Module-specific docs
- **[Assets/Scenes/TEST_SCENE_SETUP.md](Assets/Scenes/TEST_SCENE_SETUP.md)** - Test scene creation

## Project Structure
```
Assets/
├── Models/          # ONNX segmentation models
├── Scripts/         # C# scripts organized by module
├── Scenes/          # Unity scenes
├── Prefabs/         # Reusable UI and AR components
└── Resources/       # Runtime-loaded assets
```

## Key Features
- Real-time spalling detection using ONNX models
- AR overlay on real-world surfaces via spatial mapping
- Hands-free interaction (gaze + voice commands)
- Defect area calculation and logging
- Multi-format report generation (PDF, CSV, GeoJSON)

## License
[Add your license here]
