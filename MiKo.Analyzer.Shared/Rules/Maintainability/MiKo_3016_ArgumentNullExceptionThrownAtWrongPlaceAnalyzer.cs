using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MiKoSolutions.Analyzers.Rules.Maintainability
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_3016_ArgumentNullExceptionThrownAtWrongPlaceAnalyzer : ObjectCreationExpressionMaintainabilityAnalyzer
    {
        public const string Id = "MiKo_3016";

        private static readonly HashSet<string> Mappings = new HashSet<string>(StringComparer.Ordinal)
                                                               {
                                                                   nameof(ArgumentNullException),
                                                                   TypeNames.ArgumentNullException,
                                                               };

        private static readonly string[] EqualsMethods =
                                                         {
                                                             nameof(Equals),
                                                             nameof(ReferenceEquals),
                                                         };

        public MiKo_3016_ArgumentNullExceptionThrownAtWrongPlaceAnalyzer() : base(Id)
        {
        }

        protected override void InitializeCore(CompilationStartAnalysisContext context)
        {
            base.InitializeCore(context);

            context.RegisterSyntaxNodeAction(AnalyzeInvocation, SyntaxKind.InvocationExpression);
        }

        protected override bool ShallAnalyzeObjectCreation(ObjectCreationExpressionSyntax node, SemanticModel semanticModel) => Mappings.Contains(node.Type.ToString());

        protected override IEnumerable<Diagnostic> AnalyzeObjectCreation(ObjectCreationExpressionSyntax node, SemanticModel semanticModel)
        {
            var condition = node.GetRelatedCondition();

            if (condition is null)
            {
                // nothing there
                return Array.Empty<Diagnostic>();
            }

            var parameter = node.GetUsedParameter();

            if (parameter != null)
            {
                switch (condition)
                {
                    case BinaryExpressionSyntax binary when binary.Left is IdentifierNameSyntax || binary.Right is IdentifierNameSyntax:
                    case IsPatternExpressionSyntax pattern when pattern.Expression is IdentifierNameSyntax:
                    case InvocationExpressionSyntax invocation when invocation.GetName().EqualsAny(EqualsMethods, StringComparison.OrdinalIgnoreCase):
                    case IdentifierNameSyntax identifier when IsSwitchCaseNull(identifier, node, parameter.GetName()):
                    {
                        // seems like a correct usage
                        return Array.Empty<Diagnostic>();
                    }
                }
            }

            return new[] { Issue(node.Type) };
        }

        private static bool IsSwitchCaseNull(IdentifierNameSyntax identifier, SyntaxNode node, string parameterName)
        {
            if (identifier.Parent is SwitchStatementSyntax && identifier.GetName() == parameterName)
            {
                var switchSection = node.GetEnclosingWithinMethod<SwitchSectionSyntax>();

                if (switchSection != null && switchSection.DescendantNodes<CaseSwitchLabelSyntax>().Any(_ => _.Value.IsKind(SyntaxKind.NullLiteralExpression)))
                {
                    // we are in the 'case null:' clause
                    return true;
                }
            }

            return false;
        }

        private void AnalyzeInvocation(SyntaxNodeAnalysisContext context)
        {
            if (context.Node is InvocationExpressionSyntax node)
            {
                var arguments = node.ArgumentList.Arguments;

                if (arguments.Count > 0 && node.GetName().AsSpan().StartsWith("Throw") && node.GetIdentifierName() is nameof(ArgumentNullException))
                {
                    if (arguments[0].Expression is IdentifierNameSyntax identifier)
                    {
                        var identifierName = identifier.GetName();

                        if (context.ContainingSymbol is IMethodSymbol method && method.Parameters.Any(_ => _.Name == identifierName))
                        {
                            // no issue
                            return;
                        }
                    }

                    ReportDiagnostics(context, Issue(node.Expression));
                }
            }
        }
    }
}