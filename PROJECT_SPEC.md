# Project: HoloLens Spalling Detection AR App

## Overview
This project builds a Unity + MRTK application for **HoloLens 2** that detects and visualizes concrete spalling defects in real time using an **ONNX segmentation model** provided by the AI team.  
The system enables bridge inspectors to see, confirm, and log defects directly in AR using gaze and voice commands.

---

## 🎯 Goals
- Capture HoloLens camera frames and run segmentation inference using **Unity Barracuda**.
- Overlay the predicted **spalling mask** on the real bridge surface using **spatial mapping**.
- Compute the **area (cm²)** of detected defects and optionally estimate uncertainty.
- Provide **hands-free interaction** using **gaze and voice commands**.
- Store confirmed defect data locally (JSON/SQLite).
- Generate end-of-session reports (PDF, CSV, GeoJSON).

---

## 🧩 Core Components

### 1. Camera Capture Module
- Access the HoloLens 2 PV camera stream.
- Capture frames at adjustable resolution (e.g., 1280×720).
- Preprocess and resize frames to model input (e.g., 224×224).
- Provide frames to the inference module.

### 2. ONNX Model Inference Module
- Load and execute the provided ONNX segmentation model (`spalling_seg.onnx`) using **Unity Barracuda**.
- Output: Binary mask highlighting spalling regions.
- Support GPU inference when available.

### 3. AR Overlay & Visualization Module
- Use **HoloLens Spatial Mapping** to access real-world mesh.
- Project the segmentation mask polygon onto the 3D surface via **raycasting**.
- Render the detected region as a semi-transparent colored overlay aligned with the real surface.

### 4. Area Computation Module
- Convert the 2D segmentation mask to a 3D polygon using raycast hit points.
- Compute the polygon’s surface area in cm².
- Optionally estimate measurement uncertainty (±6%).

### 5. Voice & Gaze Interaction Module
- Implement **gaze-based selection** (via MRTK eye-tracking).
- Integrate **Microsoft Speech SDK** for voice commands:
  - “Confirm Prediction”
  - “Change Severity: Mild / Moderate / Severe”
  - “Rebar Visible: Yes / No”
  - “Add Note”
  - “Generate Report”
- Convert voice input to text notes (speech-to-text).

### 6. Data Logging Module
For each confirmed defect, log:
- AI confidence score  
- Area (cm²) and uncertainty  
- Suggested and final severity  
- Rebar visible (yes/no)  
- Inspector notes  
- 3D polygon geometry  
- Associated photos  
- Spatial anchor or GPS location  

Store locally in **JSON or SQLite**.  
Use unique session IDs to group multiple defects per inspection.

### 7. Report Generation Module
- Generate a **PDF summary** with annotated images.  
- Create **CSV** for tabular data.  
- Export **GeoJSON** for GIS integration.  
- Provide file-save dialogs for the inspector.

---

## 🛠 Tools & Frameworks
- **Unity 2022+ (URP)**
- **MRTK3** or MRTK2 (for HoloLens 2)
- **Unity Barracuda** (ONNX runtime)
- **Microsoft Speech SDK**
- **Unity Spatial Mapping**
- **SQLite / JSON.NET**
- **Unity PDF or File Writer Plugin**

---

## 🧱 Folder Structure
