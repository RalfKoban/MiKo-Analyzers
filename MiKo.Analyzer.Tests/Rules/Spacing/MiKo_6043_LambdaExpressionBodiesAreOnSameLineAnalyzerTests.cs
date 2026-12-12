using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using NUnit.Framework;

using TestHelper;

//// ncrunch: rdi off
namespace MiKoSolutions.Analyzers.Rules.Spacing
{
    [TestFixture]
    public sealed class MiKo_6043_LambdaExpressionBodiesAreOnSameLineAnalyzerTests : CodeFixVerifier
    {
        [Test]
        public void No_issue_is_reported_for_single_line_simple_lambda_body()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(i => { return 42; });
                                             }

                                             private int DoSomethingCore(Func<int, int> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_simple_lambda_body()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(i => 
                                                                             { return 42; });
                                             }

                                             private int DoSomethingCore(Func<int, int> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_single_line_parenthesized_lambda_body()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore((i) => { return 42; });
                                             }

                                             private int DoSomethingCore(Func<int, int> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_body()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore((i) => 
                                                                             { return 
                                                                                      42; });
                                             }

                                             private int DoSomethingCore(Func<int, int> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_single_line_simple_lambda_expression()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(i => 42);
                                             }

                                             private int DoSomethingCore(Func<int, int> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_simple_lambda_expression_with_initializer()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int SomeProperty { get; set; }

                                             public TestMe DoSomething()
                                             {
                                                 return DoSomethingCore(i => new TestMe
                                                                                 {
                                                                                     SomeProperty = i,
                                                                                 });
                                             }

                                             private TestMe DoSomethingCore(Func<int, TestMe> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_simple_lambda_expression_with_nested_lambda_containing_initializer()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int SomeProperty { get; set; }

                                             public TestMe DoSomething()
                                             {
                                                 return DoSomethingCore(i => DoSomethingCore(j => new TestMe
                                                                                                      {
                                                                                                            SomeProperty = j,
                                                                                                      }));
                                             }

                                             private TestMe DoSomethingCore(Func<int, TestMe> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_simple_lambda_expression_with_deeply_nested_lambda_containing_initializer()
        {
            No_issue_is_reported_for("""

                                     using System;
                                     using System.Collections.Generic;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int SomeProperty { get; set; }

                                             public TestMe DoSomething()
                                             {
                                                 var items = new List<int>();

                                                 return DoSomethingCore(i => items.Select(x => new TestMe
                                                                                               {
                                                                                                   SomeProperty = i + x,
                                                                                               })
                                                                                  .ToList());
                                             }

                                             private TestMe DoSomethingCore(Func<int, IEnumerable<TestMe>> callback)
                                             {
                                                 return callback(42).FirstOrDefault();
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_simple_lambda_expression_with_anonymous_initializer()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int SomeProperty { get; set; }

                                             public TestMe DoSomething()
                                             {
                                                 return DoSomethingCore(i => new
                                                                             {
                                                                                 SomeProperty = i,
                                                                             });
                                             }

                                             private TestMe DoSomethingCore(Func<int, TestMe> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_simple_lambda_expression_with_nested_lambda_containing_anonymous_initializer()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int SomeProperty { get; set; }

                                             public TestMe DoSomething()
                                             {
                                                 return DoSomethingCore(i => DoSomethingCore(j => new
                                                                                                  {
                                                                                                        SomeProperty = j,
                                                                                                  }));
                                             }

                                             private TestMe DoSomethingCore(Func<int, TestMe> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_simple_lambda_expression_with_deeply_nested_lambda_containing_anonymous_initializer()
        {
            No_issue_is_reported_for("""

                                     using System;
                                     using System.Collections.Generic;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int SomeProperty { get; set; }

                                             public TestMe DoSomething()
                                             {
                                                 var items = new List<int>();

                                                 return DoSomethingCore(i => items.Select(x => new
                                                                                               {
                                                                                                   SomeProperty = i + x,
                                                                                               })
                                                                                  .ToList());
                                             }

                                             private TestMe DoSomethingCore(Func<int, IEnumerable<TestMe>> callback)
                                             {
                                                 return callback(42).FirstOrDefault();
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_single_line_parenthesized_lambda_expression()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(() => 42);
                                             }

                                             private int DoSomethingCore(Func<int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_expression_with_object_initializer()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int Property1 { get; set; }

                                             public int Property2 { get; set; }

                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(() => new TestMe
                                                                                  {
                                                                                      Property1 = 1,
                                                                                      Property2 = 2,
                                                                                  });
                                             }

                                             private TestMe DoSomethingCore(Func<TestMe> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_expression_with_object_argument_list()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int Property1 { get; set; }

                                             public int Property2 { get; set; }

                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(() => new TestMe(
                                                                                      Property1 = 1,
                                                                                      Property2 = 2)
                                                                       );
                                             }

                                             private TestMe DoSomethingCore(Func<TestMe> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_expression_with_logical_operators()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething(bool a, bool b, bool c)
                                             {
                                                 return DoSomethingCore(() => a
                                                                              && b
                                                                              || c);
                                             }

                                             private int DoSomethingCore(Func<int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_expression_with_chained_invocations_exceeding_line_length()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething(TestMe other)
                                             {
                                                 return DoSomethingCore(() => other.SomethingVeryLongThatReturnsMe()
                                                                                   .SomethingVeryLongThatReturnsMe()
                                                                                   .SomethingVeryLongThatReturnsMe()
                                                                                   .SomethingVeryLongThatReturnsMe()
                                                                                   .SomethingVeryLongThatReturnsMe()
                                                                                   .SomeValue);
                                             }

                                             private int DoSomethingCore(Func<int> callback)
                                             {
                                                 return callback();
                                             }

                                             private TestMe SomethingVeryLongThatReturnsMe() => this;

                                             private int SomeValue { get; }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_expression_with_multiline_interpolated_string()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     using NUnit.Framework;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             [Test]
                                             public void DoSomething(string actual, string newSource)
                                             {
                                                 Assert.That(
                                                         actual,
                                                         Is.EqualTo(newSource),
                                                         () => $@"Fix created unexpected document.
                                     New document:
                                     ################################################
                                     {actual}
                                     ################################################");
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_expression_with_multiline_interpolated_raw_string()
        {
            No_issue_is_reported_for(""""

                                     using System;

                                     using NUnit.Framework;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             [Test]
                                             public void DoSomething(string actual, string newSource)
                                             {
                                                 Assert.That(
                                                         actual,
                                                         Is.EqualTo(newSource),
                                                         () => $"""Fix created unexpected document.
                                     New document:
                                     ################################################
                                     {actual}
                                     ################################################
                                     """);
                                             }
                                         }
                                     }

                                     """");
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_expression_with_multiline_raw_string_concatenation()
        {
            No_issue_is_reported_for(""""

                                     using System;

                                     using NUnit.Framework;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             [Test]
                                             public void DoSomething(string actual, string newSource)
                                             {
                                                 Assert.That(
                                                         actual,
                                                         Is.EqualTo(newSource),
                                                         () => """
                                                         Fix created unexpected document.
                                     New document:
                                     ################################################
                                     """ + actual + @"
                                     ################################################");
                                             }
                                         }
                                     }

                                     """");
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_expression_with_multiline_verbatim_string_concatenation()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     using NUnit.Framework;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             [Test]
                                             public void DoSomething(string actual, string newSource)
                                             {
                                                 Assert.That(
                                                         actual,
                                                         Is.EqualTo(newSource),
                                                         () => @"Fix created unexpected document.
                                     New document:
                                     ################################################
                                     " + actual + @"
                                     ################################################");
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void No_issue_is_reported_for_multi_line_parenthesized_lambda_expression_with_multiline_verbatim_string()
        {
            No_issue_is_reported_for("""

                                     using System;

                                     using NUnit.Framework;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             [Test]
                                             public void DoSomething(string actual, string newSource)
                                             {
                                                 Assert.That(
                                                         actual,
                                                         Is.EqualTo(newSource),
                                                         () => @"Fix created unexpected document.
                                     New document:
                                     ################################################
                                     ################################################");
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void An_issue_is_reported_for_simple_lambda_expression_with_line_break_before_arrow()
        {
            An_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(i 
                                                                          => 42);
                                             }

                                             private int DoSomethingCore(Func<int, int> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void An_issue_is_reported_for_simple_lambda_expression_with_line_break_after_arrow()
        {
            An_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(i => 
                                                                             42);
                                             }

                                             private int DoSomethingCore(Func<int, int> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void An_issue_is_reported_for_parenthesized_lambda_expression_with_line_break_before_arrow()
        {
            An_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(() 
                                                                          => 42);
                                             }

                                             private int DoSomethingCore(Func<int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void An_issue_is_reported_for_parenthesized_lambda_expression_with_line_break_after_arrow()
        {
            An_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(() => 
                                                                                 42);
                                             }

                                             private int DoSomethingCore(Func<int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void An_issue_is_reported_for_parenthesized_multi_parameter_lambda_expression_with_line_break_after_arrow()
        {
            An_issue_is_reported_for("""

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore((x, y) => 
                                                                                 x
                                                                                     +
                                                                                         y);
                                             }

                                             private int DoSomethingCore(Func<int, int, int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_line_break_before_arrow()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public int DoSomething()
                                                {
                                                    return DoSomethingCore(i 
                                                                             => 42);
                                                }

                                                private int DoSomethingCore(Func<int, int> callback)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(i => 42);
                                             }

                                             private int DoSomethingCore(Func<int, int> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_line_break_after_arrow()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public int DoSomething()
                                                {
                                                    return DoSomethingCore(i => 
                                                                                42);
                                                }

                                                private int DoSomethingCore(Func<int, int> callback)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(i => 42);
                                             }

                                             private int DoSomethingCore(Func<int, int> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_lambda_expression_with_line_break_before_arrow()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public int DoSomething()
                                                {
                                                    return DoSomethingCore(() 
                                                                             => 42);
                                                }

                                                private int DoSomethingCore(Func<int> callback)
                                                {
                                                    return callback();
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(() => 42);
                                             }

                                             private int DoSomethingCore(Func<int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_lambda_expression_with_line_break_after_arrow()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public int DoSomething()
                                                {
                                                    return DoSomethingCore(() => 
                                                                                    42);
                                                }

                                                private int DoSomethingCore(Func<int> callback)
                                                {
                                                    return callback();
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore(() => 42);
                                             }

                                             private int DoSomethingCore(Func<int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_multi_parameter_lambda_expression_with_line_break_after_arrow()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public int DoSomething()
                                                {
                                                    return DoSomethingCore((x, y) => 
                                                                                    x
                                                                                        +
                                                                                            y);
                                                }

                                                private int DoSomethingCore(Func<int, int, int> callback)
                                                {
                                                    return callback();
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore((x, y) => x + y);
                                             }

                                             private int DoSomethingCore(Func<int, int, int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_3_parameter_lambda_expression_with_line_break_after_arrow()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public int DoSomething()
                                                {
                                                    return DoSomethingCore((x, y, z) => 
                                                                                        x
                                                                                          +
                                                                                            y
                                                                                        +
                                                                               z);
                                                }

                                                private int DoSomethingCore(Func<int, int, int, int> callback)
                                                {
                                                    return callback();
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public int DoSomething()
                                             {
                                                 return DoSomethingCore((x, y, z) => x + y + z);
                                             }

                                             private int DoSomethingCore(Func<int, int, int, int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_lambda_expression_with_multi_line_invocation()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static int DoSomething(int a, int b, int c)
                                                {
                                                    return DoSomethingCore((x, y, z) => 
                                                                                        TestMe
                                                                                            .DoSomething(
                                                                                                        x,
                                                                                                            y,
                                                                                                                z));
                                                }

                                                private int DoSomethingCore(Func<int, int, int, int> callback)
                                                {
                                                    return callback();
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static int DoSomething(int a, int b, int c)
                                             {
                                                 return DoSomethingCore((x, y, z) => TestMe.DoSomething(x, y, z));
                                             }

                                             private int DoSomethingCore(Func<int, int, int, int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_lambda_expression_with_invocation_containing_long_parameter()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static int DoSomething(int a, int b, int c)
                                                {
                                                    return DoSomethingCore((x, y, z) => TestMe.DoSomething(x,
                                                                                                               string.Format("{0} is some very strange number, {1} would fit much better whereas {2} would be best", a, b, c),
                                                                                                                    z));
                                                }

                                                private int DoSomethingCore(Func<int, string, int, int> callback)
                                                {
                                                    return callback();
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static int DoSomething(int a, int b, int c)
                                             {
                                                 return DoSomethingCore((x, y, z) => TestMe.DoSomething(x, string.Format("{0} is some very strange number, {1} would fit much better whereas {2} would be best", a, b, c), z));
                                             }

                                             private int DoSomethingCore(Func<int, string, int, int> callback)
                                             {
                                                 return callback();
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_nested_lambda_expression_with_multi_line_invocation()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static int DoSomething(int a, int b, int c)
                                                {
                                                    return DoSomethingCore((x, y) => TestMe.DoSomethingCore((d, e) => TestMe.DoSomething(
                                                                                                                                        e,
                                                                                                                                        d,
                                                                                                                                        y))));
                                                }

                                                private static int DoSomethingCore(Func<int, int, int> callback)
                                                {
                                                    return callback(1, 2);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static int DoSomething(int a, int b, int c)
                                             {
                                                 return DoSomethingCore((x, y) => TestMe.DoSomethingCore((d, e) => TestMe.DoSomething(e, d, y))));
                                             }

                                             private static int DoSomethingCore(Func<int, int, int> callback)
                                             {
                                                 return callback(1, 2);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_lambda_expression_with_multi_line_invocation_in_argument_list()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static int DoSomething(int a, int b, int c)
                                                {
                                                    return DoSomethingCore(
                                                                    (x, y) => TestMe.DoSomething(
                                                                                x,
                                                                                y),
                                                                    true);
                                                }

                                                private static int DoSomethingCore(Func<int, int, int> callback, bool flag)
                                                {
                                                    return callback(1, 2);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static int DoSomething(int a, int b, int c)
                                             {
                                                 return DoSomethingCore(
                                                                 (x, y) => TestMe.DoSomething(x, y),
                                                                 true);
                                             }

                                             private static int DoSomethingCore(Func<int, int, int> callback, bool flag)
                                             {
                                                 return callback(1, 2);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_multi_line_invocation_in_argument_list()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static int DoSomething(int a, int b, int c)
                                                {
                                                    return DoSomethingCore(
                                                                    x => TestMe.DoSomething(
                                                                                x,
                                                                                08,
                                                                                15),
                                                                    true);
                                                }

                                                private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static int DoSomething(int a, int b, int c)
                                             {
                                                 return DoSomethingCore(
                                                                 x => TestMe.DoSomething(x, 08, 15),
                                                                 true);
                                             }

                                             private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_empty_object_initializer()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static int DoSomething()
                                                {
                                                    return DoSomethingCore(
                                                                    x => new TestMe
                                                                             {
                                                                             },
                                                                    true);
                                                }

                                                private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static int DoSomething()
                                             {
                                                 return DoSomethingCore(
                                                                 x => new TestMe { },
                                                                 true);
                                             }

                                             private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_lambda_expression_with_empty_object_initializer()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static int DoSomething()
                                                {
                                                    return DoSomethingCore(
                                                                    (x) => new TestMe
                                                                               {
                                                                               },
                                                                    true);
                                                }

                                                private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static int DoSomething()
                                             {
                                                 return DoSomethingCore(
                                                                 (x) => new TestMe { },
                                                                 true);
                                             }

                                             private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_empty_anonymous_object_initializer()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static int DoSomething()
                                                {
                                                    return DoSomethingCore(
                                                                    x => new
                                                                         {
                                                                         },
                                                                    true);
                                                }

                                                private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static int DoSomething()
                                             {
                                                 return DoSomethingCore(
                                                                 x => new { },
                                                                 true);
                                             }

                                             private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_lambda_expression_with_empty_anonymous_object_initializer()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static int DoSomething()
                                                {
                                                    return DoSomethingCore(
                                                                    (x) => new
                                                                           {
                                                                           },
                                                                    true);
                                                }

                                                private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static int DoSomething()
                                             {
                                                 return DoSomethingCore(
                                                                 (x) => new { },
                                                                 true);
                                             }

                                             private static int DoSomethingCore(Func<int, int> callback, bool flag)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_lambda_expression_with_conditional_access_spanning_multiple_lines()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething()
                                                {
                                                    return DoSomethingCore((someValue) => someValue
                                                                                            ?.ToString());
                                                }

                                                private static string DoSomethingCore(Func<int, string> callback)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething()
                                             {
                                                 return DoSomethingCore((someValue) => someValue?.ToString());
                                             }

                                             private static string DoSomethingCore(Func<int, string> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_conditional_access_and_closing_parenthesis_both_on_separate_lines()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething()
                                                {
                                                    return DoSomethingCore(someValue =>
                                                                           someValue?.ToString()
                                                                          );
                                                }

                                                private static string DoSomethingCore(Func<int, string> callback)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething()
                                             {
                                                 return DoSomethingCore(someValue => someValue?.ToString());
                                             }

                                             private static string DoSomethingCore(Func<int, string> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_parenthesized_lambda_expression_with_conditional_access_and_closing_parenthesis_both_on_separate_lines()
        {
            const string OriginalCode = """

                                        using System;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething()
                                                {
                                                    return DoSomethingCore((someValue) =>
                                                                           someValue?.ToString()
                                                                          );
                                                }

                                                private static string DoSomethingCore(Func<int, string> callback)
                                                {
                                                    return callback(42);
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething()
                                             {
                                                 return DoSomethingCore((someValue) => someValue?.ToString());
                                             }

                                             private static string DoSomethingCore(Func<int, string> callback)
                                             {
                                                 return callback(42);
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_BinaryPatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _ is StringComparison.Ordinal or StringComparison.OrdinalIgnoreCase
                                                or StringComparison.InvariantCulture or StringComparison.InvariantCultureIgnoreCase))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is StringComparison.Ordinal or StringComparison.OrdinalIgnoreCase or StringComparison.InvariantCulture or StringComparison.InvariantCultureIgnoreCase))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_ConstantPatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _
                                                                               is
                                                                                  StringComparison.Ordinal))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is StringComparison.Ordinal))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_DeclarationPatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _
                                                                               is
                                                                                  StringComparison
                                                                                    comparison))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is StringComparison comparison))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_ListPatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<int[]> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _ is [1, 2,
                                                                                   3, 4]))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<int[]> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is [1, 2, 3, 4]))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_ParenthesizedPatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<int> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _ is
                                                                                (
                                                                                  > 0
                                                                                    and
                                                                                     < 10
                                                                                         )))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<int> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is (> 0 and < 10)))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_RecursivePatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<string> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _ is
                                                                                  {
                                                                                      Length: > 0,
                                                                                      Length: < 10
                                                                                  }))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<string> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is { Length: > 0, Length: < 10 }))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_RelationalPatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<int> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _ is
                                                                                 >
                                                                                  10))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<int> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is > 10))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_SlicePatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<int[]> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _ is [1, .. var
                                                                                       remaining]))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<int[]> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is [1, .. var remaining]))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_TypePatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<object> comparisons)
                                                {
                                                    if (comparisons.Any(_ =>
                                                                            _
                                                                             is
                                                                               System.
                                                                                  StringComparison
                                                                              ))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<object> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is System.StringComparison))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_UnaryPatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _ is not
                                                                              StringComparison.Ordinal))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is not StringComparison.Ordinal))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_simple_lambda_expression_with_VarPatternSyntax_on_separate_line()
        {
            const string OriginalCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;

                                        namespace Bla
                                        {
                                            public class TestMe
                                            {
                                                public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                                {
                                                    if (comparisons.Any(_ => _ is var
                                                                              comparison))
                                                    {
                                                        return string.Empty;
                                                    }

                                                    return "stuff";
                                                }
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;
                                     using System.Collections.Generic;
                                     using System.Linq;

                                     namespace Bla
                                     {
                                         public class TestMe
                                         {
                                             public static string DoSomething(IEnumerable<StringComparison> comparisons)
                                             {
                                                 if (comparisons.Any(_ => _ is var comparison))
                                                 {
                                                     return string.Empty;
                                                 }

                                                 return "stuff";
                                             }
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        protected override string GetDiagnosticId() => MiKo_6043_LambdaExpressionBodiesAreOnSameLineAnalyzer.Id;

        protected override DiagnosticAnalyzer GetObjectUnderTest() => new MiKo_6043_LambdaExpressionBodiesAreOnSameLineAnalyzer();

        protected override CodeFixProvider GetCSharpCodeFixProvider() => new MiKo_6043_CodeFixProvider();
    }
}