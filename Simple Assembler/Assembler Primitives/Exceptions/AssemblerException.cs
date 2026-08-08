using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    public class AssemblerException : Exception
    {
        public Operation? operation;
        public AssemblerException(Operation? op = null) : base() {
            operation = op;
        }
        public AssemblerException(string message, Operation? op = null) : base(message) {
            operation = op;
        }
    }
}
