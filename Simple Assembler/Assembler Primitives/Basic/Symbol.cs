using Simple_Assembler.Assembler_Primitives.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Basic
{
    public record Symbol : IValue
    {
        public ValidOperations ValidOperations { get; internal init; } = ValidOperations.Read;

        public virtual bool HasValue { get; internal set; } = false;
        public byte[]? Value { get; internal set; } = null;

        public virtual string Mnemonic { get; init; } = "NULL";

        public virtual ByteConvertible<object> Address { get; internal set; } = 0; // Can change unlike a lot of others because symbols may only resolve after a pass

        public virtual uint SymbolLength { get; internal set; } = (uint)0;
        public bool IsSymbol { get; private init; } = true;


        // Technically doesn't truly exist. Complicated
        public bool IsUsageValid(IOperation operation, IValue[] values)
        {
            return HasValue;
        }

        public void ResolveSymbol(byte[] address, byte[] value)
        {
            if (!HasValue) {
                Address = address;
                HasValue = true;
                Value = value;
                SymbolLength = (uint)value.Length;
            }
        }

        public byte[] GetValue()
        {
            if (!HasValue)
            {
                throw new UndefinedSymbolException("Attempted to use symbol before it was resolved!", this);
            }
            return new byte[999999]; 
        }
    }
}
