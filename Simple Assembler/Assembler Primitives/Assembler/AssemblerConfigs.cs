using Simple_Assembler.Assembler_Primitives;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Assembler
{
    public sealed record AssemblerConfigs
    {
        public required TextWriter output {  get; init; }
        public required TextReader input {  get; init; }

        public required CPU architecture { get; init; }
    }
}
