using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    public class AssemblerException : Exception
    {
        public AssemblerException() : base() { }
        public AssemblerException(string message) : base(message) { }
    }
}
