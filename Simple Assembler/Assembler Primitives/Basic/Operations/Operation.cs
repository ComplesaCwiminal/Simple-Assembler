using Simple_Assembler.Assembler_Primitives.Basic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{
    public class Operation
    {
        public readonly IOperation operationType;
        public readonly IValue[] registersToUse;
        private CPU cpu;
        public Operation(CPU cpu, IOperation operationType, IValue[] registersToUse)
        {
            this.operationType = operationType;
            this.registersToUse = registersToUse;
            this.cpu = cpu;

        }

        public string GetHexString()
        {
            return Convert.ToHexString(GetBytes());
        }

        // The output of the operation, typically one word, but may be several.
        public byte[] GetBytes()
        {
            return operationType.Emit(registersToUse, cpu);
        }
    }
}
