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

        public ByteConvertible<object> value { get; private set; } = 0;

        public IMM()
        {

        }

        public void SetValue(ushort val)
        {
            SetValue(BitConverter.GetBytes(val));
        }

        public void SetValue(ByteConvertible<object> val)
        {
            value = val;
        }

        public override bool IsUsageValid(IOperation operation, IValue[] values)
        {
            IMM? thisIMM = null;
            foreach (var item in values)
            {
                if (item.GetType().IsAssignableTo(typeof(IMM)))
                {
                    if (item.HasValue)
                    {
                        // The IMM shouldn't appear twice.
                        if (thisIMM != null)
                        {
                             throw new ImmDuplicatesException(thisIMM, (IMM)item);
                        }
                        thisIMM = (IMM)item;
                    }
                }
            }
            return true;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Current value: 0x{Convert.ToHexString(value.ConvertToBytes(0))}";
        }
    }
}
