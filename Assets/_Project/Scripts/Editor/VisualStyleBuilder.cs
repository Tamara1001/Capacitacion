using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Surface = LotoSim.Editor.SurfaceTextures.Surface;

namespace LotoSim.Editor
{
    /// <summary>
    /// Estilo visual "realismo simplificado": superficies con textura y relieve, metales que reflejan un entorno de
    /// galpón y sombras de contacto. Regenera texturas, materiales, reflejos y configuración de render sin tocar escenas.
    /// Los materiales conservan sus nombres M_GB_* porque los FBX se enganchan por nombre.
    /// </summary>
    public static class VisualStyleBuilder
    {
        private const string MaterialsFolder = "Assets/_Project/Art/Materials/Greybox/";
        public const string ReflectionPath = "Assets/_Project/Art/Textures/T_RoomReflection.asset";

        [MenuItem("LotoSim/Estilo/Regenerar materiales y render")]
        public static void Build()
        {
            Surface paint = SurfaceTextures.Paint(), brushed = SurfaceTextures.Brushed(), rubber = SurfaceTextures.Rubber(),
                fabric = SurfaceTextures.Fabric(), plaster = SurfaceTextures.Plaster(), wood = SurfaceTextures.Wood(),
                sheet = SurfaceTextures.Corrugated();

            // Sala
            Add("Floor", "#BDBEB9", 0f, 0.5f, SurfaceTextures.Floor(), grime: 0.55f);
            Add("Wall", "#ECEAE3", 0f, 0.16f, plaster);
            Add("Dado", "#8FA3A8", 0f, 0.36f, plaster);
            Add("Ceiling", "#DCE0E1", 0.05f, 0.35f, sheet);
            Add("Beam", "#6F7A82", 0.1f, 0.42f, paint);
            Add("Door", "#45627D", 0.05f, 0.45f, paint, 0.6f);
            Add("Wood", "#A88A68", 0f, 0.35f, wood);

            // Equipos
            Add("PumpBlue", "#2B5C93", 0f, 0.55f, paint, 0.75f);
            Add("PipeGreen", "#357B54", 0f, 0.55f, paint, 0.6f);
            Add("Steel", "#B2B9BD", 0.8f, 0.58f, brushed, 0.5f, "#D3D8DB");
            Add("Graphite", "#3A4147", 0.25f, 0.42f, paint, 0.7f, "#7C8489");
            Add("GreyPaint", "#98A1A5", 0f, 0.46f, paint, 0.5f, "#C9CED0");
            Add("Plate", "#BFC6C9", 0.35f, 0.5f, brushed);
            Add("Locker", "#53718C", 0f, 0.44f, paint, 0.6f);
            Add("Panel", "#DAD8CF", 0f, 0.46f, paint, 0.45f, "#8F9698");
            Add("Dark", "#26282A", 0f, 0.28f, rubber, 0.35f, "#4A4D50");
            Add("Worn", "#6E5C49", 0.55f, 0.32f, brushed);

            // Seguridad y mano
            Add("Orange", "#DE6F1D", 0f, 0.5f, paint, 0.35f, "#E9A877");
            Add("Red", "#BE261E", 0f, 0.55f, paint, 0.35f, "#D8776F");
            Add("Green", "#2C8F5B", 0f, 0.5f, paint);
            Add("Yellow", "#E9AE1B", 0f, 0.5f, paint, 0.6f);
            Add("Blue", "#2A5C8E", 0f, 0.42f, paint);
            Add("White", "#F1F2EE", 0f, 0.4f, paint);
            Add("Sign_2D7FF9", "#1F5FA8", 0f, 0.45f, paint);
            Add("Sign_D3272E", "#BE261E", 0f, 0.45f, paint);
            Add("Sign_FFC629", "#EBB31F", 0f, 0.45f, paint);
            Add("Worker", "#3B5673", 0f, 0.12f, fabric);
            Add("Skin", "#C2946F", 0f, 0.3f, null);

            var ghost = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialsFolder}M_GB_Ghost.mat");
            ghost.SetColor("_BaseColor", new Color(1f, 0.74f, 0.2f, 0.32f));
            EditorUtility.SetDirty(ghost);

