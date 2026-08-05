using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    // Could also be called trailing garbage in operand
    public class UnknownOperandValueException : AssemblerException
    {
        string operandValue;
        public UnknownOperandValueException(string? operandValue = null) : base() 
        {
            this.operandValue = operandValue ?? "Unknown";
        }
        public UnknownOperandValueException(string message, string? operandValue = null) : base(message)
        {
            this.operandValue = operandValue ?? "Unknown";
        }

    }
}
