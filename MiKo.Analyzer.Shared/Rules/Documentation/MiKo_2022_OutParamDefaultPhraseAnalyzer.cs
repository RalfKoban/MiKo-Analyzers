using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_2022_OutParamDefaultPhraseAnalyzer : ParamDocumentationAnalyzer
    {
        public const string Id = "MiKo_2022";

        public MiKo_2022_OutParamDefaultPhraseAnalyzer() : base(Id) => IgnoreEmptyParameters = false;

        protected override bool ShallAnalyzeParameter(IParameterSymbol parameter) => parameter.IsOut();

        protected override Diagnostic[] AnalyzeParameter(IParameterSymbol parameter, XmlElementSyntax parameterComment, string comment)
        {
            var phrases = GetStartingPhrase(parameter);

            return AnalyzePlainTextStartingPhrase(parameter, parameterComment, comment, phrases);
        }

        protected override Location GetIssueLocation(XmlElementSyntax parameterComment)
        {
            var element = parameterComment.GetElementOrNestedParaElement();
            var contents = element.Content;

            return contents.Count > 0
                   ? contents.GetFirstTextIssueLocation()
                   : base.GetIssueLocation(element);
        }

        private static string[] GetStartingPhrase(IParameterSymbol parameter) => parameter.Type.IsBoolean()
                                                                                 ? Constants.Comments.OutBoolParameterStartingPhrase
                                                                                 : Constants.Comments.OutParameterStartingPhrase;
    }
}