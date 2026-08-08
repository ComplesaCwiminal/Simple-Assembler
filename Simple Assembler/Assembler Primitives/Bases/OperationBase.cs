using Simple_Assembler.Assembler_Primitives.Basic;
using Simple_Assembler.Assembler_Primitives.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Assembler_Primitives
{
    public record OperationBase() : IOperation
    {
        public string Mnemonic { get; init; } = "null";

        public string[] Aliases { get; init; } = Array.Empty<string>();

        public ByteConvertible<object> Address { get; init; }
        public ValidOperations[] Operands { get; init; } = Array.Empty<ValidOperations>();
        public int?[] OutputMapping { get; init; } = Array.Empty<int?>();

        public bool IsSymbol { get; private init; } = true;

        public uint? LengthOverride { get; init; } = null;

        public OperationBase(params ValidOperations?[] registers) : this()
        {
            var a = 0;
            List<ValidOperations> ops = new List<ValidOperations>();
            OutputMapping = new int?[registers.Length];

            foreach (var i in registers)
            {
                if(i != null)
                {
                    // Default isn't even needed. It can't be null. Compiler said so tho lmao
                    ops.Add(i ?? default);
                    OutputMapping[a] = ops.Count - 1;
                } else
                {
                    OutputMapping[a] = null;
                }
                a++;
            }

            Operands = ops.ToArray();
        }

        public virtual byte[] Emit(IValue[] values, CPU runner)
        {
            var len = LengthOverride ?? runner.wordLength;

            List<byte> outputs = new List<byte>();
            byte[]? immBytes = null;

            if (!ValidateRegisters(values))
            {
                throw new InvalidRegisterUsageException();
            }

            // Add the opcode
            outputs.AddRange(Address.ConvertToBytes(runner.opcodeLength / 8));

            for (var i = 0; i < OutputMapping.Length; i++)
            {
                if (OutputMapping[i] == null)
                {
                    for (var i2 = 0; i2 < runner.operandsLength / 8; i2++)
                    {
                        outputs.Add(0x0); // Add an empty byte because it means it's been skipped.
                    }
                }
                else
                {

                    var value = values[OutputMapping[i].GetValueOrDefault()];

                    if (value.GetType().IsAssignableTo(typeof(Symbol)))
                    {
                        //var symbol = (Symbol)value;
                        IMM imm = (runner.registers["IMM"] as IMM) with { };
                        imm.SetValue(((Symbol)value).GetValue(true));
                        value = imm;
                    }

                    if (value.HasValue)
                    {
                        if (value.GetType().IsAssignableTo(typeof(IMM)))
                        {
                            // The IMM shouldn't appear twice.
                            if (immBytes != null)
                            {
                                throw new ImmDuplicatesException((IMM)value);
                            }
                            immBytes = ((IMM)value).value.ConvertToBytes(runner.immLength);
                        }
                    }

                    outputs.AddRange(value.Address.ConvertToBytes(runner.operandsLength / 8));
                }
            }

            // Add padding :)
            while (outputs.Count < len - runner.immLength)
            {
                outputs.Add(0);
            }

            // Add the Imm or default it
            outputs.AddRange(immBytes ?? new byte[runner.immLength]);

            if(outputs.Count > len)
            {
                throw new AssemblerOperationException("Resulting assembly is longer than expected!", this, values);
            }

            // Convert it into an array as it's not really flexible past this point.
            return outputs.ToArray();
        }

        public bool ValidateRegisters(IValue[] operands)
        {
            if (operands.Length < this.Operands.Length)
            {
                return false;
            }

            for (int i = 0; i < this.Operands.Length; i++)
            {
                if (!operands[i].IsUsageValid(this, operands)) { 
                    return false; 
                }
                // Make sure the register supports the required operations
                if ((operands[i].ValidOperations & this.Operands[i]) != this.Operands[i])
                {
                    throw new InvalidRegisterUsageException($"Operation needs this operand to have {((~(operands[i].ValidOperations & this.Operands[i])) & this.Operands[i]).ToString()} permissions!", operands[i]);
                }
            }

            return true;
        }

        public override string ToString()
        {
            return $"Operation: {Mnemonic} - address: {Address.ToString()} ";
        }

        // Basic operations do not need any init
        public virtual void Init(CPU runner)
        {

        }
    }
}
