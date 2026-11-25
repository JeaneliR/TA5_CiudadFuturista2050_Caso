using UnityEngine;
using UnityEngine.XR;

namespace TA5
{
    /// <summary>
    /// Misma escena, dos jugadores: en Android/iOS se activa el jugador movil (joystick tactil);
    /// en PC se activa el rig XR (HTC VIVE) si hay un visor activo; si no, el jugador movil sirve de modo escritorio.
    /// </summary>
    public class PlatformRigSwitcher : MonoBehaviour
    {
        public GameObject mobileRig;
        public GameObject xrRig;      // XR Origin (se asigna con el menu TA5 > 2)
        public Transform startPoint;  // Portal de entrada

        void Start()
        {
            bool useMobile;
#if UNITY_ANDROID || UNITY_IOS
            useMobile = true;
#else
            useMobile = !XRSettings.isDeviceActive;
#endif
            if (xrRig == null) useMobile = true;

            if (mobileRig != null) mobileRig.SetActive(useMobile);
            if (xrRig != null)
            {
                xrRig.SetActive(!useMobile);
                if (!useMobile && startPoint != null)
                    xrRig.transform.SetPositionAndRotation(startPoint.position, startPoint.rotation);
            }
            Debug.Log("[TA5] Modo de navegacion: " + (useMobile ? "MOVIL/ESCRITORIO (joystick)" : "VR (HTC VIVE)"));
        }
    }
}