            BuildReflection();
            ConfigureWebPipeline();
            AssetDatabase.SaveAssets();
            Debug.Log("[Estilo] Materiales, reflejos y render regenerados");
        }

        private static void Add(string name, string hex, float metallic, float smoothness, Surface surface,
            float wear = 0f, string wearHex = "#9AA1A5", float grime = 0.3f)
        {
            string path = $"{MaterialsFolder}M_GB_{name}.mat";
            var shader = Shader.Find("LotoSim/SurfaceLit") ?? throw new InvalidOperationException("Falta LotoSim/SurfaceLit");
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else if (material.shader != shader)
            {
                // Material nuevo encima del viejo: así no quedan propiedades del Lit que ya no se usan.
                var clean = new Material(shader) { name = material.name };
                EditorUtility.CopySerialized(clean, material);
                UnityEngine.Object.DestroyImmediate(clean);
            }
            ColorUtility.TryParseHtmlString(hex, out var color);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Wear", wear);
            ColorUtility.TryParseHtmlString(wearHex, out var wearColor);
            material.SetColor("_WearColor", wearColor);
            material.SetFloat("_Grime", grime);
            material.SetTexture("_BaseMap", surface?.Color);
            material.SetTexture("_BumpMap", surface?.Normal);
            material.SetFloat("_Meters", surface?.Meters ?? 1f);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
        }

        // ---------- Render ----------

        /// <summary>
        /// La web usa el nivel de calidad "Mobile". Venía al 80 % de resolución, sin suavizado de bordes ni sombras de
        /// contacto. Para el visor hará falta una configuración propia, más liviana (F de VR en AUDIT_V2).
        /// </summary>
        private static void ConfigureWebPipeline()
        {
            const string rendererPath = "Assets/Settings/Mobile_Renderer.asset";
            const string lowPath = "Assets/Settings/Mobile_Renderer_Low.asset";
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);

            var low = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(lowPath);
            if (low == null)
            {
                AssetDatabase.CopyAsset(rendererPath, lowPath);
                low = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(lowPath);
            }
            AmbientOcclusion(renderer, 1.1f, 0.25f, true);
            AmbientOcclusion(AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/PC_Renderer.asset"), 1.1f, 0.25f, false);

            var so = new SerializedObject(pipeline);
            var list = so.FindProperty("m_RendererDataList");
            list.arraySize = 2;
            list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            list.GetArrayElementAtIndex(1).objectReferenceValue = low;
            so.FindProperty("m_SoftShadowsSupported").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            pipeline.renderScale = 1f;
            pipeline.msaaSampleCount = 4;
            pipeline.shadowDistance = 16f;
            pipeline.shadowCascadeCount = 1;
            pipeline.mainLightShadowmapResolution = 2048;
            EditorUtility.SetDirty(pipeline);

            var pc = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
            pc.msaaSampleCount = 4;
            pc.shadowDistance = 16f;
            pc.shadowCascadeCount = 1;
            EditorUtility.SetDirty(pc);
        }

        // El tipo no es público en todas las versiones de URP.
        private static void AmbientOcclusion(UniversalRendererData renderer, float intensity, float radius, bool downsample)
        {
            var type = typeof(UniversalRendererData).Assembly.GetType("UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion") ??
                       throw new InvalidOperationException("No se encontró SSAO en URP");
            var feature = renderer.rendererFeatures.Find(f => f != null && f.GetType() == type);
            if (feature == null)
            {
                feature = (ScriptableRendererFeature)ScriptableObject.CreateInstance(type);
                feature.name = "ScreenSpaceAmbientOcclusion";
                AssetDatabase.AddObjectToAsset(feature, renderer);
                renderer.rendererFeatures.Add(feature);
            }
            var so = new SerializedObject(feature);
            so.FindProperty("m_Settings.Intensity").floatValue = intensity;
            so.FindProperty("m_Settings.Radius").floatValue = radius;
            so.FindProperty("m_Settings.Downsample").boolValue = downsample;
            so.ApplyModifiedPropertiesWithoutUndo();
            renderer.SetDirty();
            EditorUtility.SetDirty(renderer);
        }

