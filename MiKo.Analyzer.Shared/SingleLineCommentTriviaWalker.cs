using System;
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace MiKoSolutions.Analyzers
{
    public sealed class SingleLineCommentTriviaWalker : CSharpSyntaxWalker
    {
        private List<SyntaxTrivia> m_foundTrivia;

        private SingleLineCommentTriviaWalker() : base(SyntaxWalkerDepth.Trivia) // Must pass SyntaxWalkerDepth.Trivia to visit trivia
        {
        }

        public static IReadOnlyList<SyntaxTrivia> Collect(SyntaxNode node)
        {
            var walker = new SingleLineCommentTriviaWalker();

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
            var trailingTriviaCount = trailingTrivia.Count;

            if (leadingTriviaCount > 0)
            {
                for (var i = 0; i < leadingTriviaCount; i++)
                {
                    var trivia = leadingTrivia[i];

                    if (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia))
                    {
                        if (m_foundTrivia is null)
                        {
                            m_foundTrivia = new List<SyntaxTrivia>(8);
                        }

                        m_foundTrivia.Add(trivia);
                    }
                }
            }

            if (trailingTriviaCount > 0)
            {
                for (var i = 0; i < trailingTriviaCount; i++)
                {
                    var trivia = trailingTrivia[i];

                    if (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia))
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