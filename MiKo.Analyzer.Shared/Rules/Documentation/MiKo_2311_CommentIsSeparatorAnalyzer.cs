using System;
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_2311_CommentIsSeparatorAnalyzer : DocumentationAnalyzer
    {
        public const string Id = "MiKo_2311";

        private static readonly string[] Separators = { "----", "****", "====", "####" };

        public MiKo_2311_CommentIsSeparatorAnalyzer() : base(Id)
        {
        }

        internal static bool CommentContainsSeparator(in ReadOnlySpan<char> comment) => comment.ContainsAny(Separators);

        protected override void InitializeCore(CompilationStartAnalysisContext context) => context.RegisterSyntaxTreeAction(AnalyzeComment);

        private void AnalyzeComment(SyntaxTreeAnalysisContext context)
        {
            var issues = AnalyzeComment(context.Tree);

            if (issues.Length > 0)
            {
                ReportDiagnostics(context, issues);
            }
        }

        private Diagnostic[] AnalyzeComment(SyntaxTree tree)
        {
            var root = tree.GetCompilationUnitRoot();

            var foundTrivia = SingleLineCommentTriviaWalker.Collect(root);
            var foundTriviaCount = foundTrivia.Count;

            if (foundTriviaCount is 0)
            {
                return Array.Empty<Diagnostic>();
            }

            List<Diagnostic> issues = null;

            for (var i = 0; i < foundTriviaCount; i++)
            {
                SyntaxTrivia trivia = foundTrivia[i];

                if (CommentContainsSeparator(trivia.ToString().AsSpan()))
                {
                    if (issues is null)
                    {
                        issues = new List<Diagnostic>(foundTriviaCount);
                    }

                    issues.Add(Issue(trivia));
                }
            }

            return issues?.ToArray() ?? Array.Empty<Diagnostic>();
        }
    }
}