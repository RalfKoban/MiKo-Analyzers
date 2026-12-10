using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MiKoSolutions.Analyzers.Rules.Maintainability
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class MiKo_3132_TestAssertsDoNotAssertNullReferenceExceptionAnalyzer : MaintainabilityAnalyzer
    {
        public const string Id = "MiKo_3132";

        private static readonly HashSet<string> AssertionMethods = new HashSet<string>(StringComparer.Ordinal)
                                                                       {
                                                                           "That",
                                                                           "Catch",
                                                                           "CatchAsync",
                                                                           "Throws",
                                                                           "ThrowsAsync",
                                                                       };

        public MiKo_3132_TestAssertsDoNotAssertNullReferenceExceptionAnalyzer() : base(Id)
        {
        }

        protected override bool IsUnitTestAnalyzer => true;

        protected override bool ShallAnalyze(IMethodSymbol symbol, Compilation compilation) => symbol.IsTestMethod();

        protected override IEnumerable<Diagnostic> Analyze(IMethodSymbol symbol, Compilation compilation)
        {
            List<Diagnostic> issues = null;

            var syntax = symbol.GetSyntax();

            var compilationUnit = syntax.FirstAncestor<CompilationUnitSyntax>();
            var alias = compilationUnit?.Usings.FirstOrDefault(_ => _.Name.GetName() is "System.NullReferenceException");

            var nullReferenceExceptionName = alias?.Alias.GetName() ?? nameof(NullReferenceException);

            var types = syntax.DescendantNodes<InvocationExpressionSyntax>()
                              .Where(_ => _.GetIdentifierName() is "Assert")
                              .Where(_ => AssertionMethods.Contains(_.GetName()))
                              .SelectMany(_ => _.DescendantNodes<TypeSyntax>().Where(__ => __.GetName() == nullReferenceExceptionName))
                              .SkipWhere(ShallIgnore);

            foreach (var type in types)
            {
                if (issues is null)
                {
                    issues = new List<Diagnostic>(1);
                }

                issues.Add(Issue(type));
            }

            return issues?.ToArray() ?? Array.Empty<Diagnostic>();
        }

        private static bool ShallIgnore(TypeSyntax type)
        {
            var parent = type.Parent;

            if (parent is ObjectCreationExpressionSyntax)
            {
                return true; // do not report tests that simulate behavior
            }

            var grandParent = parent?.Parent?.Parent;

            if (grandParent is MemberAccessExpressionSyntax maes)
            {
                return ShallIgnoreLocal(maes.GetIdentifierName());
            }

            if (grandParent?.Parent is InvocationExpressionSyntax i)
            {
                return ShallIgnoreLocal(i.GetIdentifierName());
            }

            return false;

            bool ShallIgnoreLocal(string identifierName)
            {
                switch (identifierName)
                {
                    case "Not":
                        return true; // do not report tests that assert that the exception is NOT a NullReferenceException

                    case "InnerException":
                        return true; // do not report tests that assert that the inner exception is a NullReferenceException

                    default:
                        return false;
                }
            }
        }
    }
}