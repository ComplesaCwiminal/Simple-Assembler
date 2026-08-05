using Simple_Assembler.Assembler_Primitives.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{
    // Symbolic operations are for operations that don't actually exist. Ergo they have to be outputted as multiple Operations
    public abstract record SymbolicOperation : OperationBase
    {
        // Force it to be defined differently,
        public abstract Operation[] GetSteps(InstructionEncoder encoder, IValue[] values);

    }
}
