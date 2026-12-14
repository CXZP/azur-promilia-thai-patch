using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AzurPromiliaThaiPatcher;

/// <summary>
/// Builds the Local Wiki's pictures from the player's own installed game, read-only.
/// The payload carries only a map (which bundle, which byte range, which texture format); this class opens the
/// bundle, decrypts the block table (UnityCN scheme, the same one UnityPy implements), LZ4-decompresses only the
/// blocks that hold the picture, decodes DXT1/DXT5/RGBA and writes a PNG. Nothing in the game folder is written.
/// </summary>
public static class WikiImageExtractor
{
    public sealed class Entry
    {
        public string o { get; set; } = "";   // output path relative to the wiki folder
        public string f { get; set; } = "";   // bundle file relative to <Game>_Data
        public long fs { get; set; }          // expected file size (skips the entry if the game updated the file)
        public long bo { get; set; }          // UnityFS start inside the .r file
        public long bl { get; set; }          // UnityFS length
        public string n { get; set; } = "";   // node (CAB or .resS) holding the pixel bytes
        public long off { get; set; }         // pixel bytes offset inside the node
        public int sz { get; set; }           // pixel bytes size
        public int fmt { get; set; }          // Unity TextureFormat
        public int w { get; set; }
        public int h { get; set; }
        // optional crop (sprite inside an atlas), pixels from the top-left of the decoded picture
        public int cx { get; set; }
        public int cy { get; set; }
        public int cw { get; set; }
        public int ch { get; set; }
    }

    /// <summary>Cuts the entry's crop rectangle out of a decoded BGRA picture; returns the input when there is none.</summary>
    public static (byte[] px, int w, int h) Crop(byte[] bgra, Entry e)
    {
        if (e.cw <= 0 || e.ch <= 0) return (bgra, e.w, e.h);
        int cx = Math.Clamp(e.cx, 0, e.w - 1), cy = Math.Clamp(e.cy, 0, e.h - 1);
        int cw = Math.Min(e.cw, e.w - cx), ch = Math.Min(e.ch, e.h - cy);
        var o = new byte[cw * ch * 4];
        for (int y = 0; y < ch; y++)
            Buffer.BlockCopy(bgra, ((cy + y) * e.w + cx) * 4, o, y * cw * 4, cw * 4);
        return (o, cw, ch);
    }

    static readonly byte[] Key = Encoding.ASCII.GetBytes("z4l23bh5#35h&321");
    static readonly byte[] Sig = Encoding.ASCII.GetBytes("#$manjuuunity*!@");

