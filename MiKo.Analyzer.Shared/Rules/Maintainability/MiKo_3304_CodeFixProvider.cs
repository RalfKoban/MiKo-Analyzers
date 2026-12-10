using System.Collections.Generic;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MiKoSolutions.Analyzers.Rules.Maintainability
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MiKo_3304_CodeFixProvider)), Shared]
    public sealed class MiKo_3304_CodeFixProvider : MaintainabilityCodeFixProvider
    {
        public override string FixableDiagnosticId => "MiKo_3304";

        protected override SyntaxNode GetSyntax(IEnumerable<SyntaxNode> syntaxNodes) => syntaxNodes.OfType<AnonymousMethodExpressionSyntax>().FirstOrDefault();

        protected override Task<SyntaxNode> GetUpdatedSyntaxAsync(SyntaxNode syntax, Diagnostic issue, Document document, CancellationToken cancellationToken)
        {
            var updatedSyntax = GetUpdatedSyntax(syntax);

            return Task.FromResult(updatedSyntax);
        }

        private static SyntaxNode GetUpdatedSyntax(SyntaxNode syntax)
        {
            if (syntax is AnonymousMethodExpressionSyntax method)
            {
                var methodBody = method.Body;
                var arrowToken = SyntaxKind.EqualsGreaterThanToken.AsToken();

                var lambda = SyntaxFactory.ParenthesizedLambdaExpression(method.ParameterList ?? SyntaxFactory.ParameterList(), methodBody)
                                          .WithModifiers(method.Modifiers);

                if (method.DelegateKeyword.IsOnSameLineAs(methodBody) is false)
                {
                    return lambda.WithArrowToken(arrowToken.WithForcedEndOfLine());
                }

                return lambda;
            }

            return syntax;
        }
    }
}