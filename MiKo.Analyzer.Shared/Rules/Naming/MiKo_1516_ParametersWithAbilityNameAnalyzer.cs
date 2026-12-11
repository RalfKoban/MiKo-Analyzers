using System;
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using MiKoSolutions.Analyzers.Linguistics;

namespace MiKoSolutions.Analyzers.Rules.Naming
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_1516_ParametersWithAbilityNameAnalyzer : NamingAnalyzer
    {
        public const string Id = "MiKo_1516";

        public MiKo_1516_ParametersWithAbilityNameAnalyzer() : base(Id, SymbolKind.Parameter)
        {
        }

        protected override bool ShallAnalyze(IParameterSymbol symbol, Compilation compilation)
        {
            if (symbol?.Type.IsBoolean() is true)
            {
                var symbolName = GetPartToInspect(symbol.Name);

                return EndsWithAbility(symbolName) && symbolName.HasUpperCaseLettersAbove(1) is false;
            }

            return false;
        }

        protected override IEnumerable<Diagnostic> AnalyzeName(IParameterSymbol symbol, Compilation compilation)
        {
            var betterName = AdjectiveFinder.GetAdjectiveForNoun(GetPartToInspect(symbol.Name), FirstWordAdjustment.StartLowerCase);

            return new[] { Issue(symbol, betterName, CreateBetterNameProposal(betterName)) };
        }

        private static bool EndsWithAbility(ReadOnlySpan<char> symbolName) => symbolName.Length > 5
                                                                           && symbolName.EndsWith('y')
                                                                           && symbolName.EndsWith("ity")
                                                                           && symbolName.EndsWith("City") is false; // abilities seem to end with 'ity', such as 'Visibility' or 'Creativity'

        private static ReadOnlySpan<char> GetPartToInspect(string name)
        {
            const string Condition = "Condition";

            return name.EndsWith(Condition, StringComparison.Ordinal)
                   ? name.AsSpan(0, name.Length - Condition.Length)
                   : name.AsSpan();
        }
    }
}