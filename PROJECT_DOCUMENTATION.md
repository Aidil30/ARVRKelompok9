# 📱 AR VR Project Documentation

## 📋 Daftar Isi
1. [Overview Project](#overview-project)
2. [Flowchart Sistem](#flowchart-sistem)
3. [Komponen Utama](#komponen-utama)
4. [Tools & Libraries yang Digunakan](#tools--libraries-yang-digunakan)
5. [Struktur Project](#struktur-project)
6. [Teknologi Stack](#teknologi-stack)

---

## 🎯 Overview Project

### Deskripsi Singkat
**ARVR** adalah aplikasi **Augmented Reality (AR)** yang menggunakan **Eye Tracking** untuk menciptakan pengalaman interaktif yang responsif terhadap gerakan mata dan kepala pengguna. Project ini memanfaatkan teknologi AR Foundation dari Unity untuk mendukung cross-platform (Android via ARCore dan iOS via ARKit).

### Fitur Utama
- 🎨 **Face Tracking**: Mendeteksi wajah pengguna secara real-time
- 👁️ **Eye Tracking**: Melacak posisi mata untuk interaksi UI yang lebih natural
- 🎯 **Foveated Rendering**: Zona fokus visual yang bergerak sesuai pergerakan mata
- 📱 **Cross-Platform Support**: Bekerja di Android (ARCore) dan iOS (ARKit)
- 🔄 **Fallback System**: Fallback ke head tracking jika eye data tidak tersedia

### Target Platform
- **Android**: Menggunakan ARCore
- **iOS**: Menggunakan ARKit  
- **Unity Version**: 2022.3.62f2

---

## 🔄 Flowchart Sistem

```
┌─────────────────────────────────────────────────────────────────┐
│                   APLIKASI AR VR DIMULAI                        │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
                    ┌─────────────────┐
                    │  Initialize XR  │
                    │   (ARCore/ARKit)│
                    └────────┬────────┘
                             │
                    ┌────────▼────────┐
                    │ Start Face Mgr  │
                    │ (ARFaceManager) │
                    └────────┬────────┘
                             │
                    ┌────────▼──────────────┐
                    │  Update Loop (Per     │
                    │  Frame - 60fps)       │
                    └────────┬──────────────┘
                             │
                ┌────────────┴────────────┐
                │                         │
         ┌──────▼──────┐        ┌─────────▼──────┐
         │ Check Face  │        │ Check Platform │
         │ Detected?   │        │ Type           │
         └──────┬──────┘        └─────────┬──────┘
                │                         │
         ┌──────▼──────┐        ┌─────────▼──────────┐
         │   NO        │        │   ARCore/Android   │
         │  SKIP       │        │   or ARKit/iOS?    │
         └─────────────┘        └─────────┬──────────┘
                                          │
              ┌───────────────────────────┼───────────────────────┐
              │                           │                       │
        ┌─────▼─────┐          ┌──────────▼──────────┐   ┌────────▼───────┐
        │  Android  │          │  iOS / Fallback    │   │  Eye Data      │
        │ (ARCore)  │          │  Available?        │   │  Available?    │
        └─────┬─────┘          └──────────┬─────────┘   └────────┬───────┘
              │                           │                      │
        ┌─────▼──────────┐        ┌──────▼─────────┐   ┌─────────▼────┐
        │ Use Eye Data   │        │ Use Head Data  │   │  YES - Use    │
        │ (Left Eye)     │        │ (Rotation)     │   │  Eye Rotation │
        └─────┬──────────┘        └──────┬─────────┘   └─────────┬────┘
              │                           │                      │
              └───────────────┬───────────┴──────────────────────┘
                              │
                    ┌─────────▼──────────┐
                    │ Calculate Move    │
                    │ moveX, moveY      │
                    └─────────┬─────────┘
                              │
                    ┌─────────▼──────────────┐
                    │ Convert to Screen     │
                    │ Coordinates           │
                    │ (Apply Sensitivity)   │
                    └─────────┬──────────────┘
                              │
                    ┌─────────▼──────────────┐
                    │ Apply Clamping        │
                    │ (Batasi Range)        │
                    └─────────┬──────────────┘
                              │
                    ┌─────────▼──────────────┐
                    │ Lerp UI Update        │
                    │ (Smooth Movement)     │
                    └─────────┬──────────────┘
                              │
                    ┌─────────▼──────────────┐
                    │ Move Vignette Zone    │
                    │ to New Position       │
                    └─────────┬──────────────┘
                              │
                    ┌─────────▼──────────────┐
                    │ Render Frame          │
                    │ Update Display        │
                    └─────────┬──────────────┘
                              │
                    ┌─────────▼──────────────┐
                    │ Frame Complete        │
                    │ Wait Next Frame       │
                    └─────────┬──────────────┘
                              │
                              └─────────────┐
                                            │
                    ┌───────────────────────▼────┐
                    │  Application Running?      │
                    └───┬───────────────────┬────┘
                        │                   │
                    YES │                   │ NO
                        │                   │
          ┌─────────────▼┐         ┌────────▼─────────┐
          │ Loop ke      │         │ Cleanup & Exit   │
          │ Frame Baru   │         │ (OnDestroy)      │
          └──────┬───────┘         └──────────────────┘
                 │
                 └───────────────────┐
                                     │
                    ┌────────────────▼─────┐
                    │  Aplikasi Berhenti   │
                    └──────────────────────┘
```

### Penjelasan Flowchart

1. **Initialization Phase**:
   - Aplikasi dimulai dan menginisialisasi XR (ARCore/ARKit)
   - ARFaceManager mulai mendeteksi wajah pengguna

2. **Detection Phase**:
   - Setiap frame, sistem cek apakah wajah terdeteksi
   - Jika tidak ada wajah, skip ke frame berikutnya

3. **Platform Detection**:
   - Tentukan platform: Android (ARCore) atau iOS (ARKit)
   - Ini menentukan jenis data tracking yang tersedia

4. **Eye vs Head Tracking**:
   - **Jika ada Eye Data**: Gunakan rotasi mata kiri
   - **Jika tidak ada (Fallback)**: Gunakan rotasi kepala × 1.5

5. **Coordinate Calculation**:
   - Convert rotation data ke screen coordinates
   - Apply sensitivity multiplier (3000 default)

6. **Boundary Clamping**:
   - Batasi movement agar tidak keluar layar
   - Range: X [-600, 600], Y [-1000, 1000]

7. **UI Update**:
   - Smooth interpolation (Lerp) untuk gerakan halus
   - Update posisi vignette zone (clear zone)

8. **Loop & Render**:
   - Frame selesai, persiapkan frame berikutnya
   - Proses berlanjut sampai aplikasi ditutup

---

## 🧩 Komponen Utama

### 1. **EyeTrackingController.cs**
**File**: `Assets/Scripts/EyeTrackingController.cs`

| Property | Type | Deskripsi |
|----------|------|-----------|
| `faceManager` | ARFaceManager | Manager untuk mendeteksi dan track wajah |
| `clearZone` | RectTransform | UI element vignette (zona fokus) |
| `mainCanvas` | Canvas | Canvas utama aplikasi |
| `sensitivityX` | float | Sensitivitas gerakan horizontal (default: 3000) |
| `sensitivityY` | float | Sensitivitas gerakan vertikal (default: 3000) |

**Fungsi Utama**:
- `Update()`: Proses setiap frame
  - Cek apakah wajah terdeteksi
  - Dapatkan data mata atau kepala
  - Kalkulasi gerakan dan update UI

**Logic Penting**:
```csharp
// Eye Data Priority (ARCore/Android)
if (face.leftEye != null)
    Use eye rotation

// Fallback to Head (ARKit/iOS)
else
    Use head rotation × 1.5
```

### 2. **ARFaceManager**
**Dari**: `UnityEngine.XR.ARFoundation`

Mengelola deteksi dan tracking wajah real-time.

| Method | Deskripsi |
|--------|-----------|
| `trackables.count` | Jumlah wajah yang terdeteksi |
| `face.trackingState` | Status tracking (Tracking/Limited/None) |
| `face.leftEye` | Transform mata kiri |
| `face.transform` | Transform kepala/wajah |

### 3. **Scene Files**

| Scene | Tujuan |
|-------|--------|
| `SampleScene.unity` | Main scene aplikasi AR |
| `scenetes.unity` | Testing/development scene |

### 4. **Prefabs & Materials**

| Asset | Tujuan |
|-------|--------|
| `AR Default Face.prefab` | Prefab default untuk face tracking |
| `Mat_Avatar.mat` | Material untuk avatar/wajah |
| Icon images | Asset UI untuk interface |

---

## 🛠️ Tools & Libraries yang Digunakan

### 📦 **Core XR/AR Libraries**

#### 1. **AR Foundation** (v5.2.0)
```
com.unity.xr.arfoundation: 5.2.0
```
- **Fungsi**: Framework utama untuk AR cross-platform
- **Penggunaan**: Menyediakan ARFaceManager, ARSession, tracking
- **Platform Support**: Abstraksi untuk ARCore dan ARKit
- **Dokumentasi**: https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@5.2

#### 2. **ARCore** (v5.2.0)
```
com.unity.xr.arcore: 5.2.0
```
- **Fungsi**: Plugin native untuk Android AR
- **Penggunaan**: Eye tracking, face detection di Android
- **Requirement**: Android device dengan ARCore support
- **Features**: 
  - Face tracking dengan eye movement
  - Depth estimation
  - Cloud anchors

#### 3. **ARKit** (v5.2.0)
```
com.unity.xr.arkit: 5.2.0
```
- **Fungsi**: Plugin native untuk iOS AR
- **Penggunaan**: Face tracking dan head detection di iOS
- **Requirement**: iOS 14.3+, iPhone dengan TrueDepth camera
- **Features**:
  - Face mesh tracking
  - Head pose estimation
  - Fallback untuk eye tracking

### 🎨 **UI & Rendering Libraries**

#### 4. **UI Toolkit (UGUI)** (v1.0.0)
```
com.unity.ugui: 1.0.0
com.unity.modules.ui: 1.0.0
com.unity.modules.uielements: 1.0.0
```
- **Fungsi**: System UI untuk canvas dan UI elements
- **Penggunaan**: Vignette zone (clearZone), canvas management
- **Features**: RectTransform, Canvas, UI events

#### 5. **TextMeshPro** (v3.0.7)
```
com.unity.textmeshpro: 3.0.7
```
- **Fungsi**: Advanced text rendering
- **Penggunaan**: Text display untuk UI
- **Features**: Custom fonts, text styling, SDF rendering

### 🎬 **Animation & Timeline**

#### 6. **Timeline** (v1.7.7)
```
com.unity.timeline: 1.7.7
```
- **Fungsi**: Cinematic sequencing dan animation timeline
- **Penggunaan**: Animasi cutscene atau event-driven animation
- **Features**: Track-based animation, keyframe control

### 🧠 **Visual Scripting**

#### 7. **Visual Scripting** (v1.9.4)
```
com.unity.visualscripting: 1.9.4
```
- **Fungsi**: Node-based visual programming
- **Penggunaan**: Possible game logic tanpa code (opsional)
- **Features**: Graph-based scripting, node library

### 📊 **Development Tools**

#### 8. **Collab Proxy** (v2.10.2)
```
com.unity.collab-proxy: 2.10.2
```
- **Fungsi**: Version control & collaboration
- **Penggunaan**: Cloud save, team collaboration
- **Features**: Project versioning, conflict resolution

#### 9. **Development Tools** (v1.0.1)
```
com.unity.feature.development: 1.0.1
```
- **Fungsi**: Compilation, debugging, profiling tools
- **Penggunaan**: Development dan testing
- **Features**: Debugger, profiler, analytics

### 🔧 **Core Unity Modules**

| Module | Fungsi |
|--------|--------|
| `com.unity.modules.ai` | AI pathfinding (NavMesh) |
| `com.unity.modules.animation` | Animation system |
| `com.unity.modules.physics` | 3D physics |
| `com.unity.modules.physics2d` | 2D physics |
| `com.unity.modules.video` | Video playback |
| `com.unity.modules.audio` | Audio system |
| `com.unity.modules.jsonserialize` | JSON data handling |
| `com.unity.modules.imageconversion` | Image format conversion |
| `com.unity.modules.assetbundle` | Asset bundling |
| `com.unity.modules.screencapture` | Screenshot/recording |

### 📱 **Platform-Specific Modules**

| Module | Fungsi |
|--------|--------|
| `com.unity.modules.androidjni` | Android JNI integration |
| `com.unity.modules.xr` | XR core systems |
| `com.unity.modules.vr` | VR support |

---

## 📂 Struktur Project

```
ARVR/
│
├── Assets/                          # Main assets folder
│   ├── Prefabs/                     # Reusable game objects
│   │   ├── AR Default Face.prefab   # Face tracking prefab
│   │   ├── Mat_Avatar.mat           # Avatar material
│   │   └── [Icon assets]            # UI icons
│   │
│   ├── Scenes/                      # Game scenes
│   │   ├── SampleScene.unity        # Main AR scene
│   │   └── scenetes.unity           # Test scene
│   │
│   ├── Scripts/                     # C# scripts
│   │   └── EyeTrackingController.cs # Main eye tracking logic
│   │
│   └── XR/                          # XR configuration
│       ├── Settings/                # AR platform settings
│       │   ├── ARCoreSettings.asset
│       │   ├── ARKitSettings.asset
│       │   └── XRSimulationSettings.asset
│       ├── Loaders/                 # XR plugin loaders
│       │   ├── ARCoreLoader.asset
│       │   ├── ARKitLoader.asset
│       │   └── SimulationLoader.asset
│       └── Resources/               # XR runtime resources
│
├── ProjectSettings/                 # Unity project configuration
│   ├── ProjectVersion.txt           # Unity version: 2022.3.62f2
│   ├── ProjectSettings.asset        # Main project settings
│   ├── QualitySettings.asset        # Graphics quality levels
│   ├── TagManager.asset             # Tags & layers
│   └── [Other settings]             # Audio, input, etc.
│
├── Packages/                        # Package dependencies
│   ├── manifest.json                # Package list
│   └── packages-lock.json           # Locked versions
│
└── Logs/                            # Build & runtime logs
```

### Key Folders Explained

| Folder | Isi | Fungsi |
|--------|-----|--------|
| `Assets/Scripts` | Source code C# | Game logic & controllers |
| `Assets/Scenes` | .unity files | Game level/environment |
| `Assets/Prefabs` | Reusable objects | Face tracking, UI components |
| `Assets/XR` | AR configuration | ARCore/ARKit settings |
| `ProjectSettings` | Project config | Unity engine settings |
| `Packages` | Dependencies | Package versions & locks |

---

## 🏗️ Teknologi Stack

### **Backend/Runtime**

| Technology | Version | Purpose |
|------------|---------|---------|
| **Unity Engine** | 2022.3.62f2 | Main game engine & XR framework |
| **C#** | .NET Framework | Programming language |
| **ARCore** | 5.2.0 | Android AR plugin |
| **ARKit** | 5.2.0 | iOS AR plugin |

### **Architecture Pattern**

```
┌─────────────────────────────────────┐
│      AR Foundation (Cross-Platform)  │
├─────────────────────────────────────┤
│  ARCore (Android) │ ARKit (iOS)     │
├─────────────────────────────────────┤
│  Face Detection & Eye Tracking       │
├─────────────────────────────────────┤
│  EyeTrackingController (Main Logic)  │
├─────────────────────────────────────┤
│  UI Rendering (Canvas + RectTransform)│
└─────────────────────────────────────┘
```

### **Data Flow**

```
Device Camera
    ↓
ARCore/ARKit Plugin
    ↓
Face Detection → Eye Tracking
    ↓
Rotation Data (Eye/Head)
    ↓
EyeTrackingController
    ↓
Calculate Screen Position
    ↓
Update Vignette UI
    ↓
Rendered Output
```

### **Performance Characteristics**

| Aspek | Target | Notes |
|-------|--------|-------|
| Frame Rate | 60 FPS | Real-time AR tracking |
| Latency | <50ms | Eye tracking responsiveness |
| Memory | ~300-500MB | Typical AR app memory |
| Battery | Moderate | Continuous camera + processing |
| Platform | Android 7.0+, iOS 14.3+ | AR device requirements |

---

## 🚀 Cara Menggunakan Project

### **1. Setup Development Environment**

```bash
# Install Unity 2022.3.62f2
# (Download dari Unity Hub)

# Clone/Open project di Unity
# File → Open Project → Select ARVR folder
```

### **2. Build untuk Android (ARCore)**

```bash
# File → Build Settings
# Platform: Android
# XR Plugin Management: Enable ARCore
# Build & Run
```

### **3. Build untuk iOS (ARKit)**

```bash
# File → Build Settings
# Platform: iOS
# XR Plugin Management: Enable ARKit
# Build & Run (atau open Xcode project)
```

### **4. Testing di Editor**

```bash
# Play mode dengan XR Device Simulator
# XR Plugin Management → Enable Simulator
# Test eye tracking dengan mouse movement
```

---

## 📝 Key Features Breakdown

### **Eye Tracking System**

**Pro**:
- ✅ Natural interaction based on gaze
- ✅ Accurate eye position detection
- ✅ Works on Android (ARCore) dan iOS (ARKit)

**Limitation**:
- ⚠️ Requires face/eye visibility
- ⚠️ Performance depends on device
- ⚠️ Privacy concern (camera always on)

### **Foveated Rendering**

**Concept**: Zona fokus (clear zone) yang mengikuti pergerakan mata

```
┌────────────────────────────┐
│  Low Resolution (Blur)     │
│  ┌──────────────────────┐  │
│  │ High Res (Clear Zone)│  │
│  │   (Follows Eye)      │  │
│  └──────────────────────┘  │
│                            │
└────────────────────────────┘
```

**Keuntungan**:
- 🔋 Hemat battery
- 🚀 Performance boost
- 👁️ Lebih natural

### **Fallback System**

```
Platform Check
    ↓
├─ Android (ARCore) → Eye data tersedia? 
│                     ├─ YES: Use eye
│                     └─ NO: Use head
│
└─ iOS (ARKit) → Eye data tersedia?
                 ├─ YES: Use eye
                 └─ NO: Use head × 1.5
```

---

## 🔍 Technical Deep Dive

### **Sensitivity Configuration**

```csharp
public float sensitivityX = 3000f;  // Horizontal sensitivity
public float sensitivityY = 3000f;  // Vertical sensitivity

// Calculation:
screenX = moveX * sensitivityX;     // Convert rotation to pixels
screenY = moveY * sensitivityY;
```

**Adjusting Sensitivity**:
- ⬆️ **Lebih besar**: Gerakan mata lebih terasa (sensitive)
- ⬇️ **Lebih kecil**: Gerakan mata kurang terasa (smooth)

### **Smooth Movement (Lerp)**

```csharp
clearZone.anchoredPosition = Vector2.Lerp(
    clearZone.anchoredPosition,         // Current position
    new Vector2(screenX, screenY),      // Target position
    Time.deltaTime * 8f                 // Speed (0-1 range per frame)
);
```

- **Lerp Speed**: 8f = 8 units per second
- **Hasil**: Gerakan yang smooth, tidak jitter

### **Clamping (Boundary)**

```csharp
screenX = Mathf.Clamp(screenX, -600, 600);       // X range
screenY = Mathf.Clamp(screenY, -1000, 1000);     // Y range
```

- **Fungsi**: Mencegah vignette keluar dari layar
- **Range**: Disesuaikan dengan resolusi device

---

## 📊 Debugging Tips

### **Jika Eye Tracking Tidak Bekerja**

1. ✅ Cek apakah device support ARCore/ARKit
2. ✅ Enable XR Plugin Management di Build Settings
3. ✅ Check camera permission (Android/iOS)
4. ✅ Pastikan wajah terlihat ke camera
5. ✅ Test di actual device (bukan simulator)

### **Jika UI Tidak Smooth**

1. ⚙️ Turunkan `sensitivityX/Y` values
2. ⚙️ Adjust Lerp speed factor (8f)
3. ⚙️ Check frame rate (target 60 FPS)
4. ⚙️ Profile dengan Profiler window

### **Jika Fallback Tidak Bekerja**

1. 🔍 Verify platform detection
2. 🔍 Check `face.leftEye != null` condition
3. 🔍 Test dengan head tracking override

---

## 🔐 Security & Privacy Considerations

- 📷 **Camera Access**: Aplikasi memerlukan permission kamera
- 🔒 **Data Processing**: Eye tracking data diproses locally (tidak dikirim ke server)
- 👤 **User Privacy**: Informasikan pengguna tentang eye tracking
- 📱 **Platform Permissions**:
  - Android: `CAMERA` permission
  - iOS: Camera usage description di Info.plist

---

## 📚 Referensi & Resources

### **Official Documentation**
- [Unity AR Foundation Docs](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@latest)
- [ARCore Documentation](https://developers.google.com/ar/develop/unity-arf)
- [ARKit Documentation](https://developer.apple.com/arkit/)

### **Useful Links**
- [Unity Forum - AR Section](https://forum.unity.com/forums/ar.185/)
- [ARFoundation Samples](https://github.com/Unity-Technologies/arfoundation-samples)
- [Eye Tracking Best Practices](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@5.2/manual/index.html)

### **Related Topics**
- Gaze-Based UI Interaction
- Foveated Rendering Optimization
- Multi-Platform XR Development
- Real-time Face Recognition

---

## 📝 Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0.0 | 2025-12-01 | Initial documentation |
| | | - Flowchart & architecture |
| | | - Library inventory |
| | | - Technical deep dive |

---

**Last Updated**: December 1, 2025  
**Project Author**: Amrlmlna  
**Repository**: https://github.com/Amrlmlna/ARVR

---

## 📞 Support & Questions

Untuk pertanyaan lebih lanjut tentang project:
1. Check Unity documentation
2. Review source code di `Assets/Scripts/`
3. Test di actual device untuk hasil terbaik
4. Adjust parameters sesuai kebutuhan

Happy coding! 🚀
