using System.Collections.Generic;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MiKoSolutions.Analyzers.Rules.Spacing
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MiKo_6043_CodeFixProvider)), Shared]
    public sealed class MiKo_6043_CodeFixProvider : SpacingCodeFixProvider
    {
        public override string FixableDiagnosticId => "MiKo_6043";

        protected override SyntaxNode GetSyntax(IEnumerable<SyntaxNode> syntaxNodes)
        {
            foreach (var node in syntaxNodes)
            {
                switch (node)
                {
                    case ParenthesizedLambdaExpressionSyntax _:
                    case SimpleLambdaExpressionSyntax _:
                        return node;
                }
            }

            return null;
        }

        protected override Task<SyntaxNode> GetUpdatedSyntaxAsync(SyntaxNode syntax, Diagnostic issue, Document document, CancellationToken cancellationToken)
        {
            var updatedSyntax = GetUpdatedSyntax(syntax);

            return Task.FromResult(updatedSyntax);
        }

        protected override Task<SyntaxNode> GetUpdatedSyntaxRootAsync(Document document, SyntaxNode root, SyntaxNode syntax, SyntaxAnnotation annotationOfSyntax, Diagnostic issue, CancellationToken cancellationToken)
        {
            var updatedSyntaxRoot = GetUpdatedSyntaxRoot(root, syntax);

            return Task.FromResult(updatedSyntaxRoot);
        }

        private static SyntaxNode GetUpdatedSyntaxRoot(SyntaxNode root, SyntaxNode syntax)
        {
            if (syntax.Parent is ArgumentSyntax a && a.Parent is ArgumentListSyntax list && list.Arguments.Count is 1)
            {
                return root.ReplaceNode(list, list.WithCloseParenToken(list.CloseParenToken.WithoutLeadingTrivia()));
            }

            return root;
        }

        private static GenericNameSyntax GetUpdatedSyntax(GenericNameSyntax syntax) => syntax.WithIdentifier(syntax.Identifier)
                                                                                             .WithTypeArgumentList(syntax.TypeArgumentList.PlacedOnSameLine());

        private static IdentifierNameSyntax GetUpdatedSyntax(IdentifierNameSyntax syntax) => syntax?.WithoutTrivia();

        private static InitializerExpressionSyntax GetUpdatedSyntax(InitializerExpressionSyntax syntax)
        {
            return syntax.WithoutTrivia()
                         .WithOpenBraceToken(syntax.OpenBraceToken.WithoutTrivia().WithLeadingSpace()) // remove the spaces or line breaks around the opening bracket
                         .WithCloseBraceToken(syntax.CloseBraceToken.WithoutTrivia().WithLeadingSpace()); // remove the spaces or line breaks around the closing bracket
        }

        private static ObjectCreationExpressionSyntax GetUpdatedSyntax(ObjectCreationExpressionSyntax syntax) => syntax.WithoutTrivia()
                                                                                                                       .WithNewKeyword(syntax.NewKeyword.WithoutTrivia().WithTrailingSpace())
                                                                                                                       .WithType(syntax.Type.PlacedOnSameLine())
                                                                                                                       .WithInitializer(GetUpdatedSyntax(syntax.Initializer));

        private static SimpleNameSyntax GetUpdatedSyntax(SimpleNameSyntax syntax)
        {
            switch (syntax)
            {
                case IdentifierNameSyntax identifier: return GetUpdatedSyntax(identifier);
                case GenericNameSyntax generic: return GetUpdatedSyntax(generic);
                default:
                    return syntax?.WithoutTrivia();
            }
        }

        private static SyntaxToken GetUpdatedSyntax(in SyntaxToken token) => token.WithSurroundingSpace();

        private SyntaxNode GetUpdatedSyntax(SyntaxNode syntax)
        {
            switch (syntax)
            {
                case ParenthesizedLambdaExpressionSyntax p: return GetUpdatedSyntax(p);
                case SimpleLambdaExpressionSyntax s: return GetUpdatedSyntax(s);

                default:
                    // we cannot fix it
                    return syntax;
            }
        }

        private AnonymousObjectCreationExpressionSyntax GetUpdatedSyntax(AnonymousObjectCreationExpressionSyntax syntax)
        {
            return syntax.WithoutTrivia()
                         .WithNewKeyword(syntax.NewKeyword.WithoutTrivia())
                         .WithOpenBraceToken(syntax.OpenBraceToken.WithoutTrivia().WithLeadingSpace()) // remove the spaces or line breaks around the opening bracket
                         .WithCloseBraceToken(syntax.CloseBraceToken.WithoutTrivia().WithLeadingSpace()) // remove the spaces or line breaks around the closing bracket
                         .WithInitializers(GetUpdatedSyntax(syntax.Initializers, syntax.OpenBraceToken, Constants.Indentation));
        }

        private ConditionalAccessExpressionSyntax GetUpdatedSyntax(ConditionalAccessExpressionSyntax syntax) => syntax.WithoutTrivia()
                                                                                                                      .WithOperatorToken(syntax.OperatorToken.WithoutTrivia())
                                                                                                                      .WithWhenNotNull(GetUpdatedSyntax(syntax.WhenNotNull))
                                                                                                                      .WithExpression(GetUpdatedSyntax(syntax.Expression));

        private ExpressionSyntax GetUpdatedSyntax(ExpressionSyntax syntax)
        {
            switch (syntax)
            {
                case null: return null;
                case SimpleNameSyntax name: return GetUpdatedSyntax(name);
                case AnonymousObjectCreationExpressionSyntax aoces: return GetUpdatedSyntax(aoces);
                case ConditionalAccessExpressionSyntax conditional: return GetUpdatedSyntax(conditional);
                case ObjectCreationExpressionSyntax oces: return GetUpdatedSyntax(oces);
                case ParenthesizedLambdaExpressionSyntax p: return GetUpdatedSyntax(p);
                case SimpleLambdaExpressionSyntax s: return GetUpdatedSyntax(s);

                default:
                    return syntax.PlacedOnSameLine();
            }
        }

        private ParenthesizedLambdaExpressionSyntax GetUpdatedSyntax(ParenthesizedLambdaExpressionSyntax syntax) => syntax.WithParameterList(syntax.ParameterList.PlacedOnSameLine())
                                                                                                                          .WithArrowToken(GetUpdatedSyntax(syntax.ArrowToken))
                                                                                                                          .WithExpressionBody(GetUpdatedSyntax(syntax.ExpressionBody))
                                                                                                                          .WithLeadingTriviaFrom(syntax);

        private SimpleLambdaExpressionSyntax GetUpdatedSyntax(SimpleLambdaExpressionSyntax syntax) => syntax.WithParameter(syntax.Parameter.PlacedOnSameLine())
                                                                                                            .WithArrowToken(GetUpdatedSyntax(syntax.ArrowToken))
                                                                                                            .WithExpressionBody(GetUpdatedSyntax(syntax.ExpressionBody))
                                                                                                            .WithLeadingTriviaFrom(syntax);
    }
}