using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    public class SymbolIndexingException : AssemblerException
    {
        public string offendingIndex = string.Empty;
        public SymbolIndexingException(string offendingIndex) : base()
        {
            this.offendingIndex = offendingIndex;
        }

        public SymbolIndexingException(string message, string offendingIndex) : base(message)
        {
            this.offendingIndex = offendingIndex;
        }
    }
}
