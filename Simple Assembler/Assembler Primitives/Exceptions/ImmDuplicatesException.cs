using Simple_Assembler.Assembler_Primitives.Basic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Exceptions
{
    public sealed class ImmDuplicatesException : InvalidRegisterUsageException
    {
        // We're shadowing on purpose here, just to allow for the more derived version to be used.
        public new IMM register;
        public ImmDuplicatesException(IMM imm) : this(imm, "You cannot have more than one usage of the IMM in a single operation!")
        { }
        public ImmDuplicatesException(IMM imm, string message) : base(message)
        {
            register = imm;
        }
    }
}
