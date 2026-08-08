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
        public new IMM? duplicate;
        public ImmDuplicatesException(IMM imm, IMM? duplicate = null) : this(imm, "You cannot have more than one usage of the IMM in a single operation!", duplicate)
        {
        }
        public ImmDuplicatesException(IMM imm, string message, IMM? duplicate = null) : base(message)
        {
            register = imm;
            this.duplicate = duplicate;
        }
    }
}
