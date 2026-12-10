using System.Linq;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using NUnit.Framework;

using TestHelper;

//// ncrunch: rdi off
namespace MiKoSolutions.Analyzers.Rules.Documentation
{
    [TestFixture]
    public sealed class MiKo_2224_DocumentationPlacesContentsOnSeparateLineAnalyzerTests : CodeFixVerifier
    {
        private static readonly string[] Tags =
                                                [
                                                    Constants.XmlTag.Content,
                                                    Constants.XmlTag.Example,
                                                    Constants.XmlTag.Exception,
                                                    Constants.XmlTag.List,
                                                    Constants.XmlTag.Note,
                                                    Constants.XmlTag.Overloads,
                                                    Constants.XmlTag.Para,
                                                    Constants.XmlTag.Param,
                                                    Constants.XmlTag.Remarks,
                                                    Constants.XmlTag.Response,
                                                    Constants.XmlTag.Returns,
                                                    Constants.XmlTag.Summary,
                                                    Constants.XmlTag.TypeParam,
                                                    Constants.XmlTag.Value,
                                                ];

        private static readonly string[] TagsToIgnore = [Constants.XmlTag.See, Constants.XmlTag.ParamRef, Constants.XmlTag.TypeParamRef, Constants.XmlTag.C, Constants.XmlTag.Code];

        [Test]
        public void No_issue_is_reported_for_empty_XML_tag_on_single_line_([ValueSource(nameof(Tags))] string tag) => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <" + tag + @"/>
    public void DoSomething()
    {
    }
}
");

