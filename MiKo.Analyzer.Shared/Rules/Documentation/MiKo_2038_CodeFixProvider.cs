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
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MiKo_2038_CodeFixProvider)), Shared]
    public sealed class MiKo_2038_CodeFixProvider : SummaryDocumentationCodeFixProvider
    {
//// ncrunch: rdi off

        private static readonly string[] CommandStartingPhrases = CreateCommandStartingPhrases().Except(Constants.Comments.CommandSummaryStartingPhrase).ToArray();

        private static readonly ReplacementMap CommandReplacementMap = new ReplacementMap("MiKo_2038_Replace", CreateCommandReplacementMapEntries(CommandStartingPhrases).OrderDescendingByLengthAndText(_ => _.Key), _ => GetTermsForQuickLookup(_));

        private static readonly ReplacementMap CleanupMap = new ReplacementMap(
                                                                           "MiKo_2038_Cleanup",
                                                                           new[]
                                                                               {
                                                                                   new Pair(" commands for ", Constants.SingleSpace),
                                                                                   new Pair(" command for ", Constants.SingleSpace),
                                                                                   new Pair(" can in ", " can be used in "),
                                                                                   new Pair(" can with ", " can be used with "),
                                                                                   new Pair(" can wrap for ", " can wrap "),
                                                                                   new Pair(" can be needed for ", " can support "),
                                                                                   new Pair(" can need for ", " can support "),
                                                                                   new Pair(" can a ", " can "),
                                                                                   new Pair(" can an ", " can "),
                                                                                   new Pair(" can the ", " can "),
                                                                                   new Pair(" can extend of ", " can extend "),
                                                                                   new Pair(" export and in ", " in "),
                                                                                   new Pair(" in context menu usable extension of ", " be used within a context menu of "),
                                                                                   new Pair(" in context menu useable extension of ", " be used within a context menu of "),
                                                                                   new Pair(" in context-menu usable extension of ", " be used within a context menu of "),
                                                                                   new Pair(" in context-menu useable extension of ", " be used within a context menu of "),
                                                                                   new Pair(" can be used be used ", " can be used "),
                                                                                   new Pair(" can can ", " can "),
                                                                                   new Pair(" can must be ", " can be "),
                                                                                   new Pair(" can be used to ", " can "),
                                                                               },
                                                                           _ => GetTermsForQuickLookup(_));

//// ncrunch: rdi default

        public override string FixableDiagnosticId => "MiKo_2038";

        internal static bool CanFix(in ReadOnlySpan<char> text) => text.StartsWithAny(CommandStartingPhrases, StringComparison.OrdinalIgnoreCase);

        internal static SyntaxNode GetUpdatedSyntax(SyntaxNode syntax)
        {
            if (syntax is XmlElementSyntax element)
            {
                var preparedComment = Comment(element, CommandReplacementMap, FirstWordAdjustment.StartLowerCase);
                var updatedComment = CommentStartingWith(preparedComment, Constants.Comments.CommandSummaryStartingPhrase, FirstWordAdjustment.StartLowerCase | FirstWordAdjustment.MakeInfinite);
                var cleanedComment = Comment(updatedComment, CleanupMap);

                return cleanedComment;
            }

            return syntax;
        }

        protected override Task<SyntaxNode> GetUpdatedSyntaxAsync(SyntaxNode syntax, Diagnostic issue, Document document, CancellationToken cancellationToken)
        {
            var updatedSyntax = GetUpdatedSyntax(syntax);

            return Task.FromResult(updatedSyntax);
        }

//// ncrunch: rdi off

        private static HashSet<string> CreateCommandStartingPhrases()
        {
            var result = new HashSet<string>(StringComparer.Ordinal);

            var phrases = CreateCommandStartingPhrasesLocal();

            foreach (var phrase in phrases)
            {
                result.Add(phrase.ToUpperCaseAt(0));
                result.Add(phrase.ToLowerCaseAt(0));
            }

            return result;

            IEnumerable<string> CreateCommandStartingPhrasesLocal()
            {
                var adverbs = new[]
                                  {
                                      string.Empty,
                                      "standard ", "standard-",
                                      "toggle ", "toggle-",
                                      "backstage ", "backstage-",
                                      "back-stage ", "back-stage-",
                                      "sync ", "sync-",
                                      "synchronous ",
                                      "async ", "async-",
                                      "asynchronous ",
                                      "helper ", "helper-",
                                      "base ", "base-",
                                      "sub ", "sub-",
                                  };

                foreach (var adverb in adverbs)
                {
                    yield return "A " + adverb + "command ";
                    yield return "An " + adverb + "command ";
                    yield return "The " + adverb + "command ";
                    yield return "This " + adverb + "command ";

                    yield return (adverb + "command ").ToUpperCaseAt(0);

                    yield return "Base class for " + adverb + "commands ";
                    yield return "Base class for " + adverb;
                    yield return "Base class for ";

                    yield return "Base class for the " + adverb + "commands ";
                    yield return "Base class for the " + adverb;
                    yield return "Base class for the ";
                }

                yield return "A class ";
                yield return "The class ";
                yield return "This class ";

                yield return "Command base class ";
                yield return "A command base class ";
                yield return "An command base class ";
                yield return "The command base class ";

                var articles = new[] { "a ", "an ", "the " };

                foreach (var adverb in adverbs)
                {
                    yield return "A interface for " + adverb + "commands ";
                    yield return "An interface for " + adverb + "commands ";
                    yield return "The interface for " + adverb + "commands ";
                    yield return "Interface for " + adverb + "commands ";
                    yield return "Interface for " + adverb + "command ";

                    yield return "Represents " + adverb + "command ";

                    foreach (var article in articles)
                    {
                        yield return "A interface for " + article + adverb + "command ";
                        yield return "An interface for " + article + adverb + "command ";
                        yield return "The interface for " + article + adverb + "command ";
                        yield return "Interface for " + article + adverb + "command ";

                        yield return "Represents " + article + adverb + "command ";
                    }
                }

                yield return "Provides functionality ";
                yield return "Provides a functionality ";
                yield return "Provides an functionality ";
                yield return "Provides the functionality ";

                yield return "A interface ";
                yield return "An interface ";
                yield return "The interface ";
                yield return "Interface ";
            }
        }

        // ReSharper disable once ParameterTypeCanBeEnumerable.Local
        private static HashSet<Pair> CreateCommandReplacementMapEntries(string[] commandStartingPhrases)
        {
            var middleParts = new[]
                                  {
                                      "that can",
                                      "that is used to",
                                      "that is used for",
                                      "that is able to",
                                      "that is capable to",
                                      "that is capable for",
                                      "that's used to",
                                      "that's used for",
                                      "that's able to",
                                      "that's capable to",
                                      "that's capable for",
                                      "that must be used to",
                                      "that must be used for",
                                      "that must",
                                      "that offers to",
                                      "that tries to",
                                      "that will",
                                      "that",
                                      "which can",
                                      "which is able to",
                                      "which is capable to",
                                      "which is capable for",
                                      "which is used to",
                                      "which is used for",
                                      "which offers to",
                                      "which tries to",
                                      "which will",
                                      "which",
                                      "will",
                                      "to be able to",
                                      "to",
                                      "for",
                                      "can be used to",
                                      "can be used for",
                                      "is used to",
                                      "is used for",
                                      "used to",
                                      "used for",
                                      "is able to",
                                      "is capable to",
                                      "is capable for",
                                      "capable to",
                                      "capable for",
                                      "able to",
                                      "offers to",
                                      "tries to",
                                  };

            var results = new HashSet<Pair>();

            foreach (var phrase in commandStartingPhrases)
            {
                var start = phrase.AsSpan().Trim().ToString();

                foreach (var middle in middleParts)
                {
                    results.Add(new Pair(string.Concat(start, Constants.SingleSpace, middle, Constants.SingleSpace)));
                }

                results.Add(new Pair(string.Concat(start, Constants.SingleSpace)));
            }

            results.Add(new Pair("Offers to "));
            results.Add(new Pair("Tries to "));

            return results;
        }
    }

//// ncrunch: rdi default
}