using UnityEngine;

namespace TA5
{
    /// <summary>
    /// Luces de escenario tipo videoclip: cambian de color en el tiempo, laten con el ritmo y los focos barren la plaza.
    /// Ligero para celular (solo mueve unas pocas luces).
    /// </summary>
    public class KpopLightShow : MonoBehaviour
    {
        public Light[] lights;
        public float hueSpeed = 0.08f;      // vueltas de color por segundo
        public float pulseSpeed = 2.4f;     // latidos (radianes/seg)
        public float pulseDepth = 0.35f;    // 0 = sin latido
        public float sweepDegrees = 25f;    // barrido lateral de los focos
        public float sweepSpeed = 0.7f;

        float[] baseIntensity;
        Quaternion[] baseRot;

        void Start()
        {
            if (lights == null) return;
            baseIntensity = new float[lights.Length];
            baseRot = new Quaternion[lights.Length];
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] == null) continue;
                baseIntensity[i] = lights[i].intensity;
                baseRot[i] = lights[i].transform.localRotation;
            }
        }

        void Update()
        {
            if (lights == null || baseIntensity == null) return;
            float t = Time.time;
            for (int i = 0; i < lights.Length; i++)
            {
                Light l = lights[i];
                if (l == null) continue;
                float phase = i * 1.3f;
                float hue = Mathf.Repeat(t * hueSpeed + i * 0.23f, 1f);
                l.color = Color.HSVToRGB(hue, 0.7f, 1f);
                l.intensity = baseIntensity[i] * (1f + pulseDepth * Mathf.Sin(t * pulseSpeed + phase));
                if (l.type == LightType.Spot)
                    l.transform.localRotation = baseRot[i] * Quaternion.Euler(0f, Mathf.Sin(t * sweepSpeed + phase) * sweepDegrees, 0f);
            }
        }
    }
}
