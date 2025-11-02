# Setup Guide

Step-by-step instructions for setting up the HoloLens Spalling Detection project.

## 1. Install Unity

1. Download Unity Hub from https://unity.com/download
2. Install Unity 2022.3 LTS or later
3. During installation, select these modules:
   - Universal Windows Platform Build Support
   - Windows Build Support (IL2CPP)
   - Visual Studio (if not already installed)

## 2. Install Visual Studio

1. Download Visual Studio 2022 Community (or higher) from https://visualstudio.microsoft.com/
2. During installation, select the **Universal Windows Platform development** workload
3. In Individual Components, ensure these are selected:
   - C++ (v143) Universal Windows Platform tools
   - Windows 10/11 SDK (latest version)
   - USB Device Connectivity (for HoloLens deployment)

## 3. Install Mixed Reality Tools

### Option A: Mixed Reality Feature Tool (Recommended)
1. Download from https://aka.ms/MRFeatureTool
2. Run the tool and select this project folder
3. Select these packages:
   - Mixed Reality Toolkit Foundation
   - Mixed Reality Toolkit Standard Assets
   - Mixed Reality OpenXR Plugin

### Option B: Manual Package Installation
1. Open Unity Package Manager (Window > Package Manager)
2. Add package from git URL: `com.microsoft.mixedreality.toolkit.foundation`

## 4. Configure Unity Project for HoloLens 2

1. Open this project in Unity
2. Go to File > Build Settings
3. Click "Switch Platform" for Universal Windows Platform
4. Configure these settings:
   - **Target Device**: HoloLens
   - **Architecture**: ARM64
   - **Build Type**: D3D Project
   - **Minimum Platform Version**: 10.0.18362.0 or higher

5. Go to Edit > Project Settings:
   - **Player > XR Settings**:
     - Enable "Virtual Reality Supported"
     - Add "Windows Mixed Reality" to the SDK list
   - **Player > Publishing Settings**:
     - Enable these capabilities:
       - InternetClient
       - WebCam
       - Microphone
       - SpatialPerception
       - PrivateNetworkClientServer (for deployment)

## 5. Install Required Unity Packages

Open Unity Package Manager (Window > Package Manager) and install:
1. **Barracuda** (com.unity.barracuda) - For ONNX model inference
2. **TextMeshPro** (if not already installed)
3. **Universal RP** (if not already installed)

## 6. Add ONNX Model

1. Obtain the `spalling_seg.onnx` model from your AI team
2. Copy it to `Assets/Models/spalling_seg.onnx`
3. Select the model in Unity Inspector and verify import settings:
   - Format: ONNX
   - Optimizations: On

## 7. Configure MRTK (First-Time Setup)

1. MRTK will prompt configuration on first open - click "Apply"
2. Go to Mixed Reality > Toolkit > Configure
3. Select the MRTK Default Profile
4. In MRTK Configuration:
   - Enable eye tracking
   - Enable hand tracking
   - Configure speech commands (list provided in Constants.cs)

## 8. Build and Deploy

### Build in Unity
1. File > Build Settings
2. Click "Add Open Scenes" to include your main scene
3. Click "Build" and select output folder (e.g., "UWPBuild")
4. Wait for Unity to generate Visual Studio solution

### Build and Deploy from Visual Studio
1. Open the generated `.sln` file in Visual Studio
2. Set configuration to **Release** and **ARM64**
3. Set target to **Remote Machine**
4. Configure Remote Machine settings:
   - Address: Your HoloLens 2 IP address (found in Settings > Network)
   - Authentication Mode: Universal (Unencrypted Protocol)
5. Click Debug > Start Without Debugging (Ctrl+F5)
6. App will deploy and launch on HoloLens

## 9. HoloLens Device Setup

### Find HoloLens IP Address
1. On HoloLens, go to Settings > Network & Internet > Wi-Fi
2. Click on your connected network
3. Scroll down to find "IPv4 address"

### Enable Developer Mode
1. Settings > Update & Security > For developers
2. Turn on "Developer Mode"
3. Turn on "Device Portal"

## Troubleshooting

### "Package 'com.unity.barracuda' not found"
- Open Package Manager > Advanced > Show preview packages
- Search for "Barracuda" and install

### "MRTK not found" errors
- Re-run Mixed Reality Feature Tool
- Or manually add MRTK via Package Manager

### Build fails with "Windows 10 SDK not found"
- Open Visual Studio Installer
- Modify your installation
- Add Windows 10 SDK (10.0.18362.0 or higher)

### Deployment fails to HoloLens
- Verify HoloLens is on same network
- Check IP address is correct
- Ensure Developer Mode is enabled on HoloLens
- Try pairing via Device Portal first (https://[HoloLens-IP])

### Camera/Spatial Mapping not working
- Verify capabilities are enabled in Player > Publishing Settings
- Check MRTK profiles have Spatial Awareness enabled

## Next Steps

After successful setup:
1. Review CLAUDE.md for development workflow
2. Check PROJECT_SPEC.md for feature requirements
3. Review module READMEs in Assets/Scripts/[Module]/
4. Start with Camera module implementation and testing
