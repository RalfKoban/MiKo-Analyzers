using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;

// ncrunch: rdi off
// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
namespace MiKoSolutions.Analyzers
{
    /// <summary>
    /// Provides a set of <see langword="static"/> methods for <see cref="Diagnostic"/>s.
    /// </summary>
    internal static class DiagnosticExtensions
    {
        /// <summary>
        /// Gets the text that would be squiggled within Visual Studio for the given <see cref="Diagnostic"/>.
        /// </summary>
        /// <param name="value">
        /// The <see cref="Diagnostic"/> to get the squiggled text for.
        /// </param>
        /// <returns>
        /// A <see cref="string"/> that contains the squiggled text.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static string GetSquiggledText(this Diagnostic value) => value.Location.GetText();

        /// <summary>
        /// Determines whether the given <see cref="Diagnostic"/> is reported for the given <see cref="SyntaxTrivia"/>.
        /// </summary>
        /// <param name="value">
        /// The <see cref="Diagnostic"/> to inspect.
        /// </param>
        /// <param name="trivia">
        /// The <see cref="SyntaxTrivia"/> to inspect.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the given <see cref="Diagnostic"/> is reported for the given <see cref="SyntaxTrivia"/>; otherwise, <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsReportedFor(this Diagnostic value, in SyntaxTrivia trivia) => value.Location == trivia.GetLocation();

        /// <summary>
        /// Determines whether the given <see cref="Diagnostic"/> is reported for the given <see cref="SyntaxToken"/>.
        /// </summary>
        /// <param name="value">
        /// The <see cref="Diagnostic"/> to inspect.
        /// </param>
        /// <param name="token">
        /// The <see cref="SyntaxToken"/> to inspect.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the given <see cref="Diagnostic"/> is reported for the given <see cref="SyntaxToken"/>; otherwise, <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsReportedFor(this Diagnostic value, in SyntaxToken token) => value.Location == token.GetLocation();

        /// <summary>
        /// Determines whether the given <see cref="Diagnostic"/> is reported for the given <see cref="SyntaxNode"/>.
        /// </summary>
        /// <param name="value">
        /// The <see cref="Diagnostic"/> to inspect.
        /// </param>
        /// <param name="node">
        /// The <see cref="SyntaxNode"/> to inspect.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the given <see cref="Diagnostic"/> is reported for the given <see cref="SyntaxNode"/>; otherwise, <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsReportedFor(this Diagnostic value, in SyntaxNode node) => value.Location == node.GetLocation();

        /// <summary>
        /// Determines whether the given <see cref="Diagnostic"/> contains the given entry in its <see cref="Diagnostic.Properties"/>.
        /// </summary>
        /// <param name="value">
        /// The <see cref="Diagnostic"/> to inspect.
        /// </param>
        /// <param name="entry">
        /// The entry that shall be contained in the <see cref="Diagnostic.Properties"/> of <paramref name="value"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if <paramref name="entry"/> is contained in the <see cref="Diagnostic.Properties"/> of <paramref name="value"/>; otherwise, <see langword="false"/>.
        /// </returns>
        internal static bool Has(this Diagnostic value, string entry)
        {
            var dictionary = value.Properties;

            return dictionary.Count > 0 && dictionary.ContainsKey(entry);
        }
    }
}