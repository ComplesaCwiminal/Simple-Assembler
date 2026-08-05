using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    public class AssemblerOperationException : AssemblerException
    {
        public IOperation? Operation;
        public IValue[]? Registers;
        public AssemblerOperationException(IOperation? operation = null, IValue[]? registers = null) : base()
        {
            this.Operation = operation;
            this.Registers = registers;
        }
        public AssemblerOperationException(string Message, IOperation? operation = null, IValue[]? registers = null) : base(Message)
        {
            this.Operation = operation;
            this.Registers = registers;
        }
    }
}
