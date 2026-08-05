using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{
    [Flags]
    public enum ValidOperations
    {
        None = 0,
        Read = 1,
        Write = 2,
        RW = 3
    }

    // The primitive for a register. They are constant after creation, so watch out!
    public abstract record RegisterBase : IValue
    {
        
        public abstract ValidOperations ValidOperations { get; init; }

        public abstract bool HasValue { get; init; }

        public abstract string Mnemonic { get; init; }

        public abstract string[]? Aliases { get; init; }
        public abstract ByteConvertible<object> Address { get; init; }

        public virtual bool IsSymbol { get; init; } = false;

        internal RegisterBase() { }

        public virtual bool IsUsageValid(IOperation operation, IValue[] values)
        {
            return true;
        }

        public override string ToString()
        {
            return $"Register: {Mnemonic} - Address: 0x{Convert.ToHexString(Address.ConvertToBytes(1))} | {ValidOperations.ToString()}";
        }

    }
}
