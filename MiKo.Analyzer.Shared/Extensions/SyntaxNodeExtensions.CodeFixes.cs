using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// ncrunch: rdi off
// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
#pragma warning disable CA1506
namespace MiKoSolutions.Analyzers
{
    /// <content>
    /// Provides extensions for <see cref="SyntaxNode"/>s that are suitable for code fixes where the <see cref="Document"/> class is available.
    /// </content>
    internal static partial class SyntaxNodeExtensions
    {
        /// <summary>
        /// Converts the specified <see cref="TypeDeclarationSyntax"/> to a <see cref="TypeSyntax"/>.
        /// </summary>
        /// <param name="value">
        /// The type declaration syntax to convert.
        /// </param>
        /// <returns>
        /// A <see cref="TypeSyntax"/> representing the type declaration.
        /// </returns>
        public static TypeSyntax AsTypeSyntax(this TypeDeclarationSyntax value)
        {
            var name = value.GetName();

            if (value.TypeParameterList is TypeParameterListSyntax typeParameters)
            {
                var arguments = typeParameters.Parameters
                                              .Select(_ => _.GetName().AsTypeSyntax())
                                              .ToSeparatedSyntaxList();

                return SyntaxFactory.GenericName(SyntaxFactory.Identifier(name), SyntaxFactory.TypeArgumentList(arguments));
            }

            return name.AsTypeSyntax();
        }

        /// <summary>
        /// Gets the first XML element that is NOT empty (has some content) and matches the given tag.
        /// </summary>
        /// <param name="source">
        /// The collection of syntax nodes to search.
        /// </param>
        /// <param name="startTag">
        /// The tag of the XML elements to consider.
        /// </param>
        /// <returns>
        /// A <see cref="XmlElementSyntax"/> that is NOT empty (has some content) and matches the given tag; or <see langword="null"/> if none is found.
        /// </returns>
        internal static XmlElementSyntax FirstXmlSyntax(this IEnumerable<SyntaxNode> source, string startTag)
        {
            foreach (var node in source)
            {
                if (node is XmlElementSyntax element && element.GetName() == startTag)
                {
                    return element;
                }
            }

            foreach (var node in source)
            {
                var elementSyntaxes = node.GetXmlSyntax(startTag);

                if (elementSyntaxes.Count > 0)
                {
                    return elementSyntaxes[0];
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the first XML element that is NOT empty (has some content) and matches any of the given tags.
        /// </summary>
        /// <param name="source">
        /// The collection of syntax nodes to search.
        /// </param>
        /// <param name="startTags">
        /// The tags of the XML elements to consider.
        /// </param>
        /// <returns>
        /// A <see cref="XmlElementSyntax"/> that is NOT empty (has some content) and matches any of the given tags; or <see langword="null"/> if none is found.
        /// </returns>
        internal static XmlElementSyntax FirstXmlSyntax(this IEnumerable<SyntaxNode> source, ISet<string> startTags)
        {
            foreach (var node in source)
            {
                if (node is XmlElementSyntax element && startTags.Contains(element.GetName()))
                {
                    return element;
                }
            }

            foreach (var node in source)
            {
                var elementSyntaxes = node.GetXmlSyntax(startTags);

                if (elementSyntaxes.Count > 0)
                {
                    return elementSyntaxes[0];
                }
            }

            return null;
        }

        /// <summary>
        /// Asynchronously gets the symbol represented by the specified <see cref="SyntaxNode"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The syntax node to get the symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the syntax node.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the symbol for the syntax node, or <see langword="null"/> if no symbol is found.
        /// </returns>
        internal static async Task<ISymbol> GetSymbolAsync(this SyntaxNode value, Document document, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return null;
            }

            if (document.TryGetSemanticModel(out var semanticModel) is false)
            {
                semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
            }

            if (value is TypeSyntax typeSyntax)
            {
                return semanticModel?.GetTypeInfo(typeSyntax, cancellationToken).Type;
            }

            return semanticModel?.GetDeclaredSymbol(value, cancellationToken);
        }

        /// <summary>
        /// Asynchronously gets the symbol represented by the specified <see cref="InvocationExpressionSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The invocation expression syntax to get the symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the syntax node.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the symbol for the invocation expression, or <see langword="null"/> if no symbol is found.
        /// </returns>
        internal static async Task<ISymbol> GetSymbolAsync(this InvocationExpressionSyntax value, Document document, CancellationToken cancellationToken) => value.GetSymbol(await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false));

        /// <summary>
        /// Asynchronously gets the type symbol for the specified <see cref="ArgumentSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The argument syntax to get the type symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the argument syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the type symbol for the argument, or <see langword="null"/> if no type is found.
        /// </returns>
        internal static async Task<ITypeSymbol> GetTypeSymbolAsync(this ArgumentSyntax value, Document document, CancellationToken cancellationToken)
        {
            return value?.GetTypeSymbol(await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false));
        }

