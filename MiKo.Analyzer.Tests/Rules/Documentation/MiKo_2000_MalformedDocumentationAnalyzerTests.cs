using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using NUnit.Framework;

using TestHelper;

//// ncrunch: rdi off
namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [TestFixture]
    public sealed class MiKo_2000_MalformedDocumentationAnalyzerTests : CodeFixVerifier
    {
        private static readonly string[] ValidEntities = ["&amp;", "&lt;", "&gt;", "&apos;", "&quot;", "&#160;", "&#xA0;"];

        [Test]
        public void No_issue_is_reported_for_unavailable_XML_on_class() => No_issue_is_reported_for(@"
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_unavailable_XML_on_field() => No_issue_is_reported_for(@"
/// <summary>
/// Something valid.
/// </summary>
public sealed class TestMe
{
    private const string SomeField;
}
");

        [Test]
        public void No_issue_is_reported_for_unavailable_XML_on_field_inside_region() => No_issue_is_reported_for(@"
/// <summary>
/// Something valid.
/// </summary>
public sealed class TestMe
{
    #region Fields

    private const string SomeField;

    #endregion
}
");

        [Test]
        public void No_issue_is_reported_for_XML_on_class() => No_issue_is_reported_for(@"
/// <summary>
/// Something valid.
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_XML_on_class_with_escaped_XML_entity_([ValueSource(nameof(ValidEntities))] string entity) => No_issue_is_reported_for(@"
/// <summary>
/// Something " + entity + @" valid.
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_XML_on_class_with_escaped_XML_entity_without_spaces_([ValueSource(nameof(ValidEntities))] string entity) => No_issue_is_reported_for(@"
/// <summary>
/// Something" + entity + @"valid.
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_XML_on_class_inside_c_tag_([ValueSource(nameof(ValidEntities))] string entity) => No_issue_is_reported_for(@"
/// <summary>
/// Something valid.
/// <c>
/// Test " + entity + @" other stuff.
/// </c>
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_XML_on_class_inside_code_tag_([ValueSource(nameof(ValidEntities))] string entity) => No_issue_is_reported_for(@"
/// <summary>
/// Something valid.
/// <code>
/// Test " + entity + @" other stuff.
/// </code>
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void No_issue_is_reported_for_XML_on_method() => No_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Something valid.
    /// </summary>
    public void Valid() { }
}
");

        [Test]
        public void No_issue_is_reported_for_XML_on_property() => No_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Something valid.
    /// </summary>
    public int Valid { get; set; }
}
");

        [Test]
        public void No_issue_is_reported_for_XML_on_event() => No_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Something valid.
    /// </summary>
    public event EventHandler Valid;
}
");

        [Test]
        public void No_issue_is_reported_for_XML_on_field() => No_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Something valid.
    /// </summary>
    private string Valid;
}
");

        [Test]
        public void No_issue_is_reported_for_Multiline_XML_documentation_with_asterisk() => No_issue_is_reported_for(@"
public sealed class TestMe
{
    /** This is some comment & some test */
}
");

        [Test]
        public void An_issue_is_reported_for_malformed_XML_on_class() => An_issue_is_reported_for(@"
/// <summary>
/// Saves & Loads the relevant layout information of the ribbon within <see cref=""XmlRibbonLayout""/>
/// </summary>
public sealed class TestMe
{
}
");

        [Test]
        public void An_issue_is_reported_for_malformed_XML_on_method() => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Saves & Loads the relevant layout information of the ribbon within <see cref=""XmlRibbonLayout""/>
    /// </summary>
    public void Malform() { }
}
");

        [Test]
        public void An_issue_is_reported_for_malformed_XML_on_property() => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Saves & Loads the relevant layout information of the ribbon within <see cref=""XmlRibbonLayout""/>
    /// </summary>
    public int Malform { get; set; }
}
");

        [Test]
        public void An_issue_is_reported_for_malformed_XML_on_event() => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Saves & Loads the relevant layout information of the ribbon within <see cref=""XmlRibbonLayout""/>
    /// </summary>
    public event EventHandler Malform;
}
");

        [Test]
        public void An_issue_is_reported_for_malformed_XML_on_field() => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Saves & Loads the relevant layout information of the ribbon within <see cref=""XmlRibbonLayout""/>
    /// </summary>
    private string Malform;
}
");

        [TestCase("KeyValuePair<,>")]
        [TestCase("KeyValuePair<, >")]
        [TestCase("KeyValuePair< ,>")]
        [TestCase("KeyValuePair< , >")]
        public void An_issue_is_reported_for_malformed_remarks_XML_on_field_(string issue) => An_issue_is_reported_for(@"
public sealed class TestMe
{
    /// <summary>
    /// Fun-fact: IDictionary provides the Add(" + issue + @") interface
    /// </summary>
    private string Malform;
}
");

        [TestCase("&", "&amp;")]
        [TestCase("& ", "&amp; ")]
        [TestCase(" &", " &amp;")]
        [TestCase(" & ", " &amp; ")]
        [TestCase("<", "&lt;")]
        [TestCase("< ", "&lt; ")]
        [TestCase(" <", " &lt;")]
        [TestCase(" < ", " &lt; ")]
        public void Code_gets_fixed_for_(string malformed, string corrected)
        {
            const string Template = @"
/// <summary>
/// Saves###loads something on <see cref=""TestMe""/>.
/// </summary>
public sealed class TestMe
{
}
";

            VerifyCSharpFix(Template.Replace("###", malformed), Template.Replace("###", corrected));
        }

        [TestCase("KeyValuePair<,>")]
        [TestCase("KeyValuePair<, >")]
        [TestCase("KeyValuePair< ,>")]
        [TestCase("KeyValuePair< , >")]
        public void Code_gets_fixed_for_malformed_remarks_XML_on_field_(string issue)
        {
            const string Template = @"
public sealed class TestMe
{
    /// <summary>
    /// Fun-fact: IDictionary provides the Add(###) interface
    /// </summary>
    private string Malform;
}
";

            VerifyCSharpFix(Template.Replace("###", issue), Template.Replace("###", issue.Replace("<", "&lt;").Replace(">", "&gt;")));
        }

        protected override string GetDiagnosticId() => MiKo_2000_MalformedDocumentationAnalyzer.Id;

        protected override DiagnosticAnalyzer GetObjectUnderTest() => new MiKo_2000_MalformedDocumentationAnalyzer();

        protected override CodeFixProvider GetCSharpCodeFixProvider() => new MiKo_2000_CodeFixProvider();
    }
}