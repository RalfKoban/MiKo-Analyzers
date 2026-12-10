using System;
using System.Collections.Generic;
using System.Windows.Input;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MiKoSolutions.Analyzers.Rules.Naming
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_1010_CommandMethodsAnalyzer : NamingAnalyzer
    {
        public const string Id = "MiKo_1010";

        private static readonly string[] SpecialOnParts = { Constants.Names.On + "Executed", Constants.Names.On + "CanExecute" };
        private static readonly string[] SpecialParts = { "Executed", "CanExecute" };

        private static readonly HashSet<string> ExcludedNames = new HashSet<string>(StringComparer.Ordinal)
                                                                    {
                                                                        nameof(ICommand.CanExecute),
                                                                        nameof(ICommand.CanExecute) + Constants.Core,
                                                                        nameof(ICommand.CanExecute) + Constants.Core + Constants.AsyncSuffix,
                                                                        nameof(ICommand.CanExecute) + Constants.AsyncSuffix,
                                                                        nameof(ICommand.CanExecute) + Constants.AsyncCoreSuffix,
                                                                        nameof(ICommand.Execute),
                                                                        nameof(ICommand.Execute) + Constants.Core,
                                                                        nameof(ICommand.Execute) + Constants.Core + Constants.AsyncSuffix,
                                                                        nameof(ICommand.Execute) + Constants.AsyncSuffix,
                                                                        nameof(ICommand.Execute) + Constants.AsyncCoreSuffix,
                                                                        nameof(ICommand.CanExecuteChanged),
                                                                        Constants.Names.On + nameof(ICommand.CanExecuteChanged),
                                                                        "Raise" + nameof(ICommand.CanExecuteChanged),
                                                                    };

        public MiKo_1010_CommandMethodsAnalyzer() : base(Id)
        {
        }

        protected override bool ShallAnalyze(IMethodSymbol symbol, Compilation compilation) => base.ShallAnalyze(symbol, compilation) && symbol.IsInterfaceImplementationOf<ICommand>() is false && symbol.IsTestMethod() is false;

        protected override bool ShallAnalyzeLocalFunctions(IMethodSymbol symbol, Compilation compilation) => true;

        protected override bool ShallAnalyzeLocalFunction(IMethodSymbol symbol, Compilation compilation) => true;

        protected override IEnumerable<Diagnostic> AnalyzeName(IMethodSymbol symbol, Compilation compilation)
        {
            var issueCanExecute = AnalyzeMethodName(nameof(ICommand.CanExecute), symbol);

            if (issueCanExecute is null)
            {
                // CanExecute is not contained, thus we can check for execute (otherwise 'Execute' would already be part of the method's name)
                var issueExecute = AnalyzeMethodName(nameof(ICommand.Execute), symbol);

                if (issueExecute is null)
                {
                    return Array.Empty<Diagnostic>();
                }

                return new[] { issueExecute };
            }

            return new[] { issueCanExecute };
        }

        private static string GetProposal(string methodName, string forbiddenName)
        {
            var enhancedForbiddenName = forbiddenName + "d";

            var phrase = methodName.Contains(enhancedForbiddenName)
                         ? enhancedForbiddenName
                         : forbiddenName;

            // TODO RKN: find better name by inspecting method assignment (?)
            return methodName.Without(phrase);
        }

        private Diagnostic AnalyzeMethodName(string forbiddenName, IMethodSymbol method)
        {
            var methodName = method.Name;

            if (ExcludedNames.Contains(methodName))
            {
                return null;
            }

            if (methodName.StartsWith(Constants.Names.On, StringComparison.OrdinalIgnoreCase))
            {
                if (methodName.StartsWithAny(SpecialOnParts, StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                if (methodName.EndsWithAny(SpecialParts, StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }
            }

            if (methodName.EndsWithAny(SpecialOnParts, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (methodName.Contains(forbiddenName))
            {
                var proposal = GetProposal(methodName, forbiddenName);

                return Issue(method, proposal, CreateBetterNameProposal(proposal));
            }

            return null;
        }
    }
}