        // ---------- Reflejos ----------

        /// <summary>Reflejos de un galpón con paneles de luz. Sin algo que reflejar, el acero se ve gris plano.</summary>
        private static void BuildReflection()
        {
            const int size = 128;
            var cube = new Cubemap(size, TextureFormat.RGBAHalf, true) { name = "T_RoomReflection" };
            foreach (CubemapFace face in Enum.GetValues(typeof(CubemapFace)))
            {
                if (face == CubemapFace.Unknown)
                    continue;
                var pixels = new Color[size * size];
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                        pixels[y * size + x] = Studio(Direction(face, (x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f));
                }
                cube.SetPixels(pixels, face);
            }
            cube.Apply(true);
            cube.SmoothEdges();
            var saved = AssetDatabase.LoadAssetAtPath<Cubemap>(ReflectionPath);
            if (saved == null)
            {
                AssetDatabase.CreateAsset(cube, ReflectionPath);
                return;
            }
            EditorUtility.CopySerialized(cube, saved);
            EditorUtility.SetDirty(saved);
            UnityEngine.Object.DestroyImmediate(cube);
        }

        private static Vector3 Direction(CubemapFace face, float u, float v)
        {
            v = -v;
            switch (face)
            {
                case CubemapFace.PositiveX: return new Vector3(1, v, -u).normalized;
                case CubemapFace.NegativeX: return new Vector3(-1, v, u).normalized;
                case CubemapFace.PositiveY: return new Vector3(u, 1, -v).normalized;
                case CubemapFace.NegativeY: return new Vector3(u, -1, v).normalized;
                case CubemapFace.PositiveZ: return new Vector3(u, v, 1).normalized;
                default: return new Vector3(-u, v, -1).normalized;
            }
        }

        // Transición suave de 0 (en a) a 1 (en b), como smoothstep de HLSL. Mathf.SmoothStep hace otra cosa: interpola valores.
        private static float Edge(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        private static Color Studio(Vector3 d)
        {
            var wall = Color.Lerp(new Color(0.42f, 0.43f, 0.44f), new Color(0.74f, 0.77f, 0.8f), Mathf.SmoothStep(0f, 1f, d.y * 1.2f + 0.35f));
            if (d.y < 0f) wall = Color.Lerp(wall, new Color(0.3f, 0.3f, 0.31f), Mathf.Clamp01(-d.y * 3f));
            // Ventanales verticales: en un cilindro de acero se ven como las franjas claras y oscuras típicas del inoxidable.
            float turn = Mathf.Repeat(Mathf.Atan2(d.x, d.z) / (Mathf.PI * 2f) * 5f + 0.2f, 1f);
            float window = Edge(0.24f, 0.17f, Mathf.Abs(turn - 0.5f)) * Edge(-0.12f, 0.02f, d.y) * Edge(0.75f, 0.5f, d.y);
            wall = Color.Lerp(wall * 0.8f, new Color(1.5f, 1.55f, 1.6f), window);
            if (d.y > 0.15f)
            {
                // Se proyecta la dirección en un techo plano y se dibujan tres filas de paneles largos.
                float px = d.x / d.y, pz = d.z / d.y;
                float row = Mathf.Abs(Mathf.Repeat(px + 0.9f, 1.8f) - 0.9f);
                float panel = Edge(0.34f, 0.24f, row) * Edge(2.8f, 2.4f, Mathf.Abs(pz)) * Edge(3.4f, 2.8f, Mathf.Abs(px));
                wall += new Color(1.5f, 1.48f, 1.4f) * panel;
            }
            wall.a = 1f;
            return wall;
        }
    }
}
