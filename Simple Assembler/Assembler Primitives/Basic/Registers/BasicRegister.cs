using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Basic
{
    public record BasicRegister : RegisterBase
    {
        public required override ValidOperations ValidOperations { get; init; }

        public override bool HasValue { get; init; } = false;
        public required override string Mnemonic { get; init; }

        public required override ByteConvertible<object> Address { get; init; }

        public override string[]? Aliases { get; init; } = Array.Empty<string>();

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
