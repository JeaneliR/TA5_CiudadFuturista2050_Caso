#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TA5
{
    /// <summary>
    /// Menu TA5 > 2 (agregar rig XR del paquete XR Interaction Toolkit + areas de teleportacion),
    /// TA5 > 3 (ajustes Android) y TA5 > 4 (compilar APK).
    /// </summary>
    public static class TA5XRAndBuildTools
    {
        const string ScenePath = "Assets/_TA5/Scenes/CiudadFuturista2050.unity";

        [MenuItem("TA5/2. Agregar XR Origin y teleportacion (HTC VIVE)")]
        public static void AddXR()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            string prefabPath = null;
            foreach (string guid in AssetDatabase.FindAssets("XR Origin t:Prefab"))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                if (p.Contains("XR Origin (XR Rig)")) { prefabPath = p; break; }
                if (prefabPath == null) prefabPath = p;
            }
            if (prefabPath == null)
            {
                EditorUtility.DisplayDialog("TA5",
                    "No encontre el prefab 'XR Origin (XR Rig)'.\n\nAbre Window > Package Manager > XR Interaction Toolkit > pestana Samples > Importar 'Starter Assets' y vuelve a ejecutar este menu.",
                    "Entendido");
                return;
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            GameObject rig = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            GameObject jugadores = GameObject.Find("Jugadores");
            if (jugadores != null) rig.transform.SetParent(jugadores.transform, true);
            GameObject inicio = GameObject.Find("Inicio_Recorrido");
            if (inicio != null) rig.transform.SetPositionAndRotation(inicio.transform.position, inicio.transform.rotation);

            PlatformRigSwitcher sw = UnityEngine.Object.FindFirstObjectByType<PlatformRigSwitcher>();
            if (sw != null) sw.xrRig = rig;

            Type area = FindType("TeleportationArea");
            int count = 0;
            if (area != null)
            {
                foreach (string n in new[] { "Suelo", "Plaza", "Rampa_Torre", "Plataforma_Torre" })
                {
                    GameObject g = GameObject.Find(n);
                    if (g != null && g.GetComponent(area) == null) { ObjectFactory.AddComponent(g, area); count++; }
                }
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[TA5] XR Origin agregado desde " + prefabPath + ". Areas de teleportacion creadas: " + count +
                      ". Si el rig no trae XR Interaction Manager o Teleportation Provider, agregalos desde GameObject > XR.");
        }

        [MenuItem("TA5/3. Preparar ajustes Android")]
        public static void PrepareAndroid()
        {
            try
            {
                PlayerSettings.companyName = "UTP";
                PlayerSettings.productName = "CiudadFuturista2050";
                PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "pe.utp.ta5.ciudadfuturista");
                PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
                Debug.Log("[TA5] Ajustes Android aplicados (landscape, API 24+, IL2CPP, ARM64). Revisa File > Build Profiles / Build Settings > Android.");
            }
            catch (Exception ex) { Debug.LogError("[TA5] No se pudieron aplicar los ajustes Android: " + ex.Message); }
        }

        [MenuItem("TA5/4. Compilar APK de prueba")]
        public static void BuildApk()
        {
            PrepareAndroid();
            string dir = "Entrega/Build";
            Directory.CreateDirectory(dir);
            string apk = dir + "/CiudadFuturista2050.apk";
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = apk,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[TA5] Resultado de la compilacion: " + report.summary.result + " -> " + apk);
        }

        static Type FindType(string name)
        {
            Type fallback = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;
                try { types = asm.GetTypes(); } catch { continue; }
                foreach (var t in types)
                {
                    if (t.Name != name || !typeof(Component).IsAssignableFrom(t)) continue;
                    if (t.Namespace != null && t.Namespace.Contains("Interaction.Toolkit")) return t;
                    fallback = t;
                }
            }
            return fallback;
        }
    }
}
#endif
