using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MiKoSolutions.Analyzers.Rules.Naming
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_1002_EventHandlingMethodParametersAnalyzer : NamingAnalyzer
    {
        public const string Id = "MiKo_1002";

        public MiKo_1002_EventHandlingMethodParametersAnalyzer() : base(Id)
        {
        }

        protected override bool ShallAnalyze(IMethodSymbol symbol, Compilation compilation)
        {
            if (symbol is null)
            {
                return false;
            }

            if (symbol.IsEventHandler() || symbol.IsDependencyPropertyEventHandler())
            {
                return true;
            }

            return false;
        }

        protected override bool ShallAnalyzeLocalFunctions(IMethodSymbol symbol, Compilation compilation)
        {
            if (symbol is null)
            {
                return false;
            }

            if (symbol.IsEventHandler() || symbol.IsDependencyPropertyEventHandler())
            {
                // do not analyze when nested as the method itself already shall have 'sender' and 'e'
                return false;
            }

            return true;
        }

        protected override bool ShallAnalyzeLocalFunction(IMethodSymbol symbol, Compilation compilation)
        {
            if (symbol is null)
            {
                return false;
            }

            if (symbol.IsEventHandler() || symbol.IsDependencyPropertyEventHandler())
            {
                return true;
            }

            return false;
        }

        protected override IEnumerable<Diagnostic> AnalyzeName(IMethodSymbol symbol, Compilation compilation)
        {
            const string Parameter1 = "sender";
            var parameters = symbol.Parameters;
            var sender = parameters[0];

            if (sender.Name != Parameter1)
            {
                yield return Issue(sender, Parameter1, CreateBetterNameProposal(Parameter1));
            }

            const string Parameter2 = "e";
            var e = parameters[1];

            if (e.Name != Parameter2)
            {
                yield return Issue(e, Parameter2, CreateBetterNameProposal(Parameter2));
            }
        }
    }
}