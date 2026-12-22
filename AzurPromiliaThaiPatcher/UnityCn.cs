using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AzurPromiliaThaiPatcher;

/// <summary>
/// The game's sub-bundles are UnityFS with the UnityCN block encryption (flags 0x400; the scheme UnityPy implements as
/// ArchiveStorageDecryptor). One decryptor for the whole app: the Local Wiki's picture extraction and the live layout
/// pass both read game bundles through it. Reads only; nothing here writes to the game folder.
/// </summary>
internal sealed class UnityCnDecryptor
{
    static readonly byte[] Key = Encoding.ASCII.GetBytes("z4l23bh5#35h&321");
    static readonly byte[] Sig = Encoding.ASCII.GetBytes("#$manjuuunity*!@");

    readonly byte[] _index = new byte[16];
    readonly byte[] _sub = new byte[16];

    /// <summary>Reads the decryptor block that follows the UnityFS flags; p moves past it.</summary>
    public UnityCnDecryptor(byte[] d, ref int p)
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

/// <summary>UnityFS reading helpers shared by the Wiki pictures and the live layout pass.</summary>
internal static class UnityFs
{
    public static byte[] Lz4(byte[] src, int usz)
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

    sealed class Header
    {
        public uint Version; public string Player = "", Engine = "";
        public uint Flags; public int InfoStart; public int DataStart;
        public byte[] Info = Array.Empty<byte>();   // decompressed blocks info
        public UnityCnDecryptor? Dec;
    }

    static string CStr(byte[] b, ref int p) { int s = p; while (b[p] != 0) p++; var r = Encoding.UTF8.GetString(b, s, p - s); p++; return r; }

    static Header ReadHeader(byte[] d)
    {
        var h = new Header();
        int p = 0;
        if (CStr(d, ref p) != "UnityFS") throw new InvalidDataException("not UnityFS");
        h.Version = BinaryPrimitives.ReadUInt32BigEndian(d.AsSpan(p)); p += 4;
        h.Player = CStr(d, ref p); h.Engine = CStr(d, ref p);
        p += 8;   // total size
        uint csz = BinaryPrimitives.ReadUInt32BigEndian(d.AsSpan(p)), usz = BinaryPrimitives.ReadUInt32BigEndian(d.AsSpan(p + 4));
        h.Flags = BinaryPrimitives.ReadUInt32BigEndian(d.AsSpan(p + 8)); p += 12;
        if ((h.Flags & 0x1400) != 0) h.Dec = new UnityCnDecryptor(d, ref p);
        if (h.Version >= 7) p = (p + 15) & ~15;
        byte[] raw;
        if ((h.Flags & 0x80) != 0) { if (csz > d.Length) throw new EndOfStreamException(); raw = d.AsSpan(d.Length - (int)csz, (int)csz).ToArray(); }
        else
        {
            if (p + csz > d.Length) throw new EndOfStreamException();
            raw = d.AsSpan(p, (int)csz).ToArray(); p += (int)csz;
        }
        h.Info = (h.Flags & 0x3F) switch { 0 => raw, 2 or 3 => Lz4(raw, (int)usz), var c => throw new NotSupportedException("compression " + c) };
        if ((h.Flags & 0x200) != 0) p = (p + 15) & ~15;
        h.DataStart = p;
        return h;
    }

    /// <summary>The node names (CAB-…) of a bundle, from its blocks info alone: that table is not encrypted, so the
    /// first few hundred bytes are enough. Null when the bytes are not a readable UnityFS header.</summary>
    public static List<string>? NodeNames(byte[] headBytes)
    {
        try
        {
            var h = ReadHeader(headBytes);
            int q = 16;
            int nb = BinaryPrimitives.ReadInt32BigEndian(h.Info.AsSpan(q)); q += 4 + nb * 10;
            int nn = BinaryPrimitives.ReadInt32BigEndian(h.Info.AsSpan(q)); q += 4;
            var names = new List<string>(nn);
            for (int i = 0; i < nn; i++) { q += 20; names.Add(CStr(h.Info, ref q)); }
            return names;
        }
        catch (Exception e) when (e is InvalidDataException or EndOfStreamException or ArgumentOutOfRangeException or IndexOutOfRangeException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>The game's encrypted, LZ4 bundle as a plain one (one uncompressed block, same nodes), which
    /// AssetsTools.NET can open.</summary>
    public static byte[] ToPlain(byte[] b)
    {
        var h = ReadHeader(b);
        int q = 16;
        int nb = BinaryPrimitives.ReadInt32BigEndian(h.Info.AsSpan(q)); q += 4;
        var payload = new MemoryStream();
        int p = h.DataStart;
        for (int i = 0; i < nb; i++)
        {
            uint u = BinaryPrimitives.ReadUInt32BigEndian(h.Info.AsSpan(q)), c = BinaryPrimitives.ReadUInt32BigEndian(h.Info.AsSpan(q + 4));
            ushort fl = BinaryPrimitives.ReadUInt16BigEndian(h.Info.AsSpan(q + 8)); q += 10;
            var blk = b.AsSpan(p, (int)c).ToArray(); p += (int)c;
            int comp = fl & 0x3F;
            if (comp != 0 && h.Dec != null && (fl & 0x100) != 0) h.Dec.DecryptBlock(blk, i);
            payload.Write(comp switch { 0 => blk, 2 or 3 => Lz4(blk, (int)u), _ => throw new NotSupportedException("compression " + comp) });
        }
        var data = payload.ToArray();
        var info = new MemoryStream();
        info.Write(h.Info, 0, 16);
        static void BE(Stream s, uint v) { Span<byte> t = stackalloc byte[4]; BinaryPrimitives.WriteUInt32BigEndian(t, v); s.Write(t); }
        BE(info, 1); BE(info, (uint)data.Length); BE(info, (uint)data.Length); info.Write(new byte[2]);
        info.Write(h.Info, q, h.Info.Length - q);
        var infoBytes = info.ToArray();
        var o = new MemoryStream();
        void S(string s) { o.Write(Encoding.ASCII.GetBytes(s)); o.WriteByte(0); }
        S("UnityFS"); BE(o, h.Version); S(h.Player); S(h.Engine);
        long sizePos = o.Position; o.Write(new byte[8]);
        BE(o, (uint)infoBytes.Length); BE(o, (uint)infoBytes.Length); BE(o, 0x40u);
        if (h.Version >= 7) while (o.Position % 16 != 0) o.WriteByte(0);
        o.Write(infoBytes); o.Write(data);
        var res = o.ToArray();
        BinaryPrimitives.WriteInt64BigEndian(res.AsSpan((int)sizePos), res.Length);
        return res;
    }
}
