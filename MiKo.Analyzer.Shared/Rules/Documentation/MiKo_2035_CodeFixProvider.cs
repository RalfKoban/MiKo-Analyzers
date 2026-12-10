using System;
using System.Collections.Generic;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using MiKoSolutions.Analyzers.Linguistics;

namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MiKo_2035_CodeFixProvider)), Shared]
    public sealed class MiKo_2035_CodeFixProvider : ReturnTypeDocumentationCodeFixProvider
    {
        private static readonly HashSet<string> WellKnownTypeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                         {
                                                                             "string",
                                                                             nameof(String),
                                                                             "short",
                                                                             nameof(Int16),
                                                                             "int",
                                                                             nameof(Int32),
                                                                             "long",
                                                                             nameof(Int64),
                                                                             "ushort",
                                                                             nameof(UInt16),
                                                                             "uint",
                                                                             nameof(UInt32),
                                                                             "ulong",
                                                                             nameof(UInt64),
                                                                             "bool",
                                                                             nameof(Boolean),
                                                                             "float",
                                                                             nameof(Single),
                                                                             "double",
                                                                             nameof(Double),
                                                                             "object",
                                                                             nameof(Object),
                                                                             "decimal",
                                                                             nameof(Decimal),
                                                                             "byte",
                                                                             nameof(Byte),
                                                                             "sbyte",
                                                                             nameof(SByte),
                                                                         };

        private static readonly Lazy<MapData> MappedData = new Lazy<MapData>();

        private static readonly string[] TaskParts = Constants.Comments.GenericTaskReturnTypeStartingPhraseTemplate.FormatWith("task", "|").Split('|');

        public override string FixableDiagnosticId => "MiKo_2035";

        public static void LoadData() => GC.KeepAlive(MappedData.Value);

        protected override Task<SyntaxNode> GenericCommentAsync(XmlElementSyntax comment, string memberName, GenericNameSyntax returnType, Document document, CancellationToken cancellationToken)
        {
            var preparedComment = PrepareComment(comment);

            var updatedComment = GenericComment(preparedComment, returnType);

            var cleanedComment = CleanupComment(updatedComment);

            return Task.FromResult<SyntaxNode>(cleanedComment);
        }

        protected override Task<SyntaxNode> NonGenericCommentAsync(XmlElementSyntax comment, string memberName, TypeSyntax returnType, Document document, CancellationToken cancellationToken)
        {
            XmlElementSyntax preparedComment = returnType is ArrayTypeSyntax arrayType
                                               ? PrepareArrayComment(comment, arrayType)
                                               : PrepareComment(comment);

            var updatedComment = NonGenericComment(preparedComment, returnType);

            var cleanedComment = CleanupComment(updatedComment);

            return Task.FromResult<SyntaxNode>(cleanedComment);
        }

        private static XmlElementSyntax PrepareComment(XmlElementSyntax comment)
        {
            var adjustedComment = CommentWithContent(comment, comment.Content);

            adjustedComment = Comment(adjustedComment, MappedData.Value.PreparationMap);

            return Comment(adjustedComment, MappedData.Value.ReplacementMap);
        }

        private static XmlElementSyntax PrepareArrayComment(XmlElementSyntax comment, ArrayTypeSyntax arrayType)
        {
            if (arrayType.ElementType.IsByte())
            {
                return PrepareByteArrayComment(comment);
            }

            var preparedComment = Comment(comment, MappedData.Value.SpecialArrayReplacementMap);

            return PrepareComment(preparedComment);
        }

        private static XmlElementSyntax PrepareByteArrayComment(XmlElementSyntax comment)
        {
            var preparedComment = Comment(comment, MappedData.Value.ByteArrayReplacementMap);

            var contents = preparedComment.Content;
            var count = contents.Count;

            if (count > 1 && contents[1].IsSeeCref("byte") && contents[0].IsWhiteSpaceOnlyText())
            {
                // inspect the continue text and - if necessary - clean it up
                if (count > 2 && contents[2] is XmlTextSyntax continueText)
                {
                    var token = continueText.TextTokens.First();
                    var text = token.ValueText;

                    if (text.StartsWithAny(MappedData.Value.ByteArrayContinueTexts, StringComparison.OrdinalIgnoreCase))
                    {
                        var fixedText = text.AsCachedBuilder().Without(MappedData.Value.ByteArrayContinueTexts).ToStringAndRelease();
                        var newContinueText = continueText.ReplaceToken(token, token.WithText(fixedText));

                        preparedComment = preparedComment.ReplaceNode(continueText, newContinueText);
                    }
                }

                // remove the <see cref="byte"/> element
                preparedComment = preparedComment.Without(preparedComment.Content[1]);
            }

            return preparedComment;
        }

        private static XmlElementSyntax CleanupComment(XmlElementSyntax comment)
        {
            return Comment(comment, MappedData.Value.CleanupMap);
        }

        private static XmlElementSyntax GenericComment(XmlElementSyntax preparedComment, GenericNameSyntax returnType)
        {
            // it's either a task or a generic collection
            var returnTypeValue = returnType.Identifier.ValueText;

            if (returnTypeValue is nameof(Task))
            {
                // it is a task, so inspect the typ argument to check if it is an array type
                var middlePart = GetGenericCommentMiddlePart(returnType);

                return CommentStartingWith(preparedComment, TaskParts[0], SeeCrefTaskResult(), TaskParts[1] + middlePart);
            }

            if (returnType.GetName() is "IEnumerable")
            {
                return CommentStartingWith(preparedComment, Constants.Comments.EnumerableReturnTypeStartingPhrase);
            }

            var startingPhrase = Constants.Comments.CollectionReturnTypeStartingPhrase;

            var preparedCommentContent = preparedComment.Content;

            if (preparedCommentContent.FirstOrDefault() is XmlTextSyntax xmlText)
            {
                if (xmlText.GetTextTrimmed().IsNullOrEmpty())
                {
                    return CommentWithContent(preparedComment, preparedCommentContent.Replace(xmlText, startingPhrase.AsXmlText().WithTriviaFrom(xmlText)));
                }
            }

            if (returnType.TypeArgumentList.Arguments.Count is 1)
            {
                var typeName = GetGenericTypeArgumentTypeName(returnType);

                if (WellKnownTypeNames.Contains(typeName) is false)
                {
                    var text = typeName.AsCachedBuilder()
                                       .AdjustFirstWord(FirstWordAdjustment.MakePlural)
                                       .SeparateWords(Constants.Space, FirstWordAdjustment.StartLowerCase)
                                       .ToStringAndRelease();

                    if (text.Length > 0)
                    {
                        startingPhrase = startingPhrase + text + Constants.SingleSpace + Constants.Comments.ThatContainsTerm + Constants.SingleSpace;
                    }
                }
            }

            return CommentStartingWith(preparedComment, startingPhrase);
        }

        private static XmlElementSyntax NonGenericComment(XmlElementSyntax preparedComment, TypeSyntax returnType)
        {
            var startingPhrase = GetNonGenericMiddlePart(returnType);

            var content = preparedComment.Content;

            if (content.FirstOrDefault() is XmlTextSyntax xmlText)
            {
                const string Phrase = " that represents ";

                var text = xmlText.GetTextTrimmed();

                var index = text.IndexOf(Phrase, StringComparison.Ordinal);

                if (index > 0)
                {
                    var newStartPhrase = startingPhrase.ConcatenatedWith(text.AsSpan(index + Phrase.Length));

                    return CommentWithContent(preparedComment, content.Replace(xmlText, newStartPhrase.AsXmlText().WithTriviaFrom(xmlText)));
                }
            }

            return CommentStartingWith(preparedComment, startingPhrase);
        }

        private static string GetGenericTypeArgumentTypeName(GenericNameSyntax returnType)
        {
            var type = returnType.TypeArgumentList.Arguments[0];

            if (type is ArrayTypeSyntax arrayType)
            {
                type = arrayType.ElementType;
            }

            var name = type.GetName();

            if (returnType.Parent is MethodDeclarationSyntax m && m.ConstraintClauses is SyntaxList<TypeParameterConstraintClauseSyntax> clauses)
            {
                for (int index = 0, count = clauses.Count; index < count; index++)
                {
                    var clause = clauses[index];

                    if (name == clause.GetName())
                    {
                        var constraints = clause.Constraints;

                        if (constraints.OfType<TypeConstraintSyntax>().FirstOrDefault() is TypeConstraintSyntax constraint)
                        {
                            // seems we have a 'where T : xyz' clause
                            return constraint.Type.GetName();
                        }

                        if (constraints.OfType<ClassOrStructConstraintSyntax>().FirstOrDefault() is ClassOrStructConstraintSyntax classConstraint)
                        {
                            return classConstraint.IsKind(SyntaxKind.ClassConstraint)
                                   ? "object"
                                   : "value"; // it is a struct
                        }
                    }
                }
            }

            return name;
        }

        private static string GetGenericCommentMiddlePart(GenericNameSyntax returnType)
        {
            var argument = returnType.TypeArgumentList.Arguments[0];

            if (argument is ArrayTypeSyntax arrayType)
            {
                return arrayType.ElementType.IsByte()
                       ? Constants.Comments.ByteArrayReturnTypeStartingPhraseALowerCase
                       : Constants.Comments.ArrayReturnTypeStartingPhraseALowerCase;
            }

            return Constants.Comments.CollectionReturnTypeStartingPhraseLowerCase;
        }

        private static string GetNonGenericMiddlePart(TypeSyntax returnType)
        {
            if (returnType is ArrayTypeSyntax arrayType)
            {
                return arrayType.ElementType.IsByte()
                       ? Constants.Comments.ByteArrayReturnTypeStartingPhrase[0]
                       : Constants.Comments.ArrayReturnTypeStartingPhrase[0];
            }

            return returnType.GetName() is "IEnumerable"
                   ? Constants.Comments.EnumerableReturnTypeStartingPhrase
                   : Constants.Comments.CollectionReturnTypeStartingPhrase;
        }

//// ncrunch: rdi off
//// ncrunch: no coverage start

        private sealed class MapData
        {
#pragma warning disable SA1401 // Fields should be private
            public readonly ReplacementMap ReplacementMap;
            public readonly ReplacementMap ByteArrayReplacementMap;
            public readonly ReplacementMap SpecialArrayReplacementMap;
            public readonly string[] ByteArrayContinueTexts;
            public readonly ReplacementMap PreparationMap;
            public readonly ReplacementMap CleanupMap;
#pragma warning restore SA1401 // Fields should be private

#pragma warning disable CA1861
            public MapData()
            {
                var phrases = CreatePhrases().ToHashSet(); // TODO RKN: Order by 'A', 'An ' and 'The '

                ReplacementMap = new ReplacementMap(
                                                "MiKo_2035_Replace",
                                                AlmostCorrectTaskReturnTypeStartingPhrases.ConcatenatedWith(
                                                                                                        "A task that can be used to await.",
                                                                                                        "A task that can be used to await",
                                                                                                        "A task to await.",
                                                                                                        "A task to await",
                                                                                                        "An awaitable task.",
                                                                                                        "An awaitable task")
                                                                                          .Concat(phrases)
                                                                                          .Select(_ => new Pair(_))
                                                                                          .OrderDescendingByLengthAndText(_ => _.Key),
                                                _ => GetTermsForQuickLookup(_, quickLookupMode: QuickLookupMode.Contains));

                ByteArrayReplacementMap = new ReplacementMap(
                                                         "MiKo_2035_ByteArray_Replace",
                                                         AlmostCorrectTaskReturnTypeStartingPhrases.ConcatenatedWith(
                                                                                                                 "A array of byte containing ",
                                                                                                                 "A array of byte that contains ",
                                                                                                                 "A array of byte which contains ",
                                                                                                                 "A array of bytes containing ",
                                                                                                                 "A array of bytes that contains ",
                                                                                                                 "A array of bytes which contains ",
                                                                                                                 "A array of ",
                                                                                                                 "A array with ",
                                                                                                                 "An array of byte containing ",
                                                                                                                 "An array of byte that contains ",
                                                                                                                 "An array of byte which contains ",
                                                                                                                 "An array of bytes containing ",
                                                                                                                 "An array of bytes that contains ",
                                                                                                                 "An array of bytes which contains ",
                                                                                                                 "An array of ",
                                                                                                                 "An array with ",
                                                                                                                 "Array of ",
                                                                                                                 "Array with ",
                                                                                                                 "The array of byte containing ",
                                                                                                                 "The array of byte that contains ",
                                                                                                                 "The array of byte which contains ",
                                                                                                                 "The array of bytes containing ",
                                                                                                                 "The array of bytes that contains ",
                                                                                                                 "The array of bytes which contains ",
                                                                                                                 "The array of ",
                                                                                                                 "The array with ")
                                                                                                   .Select(_ => new Pair(_))
                                                                                                   .OrderDescendingByLengthAndText(_ => _.Key),
                                                         _ => GetTermsForQuickLookup(_, quickLookupMode: QuickLookupMode.Contains));

                ByteArrayContinueTexts = new[]
                                             {
                                                 "s containing ",
                                                 "s that contains ",
                                                 "s which contains ",
                                                 " containing ",
                                                 " that contains ",
                                                 " which contains ",
                                             };

                SpecialArrayReplacementMap = new ReplacementMap("MiKo_2035_Special", new[] { new Pair(Constants.Comments.CollectionReturnTypeStartingPhrase, Constants.Comments.ArrayReturnTypeStartingPhraseA) }, _ => _.ToArray(__ => __.Key));

                PreparationMap = new ReplacementMap("MiKo_2035_Prepare", new[] { new Pair("trivia array", "#1#") }, _ => _.ToArray(__ => __.Key));

                CleanupMap = new ReplacementMap(
                                            "MiKo_2035_Cleanup",
                                            new[]
                                                {
                                                    new Pair("#1#", "trivia"),
                                                    new Pair("the modified set", "elements from the original set"),
                                                    new Pair("the the", "the"),
                                                    new Pair("a the", "the"),
                                                    new Pair("an the", "the"),
                                                    new Pair(" of gets ", " of "),
                                                    new Pair(" of get ", " of "),
                                                    new Pair(" contains gets ", " contains "),
                                                    new Pair(" contains get ", " contains "),
                                                },
                                            _ => _.ToArray(__ => __.Key));
            }
#pragma warning restore CA1861

            private static IEnumerable<string> CreatePhrases()
            {
                var startingWords = new[] { "a", "an", "the", "a new", "the new" };
                var modifications = new[] { "readonly", "read-only", "read only", "filtered", "concurrent", "single" };
                var collections = new[]
                                      {
                                          "array", "arraylist", "array list", "list",  "collection", "dictionary", "enumerable", "enumerable collection", "syntax list", "separated syntax list", "immutable array",
                                          "hash set", "hash table", "hashed set", "hashed table", "hashing set", "hashing table", "hashset", "hashSet", "hashtable", "hashTable",
                                          "map", "queue", "stack", "bag",
                                      };
                var prepositions = new[] { "of", "with", "that contains", "which contains", "that holds", "which holds", "containing", "holding" };

                foreach (var collection in collections)
                {
                    foreach (var preposition in prepositions)
                    {
                        var phrase = string.Concat(collection, Constants.SingleSpace, preposition, Constants.SingleSpace);

                        yield return phrase;
                        yield return phrase.ToUpperCaseAt(0);

                        foreach (var modification in modifications)
                        {
                            var modificationPhrase = string.Concat(modification, Constants.SingleSpace, phrase);

                            yield return modificationPhrase;
                            yield return modificationPhrase.ToUpperCaseAt(0);

                            foreach (var startingWord in startingWords)
                            {
                                var shortStartingPhrase = string.Concat(startingWord, Constants.SingleSpace, collection, Constants.SingleSpace);

                                yield return shortStartingPhrase;
                                yield return shortStartingPhrase.ToUpperCaseAt(0);

                                var modifiedStartingPhrase = string.Concat(startingWord, Constants.SingleSpace, modificationPhrase);

                                yield return modifiedStartingPhrase;
                                yield return modifiedStartingPhrase.ToUpperCaseAt(0);

                                var startingPhrase = string.Concat(startingWord, Constants.SingleSpace, phrase);

                                if (startingPhrase is Constants.Comments.CollectionReturnTypeStartingPhraseLowerCase)
                                {
                                    // we do not want to have that as that is the correct phrase which we shall not replace
                                }
                                else
                                {
                                    yield return startingPhrase;
                                    yield return startingPhrase.ToUpperCaseAt(0);
                                }
                            }
                        }
                    }
                }
            }
        }
//// ncrunch: no coverage end
//// ncrunch: rdi default
    }
}