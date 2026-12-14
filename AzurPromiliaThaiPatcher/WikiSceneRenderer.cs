using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace AzurPromiliaThaiPatcher;

/// <summary>
/// Draws the 16:9 Soul Essence pictures the game itself draws live (Live2D model, or Spine skeleton over a 16:9
/// background) in their default pose, from the player's own installed game, read-only. Placement (position, scale,
/// 2400x1350 UI canvas) comes from each SoulEssenceL prefab, recorded at build time (fontbuild/build_wiki_scenes.py).
/// Live2D vertices come from the game's own Live2DCubismCore.dll (Plugins/x86_64); Spine uses a 4.2 setup-pose reader
/// below. Animation, physics and shader effects are not reproduced: this is the resting pose.
/// </summary>
public static class WikiSceneRenderer
{
    public sealed class Scene
    {
        public string o { get; set; } = "";
        public string k { get; set; } = "";
        public int w { get; set; }
        public int h { get; set; }
        public double cw { get; set; }
        public double ch { get; set; }
        public double px { get; set; }
        public double py { get; set; }
        public double ps { get; set; }
        public Dictionary<string, WikiImageExtractor.Entry> parts { get; set; } = new();
        /// <summary>Live2D: values saved on the prefab's CubismParameter / CubismPart components, by index.</summary>
        public float?[]? pv { get; set; }
        public float?[]? po { get; set; }
    }

    public static List<Scene> LoadScenes(Stream s) => JsonSerializer.Deserialize<List<Scene>>(s) ?? new List<Scene>();

    public static (int ok, int skipped) Run(string dataDir, string wikiDir, IReadOnlyList<Scene> scenes,
        IProgress<(int done, int total)>? progress, CancellationToken ct, List<string>? log = null)
    {
        int ok = 0, skipped = 0, done = 0;
        var blobs = new WikiImageExtractor.BlobReader(dataDir);
        foreach (var sc in scenes)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var img = sc.k == "l2d" ? DrawLive2D(dataDir, blobs, sc) : DrawSpine(blobs, sc);
                if (img == null) { skipped++; log?.Add(sc.o + ": parts missing"); }
                else
                {
                    var outPath = Path.Combine(wikiDir, sc.o.Replace('/', Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
                    WikiImageExtractor.WritePngPublic(outPath, img.ToBgra(), img.W, img.H);
                    ok++;
                }
            }
            catch (Exception ex) { skipped++; log?.Add(sc.o + ": " + ex.Message); }
            done++;
            progress?.Report((done, scenes.Count));
        }
        return (ok, skipped);
    }

    // ================================================================== canvas / rasterizer
    sealed class Tex
    {
        public readonly int W, H; public readonly byte[] P;   // BGRA premultiplied, top row first
        public Tex(byte[] bgra, int w, int h, bool pma)
        {
            W = w; H = h; P = bgra;
            if (!pma)
                for (int i = 0; i < P.Length; i += 4)
                {
                    int a = P[i + 3];
                    P[i] = (byte)((P[i] * a + 127) / 255); P[i + 1] = (byte)((P[i + 1] * a + 127) / 255); P[i + 2] = (byte)((P[i + 2] * a + 127) / 255);
                }
        }
        public void Sample(float u, float v, out float b, out float g, out float r, out float a)
        {
            float fx = u * W - 0.5f, fy = v * H - 0.5f;
            if (fx < 0) fx = 0; else if (fx > W - 1) fx = W - 1;
            if (fy < 0) fy = 0; else if (fy > H - 1) fy = H - 1;
            int x0 = (int)fx, y0 = (int)fy, x1 = Math.Min(x0 + 1, W - 1), y1 = Math.Min(y0 + 1, H - 1);
            float wx = fx - x0, wy = fy - y0;
            int i00 = (y0 * W + x0) * 4, i10 = (y0 * W + x1) * 4, i01 = (y1 * W + x0) * 4, i11 = (y1 * W + x1) * 4;
            float w00 = (1 - wx) * (1 - wy), w10 = wx * (1 - wy), w01 = (1 - wx) * wy, w11 = wx * wy;
            const float k = 1f / 255f;
            b = (P[i00] * w00 + P[i10] * w10 + P[i01] * w01 + P[i11] * w11) * k;
            g = (P[i00 + 1] * w00 + P[i10 + 1] * w10 + P[i01 + 1] * w01 + P[i11 + 1] * w11) * k;
            r = (P[i00 + 2] * w00 + P[i10 + 2] * w10 + P[i01 + 2] * w01 + P[i11 + 2] * w11) * k;
            a = (P[i00 + 3] * w00 + P[i10 + 3] * w10 + P[i01 + 3] * w01 + P[i11 + 3] * w11) * k;
        }
    }

    enum Blend { Normal, Additive, Multiply, Screen }

    sealed class Canvas
    {
        public readonly int W, H; public readonly float[] C;   // BGRA premultiplied
        public Canvas(int w, int h) { W = w; H = h; C = new float[w * h * 4]; }

        public void DrawImage(Tex t)   // stretch over the whole canvas
        {
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    t.Sample((x + 0.5f) / W, (y + 0.5f) / H, out var b, out var g, out var r, out var a);
                    int i = (y * W + x) * 4; C[i] = b; C[i + 1] = g; C[i + 2] = r; C[i + 3] = a;
                }
        }

