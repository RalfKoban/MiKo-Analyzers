using System;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using NUnit.Framework;

using TestHelper;

//// ncrunch: rdi off
namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [TestFixture]
    public sealed class MiKo_2030_ReturnTypeDefaultPhraseAnalyzerTests : CodeFixVerifier
    {
        [Test]
        public void No_issue_is_reported_for_undocumented_method() => No_issue_is_reported_for(@"
public class TestMe
{
    public object DoSomething(object o) => null;
}
");

        [Test]
        public void No_issue_is_reported_for_undocumented_property() => No_issue_is_reported_for(@"
public class TestMe
{
    public object DoSomething { get; set; }
}
");

        [Test]
        public void No_issue_is_reported_for_void_method() => No_issue_is_reported_for(@"
public class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    public void DoSomething(object o) { }
}
");

        [Test]
        public void No_issue_is_reported_for_method_with_list_in_returns() => No_issue_is_reported_for(@"
public class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    /// <returns>
    /// <list type=""bullet"">
    /// <item><description>Returns <c>0</c> (zero) if the strings are identical.</description></item>
    /// <item><description>Returns <c>1</c> if <paramref name=""x""/> has a greater value than <paramref name=""y""/>.</description></item>
    /// <item><description>Returns <c>-1</c> if <paramref name=""x""/> has a lesser value than <paramref name=""y""/>.</description></item>
    /// </list>
    /// </returns>
    public int DoSomething(object o) => 42;
}
");

        [Test, Combinatorial]
        public void No_issue_is_reported_for_method_returning_specific_types_with_standard_phrase_(
                                                                                               [Values("returns", "value")] string xmlTag,
                                                                                               [Values("A whatever", "An whatever", "The whatever")] string comment,
                                                                                               [Values("string", "bool", "Task", "Task<string>", "Task<bool>", nameof(String), nameof(Boolean))] string returnType)
            => No_issue_is_reported_for(@"
using System;
using System.Threading.Tasks;

public class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    /// <" + xmlTag + @">
    /// " + comment + @"
    /// </" + xmlTag + @">
    public " + returnType + @" DoSomething(object o) => throw new NotSupportedException();
}
");

        [Test, Combinatorial]
        public void No_issue_is_reported_for_return_value_starting_with_article_(
                                                                             [Values("returns", "value")] string xmlTag,
                                                                             [Values("A whatever", "An whatever", "The whatever")] string comment)
            => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    /// <" + xmlTag + @">
    /// " + comment + @"
    /// </" + xmlTag + @">
    public object DoSomething(object o) => null;
}
");

        [Test, Combinatorial]
        public void An_issue_is_reported_for_return_value_not_starting_with_article_(
                                                                                 [Values("returns", "value")] string xmlTag,
                                                                                 [Values("Whatever")] string comment)
            => An_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <summary>
    /// Does something.
    /// </summary>
    /// <" + xmlTag + @">
    /// " + comment + @"
    /// </" + xmlTag + @">
    public object DoSomething(object o) => null;
}
");

        [Test]
        public void Code_gets_fixed_for_empty_returns_on_same_line()
        {
            const string OriginalCode = @"
public class TestMe
{
    /// <summary />
    /// <returns></returns>
    public object DoSomething(object o) { }
}";

            const string FixedCode = @"
public class TestMe
{
    /// <summary />
    /// <returns>
    /// The TODO
    /// </returns>
    public object DoSomething(object o) { }
}";

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_is_not_fixed_for_returns_starting_with_If()
        {
            const string OriginalCode = @"
public class TestMe
{
    /// <summary />
    /// <returns>
    /// If something.
    /// </returns>
    public object DoSomething(object o) { }
}";

            VerifyCSharpFix(OriginalCode, OriginalCode);
        }

        [TestCase("Something.", "The something.")]
        [TestCase("a something.", "A something.")]
        [TestCase("an something.", "An something.")]
        [TestCase("the something.", "The something.")]
        [TestCase("this something.", "The something.")]
        [TestCase("Always something.", "The something.")]
        [TestCase("Always a something.", "A something.")]
        [TestCase("Always an something.", "An something.")]
        [TestCase("Always the something.", "The something.")]
        [TestCase("Always this something.", "The something.")]
        [TestCase("always something.", "The something.")]
        [TestCase("always a something.", "A something.")]
        [TestCase("always an something.", "An something.")]
        [TestCase("always the something.", "The something.")]
        [TestCase("always this something.", "The something.")]
        public void Code_gets_fixed_for_returns_(string originalText, string fixedText)
        {
            const string Template = @"
public class TestMe
{
    /// <summary />
    /// <returns>
    /// ###
    /// </returns>
    public object DoSomething(object o) { }
}";

            VerifyCSharpFix(Template.Replace("###", originalText), Template.Replace("###", fixedText));
        }

        [TestCase("return a something.", "A something.")]
        [TestCase("Return a something.", "A something.")]
        [TestCase("return an item.", "An item.")]
        [TestCase("Return an item.", "An item.")]
        [TestCase("return something.", "The something.")]
        [TestCase("Return something.", "The something.")]
        [TestCase("return the something.", "The something.")]
        [TestCase("Return the something.", "The something.")]
        [TestCase("return this something.", "The something.")]
        [TestCase("Return this something.", "The something.")]
        [TestCase("returns a something.", "A something.")]
        [TestCase("Returns a something.", "A something.")]
        [TestCase("returns an item.", "An item.")]
        [TestCase("Returns an item.", "An item.")]
        [TestCase("returns something.", "The something.")]
        [TestCase("Returns something.", "The something.")]
        [TestCase("returns the something.", "The something.")]
        [TestCase("Returns the something.", "The something.")]
        [TestCase("returns this something.", "The something.")]
        [TestCase("Returns this something.", "The something.")]
        public void Code_gets_fixed_for_returns_starting_with_Returns_(string originalText, string fixedText)
        {
            const string Template = @"
public class TestMe
{
    /// <summary />
    /// <returns>
    /// ###
    /// </returns>
    public object DoSomething(object o) { }
}";

            VerifyCSharpFix(Template.Replace("###", originalText), Template.Replace("###", fixedText));
        }

        [Test]
        public void Code_gets_fixed_for_para_tag()
        {
            const string Template = @"
public class TestMe
{
    /// <summary />
    /// <returns>
    /// <para>
    /// ###
    /// </para>
    /// </returns>
    public object DoSomething(object o) { }
}";

            VerifyCSharpFix(Template.Replace("###", "Returns a something."), Template.Replace("###", "A something."));
        }

        [Test]
        public void Code_gets_fixed_for_para_tag_on_same_line_as_returns()
        {
            const string Template = @"
public class TestMe
{
    /// <summary />
    /// <returns><para>
    /// ###
    /// </para></returns>
    public object DoSomething(object o) { }
}";

            VerifyCSharpFix(Template.Replace("###", "Returns a something."), Template.Replace("###", "A something."));
        }

        protected override string GetDiagnosticId() => MiKo_2030_ReturnTypeDefaultPhraseAnalyzer.Id;

        protected override DiagnosticAnalyzer GetObjectUnderTest() => new MiKo_2030_ReturnTypeDefaultPhraseAnalyzer();

        protected override CodeFixProvider GetCSharpCodeFixProvider() => new MiKo_2030_CodeFixProvider();
    }
}