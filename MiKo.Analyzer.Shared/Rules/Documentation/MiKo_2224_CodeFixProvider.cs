using System.Collections.Generic;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MiKo_2224_CodeFixProvider)), Shared]
    public sealed class MiKo_2224_CodeFixProvider : DocumentationCodeFixProvider
    {
        public override string FixableDiagnosticId => "MiKo_2224";

        protected override SyntaxNode GetSyntax(IEnumerable<SyntaxNode> syntaxNodes)
        {
            foreach (var node in syntaxNodes)
            {
                switch (node)
                {
                    case XmlElementStartTagSyntax _:
                    case XmlElementEndTagSyntax _:
                    case XmlEmptyElementSyntax _:
                        return node;
                }
            }

            return null;
        }

        protected override Task<SyntaxNode> GetUpdatedSyntaxAsync(SyntaxNode syntax, Diagnostic issue, Document document, CancellationToken cancellationToken) => Task.FromResult(syntax);

        protected override Task<SyntaxNode> GetUpdatedSyntaxRootAsync(Document document, SyntaxNode root, SyntaxNode syntax, SyntaxAnnotation annotationOfSyntax, Diagnostic issue, CancellationToken cancellationToken)
        {
            switch (syntax)
            {
                case XmlElementStartTagSyntax startTag:
                    return Task.FromResult(GetUpdatedSyntaxRoot(root, startTag, issue));

                case XmlElementEndTagSyntax endTag:
                    return Task.FromResult(GetUpdatedSyntaxRoot(root, endTag, issue));

                case XmlEmptyElementSyntax emptyElement:
                    return Task.FromResult(GetUpdatedSyntaxRoot(root, emptyElement, issue));

                default:
                    return base.GetUpdatedSyntaxRootAsync(document, root, syntax, annotationOfSyntax, issue, cancellationToken);
            }
        }

        private static SyntaxNode GetUpdatedSyntaxRoot(SyntaxNode root, XmlElementStartTagSyntax startTag, Diagnostic issue)
        {
            var addSpaceBefore = issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore);
            var addSpaceAfter = issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter);

            if (addSpaceBefore && addSpaceAfter)
            {
                return AddBoth(root, startTag);
            }

            if (addSpaceAfter)
            {
                return AddAfter(root, startTag);
            }

            if (addSpaceBefore)
            {
                return AddBefore(root, startTag);
            }

            return root;

            SyntaxNode AddBefore(SyntaxNode syntaxRoot, XmlElementStartTagSyntax tag)
            {
                if (tag.Parent is XmlElementSyntax element)
                {
                    // add space before the start tag, as that may affect the element's parent
                    if (element.Parent is XmlElementSyntax parent)
                    {
                        var index = parent.Content.IndexOf(element);

                        var updatedParent = parent.WithContent(parent.Content.Insert(index, NewLineXmlText()));

                        // (combine the XML texts, so that the new line is added to an already existing text)
                        return syntaxRoot.ReplaceNode(parent, CombineTexts(updatedParent));
                    }
                }
                else
                {
                    // seems we are at the XML root
                }

                return syntaxRoot;
            }

            SyntaxNode AddAfter(SyntaxNode syntaxRoot, XmlElementStartTagSyntax tag)
            {
                if (tag.Parent is XmlElementSyntax element)
                {
                    var updatedElement = element.WithContent(element.Content.Insert(0, NewLineXmlText()));

                    // (combine the XML texts, so that the new line is added to an already existing text)
                    return syntaxRoot.ReplaceNode(element, CombineTexts(updatedElement));
                }
                else
                {
                    // seems we are at the XML root
                }

                return syntaxRoot;
            }

            SyntaxNode AddBoth(SyntaxNode syntaxRoot, XmlElementStartTagSyntax tag)
            {
                if (tag.Parent is XmlElementSyntax element)
                {
                    if (element.Parent is XmlElementSyntax parent)
                    {
                        var index = parent.Content.IndexOf(element);

                        // first add space after the start tag, as that affects only the element, not the element's parent
                        // (combine the XML texts, so that the new line is added to an already existing text)
                        var updatedElement = CombineTexts(element.WithContent(element.Content.Insert(0, NewLineXmlText())));

                        var updatedParent = parent.ReplaceNode(element, updatedElement);

                        var updatedContent = updatedParent.Content.Insert(index, NewLineXmlText());

                        // now add space before the start tag, as that may affect the element's parent
                        // (combine the XML texts, so that the new line is added to an already existing text)
                        updatedParent = CombineTexts(updatedParent.WithContent(updatedContent));

                        return syntaxRoot.ReplaceNode(parent, updatedParent);
                    }
                    else
                    {
                        // TODO RKN
                    }
                }

                return syntaxRoot;
            }
        }

        private static SyntaxNode GetUpdatedSyntaxRoot(SyntaxNode root, XmlElementEndTagSyntax endTag, Diagnostic issue)
        {
            var addSpaceBefore = issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore);
            var addSpaceAfter = issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter);

            if (endTag.Parent is XmlElementSyntax element)
            {
                if (element.Parent is XmlElementSyntax parent)
                {
                    var updatedParent = parent;

                    // first add space before the end tag, as that affects only the element, not the element's parent
                    if (addSpaceBefore)
                    {
                        var updatedElement = element.WithContent(element.Content.Add(NewLineXmlText()));

                        updatedParent = parent.ReplaceNode(element, updatedElement);
                    }

                    // now add space after the end tag, as that may affect the element's parent
                    if (addSpaceAfter)
                    {
                        var index = parent.Content.IndexOf(element);

                        updatedParent = updatedParent.WithContent(updatedParent.Content.Insert(index + 1, NewLineXmlText()));
                    }

                    return root.ReplaceNode(parent, updatedParent);
                }
                else
                {
                    // seems we are at the XML root, so we can add only before, but not after
                    var updatedElement = element.WithContent(element.Content.Add(NewLineXmlText()));

                    return root.ReplaceNode(element, updatedElement);
                }
            }

            return root;
        }

        private static SyntaxNode GetUpdatedSyntaxRoot(SyntaxNode root, XmlEmptyElementSyntax element, Diagnostic issue)
        {
            var nodes = new List<SyntaxNode>(3) { element };

            if (issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore))
            {
                nodes.Insert(0, NewLineXmlText());
            }

            if (issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter))
            {
                nodes.Add(NewLineXmlText());
            }

            if (element.Parent is XmlElementSyntax parent)
            {
                // (combine the XML texts, so that the new line is added to an already existing text)
                var updatedParent = CombineTexts(parent.ReplaceNode(element, nodes));

                return root.ReplaceNode(parent, updatedParent);
            }

            return root.ReplaceNode(element, nodes);
        }
    }
}