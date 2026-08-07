using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{
    public interface IByteConvertible 
    {
        uint Length { get; }

        public bool IsCollection { get; }

        object ConvertToObject();
        byte[] ConvertToBytes(uint padTo = 0);
        uint GetSize();

        static byte[] ConvertToBytes(object o, uint padTo =  0)
        {
            var rst = IByteConvertible.ConvertObjectToBytes(o);
            // Short circuit
            if (padTo >= rst.Length || rst[rst.Length - 1] != 0) { return rst; }

            var lastIdx = padTo;

            for (var i = lastIdx; i < rst.Length; i++)
            {
                if (rst[i] != 0)
                {
                    lastIdx = i;
                }
            }

            return rst[new Range(0, (int)(lastIdx))];
        }
        internal static byte[] ConvertSingularToBytes(object ob) => ob switch
        {
            byte b => [b],
            char c => Char.IsAscii(c) switch
            {
                true => [Convert.ToByte(c)],
                false => throw new ArgumentException("Cannot encode non-ascii chars into the binary!")
            },
            bool t => BitConverter.GetBytes(t),
            ulong uN => BitConverter.GetBytes(uN),
            uint uN => BitConverter.GetBytes(uN),
            ushort uN => BitConverter.GetBytes(uN),
            long n => BitConverter.GetBytes(n),
            int n => BitConverter.GetBytes(n),
            short n => BitConverter.GetBytes(n),
            string s => Encoding.Default.GetBytes(s),


            IByteConvertible bc => bc.ConvertToBytes(),

            null => throw new ArgumentNullException(),
            _ => throw new ArgumentException($"Input {ob.GetType().ToString()} type unsupported."),
        };
        internal static byte[] ConvertObjectToBytes(object o)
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

        // Returns an integer representing the amount of bytes a type takes up, or zero
        static uint GetRequiredBytes(object o) => o switch
        {
            string s => (uint)s.Length,
            IEnumerable e => GetEnumerableRequiredBytes(e),
            long or ulong => 8,
            int or uint => 4,
            short or ushort => 2,
            byte or char => 1,
            ValueTuple<object> a => GetRequiredBytes(a.Item1),

            _ => 0,
        };

        internal static uint GetEnumerableRequiredBytes(IEnumerable e)
        {
            uint bytes = 0;
            foreach (object obj in e)
            {
                bytes += GetRequiredBytes(obj);
            }
            return bytes;
        }
    }
    public interface IByteConvertible<T> : IByteConvertible where T : notnull
    {
        public T ConvertToType();
    }


    public readonly struct ByteConvertible<T>(T o) : IByteConvertible, IByteConvertible<T> where T : notnull
    {
        private readonly T _value = o;

        public uint Length { get => this.GetSize(); }

        public bool IsCollection => _value switch
        {
            IEnumerable => true,
            _ => false,
        };

        public byte[] ConvertToBytes(uint padTo = 0)
        {
            return IByteConvertible.ConvertToBytes(this._value, padTo == 0 ? Length : padTo);
        }

        public T ConvertToType()
        {
            return (T)_value;
        }

        public object ConvertToObject()
        {
            return (object)_value;
        }

        public static implicit operator byte[](ByteConvertible<T> other)
        {
            return other.ConvertToBytes();
        }

        public static implicit operator T(ByteConvertible<T> other)
        {
            return other.ConvertToType();
        }

        public static implicit operator ByteConvertible<T>(T other)
        {
            return new ByteConvertible<T>(other);
        }

        public override string ToString() => _value switch
        {
            string s => $"\"{s}\"",
            char c => $"\'{c}\'",
            _ => "0x" + Convert.ToHexString(ConvertToBytes(1))
        };

        public uint GetSize()
        {
            return IByteConvertible.GetRequiredBytes(_value);
        }


        public static implicit operator ByteConvertible(ByteConvertible<T> other)
        {
            return new ByteConvertible((object)other._value);
        }
    }

    public readonly struct ByteConvertible(object o) : IByteConvertible
    {
        private readonly ByteConvertible<object> _value = new ByteConvertible<object>(o);

        public uint Length => _value.Length;
        public bool IsCollection => _value.IsCollection;
        public byte[] ConvertToBytes(uint padTo = 0)
        {
            return _value.ConvertToBytes(padTo);
        }

        public object ConvertToObject()
        {
            return _value.ConvertToObject();
        }

        public uint GetSize()
        {
            return _value.GetSize();
        }

        public static implicit operator ByteConvertible<object>(ByteConvertible other)
        {
            return other._value;
        }


        public static implicit operator ByteConvertible(long other)
        {
            return new ByteConvertible(other);
        }

        public static implicit operator byte[](ByteConvertible other)
        {
            return other.ConvertToBytes();
        }
    }
}
