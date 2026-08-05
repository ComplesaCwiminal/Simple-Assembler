using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives.Basic.Operations.Symbolic_Operations
{
    public record DivisionOperation : SymbolicOperation
    {
        private OperationBase sbb; // subtract w/ borrow
        private OperationBase jump;
        public override Operation[] GetSteps(InstructionEncoder encoder, IValue[] values)
        {
            return new Operation[]
            {

            };
        }

        public override void Init(CPU runner)
        {

        }
    }
}
