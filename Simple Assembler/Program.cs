using Simple_Assembler.Assembler_Primitives;
using Simple_Assembler.Assembler_Primitives.Basic;
using Simple_Assembler.Defined_CPUs;

namespace Simple_Assembler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var a = new EIPE().definedCPU;

            Console.WriteLine(a);
            Console.WriteLine(a.GetInstructionHexString("ADD R1 R2 R1"));
            Console.WriteLine(a.GetInstructionHexString("SUB R1 R2 R1"));
            Console.WriteLine(a.GetInstructionHexString("SBB Unknown #0xFFBB R1"));
            
            Console.WriteLine("Hello, World!");
        }
    }
}
