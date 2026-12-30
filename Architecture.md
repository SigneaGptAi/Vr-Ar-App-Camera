# Architecture – VR-AR Object Detection

## High-Level

```
[Camera ARCore] 
      ↓
[AR Session + AR Camera]
      ↓
[Object Detection Pipeline (YOLO ONNX)]
      ↓
[Detection Results] → Bounding Boxes + Labels
      ↓
[AR Overlay System] → 3D Anchors + Prefabs
      ↓
[Plane Manager] → Placement System
```

## Main Components

1. **ARObjectDetector.cs**
   - Rulează inferența YOLO pe frame-uri din cameră
   - Returnează listă de Detection (label, confidence, rect)

2. **ObjectOverlay.cs**
   - Creează / actualizează bounding boxes și label-uri 3D/UI
   - Opțional: spawnează prefab 3D pe obiectul detectat

3. **PlanePlacement.cs**
   - Gestionează ARPlaneManager
   - Raycast + place object pe plane

4. **AppManager.cs**
   - Orchestrator: start/stop detection, UI state, settings

## Model AI
- Format: ONNX
- Recomandat: YOLOv8n sau YOLOv11n (nano) pentru viteză pe mobil
- Input: 640x640
- Output: boxes + class scores

## Performanță țintă
- ≥ 25-30 FPS pe Snapdragon 7 series / Dimensity 8000+
- Latency detection < 80ms
