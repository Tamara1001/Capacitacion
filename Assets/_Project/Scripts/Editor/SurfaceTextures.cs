using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LotoSim.Editor
{
    /// <summary>
    /// Texturas de superficie generadas por código (piso, revoque, pintura, metal...). Se repiten sin costura y son
    /// grises claras: el color lo pone el material. Mismo criterio que el proyecto ModelosEmpresas.
    /// </summary>
    internal static class SurfaceTextures
    {
        private const string Folder = "Assets/_Project/Art/Textures/";

        public sealed class Surface
        {
            public Texture2D Color;
            public Texture2D Normal;
            public float Meters;
        }

        private delegate (Color color, float height) Pixel(float u, float v);

        /// <summary>Piso industrial: losas de 3 x 3 m con junta, manchas y algo de desgaste.</summary>
        public static Surface Floor() => Make("Floor", 1024, 3f, 1.1f, (u, v) =>
        {
            float stain = Fbm(u, v, 3, 5, 11), grain = Fbm(u, v, 90, 3, 12), streak = Fbm(u, v * 0.25f, 8, 3, 13);
            float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)) * 3f;
            float joint = 1f - Smooth(0.004f, 0.010f, edge), dirt = 1f - Smooth(0f, 0.3f, edge);
            float c = 0.84f + (stain - 0.5f) * 0.20f + (grain - 0.5f) * 0.09f + (streak - 0.5f) * 0.08f - dirt * 0.05f;
            return (Gray(Mathf.Lerp(c, 0.36f, joint)), grain * 0.2f - joint * 2f);
        });

        /// <summary>Revoque pintado: grano fino y manchas muy suaves.</summary>
        public static Surface Plaster() => Make("Plaster", 512, 1.8f, 0.35f, (u, v) =>
        {
            float stain = Fbm(u, v, 3, 4, 1), grain = Fbm(u, v, 128, 2, 2);
            return (Gray(0.95f + (stain - 0.5f) * 0.08f + (grain - 0.5f) * 0.05f), grain * 0.6f);
        });

        /// <summary>Pintura sobre acero: casi lisa, con algo de suciedad.</summary>
        public static Surface Paint() => Make("Paint", 512, 1.2f, 0.12f, (u, v) =>
        {
            float dirt = Fbm(u, v, 3, 5, 41), speck = Mathf.Pow(Value(u, v, 60, 42), 18f);
            return (Gray(0.94f + (dirt - 0.5f) * 0.16f - speck * 0.12f), Fbm(u, v, 64, 2, 43));
        });

        /// <summary>Metal mecanizado: rayas finas en una dirección.</summary>
        public static Surface Brushed() => Make("Brushed", 512, 0.6f, 0.08f, (u, v) =>
        {
            float line = Fbm(u * 0.02f, v, 200, 2, 51) * 0.5f + Fbm(u, v, 3, 4, 52) * 0.5f;
            return (Gray(0.90f + (line - 0.5f) * 0.14f), Value(u * 0.02f, v, 256, 53));
        });

        /// <summary>Goma o plástico texturado.</summary>
        public static Surface Rubber() => Make("Rubber", 256, 0.12f, 0.6f, (u, v) =>
        {
            float grain = Fbm(u, v, 40, 2, 81);
            return (Gray(0.90f + (grain - 0.5f) * 0.16f), grain);
        });

        /// <summary>Tela o cuero: trama fina.</summary>
        public static Surface Fabric() => Make("Fabric", 256, 0.10f, 0.9f, (u, v) =>
        {
            float weave = 0.5f + 0.25f * (Mathf.Sin(u * 64f * Mathf.PI) + Mathf.Sin(v * 64f * Mathf.PI));
            return (Gray(0.86f + weave * 0.10f + (Fbm(u, v, 4, 3, 85) - 0.5f) * 0.12f), weave);
        });

        public static Surface Wood() => Make("Wood", 512, 1.2f, 0.7f, (u, v) =>
        {
            float g = Fbm(u * 0.25f, v, 24, 4, 71);
            return (new Color(0.95f, 0.88f, 0.78f) * (0.74f + g * 0.4f), g);
        });

        /// <summary>Chapa trapezoidal de techo: cinco nervios por metro.</summary>
        public static Surface Corrugated() => Make("Corrugated", 512, 1f, 5f, (u, v) =>
        {
            float wave = Mathf.Abs(Mathf.Repeat(u * 5f, 1f) - 0.5f) * 2f, rib = Smooth(0.35f, 0.65f, wave);
            return (Gray(0.86f + rib * 0.12f + (Fbm(u, v, 4, 3, 91) - 0.5f) * 0.05f), rib);
        });

        // ---------- Ruido que se repite ----------

        private static Color Gray(float c) => new Color(c, c, c);
        private static float Smooth(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 974634777);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xffffff) / 16777215f;
            }
        }

        private static float Value(float u, float v, int period, int seed)
        {
            float x = u * period, y = v * period;
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            int W(int i) => ((i % period) + period) % period;
            return Mathf.Lerp(Mathf.Lerp(Hash(W(x0), W(y0), seed), Hash(W(x0 + 1), W(y0), seed), fx),
                              Mathf.Lerp(Hash(W(x0), W(y0 + 1), seed), Hash(W(x0 + 1), W(y0 + 1), seed), fx), fy);
        }

        private static float Fbm(float u, float v, int period, int octaves, int seed)
        {
            float sum = 0f, weight = 0.5f, total = 0f;
            for (int i = 0; i < octaves; i++, period *= 2, weight *= 0.5f) { sum += Value(u, v, period, seed + i * 17) * weight; total += weight; }
            return sum / total;
        }

        /// <summary>Tono al azar por celda, como la flor del galvanizado.</summary>
        private static float Cells(float u, float v, int period, int seed)
        {
            float x = u * period, y = v * period, best = 9f, tone = 0f;
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                {
                    int cx = ((x0 + i) % period + period) % period, cy = ((y0 + j) % period + period) % period;
                    float dx = x0 + i + Hash(cx, cy, seed) - x, dy = y0 + j + Hash(cx, cy, seed + 1) - y, d = dx * dx + dy * dy;
                    if (d < best) { best = d; tone = Hash(cx, cy, seed + 2); }
                }
            return tone;
        }

        // ---------- Archivos ----------

        private static Surface Make(string name, int size, float meters, float bump, Pixel pixel)
        {
            var colors = new Color[size * size];
            var heights = new float[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var (c, h) = pixel((x + 0.5f) / size, (y + 0.5f) / size);
                    c.a = 1f;
                    colors[y * size + x] = c;
                    heights[y * size + x] = h;
                }
            }
            var normals = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = heights[y * size + (x + 1) % size] - heights[y * size + (x + size - 1) % size];
                    float dy = heights[(y + 1) % size * size + x] - heights[(y + size - 1) % size * size + x];
                    var n = new Vector3(-dx * bump, -dy * bump, 1f).normalized;
                    normals[y * size + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }
            return new Surface
            {
                Color = Save($"T_{name}_D", size, colors, false),
                Normal = Save($"T_{name}_N", size, normals, true),
                Meters = meters
            };
        }

        private static Texture2D Save(string name, int size, Color[] pixels, bool normal)
        {
            string path = $"{Folder}{name}.png";
            var temp = new Texture2D(size, size, TextureFormat.RGB24, false, true);
            temp.SetPixels(pixels);
            byte[] bytes = temp.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(temp);
            if (!File.Exists(path) || !File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes))
            {
                Directory.CreateDirectory(Folder);
                File.WriteAllBytes(path, bytes);
                AssetDatabase.ImportAsset(path);
            }
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var type = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (importer.textureType != type || importer.anisoLevel != 8)
            {
                importer.textureType = type;
                importer.anisoLevel = 8;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        /// <summary>Rectángulo blanco de esquinas redondeadas para los paneles (se estira por nueve partes).</summary>
        public static Sprite RoundedPanel()
        {
            const string path = "Assets/_Project/UI/Sprites/T_RoundedPanel.png";
            const int size = 64;
            const float radius = 24f;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(Mathf.Abs(x + 0.5f - size / 2f) - (size / 2f - radius), 0f);
                    float dy = Mathf.Max(Mathf.Abs(y + 0.5f - size / 2f) - (size / 2f - radius), 0f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f));
                }
            }
            var temp = new Texture2D(size, size, TextureFormat.RGBA32, false);
            temp.SetPixels(pixels);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, temp.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(temp);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = Vector4.one * (radius + 1f);
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
