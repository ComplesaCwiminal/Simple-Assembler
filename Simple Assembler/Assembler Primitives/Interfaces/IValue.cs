using Simple_Assembler.Assembler_Primitives.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{
    // This is the interface for any prospective values you might wanna use
        // This interface should encapsulate symbols, registers, and even the IMM
    public interface IValue : ILine
    {

        public bool HasValue { get; }
        public ValidOperations ValidOperations { get; }


        public virtual byte[] GetValue()
        {
            return Address.ConvertToBytes(2);
        }

        // This'll need params later. I haven't decided what ones yet, though
            // I chose this for now
        public bool IsUsageValid(IOperation operation, IValue[] values);
    }
}
