using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using NUnit.Framework;

using TestHelper;

//// ncrunch: rdi off
namespace MiKoSolutions.Analyzers.Rules.Maintainability
{
    [TestFixture]
    public sealed class MiKo_3304_ReplaceAnonymousMethodsWithLambdasAnalyzerTests : CodeFixVerifier
    {
        [Test]
        public void No_issue_is_reported_for_lambda() => No_issue_is_reported_for(@"
using System;

public class TestMe
{
    public void DoSomething()
    {
        Func<int> x = () => { return 42; };
    }
}
");

        [Test]
        public void No_issue_is_reported_for_anonymous_method_when_used_as_argument() => No_issue_is_reported_for(@"
using System;
using System.Linq.Expressions;

public class TestMe
{
    public void DoSomething()
    {
        DoStuff(delegate { }); // here the 'Action' overload gets invoked
    }

    private void DoStuff(Expression<Action> expression) { }

    private void DoStuff(Action action) { }
}
");

        [Test]
        public void No_issue_is_reported_for_anonymous_method_when_used_as_named_argument() => No_issue_is_reported_for(@"
using System;
using System.Linq.Expressions;

public class TestMe
{
    public void DoSomething()
    {
        DoStuff(callback: delegate { }); // here the 'Action' overload gets invoked
    }

    private void DoStuff(Expression<Action> callback) { }

    private void DoStuff(Action callback) { }
}
");

        [Test]
        public void An_issue_is_reported_for_anonymous_method() => An_issue_is_reported_for(@"
using System;

public class TestMe
{
    public void DoSomething()
    {
        Func<int> x = delegate { return 42; };
    }
}
");

        [Test]
        public void An_issue_is_reported_for_anonymous_method_when_used_as_argument() => An_issue_is_reported_for(@"
using System;

public class TestMe
{
    public void DoSomething()
    {
        DoStuff(delegate { });
    }

    private void DoStuff(Action action) { }
}
");

        [Test]
        public void An_issue_is_reported_for_anonymous_method_when_used_as_named_argument() => An_issue_is_reported_for(@"
using System;
using System.Linq.Expressions;

public class TestMe
{
    public void DoSomething()
    {
        DoStuff(callback: delegate { });
    }

    private void DoStuff(Action callback) { }
}
");

        [Test]
        public void Code_gets_fixed_for_static_anonymous_method_without_parameters()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            public void DoSomething()
                                            {
                                                Func<int> x = static delegate { return 42; };
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         public void DoSomething()
                                         {
                                             Func<int> x = static () => { return 42; };
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_anonymous_method_without_parameters()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            public void DoSomething()
                                            {
                                                Func<int> x = delegate { return 42; };
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         public void DoSomething()
                                         {
                                             Func<int> x = () => { return 42; };
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_anonymous_method_with_parameters()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            public void DoSomething()
                                            {
                                                Func<string, string, int> x = delegate(string a, string b)
                                                                              {
                                                                                  return 42;
                                                                              };
                                            }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         public void DoSomething()
                                         {
                                             Func<string, string, int> x = (string a, string b) =>
                                                                           {
                                                                               return 42;
                                                                           };
                                         }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_anonymous_method_when_used_as_argument()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            public void DoSomething()
                                            {
                                                DoStuff(delegate { });
                                            }

                                            private void DoStuff(Action action) { }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         public void DoSomething()
                                         {
                                             DoStuff(() => { });
                                         }

                                         private void DoStuff(Action action) { }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        [Test]
        public void Code_gets_fixed_for_anonymous_method_when_used_as_named_argument()
        {
            const string OriginalCode = """

                                        using System;

                                        public class TestMe
                                        {
                                            public void DoSomething()
                                            {
                                                DoStuff(action: delegate { });
                                            }

                                            private void DoStuff(Action action) { }
                                        }

                                        """;

            const string FixedCode = """

                                     using System;

                                     public class TestMe
                                     {
                                         public void DoSomething()
                                         {
                                             DoStuff(action: () => { });
                                         }

                                         private void DoStuff(Action action) { }
                                     }

                                     """;

            VerifyCSharpFix(OriginalCode, FixedCode);
        }

        protected override string GetDiagnosticId() => MiKo_3304_ReplaceAnonymousMethodsWithLambdasAnalyzer.Id;

        protected override DiagnosticAnalyzer GetObjectUnderTest() => new MiKo_3304_ReplaceAnonymousMethodsWithLambdasAnalyzer();

        protected override CodeFixProvider GetCSharpCodeFixProvider() => new MiKo_3304_CodeFixProvider();
    }
}