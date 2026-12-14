namespace AzurPromiliaThaiPatcher;

/// <summary>BC7 block decoder (Unity TextureFormat 25). Partition and anchor tables were read back from
/// texture2ddecoder with crafted blocks; output BGRA, rows in the texture's own order.</summary>
static class Bc7
{
    static readonly string P2 = "0011001100110011000100010001000101110111011101110001001100110111000000010001001100110111011111110001001101111111000000010011011100000000000100110011011111111111000000010111111100000000000101110001011111111111000000001111111100001111111111110000000000001111000010001110111101110001000000000000000010001110011100110001000000110001000000000000100011001110000000001000110001110011001100010011000100010000000010001000110001100110011001100011011001101100000101111110100000001111111100000111000110001110001110011001110001010101010101010000111100001111010110100101101000110011110011000011110000111100010101011010101001101001011010010101101010100101011100111100111000010011110010000011001001001100001110111101110001101001100101100011110011000011011001101001100100000110011000000100111001000000001001110010000000000010011100100000010011100100011011001001001100110110110010010110001110011100001110011100011001101100110010010110001100111001011111101000000100011000111001110000111100110011001100111111000000100010111011100100010001110111";
    static readonly string P3 = "0011001102212222000100112211222100002001221122110222002200110111000000001122112200110011002200220022002211111111001100112211221100000000111122220000111111112222000011112222222200120012001200120112011201120112012201220122012200110112112212220011200122002220000100110112112201110011200122000000112211221122002200220022111101110111022202220001000122212221000000110122012200001100221022100122012200110000001200121122222201101221122101100000011012211221002211021102002201100110200222220011012201220011000020002211222100000002112212220222002200120011001100120022022201200120012001200000111122220000012012012012012001202012120101200011220011220011001111222200001101010101222222220000000021212121002211220022112200220011002200110220122102201221010122222222010100002121212121210101010101012222022201110222011100021112000211120000211221122112022201110111022200021112111200020110011001102222000000002112211201100110222222220022001100110022002211221122002200000000000021120002000100020001022212220222122201012222222222220111201122012220";
    static readonly byte[] A2 = { 15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,2,8,2,2,8,8,15,2,8,2,2,8,8,2,2,15,15,6,8,2,8,15,15,2,8,2,2,2,15,15,6,6,2,6,8,15,15,2,2,15,15,15,15,15,2,2,15 };
    static readonly byte[] A3b = { 3,3,8,3,8,3,3,8,8,8,6,6,6,5,3,3,3,3,8,3,3,3,6,8,3,8,6,6,8,5,10,8,8,3,3,5,6,8,8,10,6,3,8,5,3,6,6,8,3,3,5,5,5,8,5,10,5,10,8,13,3,12,3,3 };
    static readonly byte[] A3c = { 15,8,15,15,15,15,15,15,15,15,15,15,15,15,15,8,15,8,15,15,15,8,15,10,5,15,8,10,15,15,15,15,15,15,15,10,10,10,9,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,15,8 };
    static readonly int[] W2 = { 0, 21, 43, 64 };
    static readonly int[] W3 = { 0, 9, 18, 27, 37, 46, 55, 64 };
    static readonly int[] W4 = { 0, 4, 9, 13, 17, 21, 26, 30, 34, 38, 43, 47, 51, 55, 60, 64 };
    //                         NS PB RB ISB CB AB EPB SPB IB IB2
    static readonly int[,] M = {
        { 3, 4, 0, 0, 4, 0, 1, 0, 3, 0 }, { 2, 6, 0, 0, 6, 0, 0, 1, 3, 0 }, { 3, 6, 0, 0, 5, 0, 0, 0, 2, 0 },
        { 2, 6, 0, 0, 7, 0, 1, 0, 2, 0 }, { 1, 0, 2, 1, 5, 6, 0, 0, 2, 3 }, { 1, 0, 2, 0, 7, 8, 0, 0, 2, 2 },
        { 1, 0, 0, 0, 7, 7, 1, 0, 4, 0 }, { 2, 6, 0, 0, 5, 5, 1, 0, 2, 0 } };

    ref struct Bits
    {
        ulong lo, hi; int pos;
        public Bits(ReadOnlySpan<byte> b) { lo = BitConverter.ToUInt64(b); hi = BitConverter.ToUInt64(b[8..]); pos = 0; }
        public int Get(int n)
        {
            int v = 0;
            for (int i = 0; i < n; i++, pos++)
                v |= (int)(((pos < 64 ? lo >> pos : hi >> (pos - 64)) & 1) << i);
            return v;
        }
    }

    static int Weights(int bits, int i) => bits == 2 ? W2[i] : bits == 3 ? W3[i] : W4[i];
    static int Lerp(int a, int b, int w) => ((64 - w) * a + w * b + 32) >> 6;

