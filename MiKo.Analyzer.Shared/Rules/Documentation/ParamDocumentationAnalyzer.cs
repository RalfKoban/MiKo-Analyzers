using System;
using System.Collections.Generic;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    public abstract class ParamDocumentationAnalyzer : DocumentationAnalyzer
    {
        protected ParamDocumentationAnalyzer(string diagnosticId) : base(diagnosticId)
        {
        }

        protected bool IgnoreEmptyParameters { get; set; } = true;

        protected override bool ShallAnalyze(ISymbol symbol)
        {
            if (symbol.Kind is SymbolKind.Method)
            {
                return true;
            }

            return symbol is INamedTypeSymbol t && t.IsDelegate();
        }

        protected override IReadOnlyList<Diagnostic> AnalyzeComment(DocumentationCommentTriviaSyntax comment, ISymbol symbol, SemanticModel semanticModel)
        {
            switch (symbol)
            {
                case IMethodSymbol method:
                {
                    var parameters = method.Parameters;

                    if (parameters.Length > 0)
                    {
                        return AnalyzeParameters(parameters, comment);
                    }

                    break;
                }

                case INamedTypeSymbol type when type.DelegateInvokeMethod is IMethodSymbol invokeMethod:
                {
                    var parameters = invokeMethod.Parameters;

                    if (parameters.Length > 0)
                    {
                        return AnalyzeParameters(parameters, comment);
                    }

                    break;
                }
            }

            return Array.Empty<Diagnostic>();
        }

        protected Diagnostic[] AnalyzeStartingPhrase(IParameterSymbol parameter, XmlElementSyntax parameterComment, string comment, string[] phrases, in StringComparison comparison = StringComparison.Ordinal)
        {
            if (comment.StartsWithAny(phrases, comparison))
            {
                return Array.Empty<Diagnostic>();
            }

            var phrase = phrases[0];
            var preview = GetPreview(phrase, phrases);

            return new[] { Issue(parameter.Name, GetIssueLocation(parameterComment), preview, CreateProposal(parameter, phrase)) };
        }

        protected Diagnostic[] AnalyzePlainTextStartingPhrase(IParameterSymbol parameter, XmlElementSyntax parameterComment, string comment, string[] phrases, in StringComparison comparison = StringComparison.Ordinal)
        {
            if (comment.StartsWithAny(phrases, comparison))
            {
                return Array.Empty<Diagnostic>();
            }

            var phrase = phrases[0];
            var preview = GetPreview(phrase, phrases);

            return new[] { Issue(parameter.Name, GetIssueLocation(parameterComment), preview, CreateProposal(parameter, phrase)) };
        }

        protected virtual Location GetIssueLocation(XmlElementSyntax parameterComment) => parameterComment.GetElementOrNestedParaElement().GetContentsLocation();

        protected virtual Pair[] CreateProposal(IParameterSymbol parameter, string phrase) => CreateStartingPhraseProposal(phrase);

        protected virtual bool ShallAnalyzeParameter(IParameterSymbol parameter) => true;

        protected virtual Diagnostic[] AnalyzeParameter(IParameterSymbol parameter, XmlElementSyntax parameterComment, string comment) => Array.Empty<Diagnostic>();

        private static string GetPreview(string phrase, string[] phrases) => phrases.Length > 1 && phrase.Length <= 10
                                                                             ? phrases.HumanizedConcatenated()
                                                                             : phrase.SurroundedWithApostrophe();

        private IReadOnlyList<Diagnostic> AnalyzeParameters(in ImmutableArray<IParameterSymbol> parameters, DocumentationCommentTriviaSyntax comment)
        {
            List<Diagnostic> results = null;

            var ignoreEmptyParameters = IgnoreEmptyParameters;

            for (int index = 0, parametersLength = parameters.Length; index < parametersLength; index++)
            {
                var parameter = parameters[index];

                if (ShallAnalyzeParameter(parameter))
                {
                    var parameterComment = comment.GetParameterComment(parameter.Name);

                    if (parameterComment is null)
                    {
                        continue;
                    }

                    var parameterCommentXml = parameterComment.GetTextTrimmed();

                    if (parameterCommentXml.IsNullOrEmpty() && ignoreEmptyParameters)
                    {
                        continue;
                    }

                    if (parameterCommentXml.EqualsAny(Constants.Comments.UnusedPhrase, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var issues = AnalyzeParameter(parameter, parameterComment, parameterCommentXml);
                    var issuesCount = issues.Length;

                    if (issuesCount > 0)
                    {
                        if (results is null)
                        {
                            results = new List<Diagnostic>(issuesCount);
                        }

                        results.AddRange(issues);
                    }
                }
            }

            return (IReadOnlyList<Diagnostic>)results ?? Array.Empty<Diagnostic>();
        }
    }
}