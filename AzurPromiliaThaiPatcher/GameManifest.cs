using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AzurPromiliaThaiPatcher;

/// <summary>
/// The game's default_package manifest (0release_default_package_&lt;build&gt;.bytes), read-only. Layout found
/// 2026-12-21 on builds 3538223 and 35620693:
///   "OOY\0", u16-length strings (format "2.3.1"), 11 bytes of flags, four u16-length strings (pipeline, package,
///   build, date), u32 asset count, u32 0, then
///   asset rows, 24 bytes: u32 path string id (shared string pool), u32 first dependency, u32 dependency count,
///     u32, u32 ordinal, u32 bundle number (record index + 1 for most assets, see Locate);
///   the dependency array (u32 bundle numbers), as long as the largest first+count, plus one u32;
///   bundle records, 56 bytes, found by the "own index" field: +0 size (q), +8 CRC (u32), +12 own index,
///     +32 container file index (u32), +36 offset in that file (q);
///   …; at the very end the container files, 48 bytes each: 32-byte id, size (q) at +32, CRC (u32) at +44.
/// </summary>
internal sealed class DefaultManifest
{
    public readonly byte[] B;
    public readonly string Build;
    readonly int _rows, _assets;
    public readonly int RecordBase, RecordCount;
    readonly int _fileBase, _fileCount;

    DefaultManifest(byte[] b, string build, int rows, int assets, int recordBase, int recordCount, int fileBase, int fileCount)
    {
        B = b; Build = build; _rows = rows; _assets = assets; RecordBase = recordBase; RecordCount = recordCount;
        _fileBase = fileBase; _fileCount = fileCount;
    }

    public int AssetCount => _assets;

    public static DefaultManifest Parse(byte[] b)
    {
        if (b.Length < 128 || b[0] != (byte)'O' || b[1] != (byte)'O' || b[2] != (byte)'Y')
            throw new InvalidDataException("not a game manifest");
        int p = 4;
        string Lp() { int n = BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(p)); var s = Encoding.UTF8.GetString(b, p + 2, n); p += 2 + n; return s; }
        Lp(); p += 11;
        Lp(); Lp(); var build = Lp(); Lp();
        int n = BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(p));
        int rows = p + 8;
        if (n <= 0 || rows + 24L * n > b.Length) throw new InvalidDataException("manifest asset table");
        long dep = 0;
        for (int i = 0; i < n; i++)
            dep = Math.Max(dep, (long)U32(b, rows + 24 * i + 4) + U32(b, rows + 24 * i + 8));
        long recBase = rows + 24L * n + 4 * (dep + 1);
        int count = 0;
        while (recBase + 56L * count + 16 <= b.Length && U32(b, (int)(recBase + 56L * count + 12)) == (uint)count) count++;
        if (count < 1000) throw new InvalidDataException("manifest bundle table");
        uint maxCi = 0;
        for (int i = 0; i < count; i++) maxCi = Math.Max(maxCi, U32(b, (int)(recBase + 56L * i + 32)));
        int files = (int)maxCi + 1;
        int fileBase = b.Length - 48 * files;
        if (fileBase <= recBase + 56L * count) throw new InvalidDataException("manifest file table");
        return new DefaultManifest(b, build, rows, n, (int)recBase, count, fileBase, files);
    }

    static uint U32(byte[] b, int at) => BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(at));

    public uint AssetPathId(int row) => U32(B, _rows + 24 * row);
    public uint AssetBundleNumber(int row) => U32(B, _rows + 24 * row + 20);

    /// <summary>Position of record i's key (size q + CRC u32); container index at +32, offset at +36.</summary>
    public int RecordPos(int i) => RecordBase + 56 * i;
    public long RecSize(int i) => BinaryPrimitives.ReadInt64LittleEndian(B.AsSpan(RecordPos(i)));
    public uint RecCrc(int i) => U32(B, RecordPos(i) + 8);
    public uint RecContainer(int i) => U32(B, RecordPos(i) + 32);
    public long RecOffset(int i) => BinaryPrimitives.ReadInt64LittleEndian(B.AsSpan(RecordPos(i) + 36));
    public byte[] RecKey(int i) => B.AsSpan(RecordPos(i), 12).ToArray();

    public (long Size, uint Crc)? File(uint ci) => ci < _fileCount
        ? (BinaryPrimitives.ReadInt64LittleEndian(B.AsSpan(_fileBase + 48 * (int)ci + 32)), U32(B, _fileBase + 48 * (int)ci + 44))
        : null;

    /// <summary>Rows whose asset path is one of these (case-insensitive), read through the string pool.</summary>
    public Dictionary<string, int> FindAssets(StringPool pool, IEnumerable<string> paths)
    {
        var want = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var x in paths) want[x] = x;
        var lens = want.Keys.Select(k => Encoding.UTF8.GetByteCount(k)).ToHashSet();
        var found = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < _assets && found.Count < want.Count; i++)
        {
            uint id = AssetPathId(i);
            int len = pool.Length(id);
            if (len <= 0 || !lens.Contains(len)) continue;
            var s = pool.Get(id);
            if (s != null && want.ContainsKey(s) && !found.ContainsKey(s)) found[s] = i;
        }
        return found;
    }

    /// <summary>The record of the bundle whose CAB node is <paramref name="cab"/>. The asset row's bundle number points
    /// at record (number - 1) for most assets, but on build 35620693 34 of the 211 layout prefabs sit a few records
    /// away (up to 197), so the bundle is confirmed by its CAB name (CAB- + md5 of the bundle name), searching outward
    /// from that record. Null when no record within the window holds it.</summary>
    public int? Locate(int startRecord, string cab, Func<int, List<string>?> nodesOf, int window = 2048)
    {
        for (int d = 0; d <= window; d++)
        {
            foreach (int r in d == 0 ? new[] { startRecord } : new[] { startRecord + d, startRecord - d })
            {
                if (r < 0 || r >= RecordCount) continue;
                var nodes = nodesOf(r);
                if (nodes != null && nodes.Any(n => string.Equals(n, cab, StringComparison.OrdinalIgnoreCase))) return r;
            }
        }
        return null;
    }

    public static string CabOf(string bundleName) =>
        "CAB-" + Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(bundleName))).ToLowerInvariant();
}

