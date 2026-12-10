using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using NUnit.Framework;

using TestHelper;

//// ncrunch: rdi off
namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [TestFixture]
    public sealed class MiKo_2040_LangwordAnalyzerTests : CodeFixVerifier
    {
        private static readonly string[] Terms = ["true", "false", "null",];

        private static readonly string[] CorrectItems =
                                                        [
                                                            "<see langword=\"true\" />",
                                                            "<see langword=\"true\"/>",
                                                            "<see langword=\"false\" />",
                                                            "<see langword=\"false\"/>",
                                                            "<see langword=\"null\" />",
                                                            "<see langword=\"null\"/>",
                                                            "This is a nullable information.",
                                                            "This is a Nullable information.",
                                                            string.Empty,
                                                        ];

        private static readonly string[] WrongItemsWithoutCode = [.. CreateWrongItems(false, Terms).Take(TestLimit)];
        private static readonly string[] WrongItemsWithCode = [.. CreateWrongItems(true, Terms).Take(TestLimit)];

        private static readonly TestCaseData[] CodeFixData = [.. CreateCodeFixData().Take(TestLimit)];

        [Test]
        public void No_issue_is_reported_for_undocumented_members() => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    public event EventHandler<T> MyEvent;

    public void DoSomething() { }

    public int Age { get; set; }

    private bool m_field;
}
");

        [Test]
        public void No_issue_is_reported_for_class_summary_([ValueSource(nameof(CorrectItems))] string term) => No_issue_is_reported_for(@"
/// <summary>
/// Does something. " + term + @"
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_method_summary_([ValueSource(nameof(CorrectItems))] string term) => No_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something. " + term + @"
    /// </summary>
    public void Correct() { }
}
");

        [Test]
        public void No_issue_is_reported_for_property_summary_([ValueSource(nameof(CorrectItems))] string term) => No_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something. " + term + @"
    /// </summary>
    public int Correct { get; set; }
}
");

        [Test]
        public void No_issue_is_reported_for_event_summary_([ValueSource(nameof(CorrectItems))] string term) => No_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something. " + term + @"
    /// </summary>
    public event EventHandler Correct;
}
");

        [Test]
        public void No_issue_is_reported_for_field_summary_([ValueSource(nameof(CorrectItems))] string term) => No_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something. " + term + @"
    /// </summary>
    private string Correct;
}
");

        [Test]
        public void No_issue_is_reported_for_class_with_example_section_containing_code_tag_with_keywords_([ValueSource(nameof(Terms))] string term) => No_issue_is_reported_for(@"
/// <summary>
/// Does something.
/// </summary>
/// <example>
/// <code>
///     if (xyz is " + term + @")
///     {
///         return " + term + @";
///     }
/// </code>
/// </example>
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_class_with_remarks_section_containing_code_tag_with_keywords_([ValueSource(nameof(Terms))] string term) => No_issue_is_reported_for(@"
/// <summary>
/// Does something.
/// </summary>
/// <remarks>
/// <para>
/// <code>
///     if (xyz is " + term + @")
///     {
///         return " + term + @";
///     }
/// <code>
/// </para>
/// </remarks>
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_class_with_summary_containing_c_tag_with_keywords_in_larger_text_([ValueSource(nameof(Terms))] string term) => No_issue_is_reported_for(@"
/// <summary>
/// Does something with <c>some special text with " + term + @" here</c>.
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_class_with_summary_containing_nested_c_tags_with_keywords_and_XML_entities_([ValueSource(nameof(Terms))] string term) => No_issue_is_reported_for(@"
/// <summary>
/// Does something with <c><c>&lt;value&gt;" + term + @"&lt;/value&gt;</c></c>.
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void An_issue_is_reported_for_class_with_summary_containing_([ValueSource(nameof(WrongItemsWithCode))] string term) => An_issue_is_reported_for(@"
/// <summary>
/// Does something. " + term + @"
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void An_issue_is_reported_for_method_with_summary_containing_([ValueSource(nameof(WrongItemsWithCode))] string term) => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something. " + term + @"
    /// </summary>
    public void Malform() { }
}
");

        [Test]
        public void An_issue_is_reported_for_method_returns_section_([ValueSource(nameof(WrongItemsWithCode))] string term) => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    /// <returns>
    /// A " + term + @" .
    /// </returns>
    public int Malform() => 42;
}
");

        [Test]
        public void An_issue_is_reported_for_property_summary_([ValueSource(nameof(WrongItemsWithCode))] string term) => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something. " + term + @"
    /// </summary>
    public int Malform { get; set; }
}
");

        [Test]
        public void An_issue_is_reported_for_property_value_section_containing_([ValueSource(nameof(WrongItemsWithCode))] string term) => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    /// <value>
    /// A " + term + @" .
    /// </value>
    public int Malform { get; set; }
}
");

        [Test]
        public void An_issue_is_reported_for_event_summary_([ValueSource(nameof(WrongItemsWithCode))] string term) => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something. " + term + @"
    /// </summary>
    public event EventHandler Malform;
}
");

        [Test]
        public void An_issue_is_reported_for_field_summary_([ValueSource(nameof(WrongItemsWithCode))] string term) => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Does something. " + term + @"
    /// </summary>
    private string Malform;
}
");

        [SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1118:ParameterMustNotSpanMultipleLines", Justification = Justifications.StyleCop.SA1118)]
        [Test]
        public void An_issue_is_reported_for_parameter_documentation_with_True_and_False_as_plain_text() => An_issue_is_reported_for(2, @"
public sealed class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    /// <param name=""flag"">True, if something. Otherwise False</param>
    private void Malform(bool flag) { }
}
");

        [Test]
        public void An_issue_is_reported_for_class_example_section_containing_([ValueSource(nameof(WrongItemsWithoutCode))] string term) => An_issue_is_reported_for(@"
/// <summary>
/// Does something.
/// </summary>
/// <example>
/// " + term + @"
/// </example>
public sealed class TestMe
{
}
");

        [Test]
        public void Code_gets_fixed_for_summary_by_wrapping_keywords_in_see_langword_tags_([ValueSource(nameof(CodeFixData))] TestCaseData data)
        {
            const string Template = @"
/// <summary>
/// Does something. ### with some follow-up comment.
/// </summary>
public class TestMe
{
}
";

            VerifyCSharpFix(Template.Replace("###", data.Wrong), Template.Replace("###", data.Fixed));
        }

        [Test]
        public void Code_gets_fixed_for_summary_containing_multiple_keywords_by_wrapping_each_in_see_langword_tags()
        {
            const string OriginalCode = @"
/// <summary>
/// Does something. True with some follow-up comment, False else.
/// </summary>
public class TestMe
{
}
";

            const string FixedCode = @"
/// <summary>
/// Does something. <see langword=""true""/> with some follow-up comment, <see langword=""false""/> else.
/// </summary>
public class TestMe
{
}
";

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parameter_documentation_by_wrapping_True_and_False_in_see_langword_tags_([Values(":", ",", "")] string delimiter)
        {
            var originalCode = @"
public sealed class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    /// <param name=""flag"">True" + delimiter + @" if something. Otherwise False</param>
    private void Malform(bool flag) { }
}
";

            var fixedCode = @"
public sealed class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    /// <param name=""flag""><see langword=""true""/>" + delimiter + @" if something. Otherwise <see langword=""false""/></param>
    private void Malform(bool flag) { }
}
";

            VerifyCSharpFix(originalCode, fixedCode);
        }

        [Test]
        public void Code_gets_fixed_by_preserving_space_after_existing_see_langword_tag()
        {
            const string OriginalCode = @"
/// <returns><see langword=""true""/> if something, false else.</returns>
public class TestMe
{
}
";

            const string FixedCode = @"
/// <returns><see langword=""true""/> if something, <see langword=""false""/> else.</returns>
public class TestMe
{
}
";

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_by_wrapping_keywords_outside_code_tag_while_preserving_code_content()
        {
            const string OriginalCode = @"
/// <example>
/// true and false are compared via null.
/// <code>
/// bool b1 = true;
/// bool b2 = false;
/// object o = null.
/// </code>
/// </example>
public class TestMe
{
}
";

            const string FixedCode = @"
/// <example>
/// <see langword=""true""/> and <see langword=""false""/> are compared via <see langword=""null""/>.
/// <code>
/// bool b1 = true;
/// bool b2 = false;
/// object o = null.
/// </code>
/// </example>
public class TestMe
{
}
";

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_by_wrapping_keywords_outside_c_tag_while_preserving_c_tag_content_([ValueSource(nameof(Terms))] string term)
        {
            var originalCode = @"
public sealed class TestMe
{
    /// <summary>
    /// Does something with " + term + @" but keeps <c>some special text with " + term + @" here</c>.
    /// </summary>
    private void Malform(bool flag) { }
}
";

            var fixedCode = @"
public sealed class TestMe
{
    /// <summary>
    /// Does something with <see langword=""" + term + @"""/> but keeps <c>some special text with " + term + @" here</c>.
    /// </summary>
    private void Malform(bool flag) { }
}
";

            VerifyCSharpFix(originalCode, fixedCode);
        }

        protected override string GetDiagnosticId() => MiKo_2040_LangwordAnalyzer.Id;

        protected override DiagnosticAnalyzer GetObjectUnderTest() => new MiKo_2040_LangwordAnalyzer();

        protected override CodeFixProvider GetCSharpCodeFixProvider() => new MiKo_2040_CodeFixProvider();

//// ncrunch: no coverage start

        [ExcludeFromCodeCoverage]
        private static IEnumerable<string> CreateWrongItems(in bool withCode, params string[] tokens)
        {
            var words = new HashSet<string>(StringComparer.Ordinal);

            foreach (var token in tokens)
            {
                words.Add(token);
                words.Add(token.ToUpperCase());
                words.Add(token.ToUpperCaseAt(0));
            }

            var results = new HashSet<string>(StringComparer.Ordinal);

            if (withCode)
            {
                foreach (var token in words)
                {
                    results.Add("<code>" + token + "</code>");
                }
            }

            foreach (var token in words)
            {
                results.Add("<b>" + token + "</b>");
                results.Add("<c>" + token + "</c>");
                results.Add("<value>" + token + "</value>");
                results.Add(" " + token + " ");
                results.Add("(" + token + " ");
                results.Add("(" + token + ")");
                results.Add(" " + token + ")");
                results.Add("'" + token + "'");
                results.Add(token + ",");
                results.Add(token + ";");
                results.Add(token + ".");
                results.Add(token + "?");
                results.Add(token + "!");
                results.Add(token + ":");
                results.Add("<see langref=\"" + token + "\" />");
                results.Add("<see langref=\"" + token + "\"/>");
                results.Add("<see langref=\"" + token + "\"></see>");
                results.Add("<see langref=\"" + token + "\" ></see>");
                results.Add("<see langowrd=\"" + token + "\"/>"); // find typos
                results.Add("<see langwrod=\"" + token + "\"/>"); // find typos
                results.Add("<see langwowd=\"" + token + "\"/>"); // find typos
                results.Add("<seealso langref=\"" + token + "\" />");
                results.Add("<seealso langref=\"" + token + "\"/>");
                results.Add("<seealso langref=\"" + token + "\"></seealso>");
                results.Add("<seealso langref=\"" + token + "\" ></seealso>");
            }

            return results.OrderBy(_ => _);
        }

        [ExcludeFromCodeCoverage]
        private static IEnumerable<TestCaseData> CreateCodeFixData()
        {
            foreach (var word in Terms)
            {
                foreach (var phrase in CreateWrongItems(true, word))
                {
                    // distinguish between XML and non-XML
                    var fixedPhrase = phrase.StartsWith('<')
                                      ? $@"<see langword=""{word}""/>"
                                      : phrase.Replace(word, $@"<see langword=""{word}""/>", StringComparison.OrdinalIgnoreCase);

                    yield return new TestCaseData
                                     {
                                         Wrong = phrase,
                                         Fixed = fixedPhrase,
                                     };
                }
            }
        }

//// ncrunch: no coverage end
    }
}