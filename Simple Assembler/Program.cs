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

            //Console.WriteLine(cpu.GetInstructionHexString("ADD R1 R2 R1"));
            //Console.WriteLine(cpu.GetInstructionHexString("SUB R1 R2 R1"));

            var str1 = $"{(args.Length >= 1 ? args[0] : "input")}";
            var str2 = $"{(args.Length >= 2 ? args[1] : "output")}";
            str1 = $"{(str1.Contains('.') ? str1 : $"{str1}.eipe")}";
            str2 = $"{(str2.Contains('.') ? str2 : $"{str2}.a")}";

            var conf = new AssemblerConfigs() { architecture = cpu, output = File.Create(str2), input = File.OpenText(str1) };

#if DEBUG
            conf = AssemblerConfigs.GetConsoleConfig(conf);
#endif

            Console.WriteLine(conf.architecture.backendInfo);

            Assembler a = new Assembler(conf);

            a.Assemble().GetAwaiter().GetResult();
        }
    }
}
