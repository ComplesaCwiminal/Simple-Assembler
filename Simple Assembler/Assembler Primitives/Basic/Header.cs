using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Basic
{
    public record Header : Symbol
    {
        public override uint SymbolLength { get; internal set; } = 0; // Headers do not have length
    }
}