    public static (int ok, int skipped) Run(string dataDir, string wikiDir, IReadOnlyList<Entry> entries,
        IProgress<(int done, int total)>? progress, CancellationToken ct)
    {
        int ok = 0, skipped = 0, done = 0;
        // group by bundle so each bundle is opened once
        foreach (var grp in entries.GroupBy(e => (e.f, e.bo)))
        {
            ct.ThrowIfCancellationRequested();
            Bundle? b = null;
            try
            {
                var path = Path.Combine(dataDir, grp.Key.f.Replace('/', Path.DirectorySeparatorChar));
                var fi = new FileInfo(path);
                var first = grp.First();
                if (fi.Exists && fi.Length == first.fs)
                {
                    var raw = new byte[first.bl];
                    using (var fsr = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        fsr.Position = first.bo;
                        fsr.ReadExactly(raw);
                    }
                    b = new Bundle(raw);
                }
            }
            catch (Exception) { b = null; }

            foreach (var e in grp)
            {
                done++;
                try
                {
                    if (b == null) { skipped++; continue; }
                    var px = b.Read(e.n, e.off, e.sz);
                    var bgra = Decode(px, e.fmt, e.w, e.h);
                    if (bgra == null) { skipped++; continue; }
                    var outPath = Path.Combine(wikiDir, e.o.Replace('/', Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
                    var (cpx, cw, ch) = Crop(bgra, e);
                    WritePng(outPath, cpx, cw, ch);
                    ok++;
                }
                catch (Exception) { skipped++; }
                if (done % 25 == 0) progress?.Report((done, entries.Count));
            }
        }
        progress?.Report((entries.Count, entries.Count));
        return (ok, skipped);
    }

    public static List<Entry> LoadMap(Stream s) =>
        JsonSerializer.Deserialize<List<Entry>>(s) ?? new List<Entry>();

    /// <summary>Reads byte ranges and textures for WikiSceneRenderer, keeping the last opened bundle.</summary>
    public sealed class BlobReader
    {
        readonly string _dataDir;
        (string f, long bo)? _key; Bundle? _b;
        public BlobReader(string dataDir) { _dataDir = dataDir; }

        Bundle Open(Entry e)
        {
            if (_b != null && _key == (e.f, e.bo)) return _b;
            var path = Path.Combine(_dataDir, e.f.Replace('/', Path.DirectorySeparatorChar));
            var fi = new FileInfo(path);
            if (!fi.Exists || fi.Length != e.fs) throw new FileNotFoundException("game file changed: " + e.f);
            var raw = new byte[e.bl];
            using (var fsr = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) { fsr.Position = e.bo; fsr.ReadExactly(raw); }
            _b = new Bundle(raw); _key = (e.f, e.bo);
            return _b;
        }

        public byte[] Read(Entry e) => Open(e).Read(e.n, e.off, e.sz);

        /// <summary>BGRA, top row first, or null when the format is not decodable.</summary>
        public byte[]? Texture(Entry e) => Decode(Read(e), e.fmt, e.w, e.h);
    }

    public static void WritePngPublic(string path, byte[] bgra, int w, int h) => WritePng(path, bgra, w, h);

    // ---------- UnityFS ----------
    sealed class Bundle
    {
        readonly byte[] _d;
        readonly List<(uint u, uint c, ushort fl, long srcPos, long uncStart)> _blocks = new();
        readonly Dictionary<string, (long off, long size)> _nodes = new();
        readonly Decryptor? _dec;
        readonly Dictionary<int, byte[]> _cache = new();

        public Bundle(byte[] d)
        {
            _d = d;
            int p = 0;
            string sig = CStr(ref p);
            if (sig != "UnityFS") throw new InvalidDataException("not UnityFS");
            uint ver = BE32(ref p);
            CStr(ref p); CStr(ref p);
            p += 8; // total size
            uint csz = BE32(ref p), usz = BE32(ref p), flags = BE32(ref p);
            if ((flags & 0x1400) != 0) _dec = new Decryptor(d, ref p);
            if (ver >= 7) p = (p + 15) & ~15;
            byte[] info;
            if ((flags & 0x80) != 0) info = d.AsSpan(d.Length - (int)csz, (int)csz).ToArray();
            else { info = d.AsSpan(p, (int)csz).ToArray(); p += (int)csz; }
            info = Decompress(info, (int)usz, flags, 0);
            int q = 16;
            int nb = BE32i(info, ref q);
            long src = 0, unc = 0;
            var tmp = new List<(uint, uint, ushort)>();
            for (int i = 0; i < nb; i++) tmp.Add((BE32(info, ref q), BE32(info, ref q), BE16(info, ref q)));
            int nn = BE32i(info, ref q);
            for (int i = 0; i < nn; i++)
            {
                long off = BE64(info, ref q), size = BE64(info, ref q); q += 4;
                _nodes[CStr(info, ref q)] = (off, size);
            }
            if ((flags & 0x200) != 0) p = (p + 15) & ~15;
            src = p;
            foreach (var (u, c, fl) in tmp) { _blocks.Add((u, c, fl, src, unc)); src += c; unc += u; }
        }

        public byte[] Read(string node, long off, int size)
        {
            var (noff, _) = _nodes[node];
            long start = noff + off, end = start + size;
            var outb = new byte[size];
            for (int i = 0; i < _blocks.Count; i++)
            {
                var bk = _blocks[i];
                long bs = bk.uncStart, be = bs + bk.u;
                if (be <= start || bs >= end) continue;
                if (!_cache.TryGetValue(i, out var data))
                {
                    data = Decompress(_d.AsSpan((int)bk.srcPos, (int)bk.c).ToArray(), (int)bk.u, bk.fl, i);
                    _cache[i] = data;
                }
                long a = Math.Max(bs, start), z = Math.Min(be, end);
                Buffer.BlockCopy(data, (int)(a - bs), outb, (int)(a - start), (int)(z - a));
            }
            return outb;
        }

        byte[] Decompress(byte[] src, int usz, uint flags, int index)
        {
            int comp = (int)(flags & 0x3F);
            if (comp == 0) return src;
            if (_dec != null && (flags & 0x100) != 0) _dec.DecryptBlock(src, index);
            if (comp == 2 || comp == 3) return Lz4(src, usz);
            throw new NotSupportedException("compression " + comp);
        }

        static string CStr(byte[] b, ref int p) { int s = p; while (b[p] != 0) p++; var r = Encoding.UTF8.GetString(b, s, p - s); p++; return r; }
        string CStr(ref int p) => CStr(_d, ref p);
        uint BE32(ref int p) => BE32(_d, ref p);
        static uint BE32(byte[] b, ref int p) { uint v = (uint)(b[p] << 24 | b[p + 1] << 16 | b[p + 2] << 8 | b[p + 3]); p += 4; return v; }
        static int BE32i(byte[] b, ref int p) => (int)BE32(b, ref p);
        static ushort BE16(byte[] b, ref int p) { ushort v = (ushort)(b[p] << 8 | b[p + 1]); p += 2; return v; }
        static long BE64(byte[] b, ref int p) { long hi = BE32(b, ref p), lo = BE32(b, ref p); return hi << 32 | lo; }
    }

    // ---------- UnityCN block decryption (port of UnityPy ArchiveStorageDecryptor) ----------
    sealed class Decryptor
    {
        readonly byte[] _index = new byte[16];
        readonly byte[] _sub = new byte[16];

        public Decryptor(byte[] d, ref int p)
        {
            p += 4;
            var data = d.AsSpan(p, 16).ToArray(); var key = d.AsSpan(p + 16, 16).ToArray(); p += 33;
            var dataSig = d.AsSpan(p, 16).ToArray(); var keySig = d.AsSpan(p + 16, 16).ToArray(); p += 33;
            if (!XorAes(keySig, dataSig).SequenceEqual(Sig)) throw new InvalidDataException("bundle key mismatch");
            var x = XorAes(key, data);
            var nib = new byte[32];
            for (int i = 0; i < 16; i++) { nib[i * 2] = (byte)(x[i] >> 4); nib[i * 2 + 1] = (byte)(x[i] & 0xF); }
            Array.Copy(nib, 0, _index, 0, 16);
            int k = 0;
            for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++) _sub[k++] = nib[0x10 + i * 4 + j];
        }

        static byte[] XorAes(byte[] k, byte[] data)
        {
            using var aes = Aes.Create(); aes.Key = Key;
            var enc = aes.EncryptEcb(k, PaddingMode.None);
            var r = new byte[16]; for (int i = 0; i < 16; i++) r[i] = (byte)(data[i] ^ enc[i]); return r;
        }

        byte DecByte(byte[] v, int off, int index)
        {
            int b = _sub[((index >> 2) & 3) + 4] + _sub[index & 3] + _sub[((index >> 4) & 3) + 8] + _sub[((index & 0xFF) >> 6) + 12];
            v[off] = (byte)(((_index[v[off] & 0xF] - b) & 0xF | 0x10 * (_index[v[off] >> 4] - b)) & 0xFF);
            return v[off];
        }

        public void DecryptBlock(byte[] data, int index)
        {
            // one LZ4 sequence per step; the sequence counter (index) advances once per sequence,
            // the byte counter inside a sequence starts from it (UnityPy decrypt / decrypt_byte)
            int offset = 0;
            while (offset < data.Length)
            {
                int rem = data.Length - offset, i = index, o = offset;
                int cur = DecByte(data, o++, i++);
                int hi = cur >> 4, lo = cur & 0xF;
                if (hi == 0xF) { int b = 0xFF; while (b == 0xFF) { b = DecByte(data, o++, i++); hi += b; } }
                o += hi;
                if (o - offset < rem)
                {
                    DecByte(data, o++, i++); DecByte(data, o++, i++);
                    if (lo == 0xF) { int b = 0xFF; while (b == 0xFF) { b = DecByte(data, o++, i++); } }
                }
                offset = o;
                index++;
            }
        }
    }

    // ---------- LZ4 block ----------
    static byte[] Lz4(byte[] src, int usz)
    {
        var dst = new byte[usz];
        int s = 0, d = 0;
        while (s < src.Length)
        {
            int tok = src[s++];
            int lit = tok >> 4;
            if (lit == 15) { int b; do { b = src[s++]; lit += b; } while (b == 255); }
            Buffer.BlockCopy(src, s, dst, d, lit); s += lit; d += lit;
            if (s >= src.Length || d >= usz) break;
            int moff = src[s] | src[s + 1] << 8; s += 2;
            int ml = tok & 0xF;
            if (ml == 15) { int b; do { b = src[s++]; ml += b; } while (b == 255); }
            ml += 4;
            int from = d - moff;
            for (int i = 0; i < ml; i++) dst[d++] = dst[from + i];
        }
        return dst;
    }

    // ---------- pixels → BGRA, top row first ----------
    static byte[]? Decode(byte[] px, int fmt, int w, int h)
    {
        var o = new byte[w * h * 4];
        switch (fmt)
        {
            case 10: Dxt(px, o, w, h, false); break;   // DXT1
            case 12: Dxt(px, o, w, h, true); break;    // DXT5
            case 4:                                     // RGBA32
                for (int i = 0; i < w * h; i++) { o[i * 4] = px[i * 4 + 2]; o[i * 4 + 1] = px[i * 4 + 1]; o[i * 4 + 2] = px[i * 4]; o[i * 4 + 3] = px[i * 4 + 3]; }
                break;
            case 5:                                     // ARGB32
                for (int i = 0; i < w * h; i++) { o[i * 4] = px[i * 4 + 3]; o[i * 4 + 1] = px[i * 4 + 2]; o[i * 4 + 2] = px[i * 4 + 1]; o[i * 4 + 3] = px[i * 4]; }
                break;
            case 3:                                     // RGB24
                for (int i = 0; i < w * h; i++) { o[i * 4] = px[i * 3 + 2]; o[i * 4 + 1] = px[i * 3 + 1]; o[i * 4 + 2] = px[i * 3]; o[i * 4 + 3] = 255; }
                break;
            case 14:                                    // BGRA32
                Buffer.BlockCopy(px, 0, o, 0, Math.Min(px.Length, o.Length)); break;
            case 25: Bc7.Decode(px, o, w, h); break;    // BC7
            default: return null;
        }
        // Unity stores rows bottom-up
        var row = new byte[w * 4];
        for (int y = 0; y < h / 2; y++)
        {
            Buffer.BlockCopy(o, y * w * 4, row, 0, w * 4);
            Buffer.BlockCopy(o, (h - 1 - y) * w * 4, o, y * w * 4, w * 4);
            Buffer.BlockCopy(row, 0, o, (h - 1 - y) * w * 4, w * 4);
        }
        return o;
    }

    static void Dxt(byte[] src, byte[] dst, int w, int h, bool dxt5)
    {
        int bw = (w + 3) / 4, bh = (h + 3) / 4, bs = dxt5 ? 16 : 8, p = 0;
        Span<byte> a = stackalloc byte[16];
        Span<int> pal = stackalloc int[8];
        Span<int> r = stackalloc int[4], g = stackalloc int[4], b = stackalloc int[4], al = stackalloc int[4];
        for (int by = 0; by < bh; by++)
            for (int bx = 0; bx < bw; bx++, p += bs)
            {
                if (p + bs > src.Length) return;
                int cp = p;
                if (dxt5)
                {
                    int a0 = src[p], a1 = src[p + 1];
                    ulong bits = 0; for (int i = 0; i < 6; i++) bits |= (ulong)src[p + 2 + i] << (8 * i);
                    pal[0] = a0; pal[1] = a1;
                    if (a0 > a1) for (int i = 1; i < 7; i++) pal[i + 1] = ((7 - i) * a0 + i * a1) / 7;
                    else { for (int i = 1; i < 5; i++) pal[i + 1] = ((5 - i) * a0 + i * a1) / 5; pal[6] = 0; pal[7] = 255; }
                    for (int i = 0; i < 16; i++) a[i] = (byte)pal[(int)((bits >> (3 * i)) & 7)];
                    cp = p + 8;
                }
                int c0 = src[cp] | src[cp + 1] << 8, c1 = src[cp + 2] | src[cp + 3] << 8;
                uint idx = (uint)(src[cp + 4] | src[cp + 5] << 8 | src[cp + 6] << 16 | src[cp + 7] << 24);
                Rgb565(c0, out r[0], out g[0], out b[0]); Rgb565(c1, out r[1], out g[1], out b[1]);
                al[0] = al[1] = al[2] = al[3] = 255;
                if (c0 > c1 || dxt5)
                {
                    r[2] = (2 * r[0] + r[1]) / 3; g[2] = (2 * g[0] + g[1]) / 3; b[2] = (2 * b[0] + b[1]) / 3;
                    r[3] = (r[0] + 2 * r[1]) / 3; g[3] = (g[0] + 2 * g[1]) / 3; b[3] = (b[0] + 2 * b[1]) / 3;
                }
                else
                {
                    r[2] = (r[0] + r[1]) / 2; g[2] = (g[0] + g[1]) / 2; b[2] = (b[0] + b[1]) / 2;
                    r[3] = g[3] = b[3] = 0; al[3] = 0;
                }
                for (int i = 0; i < 16; i++)
                {
                    int x = bx * 4 + (i & 3), y = by * 4 + (i >> 2);
                    if (x >= w || y >= h) continue;
                    int k = (int)((idx >> (2 * i)) & 3), o = (y * w + x) * 4;
                    dst[o] = (byte)b[k]; dst[o + 1] = (byte)g[k]; dst[o + 2] = (byte)r[k];
                    dst[o + 3] = dxt5 ? a[i] : (byte)al[k];
                }
            }
    }

    static void Rgb565(int c, out int r, out int g, out int b)
    {
        r = (c >> 11 & 31) * 255 / 31; g = (c >> 5 & 63) * 255 / 63; b = (c & 31) * 255 / 31;
    }

    static void WritePng(string path, byte[] bgra, int w, int h)
    {
        var bmp = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, bgra, w * 4);
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(bmp));
        using var fs = File.Create(path);
        enc.Save(fs);
    }
}
