using Simple_Assembler.Assembler_Primitives.Exceptions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Simple_Assembler.Assembler_Primitives
{

    // A simple lookup for checking where to look for an operand type
    public enum PredefinedOperandTypes
    {
        IMM,
        OP,
        REG,
    }

    public class CPU
    {
        public readonly string Name;
        
        public readonly IReadOnlyDictionary<string, RegisterBase> registers; // The registers inside the CPU, used to make sure nothing is invalid
        public readonly IReadOnlyDictionary<string, IOperation> operations; // The operations the CPU supports, used to- actually. look up one line ^

        public readonly uint wordLength; // The length in bytes of each 'word', or instruction.

        public readonly uint operands; // The amount of operands usable at once. Usually 2, but for the EIPE it's 3
        public readonly uint immLength; // The length of the IMM in bytes.

        // These are normally calculated for you, based off of the the amount of operands and the length of your IMM.

        public readonly uint opcodeLength; // The length of the opcode in BITS.
        public readonly uint operandsLength; // The length of the opcode in BITS.


        public readonly bool supportsInitializers; // If it needs programs to start with . directives, like .global, or .start

        private InstructionEncoder instEncoder;
        public readonly string backendInfo;
        private CPU()
        {
            instEncoder = new InstructionEncoder(this);
        }

        internal CPU(CpuBuilder builder) : this()
        {
            this.Name = builder.Name;

            this.registers = builder.registers;
            this.operations = builder.operations;

            this.wordLength = builder.wordLength;

            this.operands = builder.operands;
            this.immLength = builder.immLength;

            this.operandsLength = builder.operandsLength;
            this.opcodeLength = builder.opcodeLength;

            this.backendInfo = string.Format(builder.backendInfoTemplate, this.Name);
        }

        public byte[] GetInstructionBytes(string instruction)
        {
            List<byte> bytesToReturn = new();
            foreach(var operation in GetOperationsFromInstruction(instruction))
            {
                bytesToReturn.AddRange(operation.GetBytes());
            }

            return bytesToReturn.ToArray();
        }

        public string GetInstructionHexString(string instruction)
        {
            return Convert.ToHexString(GetInstructionBytes(instruction));
        }

        public string GetInstructionBase64String(string instruction)
        {
            return Convert.ToBase64String(GetInstructionBytes(instruction));
        }

        public Operation[] GetOperationsFromBase(IOperation op, params string[] instPortions)
        {
            var values = instEncoder.getOperandRegisters(out _, instPortions);

            return GetOperationsFromBase(op, values);
        }
        public Operation[] GetOperationsFromBase(IOperation op, IValue[] values)
        {
            Operation[] operations;

            if (op.GetType().IsSubclassOf(typeof(SymbolicOperation)))
            {
                SymbolicOperation symOp = (SymbolicOperation)op;
                operations = symOp.GetSteps(instEncoder, values);
            }
            else
            {
                operations = new Operation[1] { instEncoder.GetOperation(op, values) };
            }

            return operations;
        }
        public Operation[] GetOperationsFromInstruction(string instruction)
        {
            var instPortions = instruction.Split(' ');

            // An instruction can't be empty.
            if (instPortions.Length == 0)
            {
                throw new InvalidInstructionException();
            }

            string operation = instPortions[0];

            if (operations.TryGetValue(operation, out var op))
            {
                if (op.Operands.Length > instPortions.Length - 1) { throw new InsufficientOperandsException(); }

                return GetOperationsFromBase(op, instPortions.Skip(1).ToArray());
            }
            throw new InvalidInstructionException($"Unknown Mnemonic, {instPortions[0]}", instruction);
        }

        public ByteConvertible<object> GetSymbolValue(string[] symbolBody)
        {
            List<object> result = new List<object>();
            foreach (var symbol in symbolBody)
            {
                if (instEncoder.TryParseSymbol(symbol, out var value))
                {
                    result.Add(value.Value.ConvertToType());
                }
                else
                {
                    throw new UnknownOperandValueException();
                }
            }

            return new ByteConvertible<object>(result);
        }

        public override string ToString()
        {
            var operationsString = string.Empty;
            foreach(var op in operations)
            {
                operationsString += $"{(operationsString == string.Empty ? "" : "\n")}    + {op.Key}: {op.Value.ToString()}";
            }

            var registersString = string.Empty;
            foreach (var reg in registers)
            {
                registersString += $"{(registersString == string.Empty ? "" : "\n")}    + {reg.Key}: {reg.Value.ToString()}";
            }

            return $"{backendInfo}:" + "\n" +
                $"Properties: " + "\n" + 
                $" + Word length: {this.wordLength} bytes" + "\n" +
                $" + IMM length: {this.immLength} bytes" + "\n" +
                $" + Opcode length: {this.opcodeLength} bits" + "\n" +
                $" + Operands length: {this.operandsLength} bits" + "\n" +
                $" + Supported Operations: {this.operations.Count}" + "\n" +
                $"{operationsString}" + "\n" +
                $" + Supported Registers: {this.registers.Count}" + "\n" +
                $"{registersString}";
        }


    }
    // A CPU contains too much to be realistically built in a constructor, so, here!
    public class CpuBuilder
    {
        internal string Name = "NULL";

        internal readonly Dictionary<string, RegisterBase> registers = new();
        internal readonly Dictionary<string, IOperation> operations = new();

        private int operationsNum = 0;
        public uint wordLength = 5; // 5 bytes; 8 bit opcode, 2 8 bit operands, and 16 bit imm

        public uint operands = 2; 
        public uint immLength = 2; // 16 bits

        public uint opcodeLength = 0;
        public uint operandsLength = 0;

        public bool supportsInitializers = true;

        public string backendInfoTemplate = $"{{0}} backend {new DateTime(2026, 8, 8).ToShortDateString()}(c) by CompleCwaft";

        private CpuBuilder() {

        } // Require the use of the new method

        /// <summary>
        /// Creates a new CPU Builder with no initial configuration
        /// </summary>
        /// <returns>A CPU Builder representing the CPU architecture you're defining</returns>
        public static CpuBuilder New()
        {
            return new CpuBuilder();
        }

        /// <summary>
        /// Creates a new CPU Builder, and initializes it with a name
        /// </summary>
        /// <param name="name">The name of this CPU architecture</param>
        /// <returns>A CPU Builder representing the CPU architecture you're defining</returns>
        public static CpuBuilder New(string name)
        {
            var builder = New().SetName(name);

            return builder;
        }

        /// <summary>
        /// Adds a group of registers to the CPU Builder, and populates their Aliases
        /// </summary>
        /// <param name="registers">A set of registers inside of the CPU</param>
        /// <returns>The Cpu builder instance for chaining</returns>
        public CpuBuilder AddRegisters(RegisterBase[] registers)
        {
            foreach (var reg in registers)
            {
                AddRegister(reg);
            }

            return this;
        }

        /// <summary>
        /// Adds a register to the CPU Builder, and populates it's Aliases
        /// </summary>
        /// <param name="register">A register inside of the CPU</param>
        /// <returns>The Cpu builder instance for chaining</returns>
        public CpuBuilder AddRegister(RegisterBase register)
        {

            this.registers.Add(register.Mnemonic, register);
            if (register.Aliases != null) {
                foreach (var alias in register.Aliases)
                {

                    this.registers.Add(alias, register);
                }
            }
            return this;
        }

        /// <summary>
        /// Removes a register from the CPU Builder, and removes it's Aliases
        /// </summary>
        /// <param name="registerName">The name or an alias of a register registered within the CPU</param>
        /// <returns>The Cpu builder instance for chaining</returns>
        public CpuBuilder RemoveRegister(string registerName)
        {
            var operation = this.registers[registerName];
            registers.Remove(registerName);

            if (operation.Aliases != null)
            {
                foreach (var alias in operation.Aliases)
                {
                    this.registers.Remove(alias);
                }
            }

            return this;
        }

        /// <summary>
        /// Adds a group of operations to the CPU Builder, and populates their Aliases
        /// </summary>
        /// <param name="operations">A set of operations inside of the CPU</param>
        /// <returns>The Cpu builder instance for chaining</returns>
        public CpuBuilder AddOperations(OperationBase[] operations)
        {
            foreach (var op in operations) {
                AddOperation(op);
            }

            return this;
        }

        /// <summary>
        /// Adds a operation to the CPU Builder, and populates it's Aliases
        /// </summary>
        /// <param name="operation">An operation inside of the CPU</param>
        /// <returns>The Cpu builder instance for chaining</returns>
        public CpuBuilder AddOperation(OperationBase operation)
        {
            this.operationsNum++;

            this.operations.Add(operation.Mnemonic, operation);
            foreach(var alias in operation.Aliases)
            {

                this.operations.Add(alias, operation);
            }

            return this;
        }

        /// <summary>
        /// Adds an operation to the CPU Builder, as defined by its name, its address, and the registers (and their restrictions) it takes
        /// </summary>
        /// <param name="operationName">The name/Mnemonic of the operation</param>
        /// <param name="address">The opcode that the operation is mapped to</param>
        /// <param name="validOps">The set of operand inputs this operation takes defined by the types that are valid to input</param>
        /// <returns></returns>
        public CpuBuilder AddOperation(string operationName, byte address, params ValidOperations?[] validOps)
        {
            return AddOperation(new OperationBase(validOps) { Mnemonic = operationName, Address = address});
        }

        /// <summary>
        /// Adds an operation to the CPU Builder, as defined by its name and the registers (and their restrictions) it takes
        /// Automatically sets it's address to one higher than the last
        /// </summary>
        /// <param name="operationName"></param>
        /// <param name="validOps"></param>
        /// <returns>The Cpu builder instance for chaining</returns>
        public CpuBuilder AddOperation(string operationName, params ValidOperations?[] validOps)
        {
            return AddOperation(operationName, (byte)(this.operationsNum + 1), validOps);
        }

        /// <summary>
        /// Removes a register from the CPU Builder, and removes it's Aliases
        /// </summary>
        /// <param name="registerName">The name or an alias of a register registered within the CPU</param>
        /// <returns>The Cpu builder instance for chaining</returns>
        public CpuBuilder RemoveOperation(string operationName)
        {
            var operation = this.operations[operationName];
            operations.Remove(operationName);

            foreach(var alias in operation.Aliases)
            {
                this.operations.Remove(alias);
            }

            this.operationsNum--;
            return this;
        }

        /// <summary>
        /// Sets the Name of CPU/Architecture this object defines. Technically cosmetic
        /// </summary>
        /// <param name="name">The name of the CPU</param>
        /// <returns>The Cpu builder instance for chaining</returns>
        public CpuBuilder SetName(string name)
        {
            this.Name = name;
            return this;
        }

        // Used to automatically spread bit remainder across 
        private uint GetUnallocatedBits()
        {
            var unallocated = wordLength * 8; // Word length is measured in bytes
            unallocated -= immLength * 8; // Imm, too
            unallocated -= opcodeLength + (operandsLength * operands); // The opcode is not for some reason

            return unallocated;
        }

        private uint GetUnfilledFields()
        {
            uint unfilled = 0;

            unfilled += (uint)(opcodeLength == 0 ? 1 : 0);
            unfilled += (uint)(operandsLength == 0 ? operands : 0);

            return unfilled;
        }

        private void PopulateRemainingFields()
        {
            var unfilled = GetUnfilledFields();
            var divisor = unfilled;
            divisor = divisor == 0 ? 1 : divisor;

            uint size = GetUnallocatedBits() / divisor;

            // What. Math says this should work and I nuked float imprecision
            if (unfilled != 0 && (GetUnallocatedBits() % 8) != 0)
            {
                throw new AssemblerException("Remaining allocation is not byte aligned!");
            }

            // I dunno.. just in case ig.
            if (operands > 0)
            {
                operandsLength = operandsLength == 0 ? size : operandsLength;
            }

            opcodeLength = (opcodeLength == 0 ? size : operands);

        }

        // Set that fucker in stone. No more changes allowed!
        public CPU Build()
        {
            PopulateRemainingFields();
            return new CPU(this);
        }
    }
}
