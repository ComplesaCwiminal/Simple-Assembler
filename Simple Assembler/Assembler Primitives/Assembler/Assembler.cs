using Simple_Assembler.Assembler_Primitives;
using Simple_Assembler.Assembler_Primitives.Basic;
using Simple_Assembler.Assembler_Primitives.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler
{
    public class Assembler
    {
        public readonly AssemblerConfigs configs;

        private Dictionary<string, IValue> documentSymbols = new();
        private Dictionary<IValue, uint> documentSymbolsDefinitions = new();

        private List<object> lines = new();

        // How many bytes in we are
        public uint position { get; private set; } = 0;

        public Assembler(AssemblerConfigs configs)
        {
            this.configs = configs;
        }

        private string StripTrash(string str) 
        {
            str = str.Trim();
            if (!str.Contains(';'))
            {
                return str;
            } else
            {
                str = str.Substring(0, str.IndexOf(";"));
                return str;
            }
        }
        private bool ShouldSkipLine(string str)
        {
            return str.Trim().Length == 0;
        }

        private void ParseLine(string str)
        {

            // Various special line types

            // Labels cannot contain spaces
            if(str.EndsWith(':') && !str.Contains(' '))
            {
                // Assume it a function header.
            }
            if(str.StartsWith('.'))
            {

            }

            var ops = this.configs.architecture.GetOperationsFromInstruction(str);
            // Assume it's an instruction and if so get all the operations that make up said instruction

            foreach (var op in ops) {
                lines.Add(op);

                position += (op.operationType.LengthOverride ?? this.configs.architecture.wordLength); // Advance our position by the amount of instructions, which should be one word long each
            }
        }
        public void Assemble()
        {
            var next = configs.input.ReadLine();
            //var Imm = (IMM)configs.architecture.registers["IMM"];
            while (next != null)
            {
                // For each line we collect, strip it of trash (comments, padding, etc)
                next = StripTrash(next);

                // Then if it still has contents try to parse it.
                if (!ShouldSkipLine(next)) {
                    ParseLine(next);
                }

                next = configs.input.ReadLine();
            }
        }



    }
}
