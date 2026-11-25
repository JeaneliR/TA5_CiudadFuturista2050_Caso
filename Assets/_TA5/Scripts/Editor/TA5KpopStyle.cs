#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TA5
{
    /// <summary>Menu TA5 -> 5: aplica un estilo "videoclip K-pop" (bloom de neon, color, niebla, focos animados, destellos).</summary>
    public static class TA5KpopStyle
    {
        const string RootName = "Estilo_KPop";
        const string MatPath = "Assets/_TA5/Materials/M_Destello.mat";
        const string VolPath = "Assets/_TA5/Materials/KPop_Volume.asset";

        [MenuItem("TA5/5. Estilo K-pop (neon, bloom, focos)")]
        public static void Apply()
        {
            RemoveRoot();
            GameObject root = new GameObject(RootName);

            // ---- Post-procesado: bloom + color + vineta ----
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolPath);
            if (profile != null) AssetDatabase.DeleteAsset(VolPath);
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, VolPath);

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.85f);
            bloom.intensity.Override(1.4f);
            bloom.scatter.Override(0.65f);
            bloom.tint.Override(new Color(1f, 0.75f, 1f));

            ColorAdjustments ca = profile.Add<ColorAdjustments>(true);
            ca.contrast.Override(14f);
            ca.saturation.Override(28f);
            ca.colorFilter.Override(new Color(1f, 0.88f, 1f));

            Vignette vg = profile.Add<Vignette>(true);
            vg.intensity.Override(0.32f);
            vg.smoothness.Override(0.6f);

            foreach (VolumeComponent vc in profile.components) AssetDatabase.AddObjectToAsset(vc, profile);
            EditorUtility.SetDirty(profile);

            GameObject volGO = new GameObject("Volumen_KPop");
            volGO.transform.SetParent(root.transform, false);
            Volume vol = volGO.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 10f;
            vol.sharedProfile = profile;

            // ---- Camaras: activar post-procesado y fondo nocturno ----
            Color fondo = new Color(0.06f, 0.0f, 0.14f);
            foreach (Camera cam in SceneCameras())
            {
                cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = fondo;
            }

            // ---- Ambiente: luz violeta y niebla de color ----
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.28f, 0.14f, 0.42f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.22f, 0.04f, 0.32f);
            RenderSettings.fogDensity = 0.010f;

            // ---- Focos de escenario alrededor de la plaza (centro 0,0,30) ----
            List<Light> show = new List<Light>();
            Vector3 centro = new Vector3(0f, 0f, 30f);
            Vector3[] pos = { new Vector3(-16f, 9f, 16f), new Vector3(16f, 9f, 16f), new Vector3(-16f, 9f, 44f), new Vector3(16f, 9f, 44f) };
            for (int i = 0; i < pos.Length; i++)
            {
                GameObject g = new GameObject("KPop_Foco_" + (i + 1));
                g.transform.SetParent(root.transform, false);
                g.transform.position = pos[i];
                g.transform.rotation = Quaternion.LookRotation((centro + Vector3.up * 1f) - pos[i]);
                Light l = g.AddComponent<Light>();
                l.type = LightType.Spot;
                l.range = 40f;
                l.spotAngle = 55f;
                l.intensity = 6f;
                l.color = Color.magenta;
                show.Add(l);
            }
            // luces puntuales de la ciudad tambien cambian de color
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude))
            {
                if (l.name.StartsWith("Luz_") && l.type == LightType.Point) show.Add(l);
            }
            GameObject showGO = new GameObject("Show_Luces");
            showGO.transform.SetParent(root.transform, false);
            KpopLightShow ks = showGO.AddComponent<KpopLightShow>();
            ks.lights = show.ToArray();

            // ---- Destellos (confeti de estrellas) en plaza y torre ----
            Material destello = MakeSparkleMaterial();
            MakeSparkles("Destellos_Plaza", root.transform, new Vector3(0f, 6f, 30f), new Vector3(34f, 12f, 34f), destello);
            MakeSparkles("Destellos_Torre", root.transform, new Vector3(0f, 10f, 76f), new Vector3(16f, 16f, 16f), destello);

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[TA5] Estilo K-pop aplicado: bloom, color, niebla, " + pos.Length + " focos animados y destellos. Pulsa Play para verlo. (TA5 > 5b para quitarlo)");
        }

        [MenuItem("TA5/5b. Quitar estilo K-pop")]
        public static void Remove()
        {
            RemoveRoot();
            RenderSettings.fog = false;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            foreach (Camera cam in SceneCameras()) cam.clearFlags = CameraClearFlags.Skybox;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[TA5] Estilo K-pop quitado.");
        }

        static void RemoveRoot()
        {
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
        }

        static List<Camera> SceneCameras()
        {
            List<Camera> list = new List<Camera>();
            foreach (Camera c in Resources.FindObjectsOfTypeAll<Camera>())
            {
                if (EditorUtility.IsPersistent(c)) continue;
                if (!c.gameObject.scene.IsValid()) continue;
                list.Add(c);
            }
            return list;
        }

        static Material MakeSparkleMaterial()
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(MatPath);
            if (m == null)
            {
                m = new Material(sh);
                AssetDatabase.CreateAsset(m, MatPath);
            }
            m.shader = sh;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
            if (m.HasProperty("_Color")) m.SetColor("_Color", Color.white);
            EditorUtility.SetDirty(m);
            return m;
        }

        static void MakeSparkles(string name, Transform parent, Vector3 pos, Vector3 area, Material mat)
        {
            GameObject g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.position = pos;
            ParticleSystem ps = g.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = 7f;
            main.startSpeed = 0.25f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.4f, 0.9f), new Color(0.3f, 0.95f, 1f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 120;
            main.gravityModifier = -0.01f;

            var em = ps.emission;
            em.rateOverTime = 16f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = area;

            ParticleSystemRenderer r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
        }
    }
}
#endif
