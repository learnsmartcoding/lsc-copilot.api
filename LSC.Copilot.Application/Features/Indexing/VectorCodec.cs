using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Features.Indexing
{
    public static class VectorCodec
    {
        public static byte[] ToBytes(float[] vector)
        {
            var bytes = new byte[vector.Length * 4];
            var span = bytes.AsSpan();

            for (int i = 0; i < vector.Length; i++)
            {
                var u = BitConverter.SingleToUInt32Bits(vector[i]);
                BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(i * 4, 4), u);
            }

            return bytes;
        }

        public static float[] FromBytes(byte[] bytes)
        {
            if (bytes.Length % 4 != 0) throw new ArgumentException("Invalid vector bytes length.");
            var len = bytes.Length / 4;
            var vector = new float[len];
            var span = bytes.AsSpan();

            for (int i = 0; i < len; i++)
            {
                var u = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(i * 4, 4));
                vector[i] = BitConverter.UInt32BitsToSingle(u);
            }

            return vector;
        }
    }
}
