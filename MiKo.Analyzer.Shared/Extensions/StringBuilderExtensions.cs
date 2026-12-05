using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

using MiKoSolutions.Analyzers.Linguistics;

// for performance reasons we switch of RDI and NCrunch instrumentation
//// ncrunch: rdi off
//// ncrunch: no coverage start
// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
namespace MiKoSolutions.Analyzers
{
    /// <summary>
    /// Provides a set of <see langword="static"/> methods for <see cref="StringBuilder"/>s.
    /// </summary>
    internal static class StringBuilderExtensions
    {
        /// <summary>
        /// The shared character array pool used for temporary buffer allocations to improve performance and reduce memory allocations.
        /// </summary>
        private static readonly ArrayPool<char> SharedPool = ArrayPool<char>.Shared;

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where the first word is adjusted according to the specified adjustment.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="adjustment">
        /// A bitwise combination of the enumeration members that specifies the adjustment to apply to the first word.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where the first word is adjusted according to the specified adjustment.
        /// </returns>
        public static StringBuilder AdjustFirstWord(this StringBuilder value, in FirstWordAdjustment adjustment)
        {
            if (value.IsNullOrEmpty() || value[0] is '<')
            {
                return value;
            }

            // only keep it if there is already a leading space (otherwise it may be on the same line without any leading space, and we would fix it in a wrong way)
            var wantedLeadingSpaces = adjustment.HasSet(FirstWordAdjustment.KeepSingleLeadingSpace) ? 1 : 0;

            value.TrimLeadingSpacesTo(wantedLeadingSpaces);

            if (value.Length <= wantedLeadingSpaces)
            {
                // nothing more to adjust
                return value;
            }

            if (adjustment.HasSet(FirstWordAdjustment.StartLowerCase))
            {
                value.StartLowerCase();
            }
            else if (adjustment.HasSet(FirstWordAdjustment.StartUpperCase))
            {
                value.StartUpperCase();
            }

            if (adjustment.HasSet(FirstWordAdjustment.MakeInfinite))
            {
                value.MakeInfinite();
            }
            else if (adjustment.HasSet(FirstWordAdjustment.MakePlural))
            {
                value.MakePlural();
            }
            else if (adjustment.HasSet(FirstWordAdjustment.MakeThirdPersonSingular))
            {
                value.MakeThirdPersonSingular();
            }

            return value;
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where the word following the specified phrase is adjusted according to the specified adjustment.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="phrase">
        /// The phrase after which the word gets adjusted.
        /// </param>
        /// <param name="adjustment">
        /// A bitwise combination of the enumeration members that specifies the adjustment to apply to the word following the phrase.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where the word following the specified phrase is adjusted according to the specified adjustment.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder AdjustWordAfter(this StringBuilder value, string phrase, in FirstWordAdjustment adjustment) => value.AdjustWordAfter(phrase.AsSpan(), adjustment);

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where the word following the specified phrase is adjusted according to the specified adjustment.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="phrase">
        /// The phrase after which the word gets adjusted.
        /// </param>
        /// <param name="adjustment">
        /// A bitwise combination of the enumeration members that specifies the adjustment to apply to the word following the phrase.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where the word following the specified phrase is adjusted according to the specified adjustment.
        /// </returns>
        public static StringBuilder AdjustWordAfter(this StringBuilder value, in ReadOnlySpan<char> phrase, in FirstWordAdjustment adjustment)
        {
            if (phrase.IsEmpty)
            {
                return value;
            }

            var length = value.Length;
            var buffer = SharedPool.Rent(length);

            value.CopyTo(0, buffer, 0, length);

            ReadOnlySpan<char> bufferSpan = buffer.AsSpan(0, length);

            var phraseStartCharacter = phrase[0];
            var phraseStartIndex = bufferSpan.IndexOf(phraseStartCharacter);

            if (phraseStartIndex <= -1)
            {
                return value;
            }

            var phraseLength = phrase.Length;
            var phraseEndCharacter = phrase[phraseLength - 1];

            for (var index = phraseStartIndex; index < length; index++)
            {
                if (bufferSpan[index] != phraseStartCharacter)
                {
                    continue;
                }

                var phraseEndIndex = index + phraseLength - 1;

                if (phraseEndIndex >= length || bufferSpan[phraseEndIndex] != phraseEndCharacter)
                {
                    continue;
                }

                if (bufferSpan.Slice(index, phraseLength).SequenceEqual(phrase))
                {
                    // get next word (separated by '_', or by ' ' for sentences)
                    var nextWordStartIndex = phraseEndIndex + 1;

                    // index is relative to the slice, so it needs to be checked for '-1' (not found) before it can be converted into an absolute index
                    var nextWordEndIndex = bufferSpan.Slice(nextWordStartIndex).IndexOfAny(Constants.Underscore, Constants.Space);

                    if (nextWordEndIndex >= 0)
                    {
                        // convert to an absolute index; '-1' is done here (not above) so the 'not found' case stays clearly separated
                        nextWordEndIndex += nextWordStartIndex - 1;

                        if (nextWordEndIndex > 0)
                        {
                            var nextWordLength = nextWordEndIndex - nextWordStartIndex + 1;

                            var nextWord = bufferSpan.Slice(nextWordStartIndex, nextWordLength);
                            var adjustedWord = nextWord.AdjustFirstWord(adjustment);

                            // cut it out
                            value.Remove(nextWordStartIndex, nextWordLength);

                            // insert word adjusted by 'handling' using 'AdjustFirstWord'
                            value.Insert(nextWordStartIndex, adjustedWord);

                            break;
                        }
                    }
                }
            }

            SharedPool.Return(buffer);

            return value;
        }

        /// <summary>
        /// Determines whether the text ends with the specified ending.
        /// </summary>
        /// <param name="value">
        /// The text to examine.
        /// </param>
        /// <param name="ending">
        /// The ending to check for.
        /// </param>
        /// <param name="comparison">
        /// One of the enumeration members that specifies the comparison rules to use.
        /// The default is <see cref="StringComparison.Ordinal"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the text ends with the specified ending; otherwise, <see langword="false"/>.
        /// </returns>
        public static bool EndsWith(this StringBuilder value, string ending, in StringComparison comparison = StringComparison.Ordinal)
        {
            if (ending.IsNullOrEmpty())
            {
                return false;
            }

            var valueLength = value.Length;
            var endingLength = ending.Length;

            if (valueLength >= endingLength)
            {
                var end = value.ToString(valueLength - endingLength, endingLength);

                return end.AsSpan().Equals(ending.AsSpan(), comparison);
            }

            return false;
        }

        /// <summary>
        /// Gets the first word from the text.
        /// </summary>
        /// <param name="value">
        /// The text to get the first word from.
        /// </param>
        /// <param name="whitespacesBefore">
        /// On successful return, contains the number of whitespaces before the first word.
        /// </param>
        /// <returns>
        /// A <see cref="string"/> that contains the first word from the text.
        /// </returns>
        public static string FirstWord(this StringBuilder value, out int whitespacesBefore)
        {
            if (value.IsNullOrEmpty())
            {
                whitespacesBefore = 0;

                return string.Empty;
            }

            // 1. Find word begin
            whitespacesBefore = value.CountLeadingWhitespaces();

            // 2. Find word end
            var wordLength = 0;

            for (int i = whitespacesBefore, length = value.Length; i < length; i++)
            {
                var c = value[i];

                if (c.IsWhiteSpace() || c.IsSentenceEnding())
                {
                    break;
                }

                wordLength++;
            }

            // 3. Cut word
            return value.ToString(whitespacesBefore, wordLength);
        }

        /// <summary>
        /// Determines whether the text contains any whitespace characters.
        /// </summary>
        /// <param name="value">
        /// The text to examine.
        /// </param>
        /// <param name="start">
        /// The zero-based starting position to begin checking.
        /// The default is <c>0</c>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the text contains any whitespace characters; otherwise, <see langword="false"/>.
        /// </returns>
        public static bool HasWhitespaces(this StringBuilder value, int start = 0)
        {
            if (value.IsNullOrEmpty())
            {
                return false;
            }

            for (var length = value.Length; start < length; start++)
            {
                if (value[start].IsWhiteSpace())
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Inserts the textual representation of a specified Unicode character into the given builder at the specified character position.
        /// </summary>
        /// <param name="value">
        /// The <see cref="StringBuilder"/> to use.
        /// </param>
        /// <param name="character">
        /// The value to insert.
        /// </param>
        /// <param name="position">
        /// The position within <paramref name="value"/> to insert multiple <paramref name="character"/> into.
        /// </param>
        /// <param name="count">
        /// The amount of times the <paramref name="character"/> shall be inserted into <paramref name="value"/>.
        /// </param>
        /// <returns>
        /// The <see cref="StringBuilder"/> containing the inserted values.
        /// </returns>
        public static StringBuilder InsertMultiple(this StringBuilder value, in char character, in int position, int count)
        {
            if (count < 0)
            {
                Throw.ArgumentOutOfRange(nameof(count), count, "Negative values are not allowed.");
            }

            while (count > 0)
            {
                value.Insert(position, character);

                count--;
            }

            return value;
        }

        /// <summary>
        /// Determines whether the text is <see langword="null"/> or empty.
        /// </summary>
        /// <param name="value">
        /// The text to examine.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the text is <see langword="null"/> or empty; otherwise, <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrEmpty(this StringBuilder value) => value is null || value.Length is 0;

        /// <summary>
        /// Determines whether the text is <see langword="null"/>, empty, or consists only of whitespace characters.
        /// </summary>
        /// <param name="value">
        /// The text to examine.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the text is <see langword="null"/>, empty, or consists only of whitespace characters; otherwise, <see langword="false"/>.
        /// </returns>
        public static bool IsNullOrWhiteSpace(this StringBuilder value) => value is null || value.CountLeadingWhitespaces() == value.Length;

        /// <summary>
        /// Determines whether the text consists of a single word without any whitespace characters.
        /// </summary>
        /// <param name="value">
        /// The text to examine.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the text consists of a single word without any whitespace characters; otherwise, <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsSingleWord(this StringBuilder value) => value?.HasWhitespaces() is false;

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all occurrences of the specified keys are replaced with their corresponding values.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="map">
        /// The key-value pairs for replacement.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all occurrences of the specified keys are replaced with their corresponding values.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder ReplaceAllWithProbe(this StringBuilder value, ReplacementMap map) => value.ReplaceAllWithProbe(map.Pairs, map.Matcher);

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all occurrences of the specified keys are replaced with their corresponding values.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="replacementPairs">
        /// The key-value pairs for replacement.
        /// </param>
        /// <param name="matcher">
        /// The (optional) matcher to invoke to see if the text contains a specific text pattern.
        /// The default is <see langword="null"/>.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all occurrences of the specified keys are replaced with their corresponding values.
        /// </returns>
        public static StringBuilder ReplaceAllWithProbe(this StringBuilder value, in ReadOnlySpan<Pair> replacementPairs, AhoCorasickMatcher matcher = null)
        {
            if (value.IsNullOrEmpty())
            {
                return value;
            }

            char[] text = null;
            var textSpan = GetTextAsRentedArray(ref value, ref text);

            if (matcher is null || matcher.IsMatch(textSpan))
            {
                for (int index = 0, count = replacementPairs.Length; index < count; index++)
                {
                    var pair = replacementPairs[index];

                    if (textSpan.Length < pair.Key.Length)
                    {
                        // cannot be part in the replacement as the substring is too long and cannot fit
                        continue;
                    }

                    var replaceStartIndex = textSpan.QuickSubstringProbeOrdinal(pair.Key.AsSpan());

                    if (replaceStartIndex is -1)
                    {
                        continue;
                    }

                    // can be part in the replacement as value seems to fit
                    value.Replace(pair.Key, pair.Value, replaceStartIndex, value.Length - replaceStartIndex);

                    // re-assign text as we might have replaced the string, but use a different array
                    textSpan = GetTextAsRentedArray(ref value, ref text);
                }
            }

            if (text != null)
            {
                SharedPool.Return(text);
            }

            return value;
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all occurrences of the specified texts are replaced with the specified replacement.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="texts">
        /// The texts to replace.
        /// </param>
        /// <param name="replacement">
        /// The replacement text.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all occurrences of the specified texts are replaced with the specified replacement.
        /// </returns>
        public static StringBuilder ReplaceAllWithProbe(this StringBuilder value, in ReadOnlySpan<string> texts, string replacement)
        {
            if (value.IsNullOrEmpty())
            {
                return value;
            }

            char[] text = null;
            var textSpan = GetTextAsRentedArray(ref value, ref text);

            for (int index = 0, length = texts.Length; index < length; index++)
            {
                var oldValue = texts[index];

                var replaceStartIndex = textSpan.QuickSubstringProbeOrdinal(oldValue.AsSpan());

                if (replaceStartIndex is -1)
                {
                    continue;
                }

                // can be part in the replacement as value seems to fit
                value.Replace(oldValue, replacement, replaceStartIndex, value.Length - replaceStartIndex);

                // re-assign text as we might have replaced the string, but use a different array
                textSpan = GetTextAsRentedArray(ref value, ref text);
            }

            if (text != null)
            {
                SharedPool.Return(text);
            }

            return value;
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where the first occurrence of the specified value is replaced with the specified new value.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="oldValue">
        /// The text to replace.
        /// </param>
        /// <param name="newValue">
        /// The replacement text.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where the first occurrence of the specified value is replaced with the specified new value.
        /// </returns>
        public static StringBuilder ReplaceWithProbe(this StringBuilder value, string oldValue, string newValue)
        {
            if (value.IsNullOrEmpty())
            {
                return value;
            }

            if (oldValue.IsNullOrEmpty())
            {
                // cannot replace an empty value
                return value;
            }

            char[] text = null;
            var textSpan = GetTextAsRentedArray(ref value, ref text);

            var replaceStartIndex = textSpan.QuickSubstringProbeOrdinal(oldValue.AsSpan());

            // we do not need the text anymore
            if (text != null)
            {
                SharedPool.Return(text);
            }

            if (replaceStartIndex is -1)
            {
                // cannot be part in the replacement as value does not fit
                return value;
            }

            return value.Replace(oldValue, newValue, replaceStartIndex, value.Length - replaceStartIndex);
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where words are separated by the specified separator character.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="separator">
        /// The separator character to use between words.
        /// </param>
        /// <param name="firstWordAdjustment">
        /// A bitwise combination of the enumeration members that specifies the adjustment to apply to the first word.
        /// The default is <see cref="FirstWordAdjustment.None"/>.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where words are separated by the specified separator character.
        /// </returns>
        public static StringBuilder SeparateWords(this StringBuilder value, in char separator, in FirstWordAdjustment firstWordAdjustment = FirstWordAdjustment.None)
        {
            if (value.IsNullOrEmpty())
            {
                return value;
            }

            var multipleUpperCases = false;

            const int CharacterToStartWith = 1;

            for (var index = CharacterToStartWith; index < value.Length; index++)
            {
                var c = value[index];

                if (c == separator)
                {
                    // keep the existing separator
                    continue;
                }

                var isUpperCaseC = c.IsUpperCase();

                if (isUpperCaseC || c.IsNumber())
                {
                    if (index == CharacterToStartWith)
                    {
                        // multiple upper cases in a line at beginning of the name, so do not flip
                        multipleUpperCases = true;
                    }

                    var previousC = value[index - 1];

                    if (multipleUpperCases)
                    {
                        // let's see if we start with an IXyz interface
                        if (previousC is 'I')
                        {
                            // seems we are in an IXyz interface
                            multipleUpperCases = false;

                            continue;
                        }

                        if (isUpperCaseC && previousC.IsNumber())
                        {
                            // nothing to do here
                        }
                        else
                        {
                            // multiple upper cases in a line, so do not flip
                            continue;
                        }
                    }

                    // let's consider an upper-case 'A' as a special situation as that is a single word
                    var isSpecialCharA = c is 'A';

                    multipleUpperCases = isSpecialCharA is false;

                    var nextC = c.ToLowerCase();

                    var nextIndex = index + 1;

                    if ((nextIndex >= value.Length || (nextIndex < value.Length && value[nextIndex].IsUpperCaseLetter())) && isSpecialCharA is false)
                    {
                        // multiple upper cases in a line, so do not flip
                        nextC = c;
                    }

                    if (previousC == separator)
                    {
                        value[index] = nextC;
                    }
                    else
                    {
                        // only add an underline if we not already have one
                        value[index] = separator;
                        index++;

                        value.Insert(index, nextC);
                    }
                }
                else
                {
                    if (multipleUpperCases)
                    {
                        if (value[index - 1].IsUpperCaseLetter())
                        {
                            // we are behind multiple upper cases in a line, so add an underline
                            value[index] = separator;
                            index++;

                            value.Insert(index, c);
                        }
                    }

                    multipleUpperCases = false;
                }
            }

            return value.AdjustFirstWord(firstWordAdjustment);
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where the specified character is lower-case.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="index">
        /// The zero-based index inside <paramref name="value"/> that is changed to lower-case.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where the specified character at <paramref name="index"/> is lower-case.
        /// </returns>
        public static StringBuilder ToLowerCaseAt(this StringBuilder value, in int index)
        {
            if (value != null && index >= 0 && index < value.Length)
            {
                value[index] = value[index].ToLowerCase();
            }

            return value;
        }

        /// <summary>
        /// Converts the text to a <see cref="string"/> and releases the <see cref="StringBuilder"/> back to the cache.
        /// </summary>
        /// <param name="value">
        /// The text to convert.
        /// </param>
        /// <returns>
        /// A <see cref="string"/> representation of the text.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string ToStringAndRelease(this StringBuilder value) => StringBuilderCache.GetStringAndRelease(value);

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where the specified character is upper-case.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="index">
        /// The zero-based index inside <paramref name="value"/> that is changed to upper-case.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where the specified character at <paramref name="index"/> is upper-case.
        /// </returns>
        public static StringBuilder ToUpperCaseAt(this StringBuilder value, in int index)
        {
            if (value != null && index >= 0 && index < value.Length)
            {
                value[index] = value[index].ToUpperCase();
            }

            return value;
        }

        /// <summary>
        /// Gets a <see cref="string"/> where all leading and trailing whitespace characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="string"/> that contains the text where all leading and trailing whitespace characters are removed.
        /// </returns>
        public static string Trim(this StringBuilder value)
        {
            var length = value.Length;

            if (length is 0)
            {
                return string.Empty;
            }

            var start = value.CountLeadingWhitespaces();
            var end = value.CountTrailingWhitespaces(start);

            return value.ToString(start, length - start - end);
        }

        /// <summary>
        /// Gets a <see cref="string"/> where all trailing whitespace characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="string"/> that contains the text where all trailing whitespace characters are removed.
        /// </returns>
        public static string TrimEnd(this StringBuilder value)
        {
            var length = value.Length;

            if (length is 0)
            {
                return string.Empty;
            }

            var end = value.CountTrailingWhitespaces();

            return value.ToString(0, length - end);
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all trailing occurrences of the specified characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="characters">
        /// The characters to remove from the end.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all trailing occurrences of the specified characters are removed.
        /// </returns>
        public static StringBuilder TrimEnd(this StringBuilder value, char[] characters)
        {
            for (int index = 0, length = characters.Length; index < length; index++)
            {
                var i = value.Length - 1;

                if (i >= 0 && value[i] == characters[index])
                {
                    value.Remove(i, 1);
                }
            }

            return value;
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where the specified number of characters are removed from the end.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="count">
        /// The number of characters to remove from the end.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where the specified number of characters are removed from the end.
        /// </returns>
        public static StringBuilder TrimEndBy(this StringBuilder value, in int count)
        {
            if (count is 0)
            {
                return value;
            }

            if (count < 0)
            {
                Throw.ArgumentOutOfRange(nameof(count), count, "Should be greater than zero.");
            }

            var length = value.Length;

            if (count > length)
            {
                Throw.ArgumentOutOfRange(nameof(count), count, $"Should be less than {length}.");
            }

            value.Length = length - count;

            return value;
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all leading and trailing whitespace characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all leading and trailing whitespace characters are removed.
        /// </returns>
        public static StringBuilder Trimmed(this StringBuilder value)
        {
            var length = value.Length;

            if (length is 0)
            {
                return value;
            }

            var start = value.CountLeadingWhitespaces();
            var end = value.CountTrailingWhitespaces(start);

            if (end > 0)
            {
                value.TrimEndBy(end);
            }

            if (start > 0)
            {
                value.TrimStartBy(start);
            }

            return value;
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all trailing whitespace characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all trailing whitespace characters are removed.
        /// </returns>
        public static StringBuilder TrimmedEnd(this StringBuilder value)
        {
            var length = value.Length;

            if (length is 0)
            {
                return value;
            }

            var end = value.CountTrailingWhitespaces();

            if (end is 0)
            {
                return value;
            }

            return value.TrimEndBy(end);
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all leading whitespace characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all leading whitespace characters are removed.
        /// </returns>
        public static StringBuilder TrimmedStart(this StringBuilder value)
        {
            var length = value.Length;

            if (length is 0)
            {
                return value;
            }

            var start = value.CountLeadingWhitespaces();

            return value.TrimStartBy(start);
        }

        /// <summary>
        /// Gets a <see cref="string"/> where all leading whitespace characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="string"/> that contains the text where all leading whitespace characters are removed.
        /// </returns>
        public static string TrimStart(this StringBuilder value)
        {
            var length = value.Length;

            if (length is 0)
            {
                return string.Empty;
            }

            var start = value.CountLeadingWhitespaces();

            return value.ToString(start, length - start);
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all leading occurrences of the specified characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="characters">
        /// The characters to remove from the start.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all leading occurrences of the specified characters are removed.
        /// </returns>
        public static StringBuilder TrimStart(this StringBuilder value, char[] characters)
        {
            for (int index = 0, length = characters.Length; index < length; index++)
            {
                if (value.Length > 0 && value[0] == characters[index])
                {
                    value.Remove(0, 1);
                }
            }

            return value;
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where the specified number of characters are removed from the start.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="count">
        /// The number of characters to remove from the start.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where the specified number of characters are removed from the start.
        /// </returns>
        public static StringBuilder TrimStartBy(this StringBuilder value, in int count)
        {
            if (count is 0)
            {
                return value;
            }

            if (count < 0)
            {
                Throw.ArgumentOutOfRange(nameof(count), count, "Should be greater than zero.");
            }

            var length = value.Length;

            if (count > length)
            {
                Throw.ArgumentOutOfRange(nameof(count), count, $"Should be less than {length}.");
            }

            return value.Remove(0, count);
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all occurrences of the specified character are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="c">
        /// The character to remove.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all occurrences of the specified character are removed.
        /// </returns>
        public static StringBuilder Without(this StringBuilder value, in char c)
        {
            for (var position = value.Length - 1; position > -1; position--)
            {
                if (value[position] == c)
                {
                    value.Remove(position, 1);
                }
            }

            return value;
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all occurrences of the specified phrase are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="phrase">
        /// The phrase to remove.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all occurrences of the specified phrase are removed.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Without(this StringBuilder value, string phrase) => value.ReplaceWithProbe(phrase, string.Empty);

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all occurrences of the specified phrases are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="phrases">
        /// The phrases to remove.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all occurrences of the specified phrases are removed.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder Without(this StringBuilder value, in ReadOnlySpan<string> phrases) => value.ReplaceAllWithProbe(phrases, string.Empty);

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all occurrences of the specified characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="c1">
        /// The first character to remove.
        /// </param>
        /// <param name="c2">
        /// The second character to remove.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all occurrences of the specified characters are removed.
        /// </returns>
        public static StringBuilder Without(this StringBuilder value, in char c1, in char c2)
        {
            for (var position = value.Length - 1; position > -1; position--)
            {
                var c = value[position];

                if (c == c1 || c == c2)
                {
                    value.Remove(position, 1);
                }
            }

            return value;
        }

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all abbreviations are replaced with their expanded forms.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all abbreviations are replaced with their expanded forms.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder WithoutAbbreviations(this StringBuilder value) => AbbreviationFinder.FindAndReplaceAllAbbreviations(value);

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where multiple consecutive whitespace characters are replaced with a single whitespace character.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where multiple consecutive whitespace characters are replaced with a single whitespace character.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder WithoutMultipleWhiteSpaces(this StringBuilder value) => value.ReplaceAllWithProbe(Constants.Comments.MultiWhitespaceStrings, Constants.Comments.SingleWhitespaceString);

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all new line characters are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all new line characters are removed.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder WithoutNewLines(this StringBuilder value) => value.Without('\r', '\n');

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where all paragraph tags are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where all paragraph tags are removed.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static StringBuilder WithoutParaTags(this StringBuilder value) => value.Without(Constants.ParaTags);

        /// <summary>
        /// Gets a <see cref="StringBuilder"/> where leading occurrences of the specified phrases are removed.
        /// </summary>
        /// <param name="value">
        /// The original text.
        /// </param>
        /// <param name="phrases">
        /// The phrases to remove from the start.
        /// </param>
        /// <param name="comparison">
        /// One of the enumeration members that specifies the comparison rules to use.
        /// The default is <see cref="StringComparison.Ordinal"/>.
        /// </param>
        /// <returns>
        /// A <see cref="StringBuilder"/> where leading occurrences of the specified phrases are removed.
        /// </returns>
        public static StringBuilder WithoutStarting(this StringBuilder value, in ReadOnlySpan<string> phrases, in StringComparison comparison = StringComparison.Ordinal)
        {
            foreach (var phrase in phrases)
            {
                var length = phrase.Length;

                if (value.Length > length)
                {
                    if (value.ToString(0, length).Equals(phrase, comparison))
                    {
                        value.TrimStartBy(length);
                    }
                }
            }

            return value;
        }

        /// <summary>
        /// Counts the number of leading whitespace characters in the text.
        /// </summary>
        /// <param name="value">
        /// The text to examine.
        /// </param>
        /// <param name="start">
        /// The zero-based starting position to begin counting.
        /// The default is <c>0</c>.
        /// </param>
        /// <returns>
        /// The number of leading whitespace characters in the text.
        /// </returns>
        private static int CountLeadingWhitespaces(this StringBuilder value, int start = 0)
        {
            var whitespaces = 0;

            for (var valueLength = value.Length; start < valueLength; start++)
            {
                if (value[start].IsWhiteSpace())
                {
                    whitespaces++;
                }
                else
                {
                    break;
                }
            }

            return whitespaces;
        }

        /// <summary>
        /// Counts the number of trailing whitespace characters in the text.
        /// </summary>
        /// <param name="value">
        /// The text to examine.
        /// </param>
        /// <param name="start">
        /// The zero-based position up to which trailing whitespaces are counted (counts backwards from the end).
        /// The default is <c>0</c>.
        /// </param>
        /// <returns>
        /// The number of trailing whitespace characters in the text.
        /// </returns>
        private static int CountTrailingWhitespaces(this StringBuilder value, in int start = 0)
        {
            var whitespaces = 0;

            for (var i = value.Length - 1; i >= start; i--)
            {
                if (value[i].IsWhiteSpace())
                {
                    whitespaces++;
                }
                else
                {
                    break;
                }
            }

            return whitespaces;
        }

        /// <summary>
        /// Gets the text as a rented character array from the shared pool.
        /// </summary>
        /// <param name="value">
        /// The text to convert.
        /// </param>
        /// <param name="text">
        /// A reference to the rented character array to use, or <see langword="null"/> if a new array should be rented.
        /// This parameter may be updated with a newly rented array if the existing one is too small.
        /// </param>
        /// <returns>
        /// A read-only span of characters representing the text.
        /// </returns>
        private static ReadOnlySpan<char> GetTextAsRentedArray(ref StringBuilder value, ref char[] text)
        {
            var size = value.Length;

            if (text is null)
            {
                text = SharedPool.Rent(size);
            }
            else
            {
                if (text.Length < size)
                {
                    SharedPool.Return(text);

                    text = SharedPool.Rent(size);
                }
            }

            value.CopyTo(0, text, 0, size);

            return text.AsSpan(0, size); // use the length of the string builder as the rented array itself may be longer than the requested size, thus leading to unexpected behavior
        }

        /// <summary>
        /// Converts the first word in the text to its infinite verb form.
        /// </summary>
        /// <param name="value">
        /// The text to modify.
        /// </param>
        private static void MakeInfinite(this StringBuilder value)
        {
            var word = value.FirstWord(out var whitespacesBefore);

            value.Remove(whitespacesBefore, word.Length);

            var infiniteWord = Verbalizer.MakeInfiniteVerb(word);

            value.Insert(whitespacesBefore, infiniteWord);
        }

        /// <summary>
        /// Converts the first word in the text to its plural form.
        /// </summary>
        /// <param name="value">
        /// The text to modify.
        /// </param>
        private static void MakePlural(this StringBuilder value)
        {
            var word = value.FirstWord(out var whitespacesBefore);

            value.Remove(whitespacesBefore, word.Length);

            var pluralWord = Pluralizer.MakePluralName(word);

            value.Insert(whitespacesBefore, pluralWord);
        }

        /// <summary>
        /// Converts the first word in the text to its 3rd person singular verb form.
        /// </summary>
        /// <param name="value">
        /// The text to modify.
        /// </param>
        private static void MakeThirdPersonSingular(this StringBuilder value)
        {
            var word = value.FirstWord(out var whitespacesBefore);

            value.Remove(whitespacesBefore, word.Length);

            var pluralWord = Verbalizer.MakeThirdPersonSingularVerb(word);

            value.Insert(whitespacesBefore, pluralWord);
        }

        /// <summary>
        /// Converts the first non-whitespace character in the text to lower-case.
        /// </summary>
        /// <param name="value">
        /// The text to modify.
        /// </param>
        private static void StartLowerCase(this StringBuilder value)
        {
            for (int i = 0, length = value.Length; i < length; i++)
            {
                var c = value[i];

                if (c.IsWhiteSpace())
                {
                    continue;
                }

                if (c.IsUpperCase())
                {
                    value[i] = c.ToLowerCase();
                }

                // we found it, so nothing more to do
                return;
            }
        }

        /// <summary>
        /// Converts the first non-whitespace character in the text to upper-case.
        /// </summary>
        /// <param name="value">
        /// The text to modify.
        /// </param>
        private static void StartUpperCase(this StringBuilder value)
        {
            for (int i = 0, length = value.Length; i < length; i++)
            {
                var c = value[i];

                if (c.IsWhiteSpace())
                {
                    continue;
                }

                if (c.IsLowerCase())
                {
                    value[i] = c.ToUpperCase();
                }

                // we found it, so nothing more to do
                return;
            }
        }

        /// <summary>
        /// Trims the leading spaces in the text to the specified count.
        /// </summary>
        /// <param name="value">
        /// The text to modify.
        /// </param>
        /// <param name="count">
        /// The number of leading spaces to keep. If fewer spaces exist, nothing is done.
        /// </param>
        private static void TrimLeadingSpacesTo(this StringBuilder value, in int count)
        {
            if (value[0] is Constants.Space)
            {
                var whitespaces = value.CountLeadingWhitespaces();

                if (whitespaces > count)
                {
                    value.Remove(count, whitespaces - count);
                }
            }
        }
    }
}