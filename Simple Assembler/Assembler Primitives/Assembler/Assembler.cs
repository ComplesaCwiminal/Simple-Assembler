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
        public uint bytePosition { get; private set; } = 0;
        private int linePosition { get; set; } = 0;
        private int inLinePosition { get; set; } = 0;
        private string currentLine { get; set; } = string.Empty;

        private bool FirstPassComplete = false;
        private bool SeenFirstOp = false;
        private bool InsertedJump = false;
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

                str = str.Trim();

                return str;
            }
        }
        private bool ShouldSkipLine(string str)
        {
            return str.Trim().Length == 0;
        }
        private void InsertJumpToStart()
        {
            if(!SeenFirstOp && !InsertedJump && this.configs.architecture.operations.ContainsKey("BRA"))
            {
                InsertedJump = true;
                var jmpOp = this.configs.architecture.operations["BRA"];
                var operation = this.configs.architecture.GetOperationsFromBase(jmpOp, new IValue[1] { new Header() });

                foreach (var op in operation.Reverse())
                {
                    lines.Insert(0, op);
                }
                bytePosition += (jmpOp.LengthOverride ?? this.configs.architecture.wordLength);
            }
        }

        private void ParseLine(string str)
        {

            // Various special line types

            // Labels cannot contain spaces

            if(str.StartsWith('.'))
            {
                InsertJumpToStart();

                var chunks = str.Split(' ');
                var sym = new Symbol() { Mnemonic = chunks[0].Substring(1) };

                var raw = string.Join(' ', chunks.Skip(1));
                List<string> portions = new();
                if (raw.Contains('\"'))
                {
                    bool align = raw.StartsWith("\"");
                    foreach (var item in raw.Split('\"'))
                    {
                        if (!align)
                        {
                            portions.Add("\"" + item + "\"");
                        }
                        else
                        {
                            portions.AddRange(item.Split(','));
                        }

                        align = !align;
                    }
                } else
                {
                    portions.AddRange(raw.Split(','));
                }

                var symVal = configs.architecture.GetSymbolValue(portions.ToArray());

                sym.ResolveSymbol(bytePosition, symVal); // It'd be directly after the last written data

                var bytes = symVal.ConvertToBytes(1);

                lines.Add(bytes);
                bytePosition += (uint)bytes.Length;

                // Assume its a symbol.
                documentSymbols.Add(sym.Mnemonic.ToUpperInvariant(), sym);
                return;
            }
            else if (str.EndsWith(':') && !str.Contains(' '))
            {
                var hdr = new Header() { Mnemonic = str.Substring(0, str.Length - 1) };
                hdr.ResolveSymbol(bytePosition);

                // Assume its a function header.
                documentSymbols.Add(hdr.Mnemonic.ToUpperInvariant(), hdr);
                return;
            }

            if(InsertedJump && !SeenFirstOp) 
            {
                if(((Operation)(lines[0])).TryGetSymbols(out var symbols))
                {
                    symbols[0].ResolveHeader(bytePosition);
                } else
                {
                    throw new AssemblerException("Illegal state!", (Operation)lines[0]);
                }
            }
            SeenFirstOp = true;

            var ops = this.configs.architecture.GetOperationsFromInstruction(str);
            // Assume it's an instruction and so get all the operations that make up said instruction

            foreach (var op in ops) {

                bytePosition += (op.operationType.LengthOverride ?? this.configs.architecture.wordLength); // Advance our position by the amount of instructions, which should be one word long each

                lines.Add(op); // Collate it into the assembly queue

                //Console.WriteLine(op.ToString());
                //Console.WriteLine(bytePosition);

                if (op.TryGetSymbols(out var symbol))
                {
                    operationSymbols.AddRange(symbol);
                }
            }
        }

        internal virtual async Task FirstPass()
        {
            inLinePosition = 0;
            var next = configs.input.ReadLine();
            //var Imm = (IMM)configs.architecture.registers["IMM"];
            while (next != null)
            {
                currentLine = next;

                //Console.WriteLine(next);
                // For each line we collect, strip it of trash (comments, padding, etc)
                next = StripTrash(next);

                // Then if it still has contents try to parse it.
                if (!ShouldSkipLine(next))
                {
                    ParseLine(next);
                }

                next = configs.input.ReadLine();
                inLinePosition++;
            }
            FirstPassComplete = true;
        }

        internal virtual async Task SecondPass()
        {
            foreach (var op in operationSymbols) {
                while(!documentSymbols.ContainsKey(op.GetLabel()))
                {
                    if(FirstPassComplete)
                    {
                        throw new UndefinedSymbolException(op);
                    }
                    await Task.Yield();
                }

                var symbolValue = documentSymbols[op.GetLabel()];

                op.ResolveSymbol(symbolValue.Address, symbolValue.GetValue());
                //Console.WriteLine(op);
            }

            linePosition = 0;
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
                if (linePosition + 1 < lines.Count)
                {
                    linePosition++;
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

            try
            {
                await fPass;
                await sPass;

                Console.WriteLine("Sucessfully finished assembling!");
            }
            catch (AssemblerException e)
            {
                if (fPass.IsFaulted)
                {
                    Console.WriteLine($"Assembler Error! Line: {currentLine} asm:{inLinePosition} threw: {e.ToString()}");
                }
                else
                {
                    Console.WriteLine($"Assembler Error! Operation: {((Operation)lines[(linePosition)])} \n at Line {linePosition} threw: {e.ToString()}");
                }
            }
            finally
            {
                configs.input.Dispose();
                configs.output.Dispose();
            }
        }



    }
}
