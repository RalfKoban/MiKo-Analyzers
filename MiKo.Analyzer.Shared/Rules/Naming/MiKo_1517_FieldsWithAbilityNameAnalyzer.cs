using System;
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using MiKoSolutions.Analyzers.Linguistics;

namespace MiKoSolutions.Analyzers.Rules.Naming
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_1517_FieldsWithAbilityNameAnalyzer : NamingAnalyzer
    {
        public const string Id = "MiKo_1517";

        public MiKo_1517_FieldsWithAbilityNameAnalyzer() : base(Id, SymbolKind.Field)
        {
        }

        protected override bool ShallAnalyze(IFieldSymbol symbol, Compilation compilation)
        {
            if (symbol?.Type.IsBoolean() is true)
            {
                var symbolName = GetPartToInspect(symbol.Name);

                return EndsWithAbility(symbolName) && symbolName.HasUpperCaseLettersAbove(1) is false;
            }

            return false;
        }

        protected override IEnumerable<Diagnostic> AnalyzeName(IFieldSymbol symbol, Compilation compilation)
        {
            var name = symbol.Name;
            var prefix = GetFieldPrefix(name);
            var betterName = prefix + AdjectiveFinder.GetAdjectiveForNoun(GetPartToInspect(name, prefix.Length), FirstWordAdjustment.StartLowerCase);

            return new[] { Issue(symbol, betterName, CreateBetterNameProposal(betterName)) };
        }

        private static bool EndsWithAbility(ReadOnlySpan<char> symbolName) => symbolName.Length > 5
                                                                           && symbolName.EndsWith('y')
                                                                           && symbolName.EndsWith("ity")
                                                                           && symbolName.EndsWith("City") is false; // abilities seem to end with 'ity', such as 'Visibility' or 'Creativity'

        private static ReadOnlySpan<char> GetPartToInspect(string name, in int start = 0)
        {
            const string Condition = "Condition";

            return name.EndsWith(Condition, StringComparison.Ordinal)
                   ? name.AsSpan(start, name.Length - start - Condition.Length)
                   : name.AsSpan(start);
        }
    }
}