using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    public class InvalidInstructionException : AssemblerException
    {
        public string? instruction;
        public InvalidInstructionException() : base() { }

        public InvalidInstructionException(string message, string? instruction = null) : base(message)
        {
            this.instruction = instruction;
        }
    }
}