        /// <summary>
        /// Asynchronously gets the type symbol for the specified <see cref="ExpressionSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The expression syntax to get the type symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the expression syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the type symbol for the expression, or <see langword="null"/> if no type is found.
        /// </returns>
        internal static async Task<ITypeSymbol> GetTypeSymbolAsync(this ExpressionSyntax value, Document document, CancellationToken cancellationToken)
        {
            if (value is null)
            {
                return null;
            }

            var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);

            var typeInfo = semanticModel.GetTypeInfo(value, cancellationToken);

            return typeInfo.Type;
        }

        /// <summary>
        /// Asynchronously gets the type symbol for the specified <see cref="MemberAccessExpressionSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The member access expression syntax to get the type symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the member access expression syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the type symbol for the member access expression, or <see langword="null"/> if no type is found.
        /// </returns>
        internal static async Task<ITypeSymbol> GetTypeSymbolAsync(this MemberAccessExpressionSyntax value, Document document, CancellationToken cancellationToken)
        {
            return value?.GetTypeSymbol(await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false));
        }

        /// <summary>
        /// Asynchronously gets the type symbol for the specified <see cref="BaseTypeSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The base type syntax to get the type symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the base type syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the type symbol for the base type, or <see langword="null"/> if no type is found.
        /// </returns>
        internal static async Task<ITypeSymbol> GetTypeSymbolAsync(this BaseTypeSyntax value, Document document, CancellationToken cancellationToken) => value?.GetTypeSymbol(await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false));

        /// <summary>
        /// Asynchronously gets the type symbol for the specified <see cref="ClassDeclarationSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The class declaration syntax to get the type symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the class declaration syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the type symbol for the class declaration, or <see langword="null"/> if no type is found.
        /// </returns>
        internal static async Task<ITypeSymbol> GetTypeSymbolAsync(this ClassDeclarationSyntax value, Document document, CancellationToken cancellationToken) => value?.GetTypeSymbol(await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false));

        /// <summary>
        /// Asynchronously gets the type symbol for the specified <see cref="RecordDeclarationSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The record declaration syntax to get the type symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the record declaration syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the type symbol for the record declaration, or <see langword="null"/> if no type is found.
        /// </returns>
        internal static async Task<ITypeSymbol> GetTypeSymbolAsync(this RecordDeclarationSyntax value, Document document, CancellationToken cancellationToken) => value?.GetTypeSymbol(await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false));

        /// <summary>
        /// Asynchronously gets the type symbol for the specified <see cref="VariableDeclarationSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The variable declaration syntax to get the type symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the variable declaration syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the type symbol for the variable declaration, or <see langword="null"/> if no type is found.
        /// </returns>
        internal static async Task<ITypeSymbol> GetTypeSymbolAsync(this VariableDeclarationSyntax value, Document document, CancellationToken cancellationToken) => value?.GetTypeSymbol(await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false));

        /// <summary>
        /// Asynchronously gets the type symbol for the specified <see cref="VariableDesignationSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The variable designation syntax to get the type symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the variable designation syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the type symbol for the variable designation, or <see langword="null"/> if no type is found.
        /// </returns>
        internal static async Task<ITypeSymbol> GetTypeSymbolAsync(this VariableDesignationSyntax value, Document document, CancellationToken cancellationToken) => value?.GetTypeSymbol(await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false));

        /// <summary>
        /// Asynchronously gets the type symbol for the specified <see cref="TypeSyntax"/> in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The type syntax to get the type symbol for.
        /// </param>
        /// <param name="document">
        /// The document that contains the type syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The value of the <see cref="Task{TResult}.Result"/> parameter contains the type symbol for the type syntax, or <see langword="null"/> if no type is found.
        /// </returns>
        internal static async Task<ITypeSymbol> GetTypeSymbolAsync(this TypeSyntax value, Document document, CancellationToken cancellationToken)
        {
            return value?.GetTypeSymbol(await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false));
        }

        /// <summary>
        /// Determines whether the specified <see cref="Document"/> has at least the given C# language version.
        /// </summary>
        /// <param name="value">
        /// The document to examine.
        /// </param>
        /// <param name="wantedVersion">
        /// One of the enumeration members that specifies the minimum required C# language version.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the document has at least the specified language version; otherwise, <see langword="false"/>.
        /// </returns>
        internal static bool HasMinimumCSharpVersion(this Document value, in LanguageVersion wantedVersion) => value.TryGetSyntaxTree(out var syntaxTree) && syntaxTree.HasMinimumCSharpVersion(wantedVersion);

        /// <summary>
        /// Asynchronously determines whether the specified <see cref="ArgumentSyntax"/> represents a constant value in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The argument syntax to examine.
        /// </param>
        /// <param name="document">
        /// The document that contains the argument syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that completes with a result of <see langword="true"/> if the argument is a constant, otherwise with a result of <see langword="false"/>.
        /// </returns>
        internal static async Task<bool> IsConstAsync(this ArgumentSyntax value, Document document, CancellationToken cancellationToken)
        {
            var identifierName = value.Expression.GetName();

            var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);

            var method = value.GetEnclosingMethod(semanticModel);
            var containingType = method.FindContainingType();

            var fields = containingType.GetFields(identifierName);

            if (fields.Count > 0)
            {
                // const value inside class
                return fields.Any(_ => _.IsConst);
            }

            // we might have properties, so we investigate the complete expression
            if (value.Expression is MemberAccessExpressionSyntax maes)
            {
                var typeSymbol = maes.GetIdentifierExpression().GetTypeSymbol(semanticModel);

                if (typeSymbol != null)
                {
                    var typeFields = typeSymbol.GetFields(identifierName);

                    if (typeFields.Count > 0)
                    {
                        // const value inside class
                        return typeFields.Any(_ => _.IsConst);
                    }
                }
            }

            // we might have a local const variable
            return method.GetSyntax()
                         .DescendantNodes<LocalDeclarationStatementSyntax>(_ => _.IsConst)
                         .Any(_ => _.Declaration.Variables.Any(__ => __.GetName() == identifierName));
        }

        /// <summary>
        /// Asynchronously determines whether the specified <see cref="ExpressionSyntax"/> represents a nullable type in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The expression syntax to examine.
        /// </param>
        /// <param name="document">
        /// The document that contains the expression syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that completes with a result of <see langword="true"/> if the expression syntax is nullable, otherwise with a result of <see langword="false"/>.
        /// </returns>
        internal static async Task<bool> IsNullableAsync(this ExpressionSyntax value, Document document, CancellationToken cancellationToken) => await value.GetSymbolAsync(document, cancellationToken).ConfigureAwait(false) is ITypeSymbol typeSymbol && typeSymbol.IsNullable();

        /// <summary>
        /// Asynchronously determines whether the specified <see cref="IsPatternExpressionSyntax"/> represents a nullable type in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The pattern expression syntax to examine.
        /// </param>
        /// <param name="document">
        /// The document that contains the pattern expression syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that completes with a result of <see langword="true"/> if the pattern is nullable, otherwise with a result of <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Task<bool> IsNullableAsync(this IsPatternExpressionSyntax value, Document document, CancellationToken cancellationToken) => value.Expression.IsNullableAsync(document, cancellationToken);

        /// <summary>
        /// Asynchronously determines whether the specified <see cref="ArgumentSyntax"/> represents an enum value in the context of the given <see cref="Document"/>.
        /// </summary>
        /// <param name="value">
        /// The argument syntax to examine.
        /// </param>
        /// <param name="document">
        /// The document that contains the argument syntax.
        /// </param>
        /// <param name="cancellationToken">
        /// The token to monitor for cancellation requests.
        /// </param>
        /// <returns>
        /// A task that completes with a result of <see langword="true"/> if the argument is an enum, otherwise with a result of <see langword="false"/>.
        /// </returns>
        internal static async Task<bool> IsEnumAsync(this ArgumentSyntax value, Document document, CancellationToken cancellationToken)
        {
            var expression = (MemberAccessExpressionSyntax)value.Expression;

            var symbol = await expression.Expression.GetSymbolAsync(document, cancellationToken).ConfigureAwait(false);

            if (symbol is ITypeSymbol type)
            {
                return type.IsEnum();
            }

            return false;
        }

        /// <summary>
        /// Determines whether the specified <see cref="SyntaxNode"/> represents a <c>&lt;see cref="..."/&gt;</c> XML element.
        /// </summary>
        /// <param name="value">
        /// The syntax node to examine.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the node is a <c>&lt;see cref="..."/&gt;</c> element; otherwise, <see langword="false"/>.
        /// </returns>
        internal static bool IsSeeCref(this SyntaxNode value)
        {
            switch (value)
            {
                case XmlEmptyElementSyntax element when element.GetName() is Constants.XmlTag.See:
                {
                    return IsCref(element.Attributes);
                }

                case XmlElementSyntax element when element.GetName() is Constants.XmlTag.See:
                {
                    return IsCref(element.StartTag.Attributes);
                }

                default:
                {
                    return false;
                }
            }

            bool IsCref(SyntaxList<XmlAttributeSyntax> syntax) => syntax.FirstOrDefault() is XmlCrefAttributeSyntax;
        }

        /// <summary>
        /// Determines whether the specified <see cref="SyntaxNode"/> represents a <c>&lt;see cref="..."/&gt;</c> XML element with the given cref value.
        /// </summary>
        /// <param name="value">
        /// The syntax node to examine.
        /// </param>
        /// <param name="type">
        /// The cref value to match.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the node is a <c>&lt;see cref="..."/&gt;</c> element with the specified cref; otherwise, <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsSeeCref(this SyntaxNode value, string type) => value.IsSeeCref(type.AsTypeSyntax());

        /// <summary>
        /// Determines whether the specified <see cref="SyntaxNode"/> represents a <c>&lt;see cref="..."/&gt;</c> XML element with the given <see cref="TypeSyntax"/>.
        /// </summary>
        /// <param name="value">
        /// The syntax node to examine.
        /// </param>
        /// <param name="type">
        /// The type syntax to match.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the node is a <c>&lt;see cref="..."/&gt;</c> element with the specified type; otherwise, <see langword="false"/>.
        /// </returns>
        internal static bool IsSeeCref(this SyntaxNode value, TypeSyntax type)
        {
            switch (value)
            {
                case XmlEmptyElementSyntax element when element.GetName() is Constants.XmlTag.See:
                {
                    return IsCref(element.Attributes, type);
                }

                case XmlElementSyntax element when element.GetName() is Constants.XmlTag.See:
                {
                    return IsCref(element.StartTag.Attributes, type);
                }

                default:
                {
                    return false;
                }
            }

            bool IsCref(SyntaxList<XmlAttributeSyntax> syntax, TypeSyntax t)
            {
                if (syntax.FirstOrDefault() is XmlCrefAttributeSyntax attribute)
                {
                    switch (attribute.Cref)
                    {
                        case NameMemberCrefSyntax m:
                            return t is GenericNameSyntax
                                   ? IsSameGeneric(m.Name, t)
                                   : IsSameName(m.Name, t);

                        case TypeCrefSyntax ct:
                            return t.ToString() == ct.Type.ToString();
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// Determines whether the specified <see cref="SyntaxNode"/> represents a <c>&lt;see cref="..."/&gt;</c> XML element with the given <see cref="TypeSyntax"/> and member name.
        /// </summary>
        /// <param name="value">
        /// The syntax node to examine.
        /// </param>
        /// <param name="type">
        /// The type syntax to match.
        /// </param>
        /// <param name="member">
        /// The member name to match.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the node is a <c>&lt;see cref="..."/&gt;</c> element with the specified type and member; otherwise, <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsSeeCref(this SyntaxNode value, string type, string member) => value.IsSeeCref(type.AsTypeSyntax(), member.AsNameSyntax());

        /// <summary>
        /// Determines whether the specified <see cref="SyntaxNode"/> represents a <c>&lt;see cref="..."/&gt;</c> XML element with the given <see cref="TypeSyntax"/> and member name.
        /// </summary>
        /// <param name="value">
        /// The syntax node to examine.
        /// </param>
        /// <param name="type">
        /// The type syntax to match.
        /// </param>
        /// <param name="member">
        /// The member name to match.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the node is a <c>&lt;see cref="..."/&gt;</c> element with the specified type and member; otherwise, <see langword="false"/>.
        /// </returns>
        internal static bool IsSeeCref(this SyntaxNode value, TypeSyntax type, NameSyntax member)
        {
            switch (value)
            {
                case XmlEmptyElementSyntax element when element.GetName() is Constants.XmlTag.See:
                {
                    return IsCref(element.Attributes, type, member);
                }

                case XmlElementSyntax element when element.GetName() is Constants.XmlTag.See:
                {
                    return IsCref(element.StartTag.Attributes, type, member);
                }

                default:
                {
                    return false;
                }
            }

            bool IsCref(SyntaxList<XmlAttributeSyntax> syntax, TypeSyntax t, NameSyntax name)
            {
                if (syntax.FirstOrDefault() is XmlCrefAttributeSyntax attribute)
                {
                    if (attribute.Cref is QualifiedCrefSyntax q && IsSameGeneric(q.Container, t))
                    {
                        if (q.Member is NameMemberCrefSyntax m && IsSameName(m.Name, name))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// Determines whether the specified <see cref="SyntaxNode"/> represents a <c>&lt;see cref="Task{TResult}.Result"/&gt;</c> XML element.
        /// </summary>
        /// <param name="value">
        /// The syntax node to examine.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the node is a <c>&lt;see cref="Task{TResult}.Result"/&gt;</c> element; otherwise, <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsSeeCrefTaskResult(this SyntaxNode value) => value.IsSeeCref("Task<TResult>", nameof(Task<object>.Result));

        /// <summary>
        /// Determines whether the specified <see cref="SyntaxNode"/> represents a <c>&lt;see cref="Task"/&gt;</c>, a <c>&lt;see cref="Task{T}"/&gt;</c> or a <c>&lt;see cref="Task{TResult}"/&gt;</c> XML element.
        /// </summary>
        /// <param name="value">
        /// The syntax node to examine.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the node is a <c>&lt;see cref="Task"/&gt;</c>, <c>&lt;see cref="Task{T}"/&gt;</c> or <c>&lt;see cref="Task{TResult}"/&gt;</c> element; otherwise, <see langword="false"/>.
        /// </returns>
        internal static bool IsSeeCrefTask(this SyntaxNode value) => value.IsSeeCref("Task") || value.IsSeeCref("Task<TResult>") || value.IsSeeCref("Task<T>");

        /// <summary>
        /// Determines whether the specified <see cref="SyntaxNode"/> represents a <see cref="string"/> creation expression.
        /// </summary>
        /// <param name="value">
        /// The syntax node to examine.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the node is a <see cref="string"/> creation expression; otherwise, <see langword="false"/>.
        /// </returns>
        internal static bool IsStringCreation(this SyntaxNode value)
        {
            if (value is BinaryExpressionSyntax b && b.IsKind(SyntaxKind.AddExpression))
            {
                if (b.Left.IsStringLiteral() || b.Right.IsStringLiteral())
                {
                    return true;
                }

                if (b.Left.IsStringCreation() || b.Right.IsStringCreation())
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets a copy of the specified <see cref="AccessorDeclarationSyntax"/> with a semicolon token.
        /// </summary>
        /// <param name="value">
        /// The accessor declaration syntax to modify.
        /// </param>
        /// <returns>
        /// A copy of the accessor declaration syntax with a semicolon token.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static AccessorDeclarationSyntax WithSemicolonToken(this AccessorDeclarationSyntax value) => value.WithSemicolonToken(SyntaxKind.SemicolonToken.AsToken());

        /// <summary>
        /// Gets a copy of the specified <see cref="MethodDeclarationSyntax"/> with a semicolon token.
        /// </summary>
        /// <param name="value">
        /// The method declaration syntax to modify.
        /// </param>
        /// <returns>
        /// A copy of the method declaration syntax with a semicolon token.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static MethodDeclarationSyntax WithSemicolonToken(this MethodDeclarationSyntax value) => value.WithSemicolonToken(SyntaxKind.SemicolonToken.AsToken());

        /// <summary>
        /// Gets a copy of the specified <see cref="PropertyDeclarationSyntax"/> with a semicolon token.
        /// </summary>
        /// <param name="value">
        /// The property declaration syntax to modify.
        /// </param>
        /// <returns>
        /// A copy of the property declaration syntax with a semicolon token.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static PropertyDeclarationSyntax WithSemicolonToken(this PropertyDeclarationSyntax value) => value.WithSemicolonToken(SyntaxKind.SemicolonToken.AsToken());

        /// <summary>
        /// Gets a copy of the specified <see cref="AccessorDeclarationSyntax"/> without a semicolon token.
        /// </summary>
        /// <param name="value">
        /// The accessor declaration syntax to modify.
        /// </param>
        /// <returns>
        /// A copy of the accessor declaration syntax without a semicolon token.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static AccessorDeclarationSyntax WithoutSemicolonToken(this AccessorDeclarationSyntax value) => value.WithSemicolonToken(SyntaxKind.None.AsToken());

        /// <summary>
        /// Gets a copy of the specified <see cref="MethodDeclarationSyntax"/> without a semicolon token.
        /// </summary>
        /// <param name="value">
        /// The method declaration syntax to modify.
        /// </param>
        /// <returns>
        /// A copy of the method declaration syntax without a semicolon token.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static MethodDeclarationSyntax WithoutSemicolonToken(this MethodDeclarationSyntax value) => value.WithSemicolonToken(SyntaxKind.None.AsToken());

        /// <summary>
        /// Gets a copy of the specified <see cref="PropertyDeclarationSyntax"/> without a semicolon token.
        /// </summary>
        /// <param name="value">
        /// The property declaration syntax to modify.
        /// </param>
        /// <returns>
        /// A copy of the property declaration syntax without a semicolon token.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static PropertyDeclarationSyntax WithoutSemicolonToken(this PropertyDeclarationSyntax value) => value.WithSemicolonToken(SyntaxKind.None.AsToken());

        /// <summary>
        /// Gets a copy of the specified <see cref="AccessorDeclarationSyntax"/> without an expression body and without a semicolon token.
        /// </summary>
        /// <param name="value">
        /// The accessor declaration syntax to modify.
        /// </param>
        /// <returns>
        /// A copy of the accessor declaration syntax without an expression body and without a semicolon token.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static AccessorDeclarationSyntax WithoutExpressionBody(this AccessorDeclarationSyntax value) => value.WithExpressionBody(null).WithoutSemicolonToken();

        /// <summary>
        /// Gets a copy of the specified <see cref="MethodDeclarationSyntax"/> without an expression body and without a semicolon token.
        /// </summary>
        /// <param name="value">
        /// The method declaration syntax to modify.
        /// </param>
        /// <returns>
        /// A copy of the method declaration syntax without an expression body and without a semicolon token.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static MethodDeclarationSyntax WithoutExpressionBody(this MethodDeclarationSyntax value) => value.WithExpressionBody(null).WithoutSemicolonToken();

        /// <summary>
        /// Gets a copy of the specified <see cref="PropertyDeclarationSyntax"/> without an expression body and without a semicolon token.
        /// </summary>
        /// <param name="value">
        /// The property declaration syntax to modify.
        /// </param>
        /// <returns>
        /// A copy of the property declaration syntax without an expression body and without a semicolon token.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static PropertyDeclarationSyntax WithoutExpressionBody(this PropertyDeclarationSyntax value) => value.WithExpressionBody(null).WithoutSemicolonToken();

        private static bool IsSameGeneric(TypeSyntax t1, TypeSyntax t2)
        {
            if (t1 is GenericNameSyntax g1 && t2 is GenericNameSyntax g2)
            {
                if (g1.Identifier.ValueText == g2.Identifier.ValueText)
                {
                    var arguments1 = g1.TypeArgumentList.Arguments;
                    var arguments2 = g2.TypeArgumentList.Arguments;

                    // keep in local variable to avoid multiple requests (see Roslyn implementation)
                    var arguments1Count = arguments1.Count;
                    var arguments2Count = arguments2.Count;

                    if (arguments1Count == arguments2Count)
                    {
                        for (var i = 0; i < arguments1Count; i++)
                        {
                            if (IsSameName(arguments1[i], arguments2[i]) is false)
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                }
            }

            return false;
        }

        private static bool IsSameName(TypeSyntax t1, TypeSyntax t2)
        {
            if (t1 is IdentifierNameSyntax n1 && t2 is IdentifierNameSyntax n2)
            {
                return n1.Identifier.ValueText == n2.Identifier.ValueText;
            }

            return t1.ToString() == t2.ToString();
        }
    }
}