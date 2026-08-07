using Simple_Assembler.Assembler_Primitives;
using Simple_Assembler.Assembler_Primitives.Basic;
using Simple_Assembler.Assembler_Primitives.Exceptions;
using Simple_Assembler.Assembler_Primitives.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Simple_Assembler
{
    public class Assembler
    {
        public readonly AssemblerConfigs configs;

        private Dictionary<string, IValue> documentSymbols = new();
        private List<Symbol> operationSymbols = new();

        private List<object> lines = new();
        private MemoryStream intermediate = new();

        // How many bytes in we are
        public uint position { get; private set; } = 0;

        private bool FirstPassComplete = false;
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

            if(str.StartsWith('.'))
            {
                var chunks = str.Split(' ');
                var sym = new Symbol() { Mnemonic = chunks[0] };
                sym.ResolveSymbol(position + 1, new ByteConvertible<object>(chunks.Skip(1))); // It'd be directly after the last written data
                // Assume it a function header.
                documentSymbols.Add(sym.Mnemonic.ToUpperInvariant(), sym);
                return;
            }
            else if (str.EndsWith(':') && !str.Contains(' '))
            {
                var hdr = new Header() { Mnemonic = str.Substring(0, str.Length - 1) };
                hdr.ResolveSymbol(position + 1); // It'd be directly after the last written data
                // Assume it a function header.
                documentSymbols.Add(hdr.Mnemonic.ToUpperInvariant(), hdr);
                return;
            }

            var ops = this.configs.architecture.GetOperationsFromInstruction(str);
            // Assume it's an instruction and if so get all the operations that make up said instruction

            foreach (var op in ops) {

                lines.Add(op); // Collate it into the assembly queue
                Console.WriteLine(op.ToString());

                if (op.TryGetSymbols(out var symbol))
                {
                    operationSymbols.AddRange(symbol);
                }

                position += (op.operationType.LengthOverride ?? this.configs.architecture.wordLength); // Advance our position by the amount of instructions, which should be one word long each
            }
        }

        internal virtual async Task FirstPass()
        {
            var next = configs.input.ReadLine();
            //var Imm = (IMM)configs.architecture.registers["IMM"];
            while (next != null)
            {
                Console.WriteLine(next);
                // For each line we collect, strip it of trash (comments, padding, etc)
                next = StripTrash(next);

                // Then if it still has contents try to parse it.
                if (!ShouldSkipLine(next))
                {
                    ParseLine(next);
                }

                next = configs.input.ReadLine();
            }
            FirstPassComplete = true;
        }

        internal virtual async Task SecondPass()
        {
            foreach (var op in operationSymbols) {
                var symbolValue = documentSymbols[op.GetLabel()];
                op.ResolveSymbol(symbolValue.Address, symbolValue.GetValue());
                Console.WriteLine(op);
            }

            foreach (var line in lines)
            {
                if(line.GetType().IsAssignableTo(typeof(Operation)))
                {
                    var op = (Operation)line;
                    if (op.hasSymbols)
                    {
                        while(op.UnresolvedSymbols > 0)
                        {
                            if(FirstPassComplete)
                            {
                                throw new UndefinedSymbolException(op);
                            }

                            await Task.Yield();
                        }
                    }

                    intermediate.Write((op).GetBytes());
                } else if (line.GetType().IsAssignableTo(typeof(byte[])))
                {
                    intermediate.Write(((byte[])line));
                }
            }

            if(configs.consoleMode)
            {
                Console.WriteLine(Convert.ToHexString(intermediate.ToArray()));
            }

            intermediate.Seek(0, SeekOrigin.Begin);
            intermediate.CopyTo(configs.output);
            configs.output.Flush();
        }

        public async Task Assemble()
        {
            var fPass = FirstPass();

            var sPass = SecondPass();

            await fPass;
            await sPass;

            //configs.output.Write(Encoding.Default.GetBytes("What the fuck 2"));
            configs.input.Dispose();
            configs.output.Dispose();

        }



    }
}