/// <summary>The game's shared string pool (raw_base package), decrypted on access with its XOR pad.</summary>
internal sealed class StringPool
{
    readonly byte[] _b, _pad;
    readonly int _osp, _count;

    public StringPool(byte[] pool, byte[] pad)
    {
        _b = pool; _pad = pad;
        int h1 = (int)U32(0x1018);
        int base2 = 0x1018 + h1;
        _osp = (int)U32(base2 + 8);
        _count = (int)U32(base2 + 16);
    }

    byte At(int pos) => pos < 0x1018 ? _b[pos] : (byte)(_b[pos] ^ _pad[(_pad[(pos >> 12) & 0xFF] + (pos & 0xFFF)) & 0xFFF]);
    uint U32(int pos) => (uint)(At(pos) | At(pos + 1) << 8 | At(pos + 2) << 16 | At(pos + 3) << 24);

    int Offset(uint idx)
    {
        if (idx == 0 || idx >= _count) return -1;
        long at = _osp + 4L * idx;
        if (at + 4 > _b.Length) return -1;
        long off = U32((int)at);
        return off <= 0 || off + 4 > _b.Length ? -1 : (int)off;
    }

    public int Length(uint idx) { int off = Offset(idx); return off < 0 ? -1 : (int)U32(off); }

    public string? Get(uint idx)
    {
        int off = Offset(idx);
        if (off < 0) return null;
        int len = (int)U32(off);
        if (len <= 0 || off + 4L + len > _b.Length) return null;
        var s = new byte[len];
        for (int i = 0; i < len; i++) s[i] = At(off + 4 + i);
        return Encoding.UTF8.GetString(s);
    }
}

/// <summary>Reads a manifest record's sub-bundle from the game folder: the container index gives the file by its
/// listed size (the game's bundle files differ in size; a tie is settled by the sub-bundle's CRC).</summary>
internal sealed class GameBundleSource
{
    readonly DefaultManifest _mf;
    readonly Dictionary<long, List<string>> _bySize = new();
    readonly Dictionary<uint, string?> _byCi = new();

    public GameBundleSource(DefaultManifest mf, string gameDir)
    {
        _mf = mf;
        foreach (var dir in new[] { Path.Combine(gameDir, "AzurPromiliaJP_Data", ".res"), Path.Combine(gameDir, "AzurPromiliaJP_Data", "StreamingAssets", ".res") })
        {
            if (!Directory.Exists(dir)) continue;
            foreach (var f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
            {
                if (f.Contains("ManifestFiles", StringComparison.OrdinalIgnoreCase)) continue;
                var len = new FileInfo(f).Length;
                if (!_bySize.TryGetValue(len, out var l)) _bySize[len] = l = new();
                l.Add(f);
            }
        }
    }

    public string? FileOf(int rec)
    {
        uint ci = _mf.RecContainer(rec);
        if (_byCi.TryGetValue(ci, out var cached)) return cached;
        string? hit = null;
        if (_mf.File(ci) is { } fe && _bySize.TryGetValue(fe.Size, out var cands))
        {
            if (cands.Count == 1) hit = cands[0];
            else hit = cands.FirstOrDefault(c => { var b = ReadRange(c, _mf.RecOffset(rec), (int)_mf.RecSize(rec)); return b != null && Crc32(b) == _mf.RecCrc(rec); });
        }
        _byCi[ci] = hit;
        return hit;
    }

    static byte[]? ReadRange(string path, long off, int len)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            if (off < 0 || off + len > fs.Length) return null;
            var b = new byte[len];
            fs.Position = off; fs.ReadExactly(b);
            return b;
        }
        catch (IOException) { return null; }
    }

    public List<string>? NodesOf(int rec)
    {
        var f = FileOf(rec);
        if (f == null) return null;
        long size = _mf.RecSize(rec);
        if (size <= 0 || size > int.MaxValue) return null;
        var head = ReadRange(f, _mf.RecOffset(rec), (int)Math.Min(size, 4096));
        if (head == null) return null;
        return UnityFs.NodeNames(head) ?? (size > 4096 ? UnityFs.NodeNames(ReadRange(f, _mf.RecOffset(rec), (int)size) ?? Array.Empty<byte>()) : null);
    }

    /// <summary>The record's sub-bundle bytes, checked against the record's size and CRC.</summary>
    public byte[]? Read(int rec)
    {
        var f = FileOf(rec);
        if (f == null) return null;
        var b = ReadRange(f, _mf.RecOffset(rec), (int)_mf.RecSize(rec));
        return b != null && Crc32(b) == _mf.RecCrc(rec) ? b : null;
    }

    static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(n =>
    {
        uint c = (uint)n;
        for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
        return c;
    }).ToArray();

    public static uint Crc32(byte[] data)
    {
        uint crc = 0xFFFFFFFFu;
        foreach (var x in data) crc = CrcTable[(crc ^ x) & 0xFF] ^ (crc >> 8);
        return crc ^ 0xFFFFFFFFu;
    }
}
