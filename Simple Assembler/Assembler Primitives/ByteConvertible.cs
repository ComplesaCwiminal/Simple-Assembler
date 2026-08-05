using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{

    public readonly struct ByteConvertible<T>(T o) where T : notnull
    {
        private readonly object _value = o;

        private byte[] ConvertSingularToBytes(object ob) => ob switch
        {
            byte b => [b],
            char c => [((byte)c)],
            bool t => BitConverter.GetBytes(t),
            ulong uN => BitConverter.GetBytes(uN),
            uint uN => BitConverter.GetBytes(uN),
            ushort uN => BitConverter.GetBytes(uN),
            long n => BitConverter.GetBytes(n),
            int n => BitConverter.GetBytes(n),
            short n => BitConverter.GetBytes(n),
            string s => Encoding.Default.GetBytes(s),

            null => throw new ArgumentNullException(),
            var any => throw new ArgumentException("Input type unsupported."),
        };
        private byte[] ConvertObjectToBytes(object o)
        {

            if (o is IEnumerable a)
            {
                List<byte> bytes = new();
                foreach (object obj in a)
                {
                    bytes.AddRange(ConvertSingularToBytes(obj));
                }
                return bytes.ToArray();
            }
            return ConvertSingularToBytes(o);
        }

        public byte[] ConvertToBytes(uint padTo = 0)
        {
            var rst = ConvertObjectToBytes(_value);
            // Short circuit
            if(padTo >= rst.Length || rst[rst.Length - 1] != 0) { return rst; }

            var lastIdx = padTo;

            for (var i = lastIdx; i < rst.Length; i++) 
            {
                if (rst[i] != 0)
                {
                    lastIdx = i;
                }
            }

            return rst[new Range(0,(int)(lastIdx))];
        }

        public T1 ConvertToType<T1>()
        {
            return (T1)_value;
        }

        public object ConvertToObject()
        {
            return ConvertToType<object>();
        }


        public static implicit operator byte[](ByteConvertible<T> other)
        {
            return other.ConvertToBytes();
        }

        public static implicit operator T(ByteConvertible<T> other)
        {
            return other.ConvertToType<T>();
        }

        public static implicit operator ByteConvertible<T>(T other)
        {
            return new ByteConvertible<T>(other);
        }

    }
}
