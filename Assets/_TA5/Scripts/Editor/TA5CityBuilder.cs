#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TA5
{
    /// <summary>
    /// Menu TA5 > 1. Construir Ciudad Futurista 2050.
    /// Crea carpetas, materiales, la escena y el jugador movil. Solo geometria primitiva (sin descargas).
    /// </summary>
    public static class TA5CityBuilder
    {
        const string Root = "Assets/_TA5";
        const string ScenePath = Root + "/Scenes/CiudadFuturista2050.unity";

#if UNITY_6000_0_OR_NEWER
        const string BuiltinFont = "LegacyRuntime.ttf";
#else
        const string BuiltinFont = "Arial.ttf";
#endif

        [MenuItem("TA5/1. Construir Ciudad Futurista 2050")]
        public static void Build()
        {
            foreach (string f in new[] { "Scenes", "Models", "Materials", "Prefabs", "Scripts", "UI", "Tests" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + f)) AssetDatabase.CreateFolder(Root, f);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ---------- Materiales (5) ----------
            Material mSuelo = Mat("M_Suelo", new Color(0.08f, 0.09f, 0.12f), false);
            Material mCamino = Mat("M_Camino", new Color(0.20f, 0.22f, 0.28f), false);
            Material mEdificio = Mat("M_Edificio", new Color(0.18f, 0.24f, 0.36f), false);
            Material mCian = Mat("M_NeonCian", new Color(0.0f, 0.9f, 1.0f), true);
            Material mMagenta = Mat("M_NeonMagenta", new Color(1.0f, 0.1f, 0.8f), true);

            // ---------- Jerarquia ----------
            GameObject entorno = Empty("Entorno", null, Vector3.zero);
            GameObject zonaA = Empty("Zona_A_Portal", entorno.transform, Vector3.zero);
            GameObject zonaB = Empty("Zona_B_Plaza", entorno.transform, new Vector3(0, 0, 30));
            GameObject zonaC = Empty("Zona_C_Torre", entorno.transform, new Vector3(0, 0, 76));
            GameObject caminos = Empty("Caminos", entorno.transform, Vector3.zero);
            GameObject limites = Empty("Limites_Invisibles", entorno.transform, Vector3.zero);
            GameObject luces = Empty("Iluminacion", null, Vector3.zero);
            GameObject jugadores = Empty("Jugadores", null, Vector3.zero);

            // Suelo (collider para no atravesarlo) 120 x 130 m, superficie en y = 0
            GameObject suelo = Prim(PrimitiveType.Cube, "Suelo", entorno.transform, new Vector3(0, -0.5f, 35), new Vector3(120, 1, 130), mSuelo);

            // Limites invisibles (solo colliders) para no salir del escenario
            Wall("Limite_Este", limites.transform, new Vector3(60.5f, 5, 35), new Vector3(1, 10, 130));
            Wall("Limite_Oeste", limites.transform, new Vector3(-60.5f, 5, 35), new Vector3(1, 10, 130));
            Wall("Limite_Sur", limites.transform, new Vector3(0, 5, -30.5f), new Vector3(120, 10, 1));
            Wall("Limite_Norte", limites.transform, new Vector3(0, 5, 100.5f), new Vector3(120, 10, 1));

            // ---------- Zona A: Portal ----------
            Prim(PrimitiveType.Cube, "Portal_Pilar_Izq", zonaA.transform, new Vector3(-3, 3, 0), new Vector3(1, 6, 1), mEdificio);
            Prim(PrimitiveType.Cube, "Portal_Pilar_Der", zonaA.transform, new Vector3(3, 3, 0), new Vector3(1, 6, 1), mEdificio);
            Prim(PrimitiveType.Cube, "Portal_Dintel", zonaA.transform, new Vector3(0, 6.5f, 0), new Vector3(8, 1, 1), mEdificio);
            Prim(PrimitiveType.Cube, "Portal_Neon_Izq", zonaA.transform, new Vector3(-3, 3, -0.55f), new Vector3(0.2f, 5.6f, 0.1f), mCian);
            Prim(PrimitiveType.Cube, "Portal_Neon_Der", zonaA.transform, new Vector3(3, 3, -0.55f), new Vector3(0.2f, 5.6f, 0.1f), mCian);
            Prim(PrimitiveType.Cube, "Portal_Neon_Dintel", zonaA.transform, new Vector3(0, 6.5f, -0.55f), new Vector3(7.6f, 0.2f, 0.1f), mMagenta);
            Sign("Letrero_Portal", zonaA.transform, new Vector3(0, 7.8f, -0.6f), "ZONA A  -  PORTAL DE ENTRADA", mEdificio);

            // ---------- Caminos (sin collider: se camina sobre el suelo) ----------
            Path("Camino_Portal_Plaza", caminos.transform, new Vector3(0, 0.03f, 8.5f), new Vector3(4, 0.06f, 13), mCamino);
            Path("Camino_Plaza_Torre", caminos.transform, new Vector3(0, 0.03f, 52.5f), new Vector3(4, 0.06f, 15), mCamino);
            for (int i = 0; i < 6; i++) // balizas de guia
            {
                Path("Baliza_P_" + i, caminos.transform, new Vector3(-2.3f, 0.3f, 3 + i * 2.2f), new Vector3(0.15f, 0.6f, 0.15f), mCian);
                Path("Baliza_T_" + i, caminos.transform, new Vector3(2.3f, 0.3f, 47 + i * 2.4f), new Vector3(0.15f, 0.6f, 0.15f), mMagenta);
            }

            // ---------- Zona B: Plaza central ----------
            Prim(PrimitiveType.Cylinder, "Plaza", zonaB.transform, new Vector3(0, 0.1f, 30), new Vector3(30, 0.1f, 30), mCamino);
            Prim(PrimitiveType.Cylinder, "Plaza_Anillo_Neon", zonaB.transform, new Vector3(0, 0.22f, 30), new Vector3(30.6f, 0.01f, 30.6f), mCian).GetComponent<Collider>().enabled = false;
            Prim(PrimitiveType.Sphere, "Holograma_Central", zonaB.transform, new Vector3(0, 6, 30), new Vector3(2.5f, 2.5f, 2.5f), mMagenta).GetComponent<Collider>().enabled = false;
            float[] hs = { 14, 20, 12, 18, 22, 10 };
            float[] zs = { 22, 30, 38, 22, 30, 38 };
            for (int i = 0; i < 6; i++)
            {
                float x = i < 3 ? -19f : 19f;
                float h = hs[i];
                Prim(PrimitiveType.Cube, "Edificio_" + (i + 1), zonaB.transform, new Vector3(x, h / 2f, zs[i]), new Vector3(6, h, 6), mEdificio);
                float face = i < 3 ? x + 3.05f : x - 3.05f;
                Prim(PrimitiveType.Cube, "Edificio_" + (i + 1) + "_Neon", zonaB.transform, new Vector3(face, h * 0.6f, zs[i]), new Vector3(0.1f, h * 0.7f, 0.6f), i % 2 == 0 ? mCian : mMagenta);
            }
            for (int i = 0; i < 4; i++) // farolas (fuera del camino)
            {
                float x = i < 2 ? -6f : 6f;
                float z = (i % 2 == 0) ? 24f : 36f;
                Prim(PrimitiveType.Cylinder, "Farola_" + (i + 1), zonaB.transform, new Vector3(x, 1.5f, z), new Vector3(0.2f, 1.5f, 0.2f), mEdificio);
                Prim(PrimitiveType.Sphere, "Farola_Luz_" + (i + 1), zonaB.transform, new Vector3(x, 3.2f, z), new Vector3(0.5f, 0.5f, 0.5f), mCian).GetComponent<Collider>().enabled = false;
            }
            Sign("Letrero_Plaza", zonaB.transform, new Vector3(-7f, 2.4f, 18f), "ZONA B  -  PLAZA CENTRAL", mEdificio);

            // ---------- Zona C: Torre de observacion ----------
            GameObject ramp = Prim(PrimitiveType.Cube, "Rampa_Torre", zonaC.transform, new Vector3(0, 1.1f, 65), new Vector3(4, 0.3f, 10.31f), mCamino);
            ramp.transform.rotation = Quaternion.Euler(-14.04f, 0, 0);
            Prim(PrimitiveType.Cylinder, "Plataforma_Torre", zonaC.transform, new Vector3(0, 2.35f, 76), new Vector3(14, 0.15f, 14), mCamino);
            Prim(PrimitiveType.Cylinder, "Torre_Cuerpo", zonaC.transform, new Vector3(0, 15f, 76), new Vector3(5, 15f, 5), mEdificio);
            Prim(PrimitiveType.Cylinder, "Torre_Cabina", zonaC.transform, new Vector3(0, 30.5f, 76), new Vector3(9, 0.8f, 9), mCian).GetComponent<Collider>().enabled = false;
            Prim(PrimitiveType.Sphere, "Torre_Antena", zonaC.transform, new Vector3(0, 33, 76), new Vector3(1.5f, 1.5f, 1.5f), mMagenta).GetComponent<Collider>().enabled = false;
            Sign("Letrero_Torre", zonaC.transform, new Vector3(-5f, 4.4f, 69.5f), "ZONA C  -  TORRE DE OBSERVACION", mEdificio);

            // Anclas para mediciones
            Transform anclaPlaza = Empty("Ancla_Plaza", zonaB.transform, new Vector3(0, 0, 30)).transform;
            Transform anclaTorre = Empty("Ancla_Torre", zonaC.transform, new Vector3(0, 2.5f, 74)).transform;
            Transform spawn = Empty("Inicio_Recorrido", zonaA.transform, new Vector3(0, 0, -4)).transform;

            // ---------- Luces (4) ----------
            Light sun = Lamp("Luz_Luna", luces.transform, LightType.Directional, new Vector3(0, 20, 0), new Color(0.55f, 0.65f, 1f), 0.7f, 0);
            sun.transform.rotation = Quaternion.Euler(50, -30, 0);
            Lamp("Luz_Plaza", luces.transform, LightType.Point, new Vector3(0, 8, 30), new Color(0.2f, 0.9f, 1f), 3f, 30f);
            Lamp("Luz_Portal", luces.transform, LightType.Point, new Vector3(0, 4, -2), new Color(1f, 0.2f, 0.8f), 2.5f, 14f);
            Lamp("Luz_Torre", luces.transform, LightType.Point, new Vector3(0, 6, 70), new Color(1f, 0.3f, 0.9f), 3f, 22f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.12f, 0.14f, 0.22f);
            RenderSettings.skybox = null;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.012f;
            RenderSettings.fogColor = new Color(0.04f, 0.05f, 0.10f);

            // ---------- Jugador movil (joystick tactil) ----------
            GameObject mob = new GameObject("Jugador_Movil");
            mob.transform.SetParent(jugadores.transform);
            mob.transform.position = spawn.position + new Vector3(0, 0.05f, 0);
            CharacterController cc = mob.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.3f; cc.center = new Vector3(0, 0.9f, 0); cc.stepOffset = 0.3f; cc.slopeLimit = 45f;

            GameObject camGO = new GameObject("Camara_Movil");
            camGO.tag = "MainCamera";
            camGO.transform.SetParent(mob.transform, false);
            camGO.transform.localPosition = new Vector3(0, 1.6f, 0);
            Camera cam = camGO.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.03f, 0.07f);
            cam.nearClipPlane = 0.1f; cam.farClipPlane = 250f;
            camGO.AddComponent<AudioListener>();

            GameObject canvasGO = new GameObject("UI_Controles_Moviles");
            canvasGO.transform.SetParent(mob.transform, false);
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGO.AddComponent<GraphicRaycaster>();

            Sprite knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            GameObject lookGO = UIImage("Zona_Mirar", canvasGO.transform, new Color(1, 1, 1, 0.02f), null);
            RectTransform lr = lookGO.GetComponent<RectTransform>();
            lr.anchorMin = new Vector2(0.45f, 0); lr.anchorMax = new Vector2(1, 1); lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
            LookPad lookPad = lookGO.AddComponent<LookPad>();

            GameObject joyBg = UIImage("Joystick_Fondo", canvasGO.transform, new Color(1, 1, 1, 0.25f), knob);
            RectTransform jr = joyBg.GetComponent<RectTransform>();
            jr.anchorMin = jr.anchorMax = new Vector2(0, 0); jr.pivot = new Vector2(0.5f, 0.5f);
            jr.anchoredPosition = new Vector2(220, 220); jr.sizeDelta = new Vector2(280, 280);
            GameObject joyHandle = UIImage("Joystick_Mando", joyBg.transform, new Color(0f, 0.9f, 1f, 0.8f), knob);
            joyHandle.GetComponent<Image>().raycastTarget = false;
            RectTransform hr = joyHandle.GetComponent<RectTransform>();
            hr.anchorMin = hr.anchorMax = new Vector2(0.5f, 0.5f); hr.sizeDelta = new Vector2(120, 120); hr.anchoredPosition = Vector2.zero;
            VirtualJoystick joy = joyBg.AddComponent<VirtualJoystick>();
            joy.background = jr; joy.handle = hr; joy.radius = 100f;

            GameObject hudGO = new GameObject("Texto_Ruta");
            hudGO.transform.SetParent(canvasGO.transform, false);
            Text hud = hudGO.AddComponent<Text>();
            hud.font = Resources.GetBuiltinResource<Font>(BuiltinFont);
            hud.fontSize = 34; hud.color = Color.white; hud.alignment = TextAnchor.UpperLeft; hud.raycastTarget = false;
            RectTransform hudR = hud.GetComponent<RectTransform>();
            hudR.anchorMin = new Vector2(0, 1); hudR.anchorMax = new Vector2(1, 1); hudR.pivot = new Vector2(0, 1);
            hudR.anchoredPosition = new Vector2(30, -20); hudR.sizeDelta = new Vector2(-60, 60);

            MobilePlayerController mpc = mob.AddComponent<MobilePlayerController>();
            mpc.cameraTransform = camGO.transform; mpc.joystick = joy; mpc.lookPad = lookPad;

            // EventSystem (modulo segun el sistema de entrada activo)
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            Type inputModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputModule != null)
            {
                Component c = es.AddComponent(inputModule);
                var m = inputModule.GetMethod("AssignDefaultActions");
                if (m != null) m.Invoke(c, null);
            }
            else es.AddComponent<StandaloneInputModule>();

            // Controladores de escena
            GameObject ctl = Empty("Controlador_TA5", null, Vector3.zero);
            PlatformRigSwitcher sw = ctl.AddComponent<PlatformRigSwitcher>();
            sw.mobileRig = mob; sw.startPoint = spawn;
            RouteTracker rt = ctl.AddComponent<RouteTracker>();
            rt.plaza = anclaPlaza; rt.torre = anclaTorre; rt.statusText = hud;

            // Build Settings
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = entorno;
            Debug.Log("[TA5] Ciudad Futurista 2050 creada en " + ScenePath + ". Pulsa Play: WASD + clic derecho (modo escritorio) o joystick con el mouse.");
        }

        // ---------------- utilidades ----------------
        static Material Mat(string name, Color c, bool emissive)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            Material m = new Material(sh);
            m.color = c;
            if (emissive)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", c * 2.2f);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            string path = Root + "/Materials/" + name + ".mat";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(m, path);
            return AssetDatabase.LoadAssetAtPath<Material>(path);
        }

        static GameObject Empty(string name, Transform parent, Vector3 pos)
        {
            GameObject g = new GameObject(name);
            if (parent != null) g.transform.SetParent(parent, false);
            g.transform.position = pos;
            return g;
        }

        static GameObject Prim(PrimitiveType t, string name, Transform parent, Vector3 pos, Vector3 scale, Material m)
        {
            GameObject g = GameObject.CreatePrimitive(t);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.position = pos;
            g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = m;
            if (t == PrimitiveType.Cylinder)
            {
                // El cilindro de Unity trae CapsuleCollider: aplastado se vuelve una "cupula" invisible. Usamos el colisionador de malla exacto.
                UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
                g.AddComponent<MeshCollider>();
            }
            return g;
        }

        static void Path(string name, Transform parent, Vector3 pos, Vector3 scale, Material m)
        {
            GameObject g = Prim(PrimitiveType.Cube, name, parent, pos, scale, m);
            UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
        }

        static void Wall(string name, Transform parent, Vector3 pos, Vector3 size)
        {
            GameObject g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.position = pos;
            BoxCollider b = g.AddComponent<BoxCollider>();
            b.size = size;
        }

        static void Sign(string name, Transform parent, Vector3 pos, string text, Material m)
        {
            GameObject board = Prim(PrimitiveType.Cube, name, parent, pos, new Vector3(9f, 1.4f, 0.2f), m);
            UnityEngine.Object.DestroyImmediate(board.GetComponent<Collider>());
            GameObject t = new GameObject(name + "_Texto");
            t.transform.SetParent(board.transform, false);
            t.transform.localPosition = new Vector3(0, 0, -0.6f);
            t.transform.localScale = new Vector3(1f / 9f, 1f / 1.4f, 5f);
            TextMesh tm = t.AddComponent<TextMesh>();
            tm.text = text;
            tm.font = Resources.GetBuiltinResource<Font>(BuiltinFont);
            t.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.fontSize = 60; tm.characterSize = 0.1f;
            tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center;
            tm.color = new Color(0f, 0.9f, 1f);
        }

        static Light Lamp(string name, Transform parent, LightType type, Vector3 pos, Color c, float intensity, float range)
        {
            GameObject g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.position = pos;
            Light l = g.AddComponent<Light>();
            l.type = type; l.color = c; l.intensity = intensity; if (range > 0) l.range = range;
            l.shadows = LightShadows.None; // mejor rendimiento en el celular
            return l;
        }

        static GameObject UIImage(string name, Transform parent, Color c, Sprite s)
        {
            GameObject g = new GameObject(name);
            g.transform.SetParent(parent, false);
            Image img = g.AddComponent<Image>();
            img.color = c; img.sprite = s; img.raycastTarget = true;
            return g;
        }
    }
}
#endif
