using System.Collections.Generic;
using System.Linq;
using Mono.Cecil.Cil;

namespace MorePlayers.Core.Rules
{
    /// <summary>Replaces hardcoded limits in a method's code.</summary>
    public sealed class ConstantRewriter
    {
        private readonly PlayerLimit limit;

        public ConstantRewriter(PlayerLimit limit) => this.limit = limit;

        /// <summary>
        /// Applies all of a method's rules together. Everything is located before anything is
        /// changed, so one rule's new value is never mistaken for another rule's constant.
        /// </summary>
        public void Rewrite(IEnumerable<Instruction> code, IEnumerable<ConstantRule> rules)
        {
            var instructions = code.ToList();
            var edits = rules.SelectMany(rule => Locate(instructions, rule).Select(i => (Instruction: i, Value: rule.ValueFor(limit)))).ToList();
            foreach (var (instruction, value) in edits)
            {
                // Changing the instruction in place keeps the jumps that lead to it.
                instruction.OpCode = value is string ? OpCodes.Ldstr : OpCodes.Ldc_I4;
                instruction.Operand = value;
            }
        }

        private static IEnumerable<Instruction> Locate(IReadOnlyList<Instruction> code, ConstantRule rule)
        {
            var loads = code.Where(i => rule.Constant.Equals(ConstantLoadedBy(i))).ToList();
            return loads.Count == rule.Total
                ? loads.Where((_, index) => rule.Replaces(index + 1))
                : throw new GameChangedException($"{rule}: expected {rule.Total} loads of the constant, found {loads.Count}");
        }

        /// <summary>The int or string that an instruction loads, or null.</summary>
        public static object ConstantLoadedBy(Instruction instruction)
        {
            var code = instruction.OpCode.Code;
            if (code >= Code.Ldc_I4_0 && code <= Code.Ldc_I4_8)
            {
                return code - Code.Ldc_I4_0;
            }

            switch (code)
            {
                case Code.Ldc_I4_S: return (int)(sbyte)instruction.Operand;
                case Code.Ldc_I4:
                case Code.Ldstr: return instruction.Operand;
                default: return null;
            }
        }
    }
}
