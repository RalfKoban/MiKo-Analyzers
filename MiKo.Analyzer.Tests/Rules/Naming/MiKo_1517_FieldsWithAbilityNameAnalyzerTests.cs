using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using NUnit.Framework;

using TestHelper;

//// ncrunch: rdi off
namespace MiKoSolutions.Analyzers.Rules.Naming
{
    [TestFixture]
    public sealed class MiKo_1517_FieldsWithAbilityNameAnalyzerTests : CodeFixVerifier
    {
        private static readonly string[] FieldPrefixes = Constants.Markers.FieldPrefixes;

        private static readonly string[] Names =
                                                 [
                                                     "Accessibility",
                                                     "Availability",
                                                     "Compatibility",
                                                     "Configurability",
                                                     "Customizability",
                                                     "Divisibility",
                                                     "Durability",
                                                     "Extensibility",
                                                     "Flexibility",
                                                     "Interoperability",
                                                     "Maintainability",
                                                     "Portability",
                                                     "Readability",
                                                     "Reliability",
                                                     "Reversibility",
                                                     "Scalability",
                                                     "Stability",
                                                     "Testability",
                                                     "Visibility",
                                                 ];

        [TestCase("something")]
        [TestCase("somethingOnly")]
        [TestCase("topologyOnly")]
        [TestCase("onlyTopology")]
        [TestCase("empty")]
        [TestCase("isEmpty")]
        [TestCase("city")]
        [TestCase("isCity")]
        public void No_issue_is_reported_for_boolean_field_name_(string name) => No_issue_is_reported_for(@"
namespace Bla
{
    public class TestMe
    {
        private bool " + name + @";
    }
}
");

        [Test]
        public void No_issue_is_reported_for_non_boolean_field_with_suffix_([ValueSource(nameof(FieldPrefixes))] string prefix, [ValueSource(nameof(Names))] string name) => No_issue_is_reported_for(@"
using NUnit.Framework;

namespace Bla
{
    [TestFixture]
    public class TestMe
    {
        private int " + prefix + "something" + name + @";
    }
}
");

        [Test]
        public void No_issue_is_reported_for_non_boolean_field_with_Condition_suffix_([ValueSource(nameof(FieldPrefixes))] string prefix, [ValueSource(nameof(Names))] string name) => No_issue_is_reported_for(@"
using NUnit.Framework;

namespace Bla
{
    [TestFixture]
    public class TestMe
    {
        private int " + prefix + "something" + name + @"Condition;
    }
}
");

        [Test]
        public void An_issue_is_reported_for_boolean_field_with_suffix_([ValueSource(nameof(FieldPrefixes))] string prefix, [ValueSource(nameof(Names))] string name) => An_issue_is_reported_for(@"
using NUnit.Framework;

namespace Bla
{
    [TestFixture]
    public class TestMe
    {
        private bool " + prefix + "something" + name + @";
    }
}
");

        [Test]
        public void An_issue_is_reported_for_boolean_field_with_Condition_suffix_([ValueSource(nameof(FieldPrefixes))] string prefix, [ValueSource(nameof(Names))] string name) => An_issue_is_reported_for(@"
using NUnit.Framework;

namespace Bla
{
    [TestFixture]
    public class TestMe
    {
        private bool " + prefix + "something" + name + @"Condition;
    }
}
");

        [TestCase("m_visibility", "m_visible")]
        [TestCase("m_visibilityCondition", "m_visible")]
        public void Code_gets_fixed_for_field_with_(string originalName, string fixedName)
        {
            const string Template = @"
namespace Bla
{
    public class TestMe
    {
        private bool ###;
    }
}
";

            VerifyCSharpFix(Template.Replace("###", originalName), Template.Replace("###", fixedName));
        }

        protected override string GetDiagnosticId() => MiKo_1517_FieldsWithAbilityNameAnalyzer.Id;

        protected override DiagnosticAnalyzer GetObjectUnderTest() => new MiKo_1517_FieldsWithAbilityNameAnalyzer();

        protected override CodeFixProvider GetCSharpCodeFixProvider() => new MiKo_1517_CodeFixProvider();
    }
}