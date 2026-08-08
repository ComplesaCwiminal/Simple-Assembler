using Simple_Assembler.Assembler_Primitives;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler
{
    public sealed record AssemblerConfigs
    {
        public required Stream output {  get; init; }
        public required TextReader input {  get; init; }

        public required CPU architecture { get; init; }
        public bool consoleMode { get; internal set; } = false;

        public static AssemblerConfigs GetConsoleConfig(CPU cpu, string code)
        {
            return new AssemblerConfigs() { output = new MemoryStream(), input = new StringReader(code), architecture = cpu, consoleMode = true };
        }

        public static AssemblerConfigs GetConsoleConfig(AssemblerConfigs configs)
        {
            return configs with { consoleMode = true };
        }
    }
}
