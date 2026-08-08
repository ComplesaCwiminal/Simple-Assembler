using Simple_Assembler.Assembler_Primitives;
using Simple_Assembler.Assembler_Primitives.Basic;
using Simple_Assembler.Assembler_Primitives.Exceptions;
using Simple_Assembler.Defined_CPUs;
using System.Text;

namespace Simple_Assembler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CPU cpu = EIPE.Instance.definedCPU;

            Console.WriteLine(cpu.GetInstructionHexString("ADD R1 R2 R1"));
            Console.WriteLine(cpu.GetInstructionHexString("SUB R1 R2 R1"));

            //var fh = File.Create("text.a");

            var conf = AssemblerConfigs.GetConsoleConfig(new AssemblerConfigs() { architecture = cpu, output = File.Create("text.eipe"), input = File.OpenText("asm.a") });

            Console.WriteLine(conf);

            Assembler a = new Assembler(conf);

            a.Assemble().GetAwaiter().GetResult();

            Console.WriteLine("Hello, World!");
        }
    }
}
