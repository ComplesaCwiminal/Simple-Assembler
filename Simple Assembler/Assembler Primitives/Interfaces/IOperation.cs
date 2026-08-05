using Simple_Assembler.Assembler_Primitives.Exceptions;
using Simple_Assembler.Assembler_Primitives.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{
    // The base for all types of operations
    public interface IOperation : ILine
    {
        public string[] Aliases { get; }

        public ValidOperations[] Operands { get; } // so basically. What you can do for each slot. 

        public int?[] OutputMapping { get; }

        public uint? LengthOverride { get; init; }


        /*
        public byte[][] Emit(IValue[] values)
        {
            List<byte[]> toReturn = new();
            
            foreach(var emmision in this.Collate(values))
            {
                emmision.Emit(values);
            }

            return toReturn.ToArray();
        }*/

        /// <summary>
        /// Emits the bytes of an operation when given the appropriate registers
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        /// <exception cref="InvalidRegisterUsageException"></exception>
        public byte[] Emit(IValue[] values, CPU runner);

        internal bool ValidateRegisters(IValue[] values);

        public void Init(CPU runner);
    }
}
