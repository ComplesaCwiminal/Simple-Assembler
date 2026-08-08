using Simple_Assembler.Assembler_Primitives.Basic;
using Simple_Assembler.Assembler_Primitives.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{
    public class InstructionEncoder
    {
        private CPU runner;
        public Operation GetOperationFromWord(string instruction)
        {
            return GetOperationFromWord(instruction.Split(' '));
        }

        public Operation GetOperationFromWord(params string[] portions)
        {
            return GetOperationFromWord(portions[0], portions.Skip(1).ToArray());
        }
        public Operation GetOperationFromWord(string mnemonic, params string[] operands)
        {
            return GetOperation(runner.operations[mnemonic], operands);
        }

        public Operation GetOperation(IOperation operation, params string[] operands)
        {
            var vals = getOperandRegisters(out var hasSymbols, operands);
            return GetOperation(operation, hasSymbols, vals);
        }

        public Operation GetOperation(IOperation operation, params IValue[] operands)
        {
            var hasSymbols = false;
            foreach (var v in operands)
            {
                if (v.IsSymbol)
                {
                    hasSymbols = true;
                }
            }

            return GetOperation(operation, hasSymbols, operands);
        }

        public Operation GetOperation(IOperation operation, bool hasSymbols, params IValue[] operands)
        {

            var op = new Operation(runner, operation, operands, hasSymbols);

            return op;
        }

        public virtual bool TryParseSymbol(string val, [NotNullWhen(true)] out ByteConvertible<object>? bytes)
        {
            val = val.Trim();

            var toParse = string.Empty;
            if (val.StartsWith('#'))
            {
                toParse = new string(val.Skip(1).ToArray()); // Remove the '#' and we'll try parsing.
            }
            else
            {
                toParse = val;
            }

            // If it's a hexadecimal string then convert it.
            if (toParse.Length > 2)
            {
                
                // More cases may be added later
                switch (toParse[0])
                {
                    case '\'': // A char literal must start and end with '' and only be one character in the middle.. duh lmao
                        if ((toParse.EndsWith("\'")))
                        {
                            try
                            {
                                bytes = Convert.ToChar(toParse[1..(toParse.Length - 1)]);
                                return true;
                            }
                            catch
                            {
                                throw new InvalidRegisterUsageException("Cannot define a char literal made of multiple chars");
                            }
                        } else
                        {
                            throw new InvalidRegisterUsageException("Cannot use special character (\') in this context!");
                        }
                    case '\"':
                        if ((toParse.EndsWith("\"")))
                        {
                            bytes = new ByteConvertible<object>(toParse[1..^1]);
                            return true;
                        }
                        else
                        {
                            throw new InvalidRegisterUsageException("Cannot use special character (\") in this context!");
                        }
                        break;
                }

                var value = new string(toParse.Skip(2).ToArray());

                switch (toParse[0..2].ToLowerInvariant())
                {
                    case "0x":
                        bytes = (Convert.ToUInt16(value, 16));
                        return true;
                    case "0b":
                        bytes = (Convert.ToUInt16(value, 2));
                        return true;
                    case "0o":
                        bytes = (Convert.ToUInt16(value, 8));
                        return true;
                }
            }
            if (ushort.TryParse(toParse, out var res))
            {
                if (res > (2 ^ (runner.immLength * 8)))
                {
                    bytes = null;
                    return false;
                    //throw new InvalidRegisterUsageException("Supplied operand is too big for this CPU!");
                }
                bytes = res;

                return true;
            }
            else
            {
                if (toParse.Length <= runner.immLength)
                {
                    bytes = (new byte[2] { (byte)(toParse.Length > 0 ? toParse[0] : '\x0000'), (byte)(toParse.Length > 1 ? toParse[1] : '\x0000') });
                    return true;
                }
                else
                {
                    bytes = null;
                    return false;
                    //throw new InvalidRegisterUsageException("Supplied operand is too big for this CPU!");
                }
            }
        }
        public virtual bool TryParseIMM(string val, [NotNullWhen(true)] out IMM? imm)
        {
            if(TryParseSymbol(val, out var bytes)) {
                // Get the IMM base
                imm = (IMM)runner.registers["IMM"] with { };

                imm.SetValue(bytes.Value);
                return true;
            }
            imm = null;
            return false;
        }

        private (char, int) getStringLiteralType(string operand)
        {
            if (operand.Contains('\''))
            {
                return ('\'', operand.IndexOf('\''));
            }
            else if (operand.Contains('\"'))
            {
                return ('\"', operand.IndexOf('\"'));
            }
            throw new ArgumentException();
        }

        public virtual IValue[] getOperandRegisters(out bool hasSymbols, params string[] operands)
        {
            char? literalType = null;
            string? literalValue = null;
            Range? literalRange = null;

            for (int o = 0; o < operands.Length; o++)
            {
                if (literalType == null)
                {
                    if (operands[o].Contains('\'') || operands[o].Contains('\"'))
                    {
                        var cnt = operands[o].Count('\'');
                        if (cnt > 1 && cnt != 2) { throw new ArgumentException(); }

                        // The next step can handle these types of literals just fine.
                        if (operands[o].Count('\'') > 1 || operands[o].Count('\"') > 1)
                        {
                            break;
                        }

                        (var type, var idx) = getStringLiteralType(operands[o]);
                        literalType = type;
                        literalValue = operands[o].Substring(idx) + " ";
                        literalRange = new Range(o, o);
                    }
                } else
                {
                    if(operands[o].Contains(literalType.Value))
                    {
                        literalRange = new Range(literalRange.Value.Start, o);
                        literalValue += operands[o][0..(operands[o].IndexOf(literalType.Value) + 1)];
                        literalType = null;
                        break;
                    }

                    literalValue += operands[o];
                }
            }

            if(literalValue != null)
            {
                if (literalType == null)
                {
                    var ops = new List<string>();

                    if (literalRange.Value.Start.Value > 0)
                    {
                        ops.AddRange(operands[0..literalRange.Value.Start]);
                    }
                    ops.Add(literalValue);
                    if (literalRange.Value.End.Value < operands.Length - 1)
                    {
                        ops.AddRange(operands[(literalRange.Value.End.Value + 1)..^0]);
                    }
                    operands = ops.ToArray();
                }
                else
                {
                    throw new ArgumentException();
                }
            }


            hasSymbols = false;
            var operandRegisters = new IValue[operands.Length];
            // Turn the mnemonics from the instruction into their actual registers.
            for (int i = 0; i < operands.Length; i++)
            {
                // Just try and get the value from the register list
                if (runner.registers.TryGetValue(operands[i].ToUpperInvariant(), out var reg))
                {
                    operandRegisters[i] = reg with { HasValue = false };
                }
                else
                {
                    if (TryParseIMM(operands[i], out var Imm))
                    {
                        operandRegisters[i] = Imm with { HasValue = true }; // 'possible null reference' NO THE FUCK IT'S NOT. penis
                                                    // Yeah yeah I fixed it, okay. All you needed was to put in the attribute, idiot.
                    }
                    else
                    {
                        hasSymbols = true;
                        // In this case the mnemonic is the symbols label. It'll need later combthrough to be resolved, though.
                        operandRegisters[i] = new Symbol() { Mnemonic = operands[i].ToUpperInvariant() };
                    }
                }
            }

            return operandRegisters;
        }

        public InstructionEncoder(CPU runner)
        {
            this.runner = runner;
        }
    }
}
