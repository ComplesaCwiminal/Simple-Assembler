using Simple_Assembler.Assembler_Primitives.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Basic
{
    public sealed record IMM : RegisterBase, IValue
    {
        public override ValidOperations ValidOperations { get; init; } = ValidOperations.Read;

        public override bool HasValue { get; init; } = true;

        public override string Mnemonic { get; init; } = "IMM";

        public override ByteConvertible<object> Address { get; init; } = 0;

        public override string[]? Aliases { get; init; } = null;

        public override bool IsSymbol { get; init; } = false;

        public byte[] value { get; private set; } = { 0 };

        public IMM()
        {

        }

        public void SetValue(ushort val)
        {
            SetValue(BitConverter.GetBytes(val));
        }

        public void SetValue(byte[] val)
        {
            // Yeah no clue about this one but hey.
            value = val.Reverse().ToArray();
        }

        public override bool IsUsageValid(IOperation operation, IValue[] values)
        {
            IMM? thisIMM = null;
            foreach (var item in values)
            {
                if (item.GetType().IsAssignableTo(typeof(IMM)))
                {
                    // The IMM shouldn't appear twice.
                    if (thisIMM != null)
                    {
                        throw new ImmDuplicatesException(thisIMM);
                    }
                    thisIMM = (IMM)item;
                }
            }
            return true;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Current value: 0x{Convert.ToHexString(value)}";
        }

        public static explicit operator IMM(Symbol symbol)
        {
            if (!symbol.HasValue) throw new UndefinedSymbolException("Attempted to use symbol before it was resolved!", symbol);
            var imm = new IMM() { value = symbol.GetValue() };
            return imm;
        }
    }
}
