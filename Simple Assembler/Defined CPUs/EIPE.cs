using Simple_Assembler.Assembler_Primitives;
using Simple_Assembler.Assembler_Primitives.Basic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler.Defined_CPUs
{
    class EIPE : CPU_definition
    {
        public static readonly EIPE Instance = new EIPE();
        static EIPE() 
        {
            Instance = new EIPE();
        }

        private EIPE() : base() { }
        internal override CPU Init()
        {
            var builder = CpuBuilder.New("EIPE-16 GP");

            builder.operands = 3;
            builder.immLength = 2;
            builder.wordLength = 6;
            builder.supportsInitializers = false;

            // Define the registers
            builder
                .AddRegister(new BasicRegister { Address = (byte)0x0, Mnemonic = "R1", ValidOperations = ValidOperations.RW })
                .AddRegister(new BasicRegister { Address = (byte)0x1, Mnemonic = "R2", ValidOperations = ValidOperations.RW })
                .AddRegister(new BasicRegister { Address = (byte)0x2, Mnemonic = "R3", ValidOperations = ValidOperations.RW })
                .AddRegister(new BasicRegister { Address = (byte)0x3, Mnemonic = "R4", ValidOperations = ValidOperations.RW })
                .AddRegister(new BasicRegister { Address = (byte)0x4, Mnemonic = "CR", ValidOperations = ValidOperations.Read })
                .AddRegister(new BasicRegister { Address = (byte)0x5, Mnemonic = "BR", ValidOperations = ValidOperations.RW }) // You know. The branch register is almost identical to the cr so I wonder why I just let it be R/W... ehhh
                .AddRegister(new BasicRegister { Address = (byte)0x6, Mnemonic = "GA", ValidOperations = ValidOperations.RW })
                .AddRegister(new BasicRegister { Address = (byte)0x7, Mnemonic = "P1", ValidOperations = ValidOperations.RW })
                .AddRegister(new BasicRegister { Address = (byte)0x8, Mnemonic = "P2", ValidOperations = ValidOperations.RW })
                .AddRegister(new BasicRegister { Address = (byte)0x9, Mnemonic = "P3", ValidOperations = ValidOperations.RW })
                .AddRegister(new BasicRegister { Address = (byte)0xA, Mnemonic = "P4", ValidOperations = ValidOperations.RW })
                .AddRegister(new BasicRegister { Address = (byte)0xB, Mnemonic = "SS", ValidOperations = ValidOperations.Read })
                .AddRegister(new BasicRegister { Address = (byte)0xE, Mnemonic = "PC", ValidOperations = ValidOperations.Read })
                .AddRegister(new IMM { Address = (byte)0x12, Mnemonic = "IMM", ValidOperations = ValidOperations.Read })
                .AddRegister(new BasicRegister { Address = (byte)0x13, Mnemonic = "VD", Aliases = new string[] { "VOID" }, ValidOperations = ValidOperations.Write });

            // Define the operations
            builder
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x00, Mnemonic = "ADC" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x01, Mnemonic = "ADD" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x02, Mnemonic = "SUB" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x03, Mnemonic = "SBB" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x04, Mnemonic = "MLC" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x05, Mnemonic = "MUL" })
                .AddOperation(new OperationBase() { Address = (byte)0x6, Mnemonic = "UNA", Aliases = new string[] { "NOP" } })
                .AddOperation(new OperationBase(ValidOperations.Read) { Address = (byte)0x07, Mnemonic = "PUS" })
                .AddOperation(new OperationBase(null, null, ValidOperations.Write) { Address = (byte)0x08, Mnemonic = "POP" }) // I misspelled this as poo the first time... uhhh good, or bad omen?
                .AddOperation(new OperationBase(ValidOperations.Read) { Address = (byte)0x09, Mnemonic = "BIS" })
                .AddOperation(new OperationBase(ValidOperations.Read) { Address = (byte)0x0A, Mnemonic = "BIU" })
                .AddOperation(new OperationBase(ValidOperations.Read) { Address = (byte)0x0B, Mnemonic = "BIC" })
                .AddOperation(new OperationBase(ValidOperations.Read) { Address = (byte)0x0C, Mnemonic = "BTF" }) //Ah yes, my favorite instruction..  BTS (ITS NOT BTS GO DIE). I don't apologize.
                .AddOperation(new OperationBase(ValidOperations.Read) { Address = (byte)0x0D, Mnemonic = "BRA" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x0E, Mnemonic = "AND" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x0F, Mnemonic = "NOT" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x10, Mnemonic = "XOR" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read) { Address = (byte)0x11, Mnemonic = "WIM" })
                .AddOperation(new OperationBase(ValidOperations.Read, null, ValidOperations.Write) { Address = (byte)0x12, Mnemonic = "RIM" })
                .AddOperation(new OperationBase(ValidOperations.Read, null, ValidOperations.Write) { Address = (byte)0x13, Mnemonic = "SAR", Aliases = new string[] { "SET", "WRT", "LDR" }})
                .AddOperation(new OperationBase(ValidOperations.Read) { Address = (byte)0x14, Mnemonic = "JSR", Aliases = new string[] { "JMP" }})
                .AddOperation(new OperationBase() { Address = (byte)0x15, Mnemonic = "RET" })
                .AddOperation(new OperationBase() { Address = (byte)0x16, Mnemonic = "HLT", Aliases = new string[] { "STP" }})
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read) { Address = (byte)0x17, Mnemonic = "CMP" }) // This is redundant. Just use void?
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x18, Mnemonic = "SHL" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x19, Mnemonic = "ROL" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x1A, Mnemonic = "SHR" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x1B, Mnemonic = "ROR" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x1C, Mnemonic = "EQU" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x1D, Mnemonic = "GRT" })
                .AddOperation(new OperationBase(ValidOperations.Read, ValidOperations.Read, ValidOperations.Write) { Address = (byte)0x1E, Mnemonic = "LST" });

            return builder.Build();
        }
    }
}
