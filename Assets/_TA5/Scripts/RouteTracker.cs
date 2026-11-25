using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace TA5
{
    /// <summary>
    /// Mide el recorrido Portal -> Plaza -> Torre (tiempo, hitos) para la tabla de pruebas. No hay interaccion con objetos.
    /// Registra en Console y en recorrido_log.csv (Application.persistentDataPath).
    /// </summary>
    public class RouteTracker : MonoBehaviour
    {
        public Transform plaza;        // ancla de la Plaza
        public Transform torre;        // ancla de la plataforma de la Torre
        public float plazaRadius = 8f;
        public float torreRadius = 5f;
        public Text statusText;

        int state;          // 0 espera, 1 en ruta, 2 plaza alcanzada, 3 completo
        Vector3 startPos;
        bool haveStart;
        float t0, tPlaza, tTorre;

        void Update()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            Vector3 p = cam.transform.position;
            if (!haveStart) { startPos = p; haveStart = true; }

            if (state == 0 && Horizontal(p - startPos).magnitude > 2f) { state = 1; t0 = Time.time; }

            if (state == 1 && Horizontal(p - plaza.position).magnitude < plazaRadius) { state = 2; tPlaza = Time.time - t0; }

            if (state == 2 && Horizontal(p - torre.position).magnitude < torreRadius && p.y > torre.position.y + 0.8f)
            {
                state = 3; tTorre = Time.time - t0; SaveRun();
            }

#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.R)) ResetRun();
#endif
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) ResetRun();
#endif
            if (statusText != null) statusText.text = BuildText();
        }

        public void ResetRun() { state = 0; haveStart = false; }

        static Vector3 Horizontal(Vector3 v) { v.y = 0f; return v; }

        string BuildText()
        {
            string a = state >= 1 ? "[OK]" : "[ ]";
            string b = state >= 2 ? "[OK] " + tPlaza.ToString("0.0") + " s" : "[ ]";
            string c = state >= 3 ? "[OK] " + tTorre.ToString("0.0") + " s" : "[ ]";
            return "Ruta  Portal " + a + "  ->  Plaza " + b + "  ->  Torre " + c;
        }

        void SaveRun()
        {
            string line = string.Format("{0:yyyy-MM-dd HH:mm:ss};{1};{2:0.0};{3:0.0}",
                DateTime.Now, Application.platform, tPlaza, tTorre);
            Debug.Log("[TA5] Recorrido completo -> fecha;plataforma;t_plaza_s;t_total_s = " + line);
            try
            {
                string path = Path.Combine(Application.persistentDataPath, "recorrido_log.csv");
                if (!File.Exists(path)) File.AppendAllText(path, "fecha;plataforma;t_plaza_s;t_total_s\n");
                File.AppendAllText(path, line + "\n");
            }
            catch (Exception ex) { Debug.LogWarning("[TA5] No se pudo escribir el log: " + ex.Message); }
        }
    }
}
