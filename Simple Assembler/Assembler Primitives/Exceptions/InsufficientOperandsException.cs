using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    public class InsufficientOperandsException : InvalidInstructionException
    {
        public InsufficientOperandsException() : base() { }
    }
}