        /// <summary>Draws textured triangles. xy: pixel coords; uv: 0..1 (v down). Colour (premultiplied by
        /// colour alpha) multiplies the texel. mask: per-pixel coverage 0..1 or null.</summary>
        public void Draw(float[] xy, float[] uv, int[] tris, Tex tex, float cr, float cg, float cb, float ca, Blend mode, float[]? mask, float[]? alphaOut = null)
        {
            for (int t = 0; t + 2 < tris.Length; t += 3)
            {
                int i0 = tris[t], i1 = tris[t + 1], i2 = tris[t + 2];
                float ax = xy[i0 * 2], ay = xy[i0 * 2 + 1], bx = xy[i1 * 2], by = xy[i1 * 2 + 1], cx = xy[i2 * 2], cy = xy[i2 * 2 + 1];
                float den = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy);
                if (Math.Abs(den) < 1e-9f) continue;
                int x0 = Math.Max((int)MathF.Floor(Math.Min(ax, Math.Min(bx, cx))), 0), x1 = Math.Min((int)MathF.Ceiling(Math.Max(ax, Math.Max(bx, cx))), W - 1);
                int y0 = Math.Max((int)MathF.Floor(Math.Min(ay, Math.Min(by, cy))), 0), y1 = Math.Min((int)MathF.Ceiling(Math.Max(ay, Math.Max(by, cy))), H - 1);
                if (x1 < x0 || y1 < y0) continue;
                float inv = 1f / den;
                float u0 = uv[i0 * 2], v0 = uv[i0 * 2 + 1], u1 = uv[i1 * 2], v1 = uv[i1 * 2 + 1], u2 = uv[i2 * 2], v2 = uv[i2 * 2 + 1];
                for (int y = y0; y <= y1; y++)
                {
                    float py = y + 0.5f;
                    for (int x = x0; x <= x1; x++)
                    {
                        float px = x + 0.5f;
                        float l1 = ((by - cy) * (px - cx) + (cx - bx) * (py - cy)) * inv;
                        float l2 = ((cy - ay) * (px - cx) + (ax - cx) * (py - cy)) * inv;
                        float l3 = 1 - l1 - l2;
                        if (l1 < -1e-5f || l2 < -1e-5f || l3 < -1e-5f) continue;
                        int pi = y * W + x;
                        float m = mask == null ? 1f : mask[pi];
                        if (m <= 0) continue;
                        tex.Sample(l1 * u0 + l2 * u1 + l3 * u2, l1 * v0 + l2 * v1 + l3 * v2, out var sb, out var sg, out var sr, out var sa);
                        float ka = ca * m;
                        sb *= cb * ka; sg *= cg * ka; sr *= cr * ka; sa *= ka;
                        if (alphaOut != null) { alphaOut[pi] = Math.Min(1f, alphaOut[pi] + sa * (1 - alphaOut[pi])); continue; }
                        int i = pi * 4;
                        switch (mode)
                        {
                            case Blend.Additive: C[i] += sb; C[i + 1] += sg; C[i + 2] += sr; break;
                            case Blend.Multiply:
                                C[i] = sb * C[i] + C[i] * (1 - sa); C[i + 1] = sg * C[i + 1] + C[i + 1] * (1 - sa); C[i + 2] = sr * C[i + 2] + C[i + 2] * (1 - sa); break;
                            case Blend.Screen:
                                C[i] = sb + C[i] * (1 - sb); C[i + 1] = sg + C[i + 1] * (1 - sg); C[i + 2] = sr + C[i + 2] * (1 - sr); C[i + 3] = sa + C[i + 3] * (1 - sa); break;
                            default:
                                C[i] = sb + C[i] * (1 - sa); C[i + 1] = sg + C[i + 1] * (1 - sa); C[i + 2] = sr + C[i + 2] * (1 - sa); C[i + 3] = sa + C[i + 3] * (1 - sa); break;
                        }
                    }
                }
            }
        }

        /// <summary>Polygon coverage (non-zero winding, pixel centres) for Spine clipping.</summary>
        public float[] Polygon(float[] xy)
        {
            var m = new float[W * H];
            int n = xy.Length / 2;
            float minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < n; i++) { minY = Math.Min(minY, xy[i * 2 + 1]); maxY = Math.Max(maxY, xy[i * 2 + 1]); }
            var xs = new List<(float x, int dir)>();
            for (int y = Math.Max(0, (int)minY); y <= Math.Min(H - 1, (int)maxY + 1); y++)
            {
                float py = y + 0.5f; xs.Clear();
                for (int i = 0; i < n; i++)
                {
                    float x0 = xy[i * 2], y0 = xy[i * 2 + 1], x1 = xy[(i + 1) % n * 2], y1 = xy[(i + 1) % n * 2 + 1];
                    if ((y0 <= py) == (y1 <= py)) continue;
                    xs.Add((x0 + (py - y0) / (y1 - y0) * (x1 - x0), y1 > y0 ? 1 : -1));
                }
                xs.Sort((a, b) => a.x.CompareTo(b.x));
                int wind = 0;
                for (int k = 0; k < xs.Count - 1; k++)
                {
                    wind += xs[k].dir;
                    if (wind == 0) continue;
                    int xa = Math.Max(0, (int)MathF.Ceiling(xs[k].x - 0.5f)), xb = Math.Min(W - 1, (int)MathF.Floor(xs[k + 1].x - 0.5f));
                    for (int x = xa; x <= xb; x++) m[y * W + x] = 1;
                }
            }
            return m;
        }

        public byte[] ToBgra()
        {
            var o = new byte[W * H * 4];
            for (int i = 0; i < W * H; i++)
            {
                float a = Math.Clamp(C[i * 4 + 3], 0, 1);
                // the picture sits on its opaque background; any uncovered pixel becomes black
                o[i * 4] = (byte)(Math.Clamp(C[i * 4], 0, 1) * 255 + 0.5f);
                o[i * 4 + 1] = (byte)(Math.Clamp(C[i * 4 + 1], 0, 1) * 255 + 0.5f);
                o[i * 4 + 2] = (byte)(Math.Clamp(C[i * 4 + 2], 0, 1) * 255 + 0.5f);
                o[i * 4 + 3] = 255;
            }
            return o;
        }
    }

    static Tex? LoadTex(WikiImageExtractor.BlobReader blobs, WikiImageExtractor.Entry e, bool pma)
    {
        var bgra = blobs.Texture(e);
        return bgra == null ? null : new Tex(bgra, e.w, e.h, pma);
    }

    static Canvas NewCanvas(WikiImageExtractor.BlobReader blobs, Scene sc)
    {
        var cv = new Canvas(sc.w, sc.h);
        if (sc.parts.TryGetValue("bg", out var bg))
        {
            var t = LoadTex(blobs, bg, false);
            if (t != null) cv.DrawImage(t);
        }
        return cv;
    }

    // ================================================================== Live2D (game's own Cubism Core)
    static unsafe class Cubism
    {
        static IntPtr _lib;
        public static delegate* unmanaged[Cdecl]<void*, uint, void*> ReviveMoc;
        public static delegate* unmanaged[Cdecl]<void*, uint> SizeofModel;
        public static delegate* unmanaged[Cdecl]<void*, void*, uint, void*> InitModel;
        public static delegate* unmanaged[Cdecl]<void*, void> Update;
        public static delegate* unmanaged[Cdecl]<void*, float*, float*, float*, void> CanvasInfo;
        public static delegate* unmanaged[Cdecl]<void*, int> Count;
        public static delegate* unmanaged[Cdecl]<void*, int*> VertexCounts, IndexCounts, TextureIndices, RenderOrders, MaskCounts;
        public static delegate* unmanaged[Cdecl]<void*, float**> Positions, Uvs;
        public static delegate* unmanaged[Cdecl]<void*, ushort**> Indices;
        public static delegate* unmanaged[Cdecl]<void*, int**> Masks;
        public static delegate* unmanaged[Cdecl]<void*, float*> Opacities, MultiplyColors, ScreenColors;
        public static delegate* unmanaged[Cdecl]<void*, byte*> ConstFlags, DynFlags;
        public static delegate* unmanaged[Cdecl]<void*, int> ParamCount, PartCount;
        public static delegate* unmanaged[Cdecl]<void*, float*> ParamValues, PartOpacities;

        public static void Load(string dataDir)
        {
            if (_lib != IntPtr.Zero) return;
            _lib = NativeLibrary.Load(Path.Combine(dataDir, "Plugins", "x86_64", "Live2DCubismCore.dll"));
            IntPtr F(string n) => NativeLibrary.GetExport(_lib, n);
            ReviveMoc = (delegate* unmanaged[Cdecl]<void*, uint, void*>)F("csmReviveMocInPlace");
            SizeofModel = (delegate* unmanaged[Cdecl]<void*, uint>)F("csmGetSizeofModel");
            InitModel = (delegate* unmanaged[Cdecl]<void*, void*, uint, void*>)F("csmInitializeModelInPlace");
            Update = (delegate* unmanaged[Cdecl]<void*, void>)F("csmUpdateModel");
            CanvasInfo = (delegate* unmanaged[Cdecl]<void*, float*, float*, float*, void>)F("csmReadCanvasInfo");
            Count = (delegate* unmanaged[Cdecl]<void*, int>)F("csmGetDrawableCount");
            VertexCounts = (delegate* unmanaged[Cdecl]<void*, int*>)F("csmGetDrawableVertexCounts");
            IndexCounts = (delegate* unmanaged[Cdecl]<void*, int*>)F("csmGetDrawableIndexCounts");
            TextureIndices = (delegate* unmanaged[Cdecl]<void*, int*>)F("csmGetDrawableTextureIndices");
            RenderOrders = (delegate* unmanaged[Cdecl]<void*, int*>)F("csmGetDrawableRenderOrders");
            MaskCounts = (delegate* unmanaged[Cdecl]<void*, int*>)F("csmGetDrawableMaskCounts");
            Positions = (delegate* unmanaged[Cdecl]<void*, float**>)F("csmGetDrawableVertexPositions");
            Uvs = (delegate* unmanaged[Cdecl]<void*, float**>)F("csmGetDrawableVertexUvs");
            Indices = (delegate* unmanaged[Cdecl]<void*, ushort**>)F("csmGetDrawableIndices");
            Masks = (delegate* unmanaged[Cdecl]<void*, int**>)F("csmGetDrawableMasks");
            Opacities = (delegate* unmanaged[Cdecl]<void*, float*>)F("csmGetDrawableOpacities");
            ConstFlags = (delegate* unmanaged[Cdecl]<void*, byte*>)F("csmGetDrawableConstantFlags");
            DynFlags = (delegate* unmanaged[Cdecl]<void*, byte*>)F("csmGetDrawableDynamicFlags");
            ParamCount = (delegate* unmanaged[Cdecl]<void*, int>)F("csmGetParameterCount");
            ParamValues = (delegate* unmanaged[Cdecl]<void*, float*>)F("csmGetParameterValues");
            PartCount = (delegate* unmanaged[Cdecl]<void*, int>)F("csmGetPartCount");
            PartOpacities = (delegate* unmanaged[Cdecl]<void*, float*>)F("csmGetPartOpacities");
            MultiplyColors = NativeLibrary.TryGetExport(_lib, "csmGetDrawableMultiplyColors", out var mc) ? (delegate* unmanaged[Cdecl]<void*, float*>)mc : null;
            ScreenColors = NativeLibrary.TryGetExport(_lib, "csmGetDrawableScreenColors", out var scc) ? (delegate* unmanaged[Cdecl]<void*, float*>)scc : null;
        }
    }

    static unsafe Canvas? DrawLive2D(string dataDir, WikiImageExtractor.BlobReader blobs, Scene sc)
    {
        if (!sc.parts.TryGetValue("moc", out var mocE)) return null;
        var texs = new List<Tex>();
        for (int i = 0; sc.parts.TryGetValue("tex" + i, out var te); i++)
        {
            var t = LoadTex(blobs, te, false);
            if (t == null) return null;
            texs.Add(t);
        }
        if (texs.Count == 0) return null;
        Cubism.Load(dataDir);
        var moc = blobs.Read(mocE);
        void* mocMem = NativeMemory.AlignedAlloc((nuint)moc.Length, 64);
        void* modelMem = null;
        try
        {
            fixed (byte* src = moc) Buffer.MemoryCopy(src, mocMem, moc.Length, moc.Length);
            var m = Cubism.ReviveMoc(mocMem, (uint)moc.Length);
            if (m == null) throw new InvalidDataException("moc3 rejected by Cubism Core");
            uint msz = Cubism.SizeofModel(m);
            modelMem = NativeMemory.AlignedAlloc(msz, 16);
            var md = Cubism.InitModel(m, modelMem, msz);
            // values saved on the prefab's CubismParameter / CubismPart components (the SDK applies them each frame)
            if (sc.pv != null && Cubism.ParamCount != null)
            {
                int pn = Cubism.ParamCount(md); float* pvals = Cubism.ParamValues(md);
                for (int i = 0; i < Math.Min(pn, sc.pv.Length); i++) if (sc.pv[i] is float v) pvals[i] = v;
            }
            if (sc.po != null && Cubism.PartCount != null)
            {
                int qn = Cubism.PartCount(md); float* qv = Cubism.PartOpacities(md);
                for (int i = 0; i < Math.Min(qn, sc.po.Length); i++) if (sc.po[i] is float v) qv[i] = v;
            }
            Cubism.Update(md);
            int n = Cubism.Count(md);
            int* vc = Cubism.VertexCounts(md), ic = Cubism.IndexCounts(md), ti = Cubism.TextureIndices(md), ro = Cubism.RenderOrders(md), mc = Cubism.MaskCounts(md);
            float** vp = Cubism.Positions(md), vu = Cubism.Uvs(md);
            ushort** ix = Cubism.Indices(md); int** mk = Cubism.Masks(md);
            float* op = Cubism.Opacities(md);
            byte* cf = Cubism.ConstFlags(md), df = Cubism.DynFlags(md);
            float* mul = Cubism.MultiplyColors != null ? Cubism.MultiplyColors(md) : null;
            float* scr = Cubism.ScreenColors != null ? Cubism.ScreenColors(md) : null;

            var cv = NewCanvas(blobs, sc);
            float k = (float)(sc.w / sc.cw);
            float[] Xy(int d)
            {
                var a = new float[vc[d] * 2];
                for (int i = 0; i < vc[d]; i++)
                {
                    a[i * 2] = (float)(sc.w / 2.0 + (sc.px + sc.ps * vp[d][i * 2]) * k);
                    a[i * 2 + 1] = (float)(sc.h / 2.0 - (sc.py + sc.ps * vp[d][i * 2 + 1]) * k);
                }
                return a;
            }
            float[] Uv(int d)
            {
                var a = new float[vc[d] * 2];
                for (int i = 0; i < vc[d]; i++) { a[i * 2] = vu[d][i * 2]; a[i * 2 + 1] = 1 - vu[d][i * 2 + 1]; }
                return a;
            }
            int[] Tris(int d) { var a = new int[ic[d]]; for (int i = 0; i < ic[d]; i++) a[i] = ix[d][i]; return a; }

            var masks = new Dictionary<string, float[]>();
            foreach (int d in Enumerable.Range(0, n).OrderBy(d => ro[d]))
            {
                if ((df[d] & 1) == 0 || op[d] <= 0.001f || ic[d] == 0) continue;
                float[]? mask = null;
                if (mc[d] > 0)
                {
                    var key = string.Join(",", Enumerable.Range(0, mc[d]).Select(i => mk[d][i]));
                    if (!masks.TryGetValue(key, out mask))
                    {
                        mask = new float[sc.w * sc.h];
                        for (int i = 0; i < mc[d]; i++)
                        {
                            int q = mk[d][i];
                            if (q < 0 || ic[q] == 0) continue;
                            cv.Draw(Xy(q), Uv(q), Tris(q), texs[Math.Min(ti[q], texs.Count - 1)], 1, 1, 1, 1, Blend.Normal, null, mask);
                        }
                        masks[key] = mask;
                    }
                    if ((cf[d] & 8) != 0) { var inv = new float[mask.Length]; for (int i = 0; i < inv.Length; i++) inv[i] = 1 - mask[i]; mask = inv; }
                }
                float r = 1, g = 1, b = 1;
                if (mul != null) { r = mul[d * 4]; g = mul[d * 4 + 1]; b = mul[d * 4 + 2]; }
                var mode = (cf[d] & 1) != 0 ? Blend.Additive : (cf[d] & 2) != 0 ? Blend.Multiply : Blend.Normal;
                cv.Draw(Xy(d), Uv(d), Tris(d), texs[Math.Min(ti[d], texs.Count - 1)], r, g, b, op[d], mode, mask);
                // screen colour: Cubism adds (1 - c) * screen; rare in these models, applied only when non-zero
                if (scr != null && (scr[d * 4] > 0 || scr[d * 4 + 1] > 0 || scr[d * 4 + 2] > 0)) { /* not reproduced */ }
            }
            return cv;
        }
        finally
        {
            NativeMemory.AlignedFree(mocMem);
            if (modelMem != null) NativeMemory.AlignedFree(modelMem);
        }
    }

    // ================================================================== Spine 4.2 (setup pose)
    sealed class Bone
    {
        public int Index, Parent = -1; public string Name = "";
        public float X, Y, Rot, Sx = 1, Sy = 1, ShX, ShY, Length; public int Inherit;
        public float Ax, Ay, Arot, Asx, Asy, AshX, AshY;
        public float A, B, C, D, Wx, Wy;
        public bool Sorted; public List<Bone> Children = new();
    }
    sealed class Slot { public string Name = ""; public int Bone; public float R = 1, G = 1, Bl = 1, A = 1; public string? Att; public Blend Mode; }
    sealed class Ik { public int Order; public int[] Bones = Array.Empty<int>(); public int Target; public int Bend; public bool Compress, Stretch, Uniform; public float Mix, Soft; }
    sealed class Tc
    {
        public int Order; public int[] Bones = Array.Empty<int>(); public int Target; public bool Local, Relative;
        public float OffRot, OffX, OffY, OffSx, OffSy, OffShY, MixRot, MixX, MixY, MixSx, MixSy, MixShY;
    }
    sealed class OrderOnly { public int Order; public int[] Bones = Array.Empty<int>(); public int Kind; }   // path (bones sorted), physics (bone)
    sealed class Att
    {
        public int Type; public string Name = "", Path = "";
        public float R = 1, G = 1, Bl = 1, A = 1;
        public float X, Y, Rot, Sx = 1, Sy = 1, W, H;          // region
        public int VertexCount; public float[]? Verts; public int[]? Bones; public float[]? Weights;   // mesh / clipping
        public float[]? RegionUvs; public int[]? Tris;
        public int SkinIndex; public string? ParentName; public int EndSlot = -1;   // linked mesh / clipping
    }

    sealed class Skeleton
    {
        public List<Bone> Bones = new(); public List<Slot> Slots = new(); public List<Ik> Iks = new(); public List<Tc> Tcs = new();
        public List<OrderOnly> Others = new();
        public List<Dictionary<(int, string), Att>> Skins = new();
    }

    sealed class SkelReader
    {
        readonly byte[] _b; int _p; public List<string> Strings = new();
        public SkelReader(byte[] b) { _b = b; }
        public byte Byte() => _b[_p++];
        public bool Bool() => _b[_p++] != 0;
        public int Int() { int v = _b[_p] << 24 | _b[_p + 1] << 16 | _b[_p + 2] << 8 | _b[_p + 3]; _p += 4; return v; }
        public long Long() { long hi = (uint)Int(), lo = (uint)Int(); return hi << 32 | lo; }
        public float Float() => BitConverter.Int32BitsToSingle(Int());
        public int Var()
        {
            int r = 0, sh = 0;
            while (true) { int b = _b[_p++]; r |= (b & 0x7F) << sh; sh += 7; if ((b & 0x80) == 0 || sh >= 35) return r; }
        }
        public string? Str()
        {
            int n = Var();
            if (n == 0) return null;
            if (n == 1) return "";
            var s = Encoding.UTF8.GetString(_b, _p, n - 1); _p += n - 1; return s;
        }
        public string? Ref() { int i = Var(); return i == 0 ? null : Strings[i - 1]; }
        public float[] Floats(int n) { var a = new float[n]; for (int i = 0; i < n; i++) a[i] = Float(); return a; }
    }

    static void Rgba(int v, out float r, out float g, out float b, out float a)
    {
        r = ((v >> 24) & 255) / 255f; g = ((v >> 16) & 255) / 255f; b = ((v >> 8) & 255) / 255f; a = (v & 255) / 255f;
    }

    static Skeleton ReadSkeleton(byte[] data)
    {
        var r = new SkelReader(data); var sk = new Skeleton();
        r.Long(); var ver = r.Str() ?? "";
        if (!ver.StartsWith("4.2")) throw new NotSupportedException("Spine " + ver);
        r.Floats(5);
        bool ne = r.Bool();
        if (ne) { r.Float(); r.Str(); r.Str(); }
        int n = r.Var(); for (int i = 0; i < n; i++) r.Strings.Add(r.Str() ?? "");
        n = r.Var();
        for (int i = 0; i < n; i++)
        {
            var b = new Bone { Index = i, Name = r.Str() ?? "" };
            if (i > 0) b.Parent = r.Var();
            b.Rot = r.Float(); b.X = r.Float(); b.Y = r.Float(); b.Sx = r.Float(); b.Sy = r.Float(); b.ShX = r.Float(); b.ShY = r.Float(); b.Length = r.Float();
            b.Inherit = r.Var(); r.Bool();
            if (ne) { r.Int(); r.Str(); r.Bool(); }
            sk.Bones.Add(b);
            if (b.Parent >= 0) sk.Bones[b.Parent].Children.Add(b);
        }
        n = r.Var();
        for (int i = 0; i < n; i++)
        {
            var s = new Slot { Name = r.Str() ?? "" };
            s.Bone = r.Var(); Rgba(r.Int(), out s.R, out s.G, out s.Bl, out s.A); r.Int();
            s.Att = r.Ref(); s.Mode = (Blend)r.Var();
            if (ne) r.Bool();
            sk.Slots.Add(s);
        }
        n = r.Var();
        for (int i = 0; i < n; i++)
        {
            r.Str(); var c = new Ik { Order = r.Var() };
            c.Bones = new int[r.Var()]; for (int j = 0; j < c.Bones.Length; j++) c.Bones[j] = r.Var();
            c.Target = r.Var();
            int f = r.Byte();
            c.Bend = (f & 2) != 0 ? 1 : -1; c.Compress = (f & 4) != 0; c.Stretch = (f & 8) != 0; c.Uniform = (f & 16) != 0;
            c.Mix = (f & 32) != 0 ? ((f & 64) != 0 ? r.Float() : 1) : 0;
            c.Soft = (f & 128) != 0 ? r.Float() : 0;
            sk.Iks.Add(c);
        }
        n = r.Var();
        for (int i = 0; i < n; i++)
        {
            r.Str(); var c = new Tc { Order = r.Var() };
            c.Bones = new int[r.Var()]; for (int j = 0; j < c.Bones.Length; j++) c.Bones[j] = r.Var();
            c.Target = r.Var();
            int f = r.Byte();
            c.Local = (f & 2) != 0; c.Relative = (f & 4) != 0;
            if ((f & 8) != 0) c.OffRot = r.Float();
            if ((f & 16) != 0) c.OffX = r.Float();
            if ((f & 32) != 0) c.OffY = r.Float();
            if ((f & 64) != 0) c.OffSx = r.Float();
            if ((f & 128) != 0) c.OffSy = r.Float();
            f = r.Byte();
            if ((f & 1) != 0) c.OffShY = r.Float();
            if ((f & 2) != 0) c.MixRot = r.Float();
            if ((f & 4) != 0) c.MixX = r.Float();
            if ((f & 8) != 0) c.MixY = r.Float();
            if ((f & 16) != 0) c.MixSx = r.Float();
            if ((f & 32) != 0) c.MixSy = r.Float();
            if ((f & 64) != 0) c.MixShY = r.Float();
            sk.Tcs.Add(c);
        }
        n = r.Var();
        for (int i = 0; i < n; i++)
        {
            r.Str(); var c = new OrderOnly { Order = r.Var(), Kind = 0 }; r.Bool();
            c.Bones = new int[r.Var()]; for (int j = 0; j < c.Bones.Length; j++) c.Bones[j] = r.Var();
            r.Var(); int f = r.Byte();
            if ((f & 128) != 0) r.Float();
            r.Floats(5);
            sk.Others.Add(c);
        }
        n = r.Var();
        for (int i = 0; i < n; i++)
        {
            r.Str(); var c = new OrderOnly { Order = r.Var(), Kind = 1 }; c.Bones = new[] { r.Var() };
            int f = r.Byte();
            foreach (int bit in new[] { 2, 4, 8, 16, 32 }) if ((f & bit) != 0) r.Float();
            if ((f & 64) != 0) r.Float();
            r.Byte(); r.Floats(3);
            if ((f & 128) != 0) r.Float();
            r.Floats(2); f = r.Byte();
            if ((f & 128) != 0) r.Float();
            sk.Others.Add(c);
        }
        var def = ReadSkin(r, true, ne);
        if (def != null) sk.Skins.Add(def);
        n = r.Var();
        for (int i = 0; i < n; i++) sk.Skins.Add(ReadSkin(r, false, ne)!);
        // linked meshes take the parent mesh's geometry
        foreach (var skin in sk.Skins)
            foreach (var kv in skin)
            {
                var a = kv.Value;
                if (a.Type != 3 || a.ParentName == null) continue;
                var src = a.SkinIndex < sk.Skins.Count && sk.Skins[a.SkinIndex].TryGetValue((kv.Key.Item1, a.ParentName), out var p) ? p : null;
                if (src == null) continue;
                a.VertexCount = src.VertexCount; a.Verts = src.Verts; a.Bones = src.Bones; a.Weights = src.Weights;
                a.RegionUvs = src.RegionUvs; a.Tris = src.Tris;
            }
        return sk;
    }

    static void ReadVertices(SkelReader r, bool weighted, Att a)
    {
        int n = r.Var(); a.VertexCount = n;
        if (!weighted) { a.Verts = r.Floats(n * 2); return; }
        var bones = new List<int>(); var w = new List<float>();
        for (int i = 0; i < n; i++)
        {
            int k = r.Var(); bones.Add(k);
            for (int j = 0; j < k; j++) { bones.Add(r.Var()); w.Add(r.Float()); w.Add(r.Float()); w.Add(r.Float()); }
        }
        a.Bones = bones.ToArray(); a.Weights = w.ToArray();
    }

    static string SeqPath(SkelReader r, string path)
    {
        int count = r.Var(), start = r.Var(), digits = r.Var(), setup = r.Var();
        return path + (start + setup).ToString().PadLeft(digits, '0');
    }

    static Dictionary<(int, string), Att>? ReadSkin(SkelReader r, bool isDefault, bool ne)
    {
        int slotCount;
        if (isDefault) { slotCount = r.Var(); if (slotCount == 0) return null; }
        else
        {
            r.Str(); if (ne) r.Int();
            for (int g = 0; g < 5; g++) { int m = r.Var(); for (int j = 0; j < m; j++) r.Var(); }
            slotCount = r.Var();
        }
        var skin = new Dictionary<(int, string), Att>();
        for (int i = 0; i < slotCount; i++)
        {
            int si = r.Var(), m = r.Var();
            for (int j = 0; j < m; j++)
            {
                string key = r.Ref() ?? "";
                int f = r.Byte();
                string name = (f & 8) != 0 ? r.Ref() ?? key : key;
                var a = new Att { Type = f & 7, Name = name };
                switch (a.Type)
                {
                    case 0:
                        a.Path = ((f & 16) != 0 ? r.Ref() : null) ?? name;
                        if ((f & 32) != 0) Rgba(r.Int(), out a.R, out a.G, out a.Bl, out a.A);
                        if ((f & 64) != 0) a.Path = SeqPath(r, a.Path);
                        if ((f & 128) != 0) a.Rot = r.Float();
                        a.X = r.Float(); a.Y = r.Float(); a.Sx = r.Float(); a.Sy = r.Float(); a.W = r.Float(); a.H = r.Float();
                        break;
                    case 1: { var t = new Att(); ReadVertices(r, (f & 16) != 0, t); if (ne) r.Int(); break; }
                    case 2:
                        {
                            a.Path = ((f & 16) != 0 ? r.Ref() : null) ?? name;
                            if ((f & 32) != 0) Rgba(r.Int(), out a.R, out a.G, out a.Bl, out a.A);
                            if ((f & 64) != 0) a.Path = SeqPath(r, a.Path);
                            int hull = r.Var();
                            ReadVertices(r, (f & 128) != 0, a);
                            a.RegionUvs = r.Floats(a.VertexCount * 2);
                            a.Tris = new int[(a.VertexCount * 2 - hull - 2) * 3];
                            for (int t = 0; t < a.Tris.Length; t++) a.Tris[t] = r.Var();
                            if (ne) { int e = r.Var(); for (int t = 0; t < e; t++) r.Var(); r.Floats(2); }
                            break;
                        }
                    case 3:
                        a.Path = ((f & 16) != 0 ? r.Ref() : null) ?? name;
                        if ((f & 32) != 0) Rgba(r.Int(), out a.R, out a.G, out a.Bl, out a.A);
                        if ((f & 64) != 0) a.Path = SeqPath(r, a.Path);
                        a.SkinIndex = r.Var(); a.ParentName = r.Ref();
                        if (ne) r.Floats(2);
                        break;
                    case 4: { var t = new Att(); ReadVertices(r, (f & 64) != 0, t); r.Floats(t.VertexCount * 2 / 6); if (ne) r.Int(); break; }
                    case 5: r.Floats(3); if (ne) r.Int(); break;
                    case 6: a.EndSlot = r.Var(); ReadVertices(r, (f & 16) != 0, a); if (ne) r.Int(); break;
                }
                skin[(si, key)] = a;
            }
        }
        return skin;
    }

    // ---- world transform (spine-libgdx 4.2 Bone / IkConstraint / TransformConstraint, Physics.none) ----
    const float DegRad = MathF.PI / 180, RadDeg = 180 / MathF.PI;

    static void UpdateWorld(Skeleton sk, Bone bn, float x, float y, float rot, float sx, float sy, float shx, float shy)
    {
        bn.Ax = x; bn.Ay = y; bn.Arot = rot; bn.Asx = sx; bn.Asy = sy; bn.AshX = shx; bn.AshY = shy;
        if (bn.Parent < 0)
        {
            float rx = (rot + shx) * DegRad, ry = (rot + 90 + shy) * DegRad;
            bn.A = MathF.Cos(rx) * sx; bn.B = MathF.Cos(ry) * sy; bn.C = MathF.Sin(rx) * sx; bn.D = MathF.Sin(ry) * sy;
            bn.Wx = x; bn.Wy = y; return;
        }
        var p = sk.Bones[bn.Parent];
        float pa = p.A, pb = p.B, pc = p.C, pd = p.D;
        bn.Wx = pa * x + pb * y + p.Wx; bn.Wy = pc * x + pd * y + p.Wy;
        switch (bn.Inherit)
        {
            case 0:
                {
                    float rx = (rot + shx) * DegRad, ry = (rot + 90 + shy) * DegRad;
                    float la = MathF.Cos(rx) * sx, lb = MathF.Cos(ry) * sy, lc = MathF.Sin(rx) * sx, ld = MathF.Sin(ry) * sy;
                    bn.A = pa * la + pb * lc; bn.B = pa * lb + pb * ld; bn.C = pc * la + pd * lc; bn.D = pc * lb + pd * ld; return;
                }
            case 1:
                {
                    float rx = (rot + shx) * DegRad, ry = (rot + 90 + shy) * DegRad;
                    bn.A = MathF.Cos(rx) * sx; bn.B = MathF.Cos(ry) * sy; bn.C = MathF.Sin(rx) * sx; bn.D = MathF.Sin(ry) * sy; return;
                }
            case 2:
                {
                    float s = pa * pa + pc * pc, prx;
                    if (s > 0.0001f) { s = Math.Abs(pa * pd - pb * pc) / s; pb = pc * s; pd = pa * s; prx = MathF.Atan2(pc, pa) * RadDeg; }
                    else { pa = 0; pc = 0; prx = 90 - MathF.Atan2(pd, pb) * RadDeg; }
                    float rx = (rot + shx - prx) * DegRad, ry = (rot + shy - prx + 90) * DegRad;
                    float la = MathF.Cos(rx) * sx, lb = MathF.Cos(ry) * sy, lc = MathF.Sin(rx) * sx, ld = MathF.Sin(ry) * sy;
                    bn.A = pa * la - pb * lc; bn.B = pa * lb - pb * ld; bn.C = pc * la + pd * lc; bn.D = pc * lb + pd * ld; return;
                }
            default:
                {
                    float r = rot * DegRad, cos = MathF.Cos(r), sin = MathF.Sin(r);
                    float za = pa * cos + pb * sin, zc = pc * cos + pd * sin;
                    float s = MathF.Sqrt(za * za + zc * zc); if (s > 0.00001f) s = 1 / s;
                    za *= s; zc *= s; s = MathF.Sqrt(za * za + zc * zc);
                    if (bn.Inherit == 3 && pa * pd - pb * pc < 0) s = -s;
                    r = MathF.PI / 2 + MathF.Atan2(zc, za);
                    float zb = MathF.Cos(r) * s, zd = MathF.Sin(r) * s;
                    float sxr = shx * DegRad, syr = (90 + shy) * DegRad;
                    float la = MathF.Cos(sxr) * sx, lb = MathF.Cos(syr) * sy, lc = MathF.Sin(sxr) * sx, ld = MathF.Sin(syr) * sy;
                    bn.A = za * la + zb * lc; bn.B = za * lb + zb * ld; bn.C = zc * la + zd * lc; bn.D = zc * lb + zd * ld; return;
                }
        }
    }

    static void UpdateApplied(Skeleton sk, Bone bn)
    {
        if (bn.Parent < 0)
        {
            bn.Ax = bn.Wx; bn.Ay = bn.Wy;
            bn.Arot = MathF.Atan2(bn.C, bn.A) * RadDeg; bn.Asx = MathF.Sqrt(bn.A * bn.A + bn.C * bn.C); bn.Asy = MathF.Sqrt(bn.B * bn.B + bn.D * bn.D);
            bn.AshX = 0; bn.AshY = MathF.Atan2(bn.A * bn.B + bn.C * bn.D, bn.A * bn.D - bn.B * bn.C) * RadDeg; return;
        }
        var p = sk.Bones[bn.Parent];
        float pa = p.A, pb = p.B, pc = p.C, pd = p.D;
        float pid = 1 / (pa * pd - pb * pc);
        float ia = pd * pid, ib = pb * pid, ic = pc * pid, id = pa * pid;
        float dx = bn.Wx - p.Wx, dy = bn.Wy - p.Wy;
        bn.Ax = dx * ia - dy * ib; bn.Ay = dy * id - dx * ic;
        float ra, rb, rc, rd;
        if (bn.Inherit == 1) { ra = bn.A; rb = bn.B; rc = bn.C; rd = bn.D; }
        else
        {
            if (bn.Inherit == 2)
            {
                float s = Math.Abs(pa * pd - pb * pc) / (pa * pa + pc * pc);
                pb = -pc * s; pd = pa * s;
                pid = 1 / (pa * pd - pb * pc); ia = pd * pid; ib = pb * pid;
            }
            else if (bn.Inherit >= 3)
            {
                float cos = MathF.Cos(bn.Rot * DegRad), sin = MathF.Sin(bn.Rot * DegRad);
                pa = pa * cos + pb * sin; pc = pc * cos + pd * sin;
                float s = MathF.Sqrt(pa * pa + pc * pc); if (s > 0.00001f) s = 1 / s;
                pa *= s; pc *= s; s = MathF.Sqrt(pa * pa + pc * pc);
                if (bn.Inherit == 3 && pid < 0) s = -s;
                float r = MathF.PI / 2 + MathF.Atan2(pc, pa);
                pb = MathF.Cos(r) * s; pd = MathF.Sin(r) * s;
                pid = 1 / (pa * pd - pb * pc); ia = pd * pid; ib = pb * pid; ic = pc * pid; id = pa * pid;
            }
            ra = ia * bn.A - ib * bn.C; rb = ia * bn.B - ib * bn.D; rc = id * bn.C - ic * bn.A; rd = id * bn.D - ic * bn.B;
        }
        bn.AshX = 0; bn.Asx = MathF.Sqrt(ra * ra + rc * rc);
        if (bn.Asx > 0.0001f)
        {
            float det = ra * rd - rb * rc;
            bn.Asy = det / bn.Asx; bn.AshY = -MathF.Atan2(ra * rb + rc * rd, det) * RadDeg; bn.Arot = MathF.Atan2(rc, ra) * RadDeg;
        }
        else { bn.Asx = 0; bn.Asy = MathF.Sqrt(rb * rb + rd * rd); bn.AshY = 0; bn.Arot = 90 - MathF.Atan2(rd, rb) * RadDeg; }
    }

    static void IkApply1(Skeleton sk, Bone bone, float tx0, float ty0, bool compress, bool stretch, bool uniform, float alpha)
    {
        var p = sk.Bones[bone.Parent];
        float pa = p.A, pb = p.B, pc = p.C, pd = p.D;
        float rotIk = -bone.AshX - bone.Arot, tx, ty;
        switch (bone.Inherit)
        {
            case 1: tx = tx0 - bone.Wx; ty = ty0 - bone.Wy; break;
            case 2:
                {
                    float s = Math.Abs(pa * pd - pb * pc) / Math.Max(0.0001f, pa * pa + pc * pc);
                    float sa = pa, sc = pc;
                    pb = -sc * s; pd = sa * s;
                    rotIk += MathF.Atan2(sc, sa) * RadDeg;
                    goto default;
                }
            default:
                {
                    float x = tx0 - p.Wx, y = ty0 - p.Wy, d = pa * pd - pb * pc;
                    if (Math.Abs(d) <= 0.0001f) { tx = 0; ty = 0; }
                    else { tx = (x * pd - y * pb) / d - bone.Ax; ty = (y * pa - x * pc) / d - bone.Ay; }
                    break;
                }
        }
        rotIk += MathF.Atan2(ty, tx) * RadDeg;
        if (bone.Asx < 0) rotIk += 180;
        if (rotIk > 180) rotIk -= 360; else if (rotIk < -180) rotIk += 360;
        float sx = bone.Asx, sy = bone.Asy;
        if (compress || stretch)
        {
            if (bone.Inherit >= 3) { tx = tx0 - bone.Wx; ty = ty0 - bone.Wy; }
            float b = bone.Length * sx;
            if (b > 0.0001f)
            {
                float dd = tx * tx + ty * ty;
                if ((compress && dd < b * b) || (stretch && dd > b * b))
                {
                    float s = (MathF.Sqrt(dd) / b - 1) * alpha + 1; sx *= s; if (uniform) sy *= s;
                }
            }
        }
        UpdateWorld(sk, bone, bone.Ax, bone.Ay, bone.Arot + rotIk * alpha, sx, sy, bone.AshX, bone.AshY);
    }

    static void IkApply2(Skeleton sk, Bone parent, Bone child, float targetX, float targetY, int bendDir, bool stretch, bool uniform, float softness, float alpha)
    {
        if (parent.Inherit != 0 || child.Inherit != 0) return;
        float px = parent.Ax, py = parent.Ay, psx = parent.Asx, psy = parent.Asy, sx = psx, sy = psy, csx = child.Asx;
        int os1, os2, s2;
        if (psx < 0) { psx = -psx; os1 = 180; s2 = -1; } else { os1 = 0; s2 = 1; }
        if (psy < 0) { psy = -psy; s2 = -s2; }
        if (csx < 0) { csx = -csx; os2 = 180; } else os2 = 0;
        float cx = child.Ax, cy, cwx, cwy, a = parent.A, b = parent.B, c = parent.C, d = parent.D;
        bool u = Math.Abs(psx - psy) <= 0.0001f;
        if (!u || stretch) { cy = 0; cwx = a * cx + parent.Wx; cwy = c * cx + parent.Wy; }
        else { cy = child.Ay; cwx = a * cx + b * cy + parent.Wx; cwy = c * cx + d * cy + parent.Wy; }
        var pp = sk.Bones[parent.Parent];
        a = pp.A; b = pp.B; c = pp.C; d = pp.D;
        float id = a * d - b * c, x = cwx - pp.Wx, y = cwy - pp.Wy;
        id = Math.Abs(id) <= 0.0001f ? 0 : 1 / id;
        float dx = (x * d - y * b) * id - px, dy = (y * a - x * c) * id - py;
        float l1 = MathF.Sqrt(dx * dx + dy * dy), l2 = child.Length * csx, a1, a2;
        if (l1 < 0.0001f)
        {
            IkApply1(sk, parent, targetX, targetY, false, stretch, false, alpha);
            UpdateWorld(sk, child, cx, cy, 0, child.Asx, child.Asy, child.AshX, child.AshY);
            return;
        }
        x = targetX - pp.Wx; y = targetY - pp.Wy;
        float tx = (x * d - y * b) * id - px, ty = (y * a - x * c) * id - py;
        float dd = tx * tx + ty * ty;
        if (softness != 0)
        {
            softness *= psx * (csx + 1) * 0.5f;
            float td = MathF.Sqrt(dd), sd = td - l1 - l2 * psx + softness;
            if (sd > 0)
            {
                float p = Math.Min(1, sd / (softness * 2)) - 1;
                p = (sd - softness * (1 - p * p)) / td;
                tx -= p * tx; ty -= p * ty; dd = tx * tx + ty * ty;
            }
        }
        if (u)
        {
            l2 *= psx;
            float cos = (dd - l1 * l1 - l2 * l2) / (2 * l1 * l2);
            if (cos < -1) { cos = -1; a2 = MathF.PI * bendDir; }
            else if (cos > 1)
            {
                cos = 1; a2 = 0;
                if (stretch) { a = (MathF.Sqrt(dd) / (l1 + l2) - 1) * alpha + 1; sx *= a; if (uniform) sy *= a; }
            }
            else a2 = MathF.Acos(cos) * bendDir;
            a = l1 + l2 * cos; b = l2 * MathF.Sin(a2);
            a1 = MathF.Atan2(ty * a - tx * b, tx * a + ty * b);
        }
        else
        {
            a = psx * l2; b = psy * l2;
            float aa = a * a, bb = b * b, ta = MathF.Atan2(ty, tx);
            c = bb * l1 * l1 + aa * dd - aa * bb;
            float c1 = -2 * bb * l1, c2 = bb - aa;
            d = c1 * c1 - 4 * c2 * c;
            bool done = false; a1 = 0; a2 = 0;
            if (d >= 0)
            {
                float q = MathF.Sqrt(d);
                if (c1 < 0) q = -q;
                q = -(c1 + q) * 0.5f;
                float r0 = q / c2, r1 = c / q;
                float rr = Math.Abs(r0) < Math.Abs(r1) ? r0 : r1;
                r0 = dd - rr * rr;
                if (r0 >= 0)
                {
                    y = MathF.Sqrt(r0) * bendDir;
                    a1 = ta - MathF.Atan2(y, rr);
                    a2 = MathF.Atan2(y / psy, (rr - l1) / psx);
                    done = true;
                }
            }
            if (!done)
            {
                float minAngle = MathF.PI, minX = l1 - a, minDist = minX * minX, minY = 0;
                float maxAngle = 0, maxX = l1 + a, maxDist = maxX * maxX, maxY = 0;
                c = -a * l1 / (aa - bb);
                if (c >= -1 && c <= 1)
                {
                    c = MathF.Acos(c);
                    x = a * MathF.Cos(c) + l1; y = b * MathF.Sin(c);
                    d = x * x + y * y;
                    if (d < minDist) { minAngle = c; minDist = d; minX = x; minY = y; }
                    if (d > maxDist) { maxAngle = c; maxDist = d; maxX = x; maxY = y; }
                }
                if (dd <= (minDist + maxDist) * 0.5f) { a1 = ta - MathF.Atan2(minY * bendDir, minX); a2 = minAngle * bendDir; }
                else { a1 = ta - MathF.Atan2(maxY * bendDir, maxX); a2 = maxAngle * bendDir; }
            }
        }
        float os = MathF.Atan2(cy, cx) * s2;
        float rotation = parent.Arot;
        a1 = (a1 - os) * RadDeg + os1 - rotation;
        if (a1 > 180) a1 -= 360; else if (a1 < -180) a1 += 360;
        UpdateWorld(sk, parent, px, py, rotation + a1 * alpha, sx, sy, 0, 0);
        rotation = child.Arot;
        a2 = ((a2 + os) * RadDeg - child.AshX) * s2 + os2 - rotation;
        if (a2 > 180) a2 -= 360; else if (a2 < -180) a2 += 360;
        UpdateWorld(sk, child, cx, cy, rotation + a2 * alpha, child.Asx, child.Asy, child.AshX, child.AshY);
    }

    static void TcApply(Skeleton sk, Tc c)
    {
        if (c.MixRot == 0 && c.MixX == 0 && c.MixY == 0 && c.MixSx == 0 && c.MixSy == 0 && c.MixShY == 0) return;
        var t = sk.Bones[c.Target];
        if (c.Local)
        {
            foreach (int bi in c.Bones)
            {
                var b = sk.Bones[bi];
                if (c.Relative)
                {
                    float rot = b.Arot + (t.Arot + c.OffRot) * c.MixRot;
                    float x = b.Ax + (t.Ax + c.OffX) * c.MixX, y = b.Ay + (t.Ay + c.OffY) * c.MixY;
                    float sx = b.Asx * (((t.Asx - 1 + c.OffSx) * c.MixSx) + 1), sy = b.Asy * (((t.Asy - 1 + c.OffSy) * c.MixSy) + 1);
                    float shy = b.AshY + (t.AshY + c.OffShY) * c.MixShY;
                    UpdateWorld(sk, b, x, y, rot, sx, sy, b.AshX, shy);
                }
                else
                {
                    float rot = b.Arot;
                    if (c.MixRot != 0) rot += (t.Arot - rot + c.OffRot) * c.MixRot;
                    float x = b.Ax, y = b.Ay;
                    x += (t.Ax - x + c.OffX) * c.MixX; y += (t.Ay - y + c.OffY) * c.MixY;
                    float sx = b.Asx, sy = b.Asy;
                    if (c.MixSx != 0 && sx != 0) sx = (sx + (t.Asx - sx + c.OffSx) * c.MixSx) / sx;
                    if (c.MixSy != 0 && sy != 0) sy = (sy + (t.Asy - sy + c.OffSy) * c.MixSy) / sy;
                    float shy = b.AshY;
                    if (c.MixShY != 0) shy += (t.AshY - shy + c.OffShY) * c.MixShY;
                    UpdateWorld(sk, b, x, y, rot, sx, sy, b.AshX, shy);
                }
            }
            return;
        }
        float ta = t.A, tb = t.B, tc = t.C, td = t.D;
        float dr = ta * td - tb * tc > 0 ? DegRad : -DegRad;
        float offRot = c.OffRot * dr, offShY = c.OffShY * dr;
        bool translate = c.MixX != 0 || c.MixY != 0;
        foreach (int bi in c.Bones)
        {
            var b = sk.Bones[bi];
            if (c.MixRot != 0)
            {
                float a = b.A, bb = b.B, cc = b.C, d = b.D;
                float r = c.Relative ? MathF.Atan2(tc, ta) + offRot : MathF.Atan2(tc, ta) - MathF.Atan2(cc, a) + offRot;
                if (r > MathF.PI) r -= 2 * MathF.PI; else if (r < -MathF.PI) r += 2 * MathF.PI;
                r *= c.MixRot;
                float cos = MathF.Cos(r), sin = MathF.Sin(r);
                b.A = cos * a - sin * cc; b.B = cos * bb - sin * d; b.C = sin * a + cos * cc; b.D = sin * bb + cos * d;
            }
            if (translate)
            {
                float wx = ta * c.OffX + tb * c.OffY + t.Wx, wy = tc * c.OffX + td * c.OffY + t.Wy;
                if (c.Relative) { b.Wx += wx * c.MixX; b.Wy += wy * c.MixY; }
                else { b.Wx += (wx - b.Wx) * c.MixX; b.Wy += (wy - b.Wy) * c.MixY; }
            }
            if (c.MixSx != 0)
            {
                float s;
                if (c.Relative) s = (MathF.Sqrt(ta * ta + tc * tc) - 1 + c.OffSx) * c.MixSx + 1;
                else { s = MathF.Sqrt(b.A * b.A + b.C * b.C); if (s != 0) s = (s + (MathF.Sqrt(ta * ta + tc * tc) - s + c.OffSx) * c.MixSx) / s; }
                b.A *= s; b.C *= s;
            }
            if (c.MixSy != 0)
            {
                float s;
                if (c.Relative) s = (MathF.Sqrt(tb * tb + td * td) - 1 + c.OffSy) * c.MixSy + 1;
                else { s = MathF.Sqrt(b.B * b.B + b.D * b.D); if (s != 0) s = (s + (MathF.Sqrt(tb * tb + td * td) - s + c.OffSy) * c.MixSy) / s; }
                b.B *= s; b.D *= s;
            }
            if (c.MixShY > 0)
            {
                float bb = b.B, d = b.D, r;
                if (c.Relative)
                {
                    r = MathF.Atan2(td, tb) - MathF.Atan2(tc, ta);
                    if (r > MathF.PI) r -= 2 * MathF.PI; else if (r < -MathF.PI) r += 2 * MathF.PI;
                    r = MathF.Atan2(d, bb) + (r - MathF.PI / 2 + offShY) * c.MixShY;
                }
                else
                {
                    float by = MathF.Atan2(d, bb);
                    r = MathF.Atan2(td, tb) - MathF.Atan2(tc, ta) - (by - MathF.Atan2(b.C, b.A));
                    if (r > MathF.PI) r -= 2 * MathF.PI; else if (r < -MathF.PI) r += 2 * MathF.PI;
                    r = by + (r + offShY) * c.MixShY;
                }
                float s = MathF.Sqrt(bb * bb + d * d);
                b.B = MathF.Cos(r) * s; b.D = MathF.Sin(r) * s;
            }
            UpdateApplied(sk, b);
        }
    }

    static void SetupPose(Skeleton sk)
    {
        var cache = new List<object>();
        void SortBone(Bone b) { if (b.Sorted) return; if (b.Parent >= 0) SortBone(sk.Bones[b.Parent]); b.Sorted = true; cache.Add(b); }
        void SortReset(List<Bone> bones) { foreach (var b in bones) { if (b.Sorted) SortReset(b.Children); b.Sorted = false; } }
        foreach (var b in sk.Bones) b.Sorted = false;
        int total = sk.Iks.Count + sk.Tcs.Count + sk.Others.Count;
        for (int i = 0; i < total; i++)
        {
            var ik = sk.Iks.FirstOrDefault(c => c.Order == i);
            if (ik != null)
            {
                SortBone(sk.Bones[ik.Target]);
                var parent = sk.Bones[ik.Bones[0]]; SortBone(parent);
                if (ik.Bones.Length == 1) { cache.Add(ik); SortReset(parent.Children); }
                else { var child = sk.Bones[ik.Bones[^1]]; SortBone(child); cache.Add(ik); SortReset(parent.Children); child.Sorted = true; }
                continue;
            }
            var tc = sk.Tcs.FirstOrDefault(c => c.Order == i);
            if (tc != null)
            {
                SortBone(sk.Bones[tc.Target]);
                foreach (int bi in tc.Bones) { var b = sk.Bones[bi]; if (tc.Local && b.Parent >= 0) SortBone(sk.Bones[b.Parent]); SortBone(b); }
                cache.Add(tc);
                foreach (int bi in tc.Bones) SortReset(sk.Bones[bi].Children);
                foreach (int bi in tc.Bones) sk.Bones[bi].Sorted = true;
                continue;
            }
            var ot = sk.Others.FirstOrDefault(c => c.Order == i);
            if (ot != null)
            {
                foreach (int bi in ot.Bones) SortBone(sk.Bones[bi]);
                foreach (int bi in ot.Bones) SortReset(sk.Bones[bi].Children);
                foreach (int bi in ot.Bones) sk.Bones[bi].Sorted = true;
            }
        }
        foreach (var b in sk.Bones) SortBone(b);

        foreach (var b in sk.Bones) { b.Ax = b.X; b.Ay = b.Y; b.Arot = b.Rot; b.Asx = b.Sx; b.Asy = b.Sy; b.AshX = b.ShX; b.AshY = b.ShY; }
        foreach (var item in cache)
        {
            switch (item)
            {
                case Bone b: UpdateWorld(sk, b, b.Ax, b.Ay, b.Arot, b.Asx, b.Asy, b.AshX, b.AshY); break;
                case Ik ik when ik.Mix != 0:
                    {
                        var t = sk.Bones[ik.Target];
                        if (ik.Bones.Length == 1) IkApply1(sk, sk.Bones[ik.Bones[0]], t.Wx, t.Wy, ik.Compress, ik.Stretch, ik.Uniform, ik.Mix);
                        else IkApply2(sk, sk.Bones[ik.Bones[0]], sk.Bones[ik.Bones[1]], t.Wx, t.Wy, ik.Bend, ik.Stretch, ik.Uniform, ik.Soft, ik.Mix);
                        break;
                    }
                case Tc tc: TcApply(sk, tc); break;
            }
        }
    }

    // ---- atlas ----
    sealed class Region { public string Page = ""; public int X, Y, W, H, Ox, Oy, Ow, Oh, Deg; public int PW, PH; }

    static Dictionary<string, Region> ReadAtlas(string text)
    {
        var regions = new Dictionary<string, Region>();
        string? page = null; int pw = 0, ph = 0; Region? cur = null;
        foreach (var raw in text.Replace("﻿", "").Split('\n'))
        {
            var s = raw.Trim();
            if (s.Length == 0) { page = null; cur = null; continue; }
            int colon = s.IndexOf(':');
            if (colon > 0)
            {
                var k = s[..colon].Trim(); var v = s[(colon + 1)..].Trim();
                var nums = v.Split(',').Select(t => int.TryParse(t.Trim(), out var q) ? q : 0).ToArray();
                if (cur == null) { if (k == "size") { pw = nums[0]; ph = nums[1]; } continue; }
                switch (k)
                {
                    case "bounds": cur.X = nums[0]; cur.Y = nums[1]; cur.W = nums[2]; cur.H = nums[3]; if (cur.Ow == 0) { cur.Ow = cur.W; cur.Oh = cur.H; } break;
                    case "offsets": cur.Ox = nums[0]; cur.Oy = nums[1]; cur.Ow = nums[2]; cur.Oh = nums[3]; break;
                    case "rotate": cur.Deg = v == "true" ? 90 : v == "false" ? 0 : nums[0]; break;
                }
            }
            else if (page == null) { page = s; cur = null; }
            else { cur = new Region { Page = page, PW = pw, PH = ph }; regions[s] = cur; }
        }
        return regions;
    }

    // region-relative uvs (0..1 over the original image, v down) -> page uvs (spine 4.x MeshAttachment.updateRegion)
    static float[] PageUvs(Region rg, float[] ruv)
    {
        float tw = rg.PW, th = rg.PH, u = rg.X / tw, v = rg.Y / th, w, h;
        var o = new float[ruv.Length];
        switch (rg.Deg)
        {
            case 90:
                u -= (rg.Oh - rg.Oy - rg.H) / tw; v -= (rg.Ow - rg.Ox - rg.W) / th; w = rg.Oh / tw; h = rg.Ow / th;
                for (int i = 0; i < ruv.Length; i += 2) { o[i] = u + ruv[i + 1] * w; o[i + 1] = v + (1 - ruv[i]) * h; }
                break;
            case 180:
                u -= (rg.Ow - rg.Ox - rg.W) / tw; v -= rg.Oy / th; w = rg.Ow / tw; h = rg.Oh / th;
                for (int i = 0; i < ruv.Length; i += 2) { o[i] = u + (1 - ruv[i]) * w; o[i + 1] = v + (1 - ruv[i + 1]) * h; }
                break;
            case 270:
                u -= rg.Oy / tw; v -= rg.Ox / th; w = rg.Oh / tw; h = rg.Ow / th;
                for (int i = 0; i < ruv.Length; i += 2) { o[i] = u + (1 - ruv[i + 1]) * w; o[i + 1] = v + ruv[i] * h; }
                break;
            default:
                u -= rg.Ox / tw; v -= (rg.Oh - rg.Oy - rg.H) / th; w = rg.Ow / tw; h = rg.Oh / th;
                for (int i = 0; i < ruv.Length; i += 2) { o[i] = u + ruv[i] * w; o[i + 1] = v + ruv[i + 1] * h; }
                break;
        }
        return o;
    }

    static float[] WorldVerts(Skeleton sk, Bone slotBone, Att a)
    {
        var o = new float[a.VertexCount * 2];
        if (a.Bones == null)
        {
            var v = a.Verts!;
            for (int i = 0; i < a.VertexCount; i++)
            {
                float x = v[i * 2], y = v[i * 2 + 1];
                o[i * 2] = x * slotBone.A + y * slotBone.B + slotBone.Wx; o[i * 2 + 1] = x * slotBone.C + y * slotBone.D + slotBone.Wy;
            }
            return o;
        }
        int bp = 0, wp = 0;
        for (int i = 0; i < a.VertexCount; i++)
        {
            int n = a.Bones[bp++]; float wx = 0, wy = 0;
            for (int j = 0; j < n; j++, wp += 3)
            {
                var b = sk.Bones[a.Bones[bp++]];
                float vx = a.Weights![wp], vy = a.Weights[wp + 1], w = a.Weights[wp + 2];
                wx += (vx * b.A + vy * b.B + b.Wx) * w; wy += (vx * b.C + vy * b.D + b.Wy) * w;
            }
            o[i * 2] = wx; o[i * 2 + 1] = wy;
        }
        return o;
    }

    static Canvas? DrawSpine(WikiImageExtractor.BlobReader blobs, Scene sc)
    {
        if (!sc.parts.TryGetValue("skel", out var se) || !sc.parts.TryGetValue("atlas", out var ae)) return null;
        var sk = ReadSkeleton(blobs.Read(se));
        var regions = ReadAtlas(Encoding.UTF8.GetString(blobs.Read(ae)));
        var pages = new Dictionary<string, Tex>();
        foreach (var kv in sc.parts.Where(p => p.Key.StartsWith("page:")))
        {
            var t = LoadTex(blobs, kv.Value, true);
            if (t == null) return null;
            pages[kv.Key[5..]] = t;
        }
        SetupPose(sk);
        var cv = NewCanvas(blobs, sc);
        float k = (float)(sc.w / sc.cw);
        float[] ToPx(float[] w)
        {
            var o = new float[w.Length];
            for (int i = 0; i < w.Length; i += 2)
            {
                o[i] = (float)(sc.w / 2.0 + (sc.px + sc.ps * w[i]) * k);
                o[i + 1] = (float)(sc.h / 2.0 - (sc.py + sc.ps * w[i + 1]) * k);
            }
            return o;
        }
        var skin = sk.Skins.Count > 0 ? sk.Skins[0] : new();
        float[]? clip = null; int clipEnd = -1;
        int[] quad = { 0, 1, 2, 2, 3, 0 };
        for (int si = 0; si < sk.Slots.Count; si++)
        {
            var s = sk.Slots[si];
            Att? a = null;
            if (s.Att != null && !skin.TryGetValue((si, s.Att), out a))
                foreach (var other in sk.Skins.Skip(1)) if (other.TryGetValue((si, s.Att), out a)) break;
            var bone = sk.Bones[s.Bone];
            if (a != null && a.Type == 6)
            {
                clip = cv.Polygon(ToPx(WorldVerts(sk, bone, a))); clipEnd = a.EndSlot;
            }
            else if (a != null && (a.Type == 0 || a.Type == 2 || a.Type == 3) && regions.TryGetValue(a.Path, out var rg)
                     && pages.TryGetValue(rg.Page, out var tex))
            {
                float[] xy, uv; int[] tris;
                if (a.Type == 0)
                {
                    float ow = rg.Ow, oh = rg.Oh;
                    float s0 = rg.Ox / ow, s1 = (rg.Ox + rg.W) / ow, t0 = (oh - rg.Oy - rg.H) / oh, t1 = (oh - rg.Oy) / oh;
                    var ruv = new[] { s0, t1, s0, t0, s1, t0, s1, t1 };
                    float co = MathF.Cos(a.Rot * DegRad), sn = MathF.Sin(a.Rot * DegRad);
                    var w = new float[8];
                    for (int i = 0; i < 8; i += 2)
                    {
                        float lx = (ruv[i] - 0.5f) * a.W * a.Sx, ly = (0.5f - ruv[i + 1]) * a.H * a.Sy;
                        float x = lx * co - ly * sn + a.X, y = lx * sn + ly * co + a.Y;
                        w[i] = x * bone.A + y * bone.B + bone.Wx; w[i + 1] = x * bone.C + y * bone.D + bone.Wy;
                    }
                    xy = ToPx(w); uv = PageUvs(rg, ruv); tris = quad;
                }
                else
                {
                    if (a.Tris == null || a.RegionUvs == null) goto next;
                    xy = ToPx(WorldVerts(sk, bone, a)); uv = PageUvs(rg, a.RegionUvs); tris = a.Tris;
                }
                for (int i = 0; i < uv.Length; i++) { /* page uvs are already normalized to the atlas page */ }
                float r = s.R * a.R, g = s.G * a.G, b = s.Bl * a.Bl, al = s.A * a.A;
                if (al > 0.001f) cv.Draw(xy, uv, tris, tex, r, g, b, al, s.Mode, clip);
            }
        next:
            if (clip != null && si == clipEnd) { clip = null; clipEnd = -1; }
        }
        return cv;
    }
}
