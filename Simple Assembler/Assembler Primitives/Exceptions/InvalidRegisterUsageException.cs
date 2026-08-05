using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    public class InvalidRegisterUsageException : AssemblerException
    {
        public IValue? register;
        public InvalidRegisterUsageException(IValue? value = null) : this("Register usage was invalid!", value) {}
        public InvalidRegisterUsageException(string message, IValue? value = null) : base(message)
        {
            register = value;
        }
    }
}
