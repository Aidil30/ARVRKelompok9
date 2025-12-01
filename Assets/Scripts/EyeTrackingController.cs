using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class EyeTrackingController : MonoBehaviour
{
    [Header("Komponen AR")]
    public ARFaceManager faceManager;

    [Header("Komponen UI Foveated")]
    public RectTransform clearZone; // Vignette Bolong
    public Canvas mainCanvas;

    [Header("Setting Sensitivitas")]
    public float sensitivityX = 3000f; 
    public float sensitivityY = 3000f;

    void Update()
    {
        if (faceManager.trackables.count == 0) return;

        foreach (ARFace face in faceManager.trackables)
        {
            if (face.trackingState == TrackingState.Tracking)
            {
                // Variabel gerak (X, Y)
                float moveX = 0;
                float moveY = 0;

                // --- LOGIKA 1: CEK MATA (ARCore/Android) ---
                if (face.leftEye != null)
                {
                    // Kalau ada data mata, pake mata
                    moveX = face.leftEye.localRotation.y;
                    moveY = face.leftEye.localRotation.x;
                }
                // --- LOGIKA 2: FALLBACK KEPALA (ARKit/iOS/Universal) ---
                else 
                {
                    // Kalau data mata kosong (iPhone via Remote), PAKE ROTASI KEPALA
                    // Ini trik jitu: Gerakan kepala dianggap gerakan atensi mata
                    moveX = face.transform.localRotation.y * 1.5f; // Kali 1.5 biar lebih gesit
                    moveY = face.transform.localRotation.x * 1.5f;
                }

                // --- GERAKKAN UI (KONVERSI KE LAYAR) ---
                
                // Kalkulasi posisi pixel
                float screenX = moveX * sensitivityX;
                float screenY = moveY * sensitivityY; // Y dibalik biar natural

                // Batasi biar gak kabur jauh (Clamping)
                // Asumsi resolusi aman 1000px
                screenX = Mathf.Clamp(screenX, -600, 600);
                screenY = Mathf.Clamp(screenY, -1000, 1000);

                // Pindahkan UI Vignette (Smooth)
                clearZone.anchoredPosition = Vector2.Lerp(clearZone.anchoredPosition, 
                                                          new Vector2(screenX, screenY), 
                                                          Time.deltaTime * 8f);
            }
        }
    }
}