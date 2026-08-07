using Simple_Assembler.Assembler_Primitives.Basic;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{
    public struct Operation
    {
        public readonly IOperation operationType;
        public readonly IValue[] registersToUse;
        private readonly CPU cpu;
        public readonly bool hasSymbols;

        public int UnresolvedSymbols { get; private set; }
        public Operation(CPU cpu, IOperation operationType, IValue[] registersToUse, bool? hasSymbols = null)
        {
            this.operationType = operationType;
            this.registersToUse = registersToUse;

            this.cpu = cpu;

            if (hasSymbols == null) {
                hasSymbols = false;
                foreach (var value in registersToUse)
                {
                    if(value.IsSymbol)
                    {
                        UnresolvedSymbols++;
                        ((Symbol)value).onSymbolResolve += resolveSymbol;
                        hasSymbols = true;
                    }
                }

            }

            this.hasSymbols = hasSymbols ?? default;
        }

        internal void resolveSymbol()
        {
            UnresolvedSymbols--;
        }
        public bool TryGetSymbols([NotNullWhen(true)] out Symbol[]? symbols)
        {
            symbols = null;
            if (hasSymbols)
            {
                List<Symbol> bols = new();
                foreach(var value in registersToUse)
                {
                    if (value.IsSymbol && value.GetType().IsAssignableTo(typeof(Symbol)))
                    {
                        bols.Add((Symbol)value);
                    }
                }
                symbols = bols.Count > 0 ? bols.ToArray() : null;
            }
            return symbols != null;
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

        public override string ToString()
        {
            var str = $"Operation:" + "\n" +
                      $" + Opcode: {this.operationType.ToString()}";

            foreach (var value in registersToUse) {
                str += $"\n   + {value.ToString()}";
            }
            return str;
        }
    }
}
