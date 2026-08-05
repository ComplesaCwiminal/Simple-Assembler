using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Interfaces
{
    public interface ILine
    {
        public string Mnemonic { get; }
        public ByteConvertible<object> Address { get; }

        public bool IsSymbol { get; }
    }
}