    public static void Decode(byte[] src, byte[] dst, int w, int h)
    {
        int bw = (w + 3) / 4, bh = (h + 3) / 4, p = 0;
        Span<int> ep = stackalloc int[6 * 2 * 4];   // subset, endpoint, channel RGBA
        Span<byte> px = stackalloc byte[64];
        for (int by = 0; by < bh; by++)
            for (int bx = 0; bx < bw; bx++, p += 16)
            {
                if (p + 16 > src.Length) return;
                Block(src.AsSpan(p, 16), px, ep);
                for (int y = 0; y < 4; y++)
                    for (int x = 0; x < 4; x++)
                    {
                        int X = bx * 4 + x, Y = by * 4 + y;
                        if (X >= w || Y >= h) continue;
                        int o = (Y * w + X) * 4, s = (y * 4 + x) * 4;
                        dst[o] = px[s + 2]; dst[o + 1] = px[s + 1]; dst[o + 2] = px[s]; dst[o + 3] = px[s + 3];
                    }
            }
    }

    static void Block(ReadOnlySpan<byte> blk, Span<byte> outRgba, Span<int> ep)
    {
        var br = new Bits(blk);
        int mode = 0;
        while (mode < 8 && br.Get(1) == 0) mode++;
        if (mode >= 8) { outRgba.Clear(); return; }
        int ns = M[mode, 0], cb = M[mode, 4], ab = M[mode, 5], ib = M[mode, 8], ib2 = M[mode, 9];
        int part = br.Get(M[mode, 1]), rot = br.Get(M[mode, 2]), isel = br.Get(M[mode, 3]);
        for (int c = 0; c < 3; c++)
            for (int s = 0; s < ns; s++)
                for (int e = 0; e < 2; e++) ep[(s * 2 + e) * 4 + c] = br.Get(cb);
        for (int s = 0; s < ns; s++)
            for (int e = 0; e < 2; e++) ep[(s * 2 + e) * 4 + 3] = ab > 0 ? br.Get(ab) : 255;
        int cbits = cb, abits = ab;
        if (M[mode, 6] == 1 || M[mode, 7] == 1)
        {
            Span<int> pbit = stackalloc int[6];
            if (M[mode, 6] == 1) for (int k = 0; k < ns * 2; k++) pbit[k] = br.Get(1);
            else for (int q = 0; q < ns; q++) pbit[q * 2] = pbit[q * 2 + 1] = br.Get(1);
            for (int k = 0; k < ns * 2; k++)
            {
                for (int c = 0; c < 3; c++) ep[k * 4 + c] = (ep[k * 4 + c] << 1) | pbit[k];
                if (ab > 0) ep[k * 4 + 3] = (ep[k * 4 + 3] << 1) | pbit[k];
            }
            cbits++; if (ab > 0) abits++;
        }
        for (int k = 0; k < ns * 2; k++)
        {
            for (int c = 0; c < 3; c++) ep[k * 4 + c] = Expand(ep[k * 4 + c], cbits);
            if (ab > 0) ep[k * 4 + 3] = Expand(ep[k * 4 + 3], abits);
        }
        Span<int> i1 = stackalloc int[16], i2 = stackalloc int[16];
        for (int i = 0; i < 16; i++)
        {
            bool anchor = i == 0 || (ns == 2 && i == A2[part]) || (ns == 3 && (i == A3b[part] || i == A3c[part]));
            i1[i] = br.Get(anchor ? ib - 1 : ib);
        }
        if (ib2 > 0) for (int i = 0; i < 16; i++) i2[i] = br.Get(i == 0 ? ib2 - 1 : ib2);
        for (int i = 0; i < 16; i++)
        {
            int s = ns == 1 ? 0 : ns == 2 ? P2[part * 16 + i] - '0' : P3[part * 16 + i] - '0';
            int e0 = s * 2 * 4, e1 = e0 + 4;
            int cw, aw;
            if (ib2 == 0) { cw = Weights(ib, i1[i]); aw = cw; }
            else if (isel == 0) { cw = Weights(ib, i1[i]); aw = Weights(ib2, i2[i]); }
            else { cw = Weights(ib2, i2[i]); aw = Weights(ib, i1[i]); }
            int r = Lerp(ep[e0], ep[e1], cw), g = Lerp(ep[e0 + 1], ep[e1 + 1], cw), b = Lerp(ep[e0 + 2], ep[e1 + 2], cw);
            int a = ab > 0 ? Lerp(ep[e0 + 3], ep[e1 + 3], aw) : 255;
            switch (rot) { case 1: (a, r) = (r, a); break; case 2: (a, g) = (g, a); break; case 3: (a, b) = (b, a); break; }
            outRgba[i * 4] = (byte)r; outRgba[i * 4 + 1] = (byte)g; outRgba[i * 4 + 2] = (byte)b; outRgba[i * 4 + 3] = (byte)a;
        }
    }

    static int Expand(int v, int n) => n >= 8 ? v : (v << (8 - n)) | (v >> (2 * n - 8));
}
