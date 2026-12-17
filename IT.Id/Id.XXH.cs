using System;
using System.Buffers.Binary;
#if NET
using System.Numerics;
#endif

using System.Runtime.CompilerServices;

namespace IT;

public readonly partial struct Id
{
    private const uint PRIME32_1 = 2654435761u;
    private const uint PRIME32_2 = 2246822519u;
    private const uint PRIME32_3 = 3266489917u;
    private const uint PRIME32_4 = 668265263u;
    private const uint PRIME32_5 = 374761393u;

    private const ulong PRIME64_1 = 11400714785074694791ul;
    private const ulong PRIME64_2 = 14029467366897019727ul;
    private const ulong PRIME64_3 = 1609587929392839161ul;
    private const ulong PRIME64_4 = 9650029242287828579ul;
    private const ulong PRIME64_5 = 2870177450012600261ul;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint XXH32()
    {
        ref byte p = ref Unsafe.AsRef(in _timestamp0);
        uint v0 = Unsafe.ReadUnaligned<uint>(ref p);
        uint v1 = Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref p, 4));
        uint v2 = Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref p, 8));

        uint h32 = (PRIME32_5 + 12) + v0 * PRIME32_3;
#if NET
        h32 = BitOperations.RotateLeft(h32, 17) * PRIME32_4 + v1 * PRIME32_3;
        h32 = BitOperations.RotateLeft(h32, 17) * PRIME32_4 + v2 * PRIME32_3;
        h32 = BitOperations.RotateLeft(h32, 17) * PRIME32_4;
#else
        h32 = (h32 << 17 | h32 >> 15) * PRIME32_4 + v1 * PRIME32_3;
        h32 = (h32 << 17 | h32 >> 15) * PRIME32_4 + v2 * PRIME32_3;
        h32 = (h32 << 17 | h32 >> 15) * PRIME32_4;
#endif
        h32 ^= h32 >> 15;
        h32 *= PRIME32_2;
        h32 ^= h32 >> 13;
        h32 *= PRIME32_3;
        return h32 ^ (h32 >> 16);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ulong XXH64() => XXH64_End(XXH64_Start());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ulong XXH64_Start()
    {
#if NET
        ulong v0 = Unsafe.ReadUnaligned<ulong>(ref Unsafe.AsRef(in _timestamp0));
        ulong h64 = (PRIME64_5 + 12) ^ (BitOperations.RotateLeft(v0 * PRIME64_2, 31) * PRIME64_1);
        return BitOperations.RotateLeft(h64, 27) * PRIME64_1 + PRIME64_4;
#else
        ulong h64 = Unsafe.ReadUnaligned<ulong>(ref Unsafe.AsRef(in _timestamp0)) * PRIME64_2;
        h64 = (PRIME64_5 + 12) ^ ((h64 << 31 | h64 >> 33) * PRIME64_1);
        return ((h64 << 27 | h64 >> 37) * PRIME64_1 + PRIME64_4);
#endif
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ulong XXH64_End(ulong h64)
    {
        return XXH64_Finalize(h64, Unsafe.ReadUnaligned<uint>(ref Unsafe.AsRef(in _pid1)));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ulong XXH64_End(ulong h64, uint inc)
    {
        uint tail = ((uint)_pid1 << 24) | (inc & 0x00FFFFFFu);
        uint v2 = BitConverter.IsLittleEndian ? BinaryPrimitives.ReverseEndianness(tail) : tail;
        return XXH64_Finalize(h64, v2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong XXH64_Finalize(ulong h64, uint v2)
    {
        h64 ^= v2 * PRIME64_1;
#if NET
        h64 = BitOperations.RotateLeft(h64, 23) * PRIME64_2 + PRIME64_3;
#else
        h64 = (h64 << 23 | h64 >> 41) * PRIME64_2 + PRIME64_3;
#endif
        h64 ^= h64 >> 33;
        h64 *= PRIME64_2;
        h64 ^= h64 >> 29;
        h64 *= PRIME64_3;
        return h64 ^ (h64 >> 32);
    }
}