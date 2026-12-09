using System;
using System.Collections.Generic;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using MiKoSolutions.Analyzers.Linguistics;

namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MiKo_2034_CodeFixProvider)), Shared]
    public sealed class MiKo_2034_CodeFixProvider : ReturnTypeDocumentationCodeFixProvider
    {
        private static readonly string[] Parts = Constants.Comments.EnumTaskReturnTypeStartingPhraseTemplate.FormatWith("task", "|").Split('|');

        private static readonly string[] UnwantedResultTexts = { ", the result will be", ", the result is" };

        private static readonly ReplacementMap CleanUpMap = new ReplacementMap(
                                                                           "MiKo_2034_Cleanup",
                                                                           CreateCleanUpMap().OrderDescendingByLengthAndText(_ => _.Key),
                                                                           _ => _.ToArray(__ => __.Key));

        public override string FixableDiagnosticId => "MiKo_2034";

        protected override Task<SyntaxNode> GenericCommentAsync(XmlElementSyntax comment, string memberName, GenericNameSyntax returnType, Document document, CancellationToken cancellationToken)
        {
            var updatedComment = GenericComment(comment);
            var fixedComment = Comment(updatedComment, CleanUpMap);

            return Task.FromResult<SyntaxNode>(fixedComment);
        }

        protected override Task<SyntaxNode> NonGenericCommentAsync(XmlElementSyntax comment, string memberName, TypeSyntax returnType, Document document, CancellationToken cancellationToken)
        {
            var updatedComment = NonGenericComment(comment);
            var fixedComment = Comment(updatedComment, CleanUpMap);

            return Task.FromResult<SyntaxNode>(fixedComment);
        }

        private static XmlElementSyntax GenericComment(XmlElementSyntax comment)
        {
            var commentStart = Parts[0];
            var commentEnd = Parts[1];

            if (TryUpdateSpecialPhrase(comment, out var updatedComment))
            {
                return Comment(updatedComment, commentStart, SeeCrefTaskResult(), commentEnd.WithoutSuffix("the "), RemoveStartingWord(updatedComment));
            }

            return Comment(comment, commentStart, SeeCrefTaskResult(), commentEnd, RemoveStartingWord(comment));
        }

        private static XmlElementSyntax NonGenericComment(XmlElementSyntax comment)
        {
            var text = Constants.Comments.EnumReturnTypeStartingPhrase[0];

            if (TryUpdateSpecialPhrase(comment, out var updatedComment))
            {
                return Comment(updatedComment, text.WithoutSuffix("the "), RemoveStartingWord(updatedComment));
            }

            return Comment(comment, text, RemoveStartingWord(comment));
        }

        private static bool TryUpdateSpecialPhrase(XmlElementSyntax comment, out XmlElementSyntax updatedSyntax)
        {
            updatedSyntax = null;

            var contents = comment.Content;

            if (contents.First() is XmlTextSyntax t)
            {
                var text = t.GetTextTrimmed();

                if (text.StartsWith("If ", StringComparison.OrdinalIgnoreCase) && text.ContainsAny(UnwantedResultTexts, StringComparison.OrdinalIgnoreCase))
                {
                    // get rid of the unwanted phrases and switch text parts
                    var parts = text.SplitBy(UnwantedResultTexts, options: StringSplitOptions.RemoveEmptyEntries);
                    var switchedText = parts.ConcatenatedWith(Constants.SingleSpace).AdjustFirstWord(FirstWordAdjustment.StartLowerCase);
                    var startText = switchedText.AsCachedBuilder().Insert(0, Constants.Space).TrimmedEnd().ToStringAndRelease();

                    var updatedContents = contents.Remove(t);

                    if (updatedContents.Count <= 1)
                    {
                        updatedContents = updatedContents.Add(startText.AsXmlText());
                    }
                    else
                    {
                        if (updatedContents[1] is XmlTextSyntax t1)
                        {
                            updatedContents = updatedContents.Replace(t1, t1.WithStartText(startText));
                        }
                        else
                        {
                            // insert at position 1, so that it is positioned after the <see> that's probably there
                            updatedContents = updatedContents.Insert(1, startText.AsXmlText());
                        }
                    }

                    updatedSyntax = comment.WithContent(updatedContents);

                    return true;
                }
            }

            return false;
        }

        private static SyntaxList<XmlNodeSyntax> RemoveStartingWord(XmlElementSyntax comment) => RemoveStartingWord(comment.WithoutFirstXmlNewLine(), Constants.Comments.ParameterStartingCodefixPhrase);

        private static SyntaxList<XmlNodeSyntax> RemoveStartingWord(XmlElementSyntax comment, in ReadOnlySpan<string> words)
        {
            var contents = comment.Content;

            if (contents.First() is XmlTextSyntax t)
            {
                var token = t.TextTokens.First();

                var text = token.ValueText.WithoutFirstWords(words);

                return comment.ReplaceToken(token, token.WithText(text)).Content;
            }

            return contents;
        }

        private static IEnumerable<Pair> CreateCleanUpMap()
        {
            yield return new Pair("TRUE:", "value");
            yield return new Pair("True:", "value");
            yield return new Pair("true:", "value");
            yield return new Pair("TRUE,", "value");
            yield return new Pair("True,", "value");
            yield return new Pair("true,", "value");
            yield return new Pair("TRUE", "value");
            yield return new Pair("True", "value");
            yield return new Pair("true", "value");
            yield return new Pair("FALSE:", string.Empty);
            yield return new Pair("False:", string.Empty);
            yield return new Pair("false:", string.Empty);
            yield return new Pair("FALSE,", string.Empty);
            yield return new Pair("False,", string.Empty);
            yield return new Pair("false,", string.Empty);
            yield return new Pair("FALSE", string.Empty);
            yield return new Pair("False", string.Empty);
            yield return new Pair("false", string.Empty);

            yield return new Pair(" ,", ",");
            yield return new Pair("  ", Constants.SingleSpace);
        }
    }
}