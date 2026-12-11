using System;
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace MiKoSolutions.Analyzers
{
    public sealed class CombinedSingleMultiLineCommentTriviaWalker : CSharpSyntaxWalker
    {
        private List<SyntaxTrivia> m_foundTrivia;

        private CombinedSingleMultiLineCommentTriviaWalker() : base(SyntaxWalkerDepth.Trivia) // Must pass SyntaxWalkerDepth.Trivia to visit trivia
        {
        }

        public static IReadOnlyList<SyntaxTrivia> Collect(SyntaxNode node)
        {
            var walker = new CombinedSingleMultiLineCommentTriviaWalker();

            walker.Visit(node);

            return (IReadOnlyList<SyntaxTrivia>)walker.m_foundTrivia ?? Array.Empty<SyntaxTrivia>();
        }

        public override void Visit(SyntaxNode node)
        {
            if (node != null && (node.HasLeadingTrivia || node.HasTrailingTrivia))
            {
                base.Visit(node);
            }
        }

        public override void VisitToken(SyntaxToken token)
        {
            var leadingTrivia = token.LeadingTrivia;
            var trailingTrivia = token.TrailingTrivia;

            var leadingTriviaCount = leadingTrivia.Count;

            if (leadingTriviaCount > 0)
            {
                for (var i = 0; i < leadingTriviaCount; i++)
                {
                    var trivia = leadingTrivia[i];

                    // we use 'RawKind' for performance reasons as most likely, we have single line comments
                    // (SyntaxKind.MultiLineCommentTrivia is 1 higher than SyntaxKind.SingleLineCommentTrivia, so we include both)
                    // Note that the method 'IsComment' got inlined here for performance reasons as invoking the method would have some remarkably costly overhead
                    if ((uint)(trivia.RawKind - (int)SyntaxKind.SingleLineCommentTrivia) <= 1)
                    {
                        if (m_foundTrivia is null)
                        {
                            m_foundTrivia = new List<SyntaxTrivia>(8);
                        }

                        m_foundTrivia.Add(trivia);
                    }
                }
            }

            var trailingTriviaCount = trailingTrivia.Count;

            if (trailingTriviaCount > 0)
            {
                for (var i = 0; i < trailingTriviaCount; i++)
                {
                    var trivia = trailingTrivia[i];

                    // we use 'RawKind' for performance reasons as most likely, we have single line comments
                    // (SyntaxKind.MultiLineCommentTrivia is 1 higher than SyntaxKind.SingleLineCommentTrivia, so we include both)
                    // Note that the method 'IsComment' got inlined here for performance reasons as invoking the method would have some remarkably costly overhead
                    if ((uint)(trivia.RawKind - (int)SyntaxKind.SingleLineCommentTrivia) <= 1)
                    {
                        if (m_foundTrivia is null)
                        {
                            m_foundTrivia = new List<SyntaxTrivia>(8);
                        }

                        m_foundTrivia.Add(trivia);
                    }
                }
            }
        }
    }
}