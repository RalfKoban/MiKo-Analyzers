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
    public sealed class MiKo_2001_EventSummaryAnalyzerTests : CodeFixVerifier
    {
        private static readonly string[] StartingPhrases = [.. CreatePhrases().Take(TestLimit)];

        [Test]
        public void No_issue_is_reported_for_non_commented_event_on_class() => No_issue_is_reported_for(@"
public class TestMe
{
    public event EventHandler MyEvent;
}
");

        [Test]
        public void No_issue_is_reported_for_non_commented_event_on_interface() => No_issue_is_reported_for(@"
public interface TestMe
{
    event EventHandler MyEvent;
}
");

        [Test]
        public void No_issue_is_reported_for_event_with_summary_starting_with_Occurs() => No_issue_is_reported_for(@"
public class TestMe
{
    /// <summary>
    /// Occurs always.
    /// </summary>
    public event EventHandler MyEvent;
}
");

        [Test]
        public void No_issue_is_reported_for_event_with_summary_starting_with_Occurs_inside_para_tag() => No_issue_is_reported_for(@"
public class TestMe
{
    /// <summary>
    /// <para>
    /// Occurs always.
    /// </para>
    /// </summary>
    public event EventHandler MyEvent;
}
");

        [TestCase("Occur")]
        [TestCase("The")]
        [TestCase("Whatever that comment means")]
        [TestCase("Invoked if the something changed")]
        [TestCase("Raised at some time")]
        public void An_issue_is_reported_for_wrong_comment_(string comment) => An_issue_is_reported_for(@"
public class TestMe
{
    /// <summary>
    /// " + comment + @"
    /// </summary>
    public event EventHandler MyEvent;
}
");

        [Test]
        public void An_issue_is_reported_for_empty_comment() => An_issue_is_reported_for(@"
public class TestMe
{
    /// <summary>
    /// </summary>
    public event EventHandler MyEvent;
}
");

        [Test]
        public void An_issue_is_reported_for_comment_with_see_cref_only() => An_issue_is_reported_for(@"
public class TestMe
{
    /// <summary>
    /// <see cref=""TestMe.MyEvent""/>
    /// </summary>
    public event EventHandler MyEvent;
}
");

        [Test]
        public void No_issue_is_reported_for_inherited_comment() => No_issue_is_reported_for(@"
public class TestMe
{
    /// <inheritdoc />
    public event EventHandler MyEvent;
}
");

        [Test]
        public void Code_gets_fixed_for_event_phrase_([ValueSource(nameof(StartingPhrases))] string originalComment, [Values("after", "before", "for")] string condition)
        {
            const string Template = @"
public class TestMe
{
    /// <summary>
    /// ### something.
    /// </summary>
    public event EventHandler MyEvent;
}
";

            VerifyCSharpFix(Template.Replace("###", originalComment + " " + condition), Template.Replace("###", "Occurs " + condition));
        }

        [Test]
        public void Code_gets_fixed_for_event_phrase_condition_([ValueSource(nameof(StartingPhrases))] string originalComment, [Values("if", "when")] string condition)
        {
            const string Template = @"
public class TestMe
{
    /// <summary>
    /// ### something.
    /// </summary>
    public event EventHandler MyEvent;
}
";

            VerifyCSharpFix(Template.Replace("###", originalComment + " " + condition), Template.Replace("###", "Occurs when"));
        }

        [Test]
        public void Code_gets_fixed_for_([Values("When", "Indicates that")] string original)
        {
            const string Template = @"
public class TestMe
{
    /// <summary>
    /// ### something.
    /// </summary>
    public event EventHandler MyEvent;
}
";

            VerifyCSharpFix(Template.Replace("###", original), Template.Replace("###", "Occurs when"));
        }

        [Test]
        public void Code_gets_fixed_for_Occurs_phrase_(
                                                   [Values("Occur", "occur", "occurs", "Occured", "Occurred", "occured", "occurred", "Occuring", "Occurring", "occuring", "occurring")] string original,
                                                   [Values("if", "when")] string condition)
        {
            const string Template = @"
public class TestMe
{
    /// <summary>
    /// ### something.
    /// </summary>
    public event EventHandler MyEvent;
}
";

            VerifyCSharpFix(Template.Replace("###", original + " " + condition), Template.Replace("###", "Occurs when"));
        }

        [TestCase("An event informing about")]
        [TestCase("An event notifying about")]
        [TestCase("An event that informs about")]
        [TestCase("An event that notifies about")]
        [TestCase("An event which informs about")]
        [TestCase("An event which notifies about")]
        [TestCase("Event informing about")]
        [TestCase("Event notifying about")]
        [TestCase("Event that informs about")]
        [TestCase("Event that notifies about")]
        [TestCase("Event which informs about")]
        [TestCase("Event which notifies about")]
        public void Code_gets_fixed_for_notifying_phrase_(string original)
        {
            const string Template = @"
public class TestMe
{
    /// <summary>
    /// ### something.
    /// </summary>
    public event EventHandler MyEvent;
}
";

            VerifyCSharpFix(Template.Replace("###", original), Template.Replace("###", "Occurs when"));
        }

        [Test]
        public void Code_gets_fixed_for_allowing_phrase_(
                                                     [Values("An event", "Event")] string start,
                                                     [Values("allowing", "that allows", "which allows")] string middle,
                                                     [Values("to perform an action", "us to perform an action")] string end)
        {
            const string Template = @"
public class TestMe
{
    /// <summary>
    /// ### something.
    /// </summary>
    public event EventHandler MyEvent;
}
";

            VerifyCSharpFix(Template.Replace("###", start + " " + middle + " " + end), Template.Replace("###", "Occurs when"));
        }

        [TestCase("Notification by a DTM that")]
        [TestCase("Notification sent by a DTM that")]
        [TestCase("Notification triggered by a DTM that")]
        [TestCase("Notification triggerd by a DTM that")] // typo
        public void Code_gets_fixed_for_DTM_phrase_(string original)
        {
            const string Template = @"
public class TestMe
{
    /// <summary>
    /// ### something.
    /// </summary>
    public event EventHandler MyEvent;
}
";

            VerifyCSharpFix(Template.Replace("###", original), Template.Replace("###", "Occurs when"));
        }

        [Test]
        public void Code_gets_fixed_with_Important_phrase_in_remarks()
        {
            const string OriginalCode = @"
public class TestMe
{
    /// <summary>
    /// Event will be raised if something happens.
    /// </summary>
    /// <remarks>
    /// IMPORTANT: This event is fired when something happens.
    /// </remarks>
    public event EventHandler MyEvent;
}
";

            const string FixedCode = @"
public class TestMe
{
    /// <summary>
    /// Occurs when something happens.
    /// </summary>
    /// <remarks>
    /// IMPORTANT: This event is fired when something happens.
    /// </remarks>
    public event EventHandler MyEvent;
}
";

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        protected override string GetDiagnosticId() => MiKo_2001_EventSummaryAnalyzer.Id;

        protected override DiagnosticAnalyzer GetObjectUnderTest() => new MiKo_2001_EventSummaryAnalyzer();

        protected override CodeFixProvider GetCSharpCodeFixProvider() => new MiKo_2001_CodeFixProvider();

        // ReSharper disable once ReturnTypeCanBeEnumerable.Local Violates CA1859
        [ExcludeFromCodeCoverage]
        private static HashSet<string> CreatePhrases()
        {
            string[] starts = ["Event", "This event", "The event", "An event", "A event"];
            string[] adverbs = [
                                    string.Empty,
                                    "is ", "that is ", "which is ",
                                    "can be ", "that can be ", "which can be ",
                                    "could be ", "that could be ", "which could be ",
                                    "shall be ", "that shall be ", "which shall be ",
                                    "should be ", "that should be ", "which should be ",
                                    "will be ", "that will be ", "which will be ",
                                    "would be ", "that would be ", "which would be ",
                               ];
            string[] verbs = ["fired", "raised", "caused", "triggerd", "triggered", "occurred", "occured", "notifying", "informing", "invoked", "invoking", "sent"];

            var results = new HashSet<string>(StringComparer.Ordinal);

            foreach (var verb in verbs)
            {
                results.Add(verb.ToUpperCaseAt(0));

                foreach (var adverb in adverbs)
                {
                    var end = string.Concat(adverb, verb);

                    results.Add(end);
                    results.Add(end.ToUpperCaseAt(0));

                    foreach (var start in starts)
                    {
                        results.Add(string.Concat(start, " ", end));
                    }
                }
            }

            string[] midTerms = [
                                 "to",
                                 "can", "that can", "which can",
                                 "could", "that could", "which could",
                                 "shall", "that shall", "which shall",
                                 "should",  "that should", "which should",
                                 "will", "that will", "which will",
                                 "would", "that would", "which would",
                                ];
            string[] verbsInfinite = ["fire", "raise", "cause", "trigger", "occur", "notify", "inform", "invoke", "send"];

            foreach (var start in starts)
            {
                foreach (var midTerm in midTerms)
                {
                    var begin = string.Concat(start, " ", midTerm, " ");

                    foreach (var verb in verbsInfinite)
                    {
                        results.Add(string.Concat(begin, verb));
                    }
                }
            }

            string[] verbsPresent = ["fires", "raises", "causes", "triggers", "occurs", "notifies", "informs", "invokes", "sends"];

            foreach (var start in starts)
            {
                foreach (var verb in verbsPresent)
                {
                    results.Add(string.Concat(start, " ", verb));
                }
            }

            results.Add("Fire");
            results.Add("Fired");
            results.Add("Fires");
            results.Add("Firing");
            results.Add("fire");
            results.Add("fired");
            results.Add("fires");
            results.Add("firing");

            results.Add("Raise");
            results.Add("Raised");
            results.Add("Raises");
            results.Add("Raising");
            results.Add("raise");
            results.Add("raised");
            results.Add("raises");
            results.Add("raising");

            results.Add("Trigger");
            results.Add("Triggered");
            results.Add("Triggers");
            results.Add("Triggering");
            results.Add("trigger");
            results.Add("triggered");
            results.Add("triggerd"); // typo
            results.Add("triggers");
            results.Add("triggering");

            results.Add("Invoked");
            results.Add("invoked");

            results.Add("Notifies");
            results.Add("Notify");
            results.Add("Notifying");

            results.Add("Inform");
            results.Add("Informs");
            results.Add("Informing");

            results.Add("Send");
            results.Add("Sending");
            results.Add("Sent");
            results.Add("send");
            results.Add("sending");
            results.Add("sent");

            return results;
        }
    }
}