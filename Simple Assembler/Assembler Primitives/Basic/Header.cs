using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Basic
{
    public record Header : Symbol
    {
        public override uint SymbolLength { get; internal set; } = 0; // Headers do not have length

        public override void ResolveSymbol(ByteConvertible address, ByteConvertible? value = null)
        {
            base.ResolveHeader(address);
            this.HasValue = true;
            this.onSymbolResolve();
        }
        public override ByteConvertible GetValue(bool preferAddress = true)
        {
            CheckValuePrereq();

            // Normally symbols assume a value indexing attempt, so... there. This will probably crash it.
            if(this.Mnemonic.StartsWith(IValue.valueSymbol) || !preferAddress)
            {
                return base.GetValue();
            }

            return Address;
        }
    }
}
