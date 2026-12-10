using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MiKoSolutions.Analyzers.Rules.Maintainability
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_3304_ReplaceAnonymousMethodsWithLambdasAnalyzer : MaintainabilityAnalyzer
    {
        public const string Id = "MiKo_3304";

        public MiKo_3304_ReplaceAnonymousMethodsWithLambdasAnalyzer() : base(Id, (SymbolKind)(-1))
        {
        }

        protected override void InitializeCore(CompilationStartAnalysisContext context) => context.RegisterSyntaxNodeAction(AnalyzeAnonymousMethodExpression, SyntaxKind.AnonymousMethodExpression);

        private static bool HasIssue(AnonymousMethodExpressionSyntax method, in SyntaxNodeAnalysisContext context)
        {
            if (method.Parent is ArgumentSyntax argument)
            {
                return HasIssue(argument, context);
            }

            return true;
        }

        private static bool HasIssue(ArgumentSyntax argument, in SyntaxNodeAnalysisContext context)
        {
            // we have to inspect more carefully
            var invocation = argument.FirstAncestor<InvocationExpressionSyntax>();

            if (invocation.GetSymbol(context.SemanticModel) is IMethodSymbol calledMethod)
            {
                var type = calledMethod.ContainingType;
                var methods = type.GetMethods(calledMethod.Name);

                if (methods.Count <= 1)
                {
                    // no overload, so we can safely report it
                    return true;
                }

                // seems we have overloads, so we have to dig deeper
                int index = -1;

                if (argument.NameColon is NameColonSyntax nameColon)
                {
                    var name = nameColon.GetName();

                    index = calledMethod.Parameters.IndexOf(_ => _.Name == name);
                }
                else if (argument.Parent is ArgumentListSyntax arguments)
                {
                    index = arguments.Arguments.IndexOf(argument);
                }

                foreach (var overload in methods)
                {
                    var parameters = overload.Parameters;

                    if (parameters.Length > index && parameters[index].Type.IsExpressionTree())
                    {
                        // we found an overload with an expression tree, so we safely do not report it
                        return false;
                    }
                }
            }

            return true;
        }

        private void AnalyzeAnonymousMethodExpression(SyntaxNodeAnalysisContext context)
        {
            if (context.Node is AnonymousMethodExpressionSyntax method && HasIssue(method, context))
            {
                ReportDiagnostics(context, Issue(method.DelegateKeyword));
            }
        }
    }
}