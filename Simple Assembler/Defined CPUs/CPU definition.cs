using Simple_Assembler.Assembler_Primitives;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Defined_CPUs
{
    abstract class CPU_definition
    {
        public CPU definedCPU { get; init; }

        internal abstract CPU Init();

        public CPU_definition()
        {
            definedCPU = Init();
            if (definedCPU == null)
            {
                throw new InvalidOperationException();
            }
        }
    }
}
