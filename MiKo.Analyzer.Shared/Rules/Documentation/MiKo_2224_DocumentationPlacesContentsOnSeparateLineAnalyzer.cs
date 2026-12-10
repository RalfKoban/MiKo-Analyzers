using System;
using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_2224_DocumentationPlacesContentsOnSeparateLineAnalyzer : OverallDocumentationAnalyzer
    {
        public const string Id = "MiKo_2224";

        private static readonly HashSet<string> Tags = new HashSet<string>(StringComparer.Ordinal)
                                                           {
                                                               Constants.XmlTag.Content,
                                                               Constants.XmlTag.Example,
                                                               Constants.XmlTag.Exception,
                                                               Constants.XmlTag.List,
                                                               Constants.XmlTag.Note,
                                                               Constants.XmlTag.Overloads,
                                                               Constants.XmlTag.Para, // (except for <para>-or-</para>)
                                                               Constants.XmlTag.Param,
                                                               Constants.XmlTag.Remarks,
                                                               Constants.XmlTag.Response,
                                                               Constants.XmlTag.Returns,
                                                               Constants.XmlTag.Summary,
                                                               Constants.XmlTag.TypeParam,
                                                               Constants.XmlTag.Value,
                                                           };

        private static readonly HashSet<string> AllowedEmptyTagsWithinTexts = new HashSet<string>(StringComparer.Ordinal)
                                                                                  {
                                                                                      Constants.XmlTag.See,
                                                                                      Constants.XmlTag.ParamRef,
                                                                                      Constants.XmlTag.TypeParamRef,
                                                                                      Constants.XmlTag.C,
                                                                                      Constants.XmlTag.Code,
                                                                                  };

        private static readonly Pair[] AddSpacesBoth = { new Pair(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore), new Pair(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter) };
        private static readonly Pair[] AddSpacesBefore = { new Pair(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore) };
        private static readonly Pair[] AddSpacesAfter = { new Pair(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter) };

        public MiKo_2224_DocumentationPlacesContentsOnSeparateLineAnalyzer() : base(Id)
        {
        }

        protected override IReadOnlyList<Diagnostic> AnalyzeComment(DocumentationCommentTriviaSyntax comment, ISymbol symbol, SemanticModel semanticModel)
        {
            List<Diagnostic> results = null;

            foreach (var node in comment.DescendantNodes())
            {
                var issue = AnalyzeNode(node);

                if (issue is null)
                {
                    continue;
                }

                if (results is null)
                {
                    results = new List<Diagnostic>(8); // it's likely that when we have an issue, we have multiple, hence we set the initial capacity to 8
                }

                results.Add(issue);
            }

            return (IReadOnlyList<Diagnostic>)results ?? Array.Empty<Diagnostic>();
        }

        private static bool IsSpecialParaOrPhrase(XmlElementSyntax element) => element.GetTextTrimmed().Equals(Constants.Comments.SpecialOrPhrase.AsSpan(), StringComparison.OrdinalIgnoreCase);

        private Diagnostic AnalyzeNode(SyntaxNode node)
        {
            switch (node)
            {
                case XmlElementStartTagSyntax startTag:
                    return AnalyzeXmlStartTag(startTag);

                case XmlElementEndTagSyntax endTag:
                    return AnalyzeXmlEndTag(endTag);

                case XmlEmptyElementSyntax emptyElement:
                    return AnalyzeEmptyXmlElement(emptyElement);

                default:
                    return null;
            }
        }

        private Diagnostic AnalyzeXmlStartTag(XmlElementStartTagSyntax tag)
        {
            var elementName = tag.GetName();

            if (Tags.Contains(elementName) is false)
            {
                return null; // that is allowed
            }

            if (elementName is Constants.XmlTag.Para && IsSpecialParaOrPhrase(tag.Parent as XmlElementSyntax))
            {
                return null; // that is allowed
            }

            var breakBefore = AddLineBreakBefore(tag);
            bool breakAfter = AddLineBreakAfter(tag);

            if (breakBefore || breakAfter)
            {
                if (breakBefore && breakAfter)
                {
                    return Issue(tag, AddSpacesBoth);
                }

                return breakBefore
                       ? Issue(tag, AddSpacesBefore)
                       : Issue(tag, AddSpacesAfter);
            }

            return null;

            bool AddLineBreakBefore(XmlElementStartTagSyntax startTag)
            {
                var sibling = startTag.Parent.PreviousSibling();

                switch (sibling)
                {
                    case XmlElementStartTagSyntax _:
                    case XmlElementEndTagSyntax _:
                    case XmlEmptyElementSyntax _:
                    case XmlElementSyntax _:
                    {
                        return startTag.IsOnSameLineAsEndOf(sibling);
                    }

                    case XmlTextSyntax text when startTag.IsOnSameLineAsEndOf(text):
                    {
                        if (text.EndsWithWhitespaceOnlyTextWithEndOfLine())
                        {
                            return false;
                        }

                        var other = sibling.PreviousSibling();

                        return other != null; // we have another sibling, so we need a line break here
                    }

                    default:
                        return false; // TODO RKN: Let's see why
                }
            }

            bool AddLineBreakAfter(XmlElementStartTagSyntax startTag)
            {
                var sibling = startTag.NextSibling();

                switch (sibling)
                {
                    case XmlElementStartTagSyntax _:
                    case XmlElementEndTagSyntax _:
                    case XmlEmptyElementSyntax _:
                    case XmlElementSyntax _:
                        return false; // no line break needed here for the start tag

                    case XmlTextSyntax text when text.IsOnSameLineAsEndOf(startTag):
                    {
                        return text.StartsWithWhitespaceOnlyTextWithEndOfLine() is false;
                    }

                    default:
                        return false; // TODO RKN: Let's see why
                }
            }
        }

        private Diagnostic AnalyzeXmlEndTag(XmlElementEndTagSyntax tag)
        {
            var elementName = tag.GetName();

            if (Tags.Contains(elementName) is false)
            {
                return null; // that is allowed
            }

            if (elementName is Constants.XmlTag.Para && IsSpecialParaOrPhrase(tag.Parent as XmlElementSyntax))
            {
                return null; // that is allowed
            }

            var breakBefore = AddLineBreakBefore(tag);
            bool breakAfter = AddLineBreakAfter(tag);

            if (breakBefore || breakAfter)
            {
                if (breakBefore && breakAfter)
                {
                    return Issue(tag, AddSpacesBoth);
                }

                return breakBefore
                       ? Issue(tag, AddSpacesBefore)
                       : Issue(tag, AddSpacesAfter);
            }

            return null;

            bool AddLineBreakBefore(XmlElementEndTagSyntax endTag)
            {
                var sibling = endTag.PreviousSibling();

                switch (sibling)
                {
                    case XmlElementStartTagSyntax _:
                    case XmlElementEndTagSyntax _:
                    case XmlEmptyElementSyntax _:
                    case XmlElementSyntax _:
                    {
                        return endTag.IsOnSameLineAsEndOf(sibling);
                    }

                    case XmlTextSyntax text when endTag.IsOnSameLineAsEndOf(text):
                    {
                        return text.EndsWithWhitespaceOnlyTextWithEndOfLine() is false;
                    }

                    default:
                        return false; // TODO RKN: Let's see why
                }
            }

            bool AddLineBreakAfter(XmlElementEndTagSyntax endTag)
            {
                var sibling = endTag.Parent.NextSibling();

                switch (sibling)
                {
                    case XmlElementStartTagSyntax _:
                    case XmlElementEndTagSyntax _:
                    case XmlEmptyElementSyntax _:
                    case XmlElementSyntax _:
                    {
                        return false;
                    }

                    case XmlTextSyntax text:
                    {
                        return text.StartsWithWhitespaceOnlyTextWithEndOfLine() is false;
                    }

                    default:
                        return false; // TODO RKN: Let's see why
                }
            }
        }

        private Diagnostic AnalyzeEmptyXmlElement(XmlEmptyElementSyntax element)
        {
            if (IsSingleItem(element))
            {
                return null; // that is allowed as it is the only element
            }

            if (IsAllowedWithinText(element))
            {
                // ignore when surrounded with texts
                return null;
            }

            var breakBefore = AddLineBreakBefore(element);
            bool breakAfter = AddLineBreakAfter(element);

            if (breakBefore || breakAfter)
            {
                if (breakBefore && breakAfter)
                {
                    return Issue(element, AddSpacesBoth);
                }

                return breakBefore
                       ? Issue(element, AddSpacesBefore)
                       : Issue(element, AddSpacesAfter);
            }

            return null;

            bool AddLineBreakBefore(XmlEmptyElementSyntax empty)
            {
                var sibling = empty.PreviousSibling();

                switch (sibling)
                {
                    case XmlElementStartTagSyntax _:
                    case XmlElementEndTagSyntax _:
                    case XmlEmptyElementSyntax _:
                    case XmlElementSyntax _:
                    {
                        return empty.IsOnSameLineAsEndOf(sibling);
                    }

                    case XmlTextSyntax text when empty.IsOnSameLineAsEndOf(text):
                    {
                        return text.EndsWithWhitespaceOnlyTextWithEndOfLine() is false;
                    }

                    default:
                        return false; // TODO RKN: Let's see why
                }
            }

            bool AddLineBreakAfter(XmlEmptyElementSyntax empty)
            {
                var sibling = empty.NextSibling();

                switch (sibling)
                {
                    case XmlElementStartTagSyntax _:
                    case XmlElementEndTagSyntax _:
                    case XmlEmptyElementSyntax _:
                    case XmlElementSyntax _:
                        return false;

                    case XmlTextSyntax text:
                    {
                        return text.StartsWithWhitespaceOnlyTextWithEndOfLine() is false;
                    }

                    default:
                        return false; // TODO RKN: Let's see why
                }
            }

            bool IsSingleItem(XmlEmptyElementSyntax empty)
            {
                foreach (var sibling in empty.Parent?.ChildNodes() ?? Array.Empty<SyntaxNode>())
                {
                    switch (sibling)
                    {
                        case XmlElementStartTagSyntax _:
                        case XmlElementEndTagSyntax _:
                        case XmlEmptyElementSyntax e when e != empty:
                        case XmlElementSyntax _:
                        {
                            return false;
                        }
                    }
                }

                return true;
            }

            bool IsAllowedWithinText(XmlEmptyElementSyntax empty) => AllowedEmptyTagsWithinTexts.Contains(empty.GetName()) && empty.PreviousSibling() is XmlTextSyntax && empty.NextSibling() is XmlTextSyntax;
        }
    }
}