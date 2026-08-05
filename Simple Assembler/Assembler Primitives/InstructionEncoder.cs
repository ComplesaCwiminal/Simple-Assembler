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
            return GetOperation(operation, getOperandRegisters(operands));
        }
        public Operation GetOperation(IOperation operation, params IValue[] operands)
        {
            var op = new Operation(runner, operation, operands);

            return op;
        }

        public virtual bool TryParseIMM(string val, [NotNullWhen(true)] out IMM? imm)
        {
            // Get the IMM base
            imm = (IMM)runner.registers["IMM"];

            var toParse = string.Empty;
            if (val.StartsWith('#'))
            {
                toParse = new string(val.Skip(1).ToArray()); // Remove the '#' and we'll try parsing.
            } else
            {
                toParse = val;
            }

            // If it's a hexadecimal string then convert it.
            if (toParse.Length > 2)
            {
                // Try and parse it as binary, hex, or octal
                if (toParse.StartsWith("0x")) {
                    imm.SetValue(Convert.ToUInt16(new string(toParse.Skip(2).ToArray()), 16));
                    return true;
                } else if(toParse.StartsWith("0b"))
                {
                    imm.SetValue(Convert.ToUInt16(new string(toParse.Skip(2).ToArray()), 2));
                    return true;
                }
                else if (toParse.StartsWith("0o"))
                {
                    imm.SetValue(Convert.ToUInt16(new string(toParse.Skip(2).ToArray()), 8));
                    return true;
                }
            }
            
            if (ushort.TryParse(toParse, out var res))
            {
                if (res > (2 ^ (runner.immLength * 8)))
                {
                    imm = null;
                    return false;
                    //throw new InvalidRegisterUsageException("Supplied operand is too big for this CPU!");
                }

                imm.SetValue(res);
                return true;
            }
            else
            {
                if (toParse.Length <= runner.immLength)
                {
                    imm.SetValue(new byte[2] { (byte)(toParse.Length > 0 ? toParse[0] : '\x0000'), (byte)(toParse.Length > 1 ? toParse[1] : '\x0000') });
                    return true;
                }
                else
                {
                    imm = null;
                    return false;
                    //throw new InvalidRegisterUsageException("Supplied operand is too big for this CPU!");
                }
            }
        }


        public virtual IValue[] getOperandRegisters(params string[] operands)
        {
            var operandRegisters = new IValue[operands.Length];
            // Turn the mnemonics from the instruction into their actual registers.
            for (int i = 0; i < operands.Length; i++)
            {
                // Just try and get the value from the register list
                if (runner.registers.TryGetValue(operands[i], out var reg))
                {
                    operandRegisters[i] = reg;
                }
                else
                {
                    if (TryParseIMM(operands[i], out var Imm))
                    {
                        operandRegisters[i] = Imm; // 'possible null reference' NO THE FUCK IT'S NOT. penis
                                                    // Yeah yeah I fixed it, okay. All you needed was to put in the attribute, idiot.
                    }
                    else
                    {
                        // In this case the mnemonic is the symbols label. It'll need later combthrough to be resolved, though.
                        operandRegisters[i] = new Symbol() { Mnemonic = operands[i]};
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
