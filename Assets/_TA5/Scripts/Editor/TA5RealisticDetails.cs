#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TA5
{
    /// <summary>
    /// Menu TA5 -> 6: hace la ciudad mas realista. Ventanas iluminadas en los edificios (textura, sin objetos extra),
    /// adoquin en la plaza, bancas alrededor de la plaza y arboles junto a los caminos.
    /// </summary>
    public static class TA5RealisticDetails
    {
        const string RootName = "Detalles_Realistas";
        const string Mats = "Assets/_TA5/Materials/";

        [MenuItem("TA5/6. Detalles realistas (ventanas, bancas, arboles)")]
        public static void Apply()
        {
            RemoveRoot();
            GameObject root = new GameObject(RootName);

            Texture2D windowsBase = SaveTex(MakeWindowsBase(), Mats + "T_Ventanas.png");
            Texture2D windowsEmis = SaveTex(MakeWindowsEmission(), Mats + "T_VentanasEmision.png");
            Texture2D pavers = SaveTex(MakePavers(), Mats + "T_Adoquin.png");

            // ---- Ventanas: cada edificio recibe un material con textura (4 ventanas de ancho, 4 cada 10 m de alto) ----
            int count = 0;
            for (int i = 1; i <= 6; i++)
            {
                GameObject b = GameObject.Find("Edificio_" + i);
                if (b == null) continue;
                float h = b.transform.localScale.y;
                Material m = MakeLit("M_Ventanas_" + i, new Color(0.9f, 0.95f, 1f), windowsBase, windowsEmis, new Color(1.6f, 1.6f, 1.6f), 0.55f, 0.15f);
                SetTiling(m, new Vector2(1f, Mathf.Max(1f, h / 10f)));
                b.GetComponent<Renderer>().sharedMaterial = m;
                count++;
            }

            // ---- Plaza: adoquin ----
            GameObject plaza = GameObject.Find("Plaza");
            if (plaza != null)
            {
                Material mp = MakeLit("M_Adoquin", Color.white, pavers, null, Color.black, 0.35f, 0f);
                SetTiling(mp, new Vector2(9f, 9f));
                plaza.GetComponent<Renderer>().sharedMaterial = mp;
            }

            // ---- Bancas alrededor de la plaza (centro 0,0,30), saltando las entradas de los caminos ----
            Material madera = MakeLit("M_Madera", new Color(0.40f, 0.24f, 0.12f), null, null, Color.black, 0.25f, 0f);
            Material metal = MakeLit("M_MetalBanca", new Color(0.08f, 0.09f, 0.13f), null, null, Color.black, 0.7f, 0.85f);
            Material neon = AssetDatabase.LoadAssetAtPath<Material>(Mats + "M_NeonCian.mat");
            Vector3 centro = new Vector3(0f, 0.2f, 30f);
            int bancas = 0;
            for (int a = 0; a < 360; a += 45)
            {
                if (a == 90 || a == 270) continue;                  // entradas Portal->Plaza y Plaza->Torre
                float rad = a * Mathf.Deg2Rad;
                Vector3 p = centro + new Vector3(Mathf.Cos(rad) * 11f, 0f, Mathf.Sin(rad) * 11f);
                MakeBench("Banca_" + (++bancas), root.transform, p, centro, madera, metal, neon);
            }

            // ---- Arboles junto a los caminos ----
            Material tronco = MakeLit("M_Tronco", new Color(0.25f, 0.15f, 0.08f), null, null, Color.black, 0.15f, 0f);
            Material hojas = MakeLit("M_Hojas", new Color(0.08f, 0.45f, 0.32f), null, null, new Color(0.02f, 0.25f, 0.2f), 0.2f, 0f);
            Vector3[] arboles =
            {
                new Vector3(-8f, 0f, 4f), new Vector3(8f, 0f, 8f), new Vector3(-8f, 0f, 12f),
                new Vector3(-9f, 0f, 52f), new Vector3(9f, 0f, 57f), new Vector3(-9f, 0f, 62f), new Vector3(9f, 0f, 67f),
                new Vector3(-30f, 0f, 20f), new Vector3(30f, 0f, 45f), new Vector3(-30f, 0f, 60f)
            };
            for (int i = 0; i < arboles.Length; i++) MakeTree("Arbol_" + (i + 1), root.transform, arboles[i], tronco, hojas);

            // Estaticos para que Unity agrupe el dibujado (mejor rendimiento en el celular)
            foreach (Transform t in root.GetComponentsInChildren<Transform>())
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[TA5] Detalles realistas aplicados: ventanas en " + count + " edificios, adoquin en la plaza, " + bancas + " bancas y " + arboles.Length + " arboles. (TA5 > 6b para quitarlos)");
        }

        [MenuItem("TA5/6b. Quitar detalles realistas")]
        public static void Remove()
        {
            RemoveRoot();
            Material ed = AssetDatabase.LoadAssetAtPath<Material>(Mats + "M_Edificio.mat");
            Material cam = AssetDatabase.LoadAssetAtPath<Material>(Mats + "M_Camino.mat");
            for (int i = 1; i <= 6; i++)
            {
                GameObject b = GameObject.Find("Edificio_" + i);
                if (b != null && ed != null) b.GetComponent<Renderer>().sharedMaterial = ed;
            }
            GameObject plaza = GameObject.Find("Plaza");
            if (plaza != null && cam != null) plaza.GetComponent<Renderer>().sharedMaterial = cam;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[TA5] Detalles realistas quitados.");
        }

        static void RemoveRoot()
        {
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
        }

        // ---------------- objetos ----------------

        static void MakeBench(string name, Transform parent, Vector3 pos, Vector3 look, Material wood, Material metal, Material neon)
        {
            GameObject b = new GameObject(name);
            b.transform.SetParent(parent, false);
            b.transform.position = pos;
            Vector3 dir = look - pos; dir.y = 0f;
            b.transform.rotation = Quaternion.LookRotation(dir);          // el frente mira al centro de la plaza

            Part("Asiento", b.transform, new Vector3(0f, 0.45f, 0f), new Vector3(1.8f, 0.07f, 0.5f), wood, true);
            Part("Respaldo", b.transform, new Vector3(0f, 0.78f, -0.23f), new Vector3(1.8f, 0.42f, 0.06f), wood, true);
            Part("Pata_Izq", b.transform, new Vector3(-0.8f, 0.22f, 0f), new Vector3(0.08f, 0.44f, 0.45f), metal, true);
            Part("Pata_Der", b.transform, new Vector3(0.8f, 0.22f, 0f), new Vector3(0.08f, 0.44f, 0.45f), metal, true);
            if (neon != null) Part("Neon", b.transform, new Vector3(0f, 0.40f, 0.24f), new Vector3(1.7f, 0.025f, 0.025f), neon, false);
        }

        static void MakeTree(string name, Transform parent, Vector3 pos, Material trunk, Material leaves)
        {
            GameObject t = new GameObject(name);
            t.transform.SetParent(parent, false);
            t.transform.position = pos;
            GameObject tr = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tr.name = "Tronco";
            tr.transform.SetParent(t.transform, false);
            tr.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            tr.transform.localScale = new Vector3(0.35f, 1.2f, 0.35f);
            tr.GetComponent<Renderer>().sharedMaterial = trunk;
            Part("Copa", t.transform, new Vector3(0f, 3.3f, 0f), new Vector3(2.8f, 2.3f, 2.8f), leaves, false, PrimitiveType.Sphere);
            Part("Copa_Alta", t.transform, new Vector3(0f, 4.4f, 0f), new Vector3(1.8f, 1.6f, 1.8f), leaves, false, PrimitiveType.Sphere);
        }

        static GameObject Part(string name, Transform parent, Vector3 localPos, Vector3 scale, Material m, bool collider, PrimitiveType type = PrimitiveType.Cube)
        {
            GameObject g = GameObject.CreatePrimitive(type);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        // ---------------- materiales y texturas ----------------

        static Material MakeLit(string name, Color color, Texture2D baseTex, Texture2D emisTex, Color emisColor, float smooth, float metallic)
        {
            string path = Mats + name + ".mat";
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
            m.shader = sh;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            if (baseTex != null)
            {
                if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", baseTex);
                if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", baseTex);
            }
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (emisTex != null || emisColor.maxColorComponent > 0.001f)
            {
                m.EnableKeyword("_EMISSION");
                if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emisColor);
                if (emisTex != null && m.HasProperty("_EmissionMap")) m.SetTexture("_EmissionMap", emisTex);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        static void SetTiling(Material m, Vector2 tiling)
        {
            if (m.HasProperty("_BaseMap")) m.SetTextureScale("_BaseMap", tiling);
            if (m.HasProperty("_MainTex")) m.SetTextureScale("_MainTex", tiling);
        }

        static Texture2D SaveTex(Texture2D t, string assetPath)
        {
            string full = Path.Combine(Application.dataPath, "..", assetPath);
            File.WriteAllBytes(full, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp != null)
            {
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.filterMode = FilterMode.Bilinear;
                imp.mipmapEnabled = true;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        // Textura de 4x4 ventanas (celdas de 64 px). Base = fachada oscura con cristal azulado.
        static Texture2D MakeWindowsBase()
        {
            const int N = 256, C = 64;
            Texture2D t = new Texture2D(N, N, TextureFormat.RGBA32, true);
            Color wall = new Color(0.10f, 0.13f, 0.22f), glass = new Color(0.16f, 0.24f, 0.38f), frame = new Color(0.05f, 0.06f, 0.10f);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int cx = x % C, cy = y % C;
                    bool inWin = cx >= 12 && cx < 52 && cy >= 10 && cy < 54;
                    bool inFrame = cx >= 9 && cx < 55 && cy >= 7 && cy < 57;
                    t.SetPixel(x, y, inWin ? glass : (inFrame ? frame : wall));
                }
            t.Apply();
            return t;
        }

        // Emision: algunas ventanas encendidas (calido, cian o rosa), el resto apagado.
        static Texture2D MakeWindowsEmission()
        {
            const int N = 256, C = 64;
            Texture2D t = new Texture2D(N, N, TextureFormat.RGBA32, true);
            System.Random rnd = new System.Random(42);
            Color[] palette = { new Color(1f, 0.82f, 0.45f), new Color(0.3f, 0.9f, 1f), new Color(1f, 0.4f, 0.85f) };
            Color[,] cell = new Color[N / C, N / C];
            for (int i = 0; i < N / C; i++)
                for (int j = 0; j < N / C; j++)
                    cell[i, j] = rnd.NextDouble() < 0.5 ? palette[rnd.Next(palette.Length)] : Color.black;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int cx = x % C, cy = y % C;
                    bool inWin = cx >= 12 && cx < 52 && cy >= 10 && cy < 54;
                    t.SetPixel(x, y, inWin ? cell[x / C, y / C] : Color.black);
                }
            t.Apply();
            return t;
        }

        static Texture2D MakePavers()
        {
            const int N = 128, C = 32;
            Texture2D t = new Texture2D(N, N, TextureFormat.RGBA32, true);
            Color a = new Color(0.30f, 0.32f, 0.42f), b = new Color(0.26f, 0.28f, 0.38f), grout = new Color(0.10f, 0.11f, 0.18f);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int cx = x % C, cy = y % C;
                    bool line = cx < 2 || cy < 2;
                    bool alt = ((x / C) + (y / C)) % 2 == 0;
                    t.SetPixel(x, y, line ? grout : (alt ? a : b));
                }
            t.Apply();
            return t;
        }
    }
}
#endif
