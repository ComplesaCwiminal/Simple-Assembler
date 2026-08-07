using Simple_Assembler.Assembler_Primitives.Basic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    public class UndefinedSymbolException : AssemblerException
    {
        public Symbol? Symbol;
        public Operation? Operation;

        public UndefinedSymbolException(Operation operation) : base()
        {
            Operation = operation;
        }

        public UndefinedSymbolException(Symbol symbol) : base() 
        { 
            Symbol = symbol;
        }
        public UndefinedSymbolException(string message, Symbol symbol) : base(message)
        {
            Symbol = symbol;
        }
    }
}