        [Test]
        public void No_issue_is_reported_for_empty_XML_tag_nested_in_text_([ValueSource(nameof(TagsToIgnore))] string tag) => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <summary>
    /// This is some nested <" + tag + @"/> text with tags.
    /// </summary>
    public void DoSomething()
    {
    }
}
");

        [Test]
        public void No_issue_is_reported_for_empty_XML_tag_with_start_and_end_on_separate_lines_([ValueSource(nameof(Tags))] string tag) => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <" + tag + @">
    /// </" + tag + @">
    public void DoSomething()
    {
    }
}
");

        [Test]
        public void No_issue_is_reported_for_empty_XML_tag_with_start_and_end_on_separate_lines_and_empty_line_in_between_([ValueSource(nameof(Tags))] string tag) => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <" + tag + @">
    /// 
    /// </" + tag + @">
    public void DoSomething()
    {
    }
}
");

        [Test]
        public void No_issue_is_reported_for_method_with_empty_para_tag_on_separate_line() => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <summary>
    /// This is some text.
    /// <para/>
    /// This is some other text.
    /// </summary>
    public void DoSomething()
    {
    }
}
");

        [Test]
        public void No_issue_is_reported_for_method_with_para_or_para() => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <returns>
    /// <see langword=""null""/>
    /// <para>-or-</para>
    /// Some null value.
    /// </returns>
    public object DoSomething()
    {
        return null;
    }
}
");

        [Test]
        public void No_issue_is_reported_for_undocumented_method() => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    public void DoSomething()
    {
    }
}
");

        [Test]
        public void No_issue_is_reported_for_XML_tag_nested_in_text_([ValueSource(nameof(TagsToIgnore))] string tag) => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <summary>
    /// This is some nested <" + tag + @">Some Text</" + tag + @"> text with tags.
    /// </summary>
    public void DoSomething()
    {
    }
}
");

        [Test]
        public void No_issue_is_reported_for_XML_tag_with_content_on_separate_line_([ValueSource(nameof(Tags))] string tag) => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    /// <" + tag + @">
    /// Does something.
    /// </" + tag + @">
    /// <returns>
    /// Some data.
    /// </returns>
    public object DoSomething()
    {
        return null;
    }
}
");

        [Test]
        public void An_issue_is_reported_for_complex_scenario()
        {
            var issues = An_issue_is_reported_for(8, """

                                                     using System;

                                                     public class TestMe
                                                     {
                                                         /// <summary><para>
                                                         /// Some text.
                                                         /// </para></summary>
                                                         /// <param name="p1"><para>
                                                         /// Some parameter.
                                                         /// </para></param>
                                                         /// <param name="p2"><para>
                                                         /// Some other parameter.
                                                         /// </para></param>
                                                         /// <returns><para>
                                                         /// Some return value.
                                                         /// </para></returns>
                                                         public string DoSomething(object p1, object p2) => null;
                                                     }

                                                     """);

            var squiggledTexts = issues.Select(_ => _.GetSquiggledText()).ToArray();

            Assert.That(squiggledTexts, Is.EquivalentTo(["<para>", "</summary>", "<para>", "</param>", "<para>", "</param>", "<para>", "</returns>"]));

            foreach (var issue in issues)
            {
                Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore), "Error for " + issue.GetSquiggledText());
            }
        }

        [Test]
        public void An_issue_is_reported_for_empty_inheritdoc_XML_tag_on_same_line_as_other_element()
        {
            var issue = An_issue_is_reported_for("""

                                                 using System;

                                                 public class TestMe
                                                 {
                                                     /// <see>
                                                     /// Some text.
                                                     /// </see><inheritdoc/>
                                                     public void DoSomething()
                                                     {
                                                     }
                                                 }

                                                 """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("<inheritdoc/>"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_empty_para_tag_on_same_line_with_another_empty_para_tag()
        {
            var issue = An_issue_is_reported_for("""

                                                 using System;

                                                 public class TestMe
                                                 {
                                                     /// <summary>
                                                     /// This is some text.
                                                     /// <para/><para/>
                                                     /// This is some other text.
                                                     /// </summary>
                                                     public void DoSomething()
                                                     {
                                                     }
                                                 }

                                                 """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("<para/>"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_empty_para_tag_on_same_line_with_text_after_it()
        {
            var issue = An_issue_is_reported_for("""

                                                 using System;

                                                 public class TestMe
                                                 {
                                                     /// <summary>
                                                     /// This is some text.
                                                     /// <para/> This is some other text.
                                                     /// </summary>
                                                     public void DoSomething()
                                                     {
                                                     }
                                                 }

                                                 """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("<para/>"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter));
        }

        [Test]
        public void An_issue_is_reported_for_empty_para_tag_on_same_line_with_text_before_it()
        {
            var issue = An_issue_is_reported_for("""

                                                 using System;

                                                 public class TestMe
                                                 {
                                                     /// <summary>
                                                     /// This is some text. <para/>
                                                     /// This is some other text.
                                                     /// </summary>
                                                     public void DoSomething()
                                                     {
                                                     }
                                                 }

                                                 """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("<para/>"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_empty_para_tag_on_same_line_with_XML_element_after_it()
        {
            var issue = An_issue_is_reported_for("""

                                                 using System;

                                                 public class TestMe
                                                 {
                                                     /// <summary>
                                                     /// This is some text.
                                                     /// <para/></summary>
                                                     public void DoSomething()
                                                     {
                                                     }
                                                 }

                                                 """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("</summary>"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_empty_para_tag_on_same_line_with_XML_element_before_it()
        {
            var issue = An_issue_is_reported_for("""

                                                 using System;

                                                 public class TestMe
                                                 {
                                                     /// <summary><para/>
                                                     /// This is some other text.
                                                     /// </summary>
                                                     public void DoSomething()
                                                     {
                                                     }
                                                 }

                                                 """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("<para/>"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_empty_para_tag_on_same_line_with_XML_elements()
        {
            var issue = An_issue_is_reported_for("""

                                                 using System;

                                                 public class TestMe
                                                 {
                                                     /// <summary>
                                                     /// This is some text.<para/>This is some other text.
                                                     /// </summary>
                                                     public void DoSomething()
                                                     {
                                                     }
                                                 }

                                                 """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("<para/>"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter));
        }

        [Test]
        public void An_issue_is_reported_for_empty_XML_tag_with_start_and_end_on_same_line_([ValueSource(nameof(Tags))] string tag)
        {
            var issue = An_issue_is_reported_for($$"""

                                                   using System;

                                                   public class TestMe
                                                   {
                                                       /// <{{tag}}></{{tag}}>
                                                       public void DoSomething()
                                                       {
                                                       }
                                                   }

                                                   """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("</" + tag + ">"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_para_tags_on_same_line_with_XML_elements()
        {
            var issues = An_issue_is_reported_for(2, """

                                                     using System;

                                                     public class TestMe
                                                     {
                                                         /// <summary>
                                                         /// This is some text.<para>some para</para>This is some other text.
                                                         /// </summary>
                                                         public void DoSomething()
                                                         {
                                                         }
                                                     }

                                                     """);

            Assert.That(issues[0].GetSquiggledText(), Is.EqualTo("<para>"));
            Assert.That(issues[0].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
            Assert.That(issues[0].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter));

            Assert.That(issues[1].GetSquiggledText(), Is.EqualTo("</para>"));
            Assert.That(issues[1].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
            Assert.That(issues[1].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter));
        }

        [Test]
        public void An_issue_is_reported_for_scenario_with_para_start_and_end_tags_on_same_line_as_surrounding_element_start_and_end_tags()
        {
            var issues = An_issue_is_reported_for(2, """

                                                     using System;

                                                     public class TestMe
                                                     {
                                                         /// <summary><para>
                                                         /// Some text.
                                                         /// </para></summary>
                                                         public string DoSomething(object p1, object p2) => null;
                                                     }

                                                     """);

            Assert.That(issues[0].GetSquiggledText(), Is.EqualTo("<para>"));
            Assert.That(issues[0].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));

            Assert.That(issues[1].GetSquiggledText(), Is.EqualTo("</summary>"));
            Assert.That(issues[1].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_single_line_para_tag_on_separate_line_from_text_before_and_after()
        {
            var issues = An_issue_is_reported_for(2, """

                                                     using System;

                                                     public class TestMe
                                                     {
                                                         /// <summary>
                                                         /// This is some text.<para>This is some other text.</para>This is even more text.
                                                         /// </summary>
                                                         public void DoSomething()
                                                         {
                                                         }
                                                     }

                                                     """);

            Assert.That(issues[0].GetSquiggledText(), Is.EqualTo("<para>"));
            Assert.That(issues[0].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
            Assert.That(issues[0].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter));

            Assert.That(issues[1].GetSquiggledText(), Is.EqualTo("</para>"));
            Assert.That(issues[1].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
            Assert.That(issues[1].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter));
        }

        [Test]
        public void An_issue_is_reported_for_whitespace_only_XML_tag_with_start_and_end_on_same_line_([ValueSource(nameof(Tags))] string tag, [Values(" ", "  ", "    ")] string gap)
        {
            var issues = An_issue_is_reported_for(2, $$"""

                                                       using System;

                                                       public class TestMe
                                                       {
                                                           /// <{{tag}}>{{gap}}</{{tag}}>
                                                           public void DoSomething()
                                                           {
                                                           }
                                                       }

                                                       """);

            Assert.That(issues[0].GetSquiggledText(), Is.EqualTo("<" + tag + ">"));
            Assert.That(issues[0].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter));

            Assert.That(issues[1].GetSquiggledText(), Is.EqualTo("</" + tag + ">"));
            Assert.That(issues[1].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_XML_tag_end_on_same_line_as_next_XML_tag_start_([ValueSource(nameof(Tags))] string tag)
        {
            var issue = An_issue_is_reported_for($$"""

                                                   using System;

                                                   public class TestMe
                                                   {
                                                       /// <{{tag}}>
                                                       /// Does something.
                                                       /// </{{tag}}><returns>
                                                       /// Some data.
                                                       /// </returns>
                                                       public object DoSomething()
                                                       {
                                                           return null;
                                                       }
                                                   }

                                                   """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("<returns>"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_XML_tag_with_inner_XML_element_on_same_line_as_end_tag_([ValueSource(nameof(Tags))] string tag)
        {
            var issue = An_issue_is_reported_for($$"""

                                                   using System;

                                                   public class TestMe
                                                   {
                                                       /// <{{tag}}>
                                                       /// <para>
                                                       /// Does something.
                                                       /// </para></{{tag}}>
                                                       public void DoSomething()
                                                       {
                                                       }
                                                   }

                                                   """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("</" + tag + ">"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_XML_tag_with_inner_XML_element_on_same_line_as_start_tag_([ValueSource(nameof(Tags))] string tag)
        {
            var issue = An_issue_is_reported_for($$"""

                                                   using System;

                                                   public class TestMe
                                                   {
                                                       /// <{{tag}}><para>
                                                       /// Does something.
                                                       /// </para>
                                                       /// </{{tag}}>
                                                       public void DoSomething()
                                                       {
                                                       }
                                                   }

                                                   """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("<para>"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_XML_tag_with_see_cref_on_same_line_as_end_tag_([ValueSource(nameof(Tags))] string tag)
        {
            var issue = An_issue_is_reported_for($$"""

                                                   using System;

                                                   public class TestMe
                                                   {
                                                       /// <{{tag}}>
                                                       /// <see cref="TestMe"/></{{tag}}>
                                                       public void DoSomething()
                                                       {
                                                       }
                                                   }

                                                   """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("</" + tag + ">"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_XML_tag_with_see_cref_on_same_line_as_start_and_end_tag_([ValueSource(nameof(Tags))] string tag)
        {
            var issues = An_issue_is_reported_for(2, $$"""

                                                       using System;

                                                       public class TestMe
                                                       {
                                                           /// <{{tag}}><see cref="TestMe"/></{{tag}}>
                                                           public void DoSomething()
                                                           {
                                                           }
                                                       }

                                                       """);

            Assert.That(issues[0].GetSquiggledText(), Is.EqualTo("""<see cref="TestMe"/>"""));
            Assert.That(issues[0].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));

            Assert.That(issues[1].GetSquiggledText(), Is.EqualTo("</" + tag + ">"));
            Assert.That(issues[1].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_XML_tag_with_see_cref_on_same_line_as_start_tag_([ValueSource(nameof(Tags))] string tag)
        {
            var issue = An_issue_is_reported_for($$"""

                                                   using System;

                                                   public class TestMe
                                                   {
                                                       /// <{{tag}}><see cref="TestMe"/>
                                                       /// </{{tag}}>
                                                       public void DoSomething()
                                                       {
                                                       }
                                                   }

                                                   """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("""<see cref="TestMe"/>"""));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_XML_tag_with_text_on_same_line_as_end_tag_([ValueSource(nameof(Tags))] string tag)
        {
            var issue = An_issue_is_reported_for($$"""

                                                   using System;

                                                   public class TestMe
                                                   {
                                                       /// <{{tag}}>
                                                       /// Does something.</{{tag}}>
                                                       public void DoSomething()
                                                       {
                                                       }
                                                   }

                                                   """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("</" + tag + ">"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_XML_tag_with_text_on_same_line_as_start_and_end_tag_([ValueSource(nameof(Tags))] string tag)
        {
            var issues = An_issue_is_reported_for(2, $$"""

                                                       using System;

                                                       public class TestMe
                                                       {
                                                           /// <{{tag}}>Does something.</{{tag}}>
                                                           public void DoSomething()
                                                           {
                                                           }
                                                       }

                                                       """);

            Assert.That(issues[0].GetSquiggledText(), Is.EqualTo("<" + tag + ">"));
            Assert.That(issues[0].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter));

            Assert.That(issues[1].GetSquiggledText(), Is.EqualTo("</" + tag + ">"));
            Assert.That(issues[1].Has(Constants.AnalyzerCodeFixSharedData.AddSpaceBefore));
        }

        [Test]
        public void An_issue_is_reported_for_XML_tag_with_text_on_same_line_as_start_tag_([ValueSource(nameof(Tags))] string tag)
        {
            var issue = An_issue_is_reported_for($$"""

                                                   using System;

                                                   public class TestMe
                                                   {
                                                       /// <{{tag}}>Does something.
                                                       /// </{{tag}}>
                                                       public void DoSomething()
                                                       {
                                                       }
                                                   }

                                                   """);

            Assert.That(issue.GetSquiggledText(), Is.EqualTo("<" + tag + ">"));
            Assert.That(issue.Has(Constants.AnalyzerCodeFixSharedData.AddSpaceAfter));
        }

        [Test]
        public void Code_gets_fixed_for_complex_scenario()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary><para>
                                            /// Some text.
                                            /// </para></summary>
                                            /// <param name="p1"><para>
                                            /// Some parameter.
                                            /// </para></param>
                                            /// <param name="p2"><para>
                                            /// Some other parameter.
                                            /// </para></param>
                                            /// <returns><para>
                                            /// Some return value.
                                            /// </para></returns>
                                            public string DoSomething(object p1, object p2) => null;
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// <para>
                                         /// Some text.
                                         /// </para>
                                         /// </summary>
                                         /// <param name="p1">
                                         /// <para>
                                         /// Some parameter.
                                         /// </para>
                                         /// </param>
                                         /// <param name="p2">
                                         /// <para>
                                         /// Some other parameter.
                                         /// </para>
                                         /// </param>
                                         /// <returns>
                                         /// <para>
                                         /// Some return value.
                                         /// </para>
                                         /// </returns>
                                         public string DoSomething(object p1, object p2) => null;
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_complex_scenario_single_line()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary><para>Some text.</para></summary>
                                            /// <param name="p1"><para>Some parameter.</para></param>
                                            /// <param name="p2"><para>Some other parameter.</para></param>
                                            /// <returns><para>Some return value.</para></returns>
                                            public string DoSomething(object p1, object p2) => null;
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// <para>
                                         /// Some text.
                                         /// </para>
                                         /// </summary>
                                         /// <param name="p1">
                                         /// <para>
                                         /// Some parameter.
                                         /// </para>
                                         /// </param>
                                         /// <param name="p2">
                                         /// <para>
                                         /// Some other parameter.
                                         /// </para>
                                         /// </param>
                                         /// <returns>
                                         /// <para>
                                         /// Some return value.
                                         /// </para>
                                         /// </returns>
                                         public string DoSomething(object p1, object p2) => null;
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_documentation_on_single_line_with_seealso_tags()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>This is some text.</summary><seealso cref="string"/><seealso cref="int"/>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// This is some text.
                                         /// </summary>
                                         /// <seealso cref="string"/>
                                         /// <seealso cref="int"/>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_scenario_with_para_start_and_end_tags_on_same_line_as_surrounding_element_start_and_end_tags()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary><para>
                                            /// Some text.
                                            /// </para></summary>
                                            public string DoSomething(object p1, object p2) => null;
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// <para>
                                         /// Some text.
                                         /// </para>
                                         /// </summary>
                                         public string DoSomething(object p1, object p2) => null;
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_seealso_tags_on_single_line()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// This is some text.
                                            /// </summary>
                                            /// <seealso cref="string"/><seealso cref="int"/>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// This is some text.
                                         /// </summary>
                                         /// <seealso cref="string"/>
                                         /// <seealso cref="int"/>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_empty_para_tag_on_separate_line_after_start_tag()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary><para/>
                                            /// This is some text.
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// <para/>
                                         /// This is some text.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_empty_para_tag_on_separate_line_before_end_tag()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// This is some text.
                                            /// <para/></summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// This is some text.
                                         /// <para/>
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_empty_para_tag_on_separate_line_from_text_after()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// This is some text.
                                            /// <para/>This is some other text.
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// This is some text.
                                         /// <para/>
                                         /// This is some other text.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_empty_para_tag_on_separate_line_from_text_before()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// This is some text.<para/>
                                            /// This is some other text.
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// This is some text.
                                         /// <para/>
                                         /// This is some other text.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_empty_para_tag_on_separate_line_from_text_before_and_after()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// This is some text.<para/>This is some other text.
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// This is some text.
                                         /// <para/>
                                         /// This is some other text.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_empty_para_tags_on_separate_lines()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// This is some text.
                                            /// <para/><para/>
                                            /// This is some other text.
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// This is some text.
                                         /// <para/>
                                         /// <para/>
                                         /// This is some other text.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_para_end_tag_on_separate_line_from_text_after()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// <para>
                                            /// This is some text.
                                            /// </para>This is some other text.
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// <para>
                                         /// This is some text.
                                         /// </para>
                                         /// This is some other text.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_para_start_tag_on_separate_line_from_text_before()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// This is some text.<para>
                                            /// This is some other text.
                                            /// </para>
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// This is some text.
                                         /// <para>
                                         /// This is some other text.
                                         /// </para>
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_response_content_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;

                                        using Microsoft.AspNetCore.Mvc

                                        public class TestMe
                                        {
                                            /// <response code="404">Not Found</response>
                                            public IActionResult DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     using Microsoft.AspNetCore.Mvc

                                     public class TestMe
                                     {
                                         /// <response code="404">
                                         /// Not Found
                                         /// </response>
                                         public IActionResult DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_see_cref_on_separate_line_after_start_tag()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary><see cref="TestMe"/>
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// <see cref="TestMe"/>
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_see_cref_on_separate_line_before_end_tag()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// <see cref="TestMe"/></summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// <see cref="TestMe"/>
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_see_cref_on_separate_line_between_start_and_end_tag()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary><see cref="TestMe" /></summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// <see cref="TestMe" />
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_single_line_para_tag_on_separate_line_from_text_before_and_after()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// This is some text.<para>This is some other text.</para>This is even more text.
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// This is some text.
                                         /// <para>
                                         /// This is some other text.
                                         /// </para>
                                         /// This is even more text.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_text_on_separate_line_after_start_tag()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>Does something.
                                            /// </summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// Does something.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_text_on_separate_line_before_end_tag()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>
                                            /// Does something.</summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// Does something.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_to_place_text_on_separate_line_between_start_and_end_tag()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            /// <summary>Does something.</summary>
                                            public void DoSomething()
                                            {
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         /// <summary>
                                         /// Does something.
                                         /// </summary>
                                         public void DoSomething()
                                         {
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        //// TODO RKN: Add tests with whitespace-only texts after the XML elements, to cover scenarios with trailing whitespaces

        protected override string GetDiagnosticId() => MiKo_2224_DocumentationPlacesContentsOnSeparateLineAnalyzer.Id;

        protected override DiagnosticAnalyzer GetObjectUnderTest() => new MiKo_2224_DocumentationPlacesContentsOnSeparateLineAnalyzer();

        protected override CodeFixProvider GetCSharpCodeFixProvider() => new MiKo_2224_CodeFixProvider();
    }
}