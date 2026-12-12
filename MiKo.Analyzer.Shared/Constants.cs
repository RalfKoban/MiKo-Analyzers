using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

//// ncrunch: rdi off
namespace MiKoSolutions.Analyzers
{
    internal static class Constants
    {
        internal const int Indentation = 4;
        internal const int IndentationForComplexElementInitializerExpression = 2;
        internal const int MinimumCharactersThreshold = 4;

        internal const string Core = "Core";
        internal const string AsyncSuffix = "Async";
        internal const string AsyncCoreSuffix = AsyncSuffix + Core;
        internal const string RoutedEventFieldSuffix = "Event";
        internal const string TestsSuffix = "Tests";

        internal const string ExceptionIdentifier = "ex";
        internal const string InnerExceptionIdentifier = "inner";

        internal const string Entity = "Entity";
        internal const string Entities = "Entities";

#pragma warning disable SA1303 // Const field names should begin with upper-case letter
        internal const string entity = "entity";
        internal const string entities = "entities";
#pragma warning restore SA1303 // Const field names should begin with upper-case letter

        internal const string Element = "Element";

#pragma warning disable SA1303 // Const field names should begin with upper-case letter
        internal const string element = "element";
        internal const string frameworkElement = "frameworkElement";
#pragma warning restore SA1303 // Const field names should begin with upper-case letter

        internal const string EnvironmentNewLine = "\r\n";

        internal const string TODO = "TODO";

        internal const char Underscore = '_';
        internal const char Space = ' ';
        internal const string SingleSpace = " ";

        internal const string CSharpFileExtension = ".cs";

        internal static readonly char[] SentenceMarkers = ".?!;:".ToCharArray();
        internal static readonly char[] SentenceClauseMarkers = ",;".ToCharArray();
        internal static readonly char[] TrailingSentenceMarkers = " \t.?!;:,".ToCharArray();

        internal static readonly string[] WhiteSpaces = { SingleSpace, "\t", "\r", "\n" };
        internal static readonly char[] WhiteSpaceCharacters = { Space, '\t', '\r', '\n' };

        internal static readonly string[] ParaTags = { "<para>", "<para />", "<para/>", "</para>" };

        internal static readonly char[] Underscores = { Underscore };

        internal static readonly string[] GeneratedCSharpFileExtensions =
                                                                          {
                                                                              ".Designer.cs",
                                                                              ".g.cs",
                                                                              ".g.i.cs",
                                                                              ".feature.cs", // SpecFlow generated code
                                                                              ".generated.cs",
                                                                          };

        internal static readonly int MaximumGeneratedCSharpFileExtensionLength = GeneratedCSharpFileExtensions.Max(_ => _.Length) + 1;

        internal static readonly string[] WellknownFileExtensions =
                                                                    {
                                                                        ".bmp",
                                                                        ".cert",
                                                                        ".config",
                                                                        ".cs",
                                                                        ".dll",
                                                                        ".doc",
                                                                        ".docx",
                                                                        ".eds",
                                                                        ".exe",
                                                                        ".gif",
                                                                        ".htm",
                                                                        ".html",
                                                                        ".jpeg",
                                                                        ".jpg",
                                                                        ".js",
                                                                        ".mp3",
                                                                        ".nupkg",
                                                                        ".pdf",
                                                                        ".png",
                                                                        ".ps1",
                                                                        ".resx",
                                                                        ".rtf",
                                                                        ".txt",
                                                                        ".vb",
                                                                        ".vbs",
                                                                        ".yaml",
                                                                        ".yml",
                                                                        ".xaml",
                                                                        ".xml",
                                                                        ".zip",
                                                                    };

        internal static class ILog
        {
            internal const string NamespaceName = "log4net";
            internal const string TypeName = "ILog";
            internal const string FullTypeName = NamespaceName + "." + TypeName;

            internal const string Debug = nameof(Debug);
            internal const string Info = nameof(Info);
            internal const string Warn = nameof(Warn);
            internal const string Error = nameof(Error);
            internal const string Fatal = nameof(Fatal);

            internal const string DebugFormat = nameof(DebugFormat);
            internal const string InfoFormat = nameof(InfoFormat);
            internal const string WarnFormat = nameof(WarnFormat);
            internal const string ErrorFormat = nameof(ErrorFormat);
            internal const string FatalFormat = nameof(FatalFormat);

            internal const string IsDebugEnabled = nameof(IsDebugEnabled);
        }

        internal static class SeriLog
        {
            internal const string NamespaceName = "Serilog";
            internal const string TypeName = "Log";
            internal const string FullTypeName = NamespaceName + "." + TypeName;

            internal const string Verbose = nameof(Verbose);
            internal const string Debug = nameof(Debug);
            internal const string Information = nameof(Information);
            internal const string Warning = nameof(Warning);
            internal const string Error = nameof(Error);
            internal const string Fatal = nameof(Fatal);
        }

        internal static class MicrosoftLogging
        {
            internal const string NamespaceName = "Microsoft.Extensions.Logging";
            internal const string TypeName = "ILogger";
            internal const string FullTypeName = NamespaceName + "." + TypeName;

            internal const string BeginScope = nameof(BeginScope);
            internal const string Log = nameof(Log);
            internal const string LogCritical = nameof(LogCritical);
            internal const string LogDebug = nameof(LogDebug);
            internal const string LogError = nameof(LogError);
            internal const string LogInformation = nameof(LogInformation);
            internal const string LogTrace = nameof(LogTrace);
            internal const string LogWarning = nameof(LogWarning);
        }

        internal static class Moq
        {
            internal const string Namespace = nameof(Moq);
            internal const string Mock = nameof(Mock);
            internal const string MockFullQualified = Namespace + "." + nameof(Mock);
            internal const string Object = nameof(Object);
            internal const string Of = nameof(Of);
            internal const string Setup = nameof(Setup);
            internal const string SetupGet = nameof(SetupGet);
            internal const string SetupSet = nameof(SetupSet);
            internal const string SetupSequence = nameof(SetupSequence);
            internal const string VerifyGet = nameof(VerifyGet);
            internal const string VerifySet = nameof(VerifySet);
            internal const string VerifyAll = nameof(VerifyAll);
            internal const string Verify = nameof(Verify);
            internal const string Verifiable = nameof(Verifiable);

            internal static class ConditionMatcher
            {
                internal const string It = nameof(It);
                internal const string Is = nameof(Is);
            }
        }

        internal static class NSubstitute
        {
            internal const string Namespace = nameof(NSubstitute);
            internal const string Substitute = nameof(Substitute);
            internal const string SubstituteFullQualified = Namespace + "." + nameof(Substitute);
            internal const string For = nameof(For);
        }

        internal static class Rhino
        {
            internal const string Namespace = "Rhino.Mocks";
            internal const string MockRepository = nameof(MockRepository);
            internal const string MockRepositoryFullQualified = Namespace + "." + nameof(MockRepository);
            internal const string CreateMock = nameof(CreateMock);
            internal const string CreateMockObject = nameof(CreateMockObject);
            internal const string CreateMockWithRemoting = nameof(CreateMockWithRemoting);
            internal const string CreateMultiMock = nameof(CreateMultiMock);
            internal const string DynamicMock = nameof(DynamicMock);
            internal const string DynamicMockWithRemoting = nameof(DynamicMockWithRemoting);
            internal const string DynamicMultiMock = nameof(DynamicMultiMock);
            internal const string GenerateDynamicMockWithRemoting = nameof(GenerateDynamicMockWithRemoting);
            internal const string GenerateMock = nameof(GenerateMock);
            internal const string GeneratePartialMock = nameof(GeneratePartialMock);
            internal const string GenerateStrictMock = nameof(GenerateStrictMock);
            internal const string GenerateStrictMockWithRemoting = nameof(GenerateStrictMockWithRemoting);
            internal const string GenerateStub = nameof(GenerateStub);
            internal const string PartialMock = nameof(PartialMock);
            internal const string PartialMultiMock = nameof(PartialMultiMock);
            internal const string RemotingMock = nameof(RemotingMock);
            internal const string StrictMock = nameof(StrictMock);
            internal const string StrictMockWithRemoting = nameof(StrictMockWithRemoting);
            internal const string StrictMultiMock = nameof(StrictMultiMock);
        }

        internal static class FluentAssertions
        {
            internal const string Namespace = "FluentAssertions";
            internal const string Should = nameof(Should);
            internal const string ShouldBeEquivalentTo = nameof(ShouldBeEquivalentTo);
        }

        internal static class MaxNamingLengths
        {
            public const int Types = 40;
            public const int Methods = 25;
            public const int Events = 25;
            public const int Properties = 25;
            public const int Parameters = 20;
            public const int Fields = Parameters + 2;
            public const int LocalVariables = 15;
            public const int LocalVariablesInLoops = 9;
        }

        internal static class Markers
        {
            internal const string ThreadStaticFieldPrefix = "t_";
            internal const string StaticFieldPrefix = "s_";
            internal const string MemberFieldPrefix = "_";
            internal const string AlternativeMemberFieldPrefix = "m_";

            internal const string Have = "Have";

            internal static readonly string[] BaseClasses = { "Abstract", "Base" };
            internal static readonly string[] Models = { "Model", "Models", "model", "models" };
            internal static readonly string[] ViewModels = { "ViewModel", "ViewModels", "viewModel", "viewModels" };
            internal static readonly string[] SpecialModels = { "Modeless", "modeless", "ModeLess", "modeLess", "semanticModel", "SemanticModel" };
            internal static readonly string[] Collections = { "EnumList", "List", "Dictionary", "ObservableCollection", "Collection", "Array", "HashSet", "Stack", "Queue", "enumList", "list", "dictionary", "observableCollection", "collection", "array", "hashSet", "stack", "queue", "Dict", "Dic" };
            internal static readonly string[] Symbols = { "T:", "P:", "M:", "F:", "E:", "!:" };
            internal static readonly string[] SymbolsAndLineBreaks = Symbols.Append(EnvironmentNewLine).ToArray();
            internal static readonly string[] Requirements = { "Must", "Need", "Shall", "Should", "Will", "Would" };
            internal static readonly string[] FieldPrefixes =
                                                              {
                                                                  string.Empty,
                                                                  MemberFieldPrefix,
                                                                  AlternativeMemberFieldPrefix,
                                                                  StaticFieldPrefix,
                                                                  ThreadStaticFieldPrefix,
                                                              };

            internal static readonly string[] BitNumbers = { "8", "16", "32", "64", "128" };

            internal static readonly string[] ReSharper = { "ReSharper disable", "ReSharper restore" };

            internal static readonly string[] AllowedCollectionEndings =
                                                                         {
                                                                             "atalog", // ignore stuff like the MEF aggregate catalog
                                                                             "ocument", // ignore stuff like the documents
                                                                             "Object",
                                                                             "tructure",
                                                                         };
        }

        internal static class Comments
        {
            internal const string CommentExterior = "//";
            internal const string XmlCommentExterior = "///";
            internal const string AlternativeStringReturnTypeStartingPhraseTemplate = "An interned copy of the {0} {1} ";
            internal const string ArrayReturnTypeStartingPhraseA = "An array of ";
            internal const string ArrayReturnTypeStartingPhraseALowerCase = "an array of ";
            internal const string ByteArrayReturnTypeStartingPhraseA = "A byte array containing ";
            internal const string ByteArrayReturnTypeStartingPhraseALowerCase = "a byte array containing ";
            internal const string Asynchronously = "Asynchronously";
            internal const string AsynchronouslyStartingPhrase = Asynchronously + SingleSpace;
            internal const string BooleanParameterEndingPhraseTemplate = "; otherwise, {0}.";
            internal const string BooleanParameterStartingPhraseTemplate = "{0} to ";
            internal const string BooleanReturnTypeEndingPhraseTemplate = "; otherwise, {0}.";
            internal const string BooleanReturnTypeStartingPhraseTemplate = "{0} if ";
            internal const string BooleanTaskReturnTypeEndingPhraseTemplate = ", otherwise with a result of {0}.";
            internal const string BooleanTaskReturnTypeStartingPhraseTemplate = "A task that completes with a result of {0} if ";
            internal const string PropertyGetterStartingPhrase = "Gets ";
            internal const string PropertySetterStartingPhrase = "Sets ";
            internal const string PropertyGetterSetterStartingPhrase = "Gets or sets ";
            internal const string BooleanPropertyGetterStartingPhrase = PropertyGetterStartingPhrase + "a value indicating ";
            internal const string BooleanPropertySetterStartingPhrase = PropertySetterStartingPhrase + "a value indicating ";
            internal const string BooleanPropertyGetterSetterStartingPhrase = PropertyGetterSetterStartingPhrase + "a value indicating ";
            internal const string CallbackTerm = "callback";
            internal const string CollectionReturnTypeStartingPhrase = "A collection of ";
            internal const string CollectionReturnTypeStartingPhraseLowerCase = "a collection of ";
            internal const string CommandPropertyGetterOnlySummaryStartingPhraseTemplate = PropertyGetterStartingPhrase + "the {0} that can ";
            internal const string CommandPropertyGetterSetterSummaryStartingPhraseTemplate = PropertyGetterSetterStartingPhrase + "the {0} that can ";
            internal const string CommandPropertySetterOnlySummaryStartingPhraseTemplate = PropertySetterStartingPhrase + "the {0} that can ";
            internal const string CommandSummaryStartingPhrase = "Represents a command that can ";
            internal const string ContinueWithTaskReturnTypeStartingPhrase = "A new continuation task.";
            internal const string DefaultCrefPhrase = DefaultStartingPhrase + "<see cref=\"{0}\"/>.";
            internal const string DefaultLangwordPhrase = DefaultStartingPhrase + "<see langword=\"{0}\"/>.";
            internal const string DefaultStartingPhrase = "The default is ";
            internal const string DefaultStartingPhraseAlternative = "The default value is ";
            internal const string DelegateSummaryStartingPhrase = "Encapsulates a method that ";
            internal const string DependencyPropertyFieldSummaryPhraseTemplate = "Identifies the {0} dependency property.";
            internal const string DependencyPropertyFieldValuePhraseTemplate = "The identifier for the {0} dependency property.";
            internal const string DeterminesWhetherPhrase = "Determines whether";
            internal const string DisposeParameterPhrase = "Indicates whether unmanaged resources shall be freed.";
            internal const string DisposeSummaryPhrase = "Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.";
            internal const string EnumerableReturnTypeStartingPhrase = "A sequence that contains ";
            internal const string EnumStartingPhrase = "Defines values that specify ";
            internal const string EnumReturnTypeStartingPhraseTemplate = "The enumerated constant that is the ";
            internal const string EnumTaskReturnTypeContinuePhraseTemplate = "the enumerated constant that is the ";
            internal const string EnumTaskReturnTypeStartingPhraseTemplate = GenericTaskReturnTypeStartingPhraseTemplate + EnumTaskReturnTypeContinuePhraseTemplate;
            internal const string EventArgsSummaryStartingPhrase = "Provides data for the ";
            internal const string EventHandlerSummaryStartingPhrase = "Handles the ";
            internal const string EventSummaryStartingPhrase = "Occurs ";
            internal const string ExampleDefaultPhrase = "The following example demonstrates ";
            internal const string ExceptionCtorExceptionParamPhraseTemplate = "The exception that is the cause of the current exception.{0}If the {1} parameter is not {2}, the current exception is raised in a {3} block that handles the inner exception.";
            internal const string ExceptionCtorExceptionParamSummaryContinuingPhrase = " and a reference to the inner exception that is the cause of this exception";
            internal const string ExceptionCtorMessageParamSummaryContinuingPhrase = " with a specified error message";
            internal const string ExceptionCtorSerializationParamRemarksPhrase = "This constructor is invoked during deserialization to reconstitute the exception object transmitted over a stream.";
            internal const string ExceptionCtorSerializationParamSummaryContinuingPhrase = " with serialized data";
            internal const string ExceptionCtorSummaryStartingPhraseTemplate = "Initializes a new instance of the {0} class";
            internal const string ExceptionPhrase = @"<exception cref=""{0}"">";
            internal const string ExceptionSplittingParaPhrase = "<para>" + SpecialOrPhrase + "</para>";
            internal const string ExceptionTypeSummaryStartingPhrase = "The exception that is thrown when ";
            internal const string ExtensionMethodClassStartingPhraseTemplate = "Provides a set of {0} methods for ";
            internal const string FactoryCreateCollectionMethodSummaryStartingPhraseTemplate = "Creates a collection of new instances of the {0} type with ";
            internal const string FactoryCreateMethodSummaryStartingPhraseTemplate = "Creates a new instance of the {0} type with ";
            internal const string FactorySummaryPhrase = "Provides support for creating ";
            internal const string FieldIsReadOnly = "This field is read-only.";
            internal const string FromCanceledTaskReturnTypeStartingPhrase = "The canceled task.";
            internal const string FromExceptionTaskReturnTypeStartingPhrase = "The faulted task.";
            internal const string FromResultTaskReturnTypeStartingPhrase = "The successfully completed task.";
            internal const string GenericTaskReturnTypeStartingPhraseTemplate = NonGenericTaskReturnTypeStartingPhraseTemplate + " The value of the {1} parameter contains ";
            internal const string IdTerm = "id";
            internal const string IdsTerm = "ids";
            internal const string IdentTerm = "ident";
            internal const string InfoTerm = "info";
            internal const string NoDefaultPhrase = "This property has no default value.";
            internal const string NonGenericTaskReturnTypeStartingPhraseTemplate = "A {0} that represents the asynchronous operation.";
            internal const string ObjectDisposedExceptionAlternatingEndingPhrase = " has been closed.";
            internal const string ObjectDisposedExceptionAlternatingPhrase = "The current instance" + ObjectDisposedExceptionAlternatingEndingPhrase;
            internal const string ObjectDisposedExceptionEndingPhrase = " has been disposed.";
            internal const string ObjectDisposedExceptionPhrase = "The current instance" + ObjectDisposedExceptionEndingPhrase;
            internal const string ParamRefBeginningPhrase = @"<paramref name=""{0}""";
            internal const string RecursivelyStartingPhrase = "Recursively ";
            internal const string RoutedEventFieldSummaryPhraseTemplate = "Identifies the {0} routed event.";
            internal const string RoutedEventFieldValuePhraseTemplate = "The identifier for the {0} routed event.";
            internal const string RunTaskReturnTypeStartingPhrase = "A task that represents the work queued to execute in the thread pool.";
            internal const string SealedClassPhrase = "This class cannot be inherited.";
            internal const string SpecialOrPhrase = "-or-";
            internal const string StringReturnTypeStartingPhraseTemplate = "A {0} {1} ";
            internal const string ThatContainsTerm = "that contains";
            internal const string ToTerm = " to ";
            internal const string ToSeekTerm = "to seek";
            internal const string TryStartingPhrase = "Attempts to";
            internal const string ValueConverterSummaryStartingPhrase = "Represents a converter that converts ";
            internal const string ValuePhrase = "Value";
            internal const string MeaningPhrase = "Meaning";
            internal const string ValueMeaningPhrase = ValuePhrase + SingleSpace + MeaningPhrase;
            internal const string LessThanZero = "Less than zero";
            internal const string Zero = "Zero";
            internal const string GreaterThanZero = "Greater than zero";
            internal const string WasNotSuccessfulPhrase = "was not successful";
            internal const string WhenAllTaskReturnTypeStartingPhrase = "A task that represents the completion of all of the supplied tasks.";
            internal const string WhenAnyTaskReturnTypeStartingPhraseTemplate = "A {0} that represents the completion of one of the supplied tasks. Its {1} is the task that completed first.";
            internal const string XmlElementEndingTag = "/>";
            internal const string XmlElementStartingTag = "<";
            internal const char XmlElementStartingTagChar = '<';

            internal const string SingleWhitespaceString = SingleSpace;

            internal static readonly string[] MultiWhitespaceStrings =
                                                                       {
                                                                           SingleSpace + SingleSpace + SingleSpace + SingleSpace,
                                                                           SingleSpace + SingleSpace + SingleSpace,
                                                                           SingleSpace + SingleSpace,
                                                                       };

            internal static readonly char[] Delimiters = { Space, '.', ',', ';', ':', '!', '?', ')', ']', '>', '}' };
            internal static readonly string[] UnusedPhrase = { "Unused.", "Unused", "This parameter is not used.", "This parameter is not used" };
            internal static readonly string[] FuturePhrase = { "Reserved for future usage.", "Reserved for future usage", "Reserved.", "Reserved", "future", };

            internal static readonly string[] EventSourcePhrase = new[] { "The source of the event.", "The source of the event" }.Concat(UnusedPhrase).ToArray();

            internal static readonly string[] AAnThePhraseWithSpaces = { "A ", "An ", "The " };
            internal static readonly string[] AAnThePhraseWithoutSpaces = { "A", "An", "The" };
            internal static readonly string[] FieldStartingPhrase = AAnThePhraseWithSpaces;
            internal static readonly string[] ParameterStartingPhrase = AAnThePhraseWithSpaces;
            internal static readonly string[] ParameterStartingCodefixPhrase = AAnThePhraseWithoutSpaces;
            internal static readonly string[] ReturnTypeStartingPhrase = AAnThePhraseWithSpaces;

            internal static readonly string[] OutParameterStartingPhrase = { "On successful return, contains " };
            internal static readonly string[] OutBoolParameterStartingPhrase = { "On successful return, indicates " };
            internal static readonly string[] EnumParameterStartingPhrase =
                                                                            {
                                                                                "One of the enumeration members that specifies ", // used as first starting phrase to be in-sync with the flags version
                                                                                "One of the enumeration members that determines ",
                                                                                "One of the enumeration members that defines ",
                                                                                "One of the enumeration values that specifies ",
                                                                                "One of the enumeration values that determines ",
                                                                                "One of the enumeration values that defines ",
                                                                                "One of the enumeration members specifying ",
                                                                                "One of the enumeration values specifying ",
                                                                                @"A <see cref=""{0}""/> value specifying ",
                                                                                @"A <see cref=""{0}"" /> value specifying ",
                                                                                @"A <see cref=""{0}""/> value that specifies ",
                                                                                @"A <see cref=""{0}"" /> value that specifies ",
                                                                                @"An <see cref=""{0}""/> value specifying ",
                                                                                @"An <see cref=""{0}"" /> value specifying ",
                                                                                @"An <see cref=""{0}""/> value that specifies ",
                                                                                @"An <see cref=""{0}"" /> value that specifies ",
                                                                                @"A <see cref=""{0}""/> value defining ",
                                                                                @"A <see cref=""{0}"" /> value defining ",
                                                                                @"A <see cref=""{0}""/> value that defines ",
                                                                                @"A <see cref=""{0}"" /> value that defines ",
                                                                                @"An <see cref=""{0}""/> value defining ",
                                                                                @"An <see cref=""{0}"" /> value defining ",
                                                                                @"An <see cref=""{0}""/> value that defines ",
                                                                                @"An <see cref=""{0}"" /> value that defines ",
                                                                                @"One of the <see cref=""{0}""/> enumeration members that specifies ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration members that specifies ",
                                                                                @"One of the <see cref=""{0}""/> enumeration members that determines ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration members that determines ",
                                                                                @"One of the <see cref=""{0}""/> enumeration members that defines ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration members that defines ",
                                                                                @"One of the <see cref=""{0}""/> enumeration values that specifies ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration values that specifies ",
                                                                                @"One of the <see cref=""{0}""/> enumeration values that determines ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration values that determines ",
                                                                                @"One of the <see cref=""{0}""/> enumeration values that defines ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration values that defines ",
                                                                                @"One of the <see cref=""{0}""/> enumeration members specifying ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration members specifying ",
                                                                                @"One of the <see cref=""{0}""/> enumeration values specifying ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration values specifying ",
                                                                                @"One of the <see cref=""{0}""/> enumeration members defining ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration members defining ",
                                                                                @"One of the <see cref=""{0}""/> enumeration values defining ",
                                                                                @"One of the <see cref=""{0}"" /> enumeration values defining ",
                                                                                @"One of the <see cref=""{0}""/> members that specifies ",
                                                                                @"One of the <see cref=""{0}"" /> members that specifies ",
                                                                                @"One of the <see cref=""{0}""/> members that determines ",
                                                                                @"One of the <see cref=""{0}"" /> members that determines ",
                                                                                @"One of the <see cref=""{0}""/> members that defines ",
                                                                                @"One of the <see cref=""{0}"" /> members that defines ",
                                                                                @"One of the <see cref=""{0}""/> values that specifies ",
                                                                                @"One of the <see cref=""{0}"" /> values that specifies ",
                                                                                @"One of the <see cref=""{0}""/> values that determines ",
                                                                                @"One of the <see cref=""{0}"" /> values that determines ",
                                                                                @"One of the <see cref=""{0}""/> values that defines ",
                                                                                @"One of the <see cref=""{0}"" /> values that defines ",
                                                                                @"One of the <see cref=""{0}""/> members specifying ",
                                                                                @"One of the <see cref=""{0}"" /> members specifying ",
                                                                                @"One of the <see cref=""{0}""/> values specifying ",
                                                                                @"One of the <see cref=""{0}"" /> values specifying ",
                                                                                @"One of the <see cref=""{0}""/> members defining ",
                                                                                @"One of the <see cref=""{0}"" /> members defining ",
                                                                                @"One of the <see cref=""{0}""/> values defining ",
                                                                                @"One of the <see cref=""{0}"" /> values defining ",
                                                                                @"The <see cref=""{0}""/> value specifying ",
                                                                                @"The <see cref=""{0}"" /> value specifying ",
                                                                                @"The <see cref=""{0}""/> value that specifies ",
                                                                                @"The <see cref=""{0}"" /> value that specifies ",
                                                                                @"The <see cref=""{0}""/> value defining ",
                                                                                @"The <see cref=""{0}"" /> value defining ",
                                                                                @"The <see cref=""{0}""/> value that defines ",
                                                                                @"The <see cref=""{0}"" /> value that defines ",
                                                                            };

            internal static readonly string[] EnumFlagsParameterStartingPhrase =
                                                                                 {
                                                                                     "A bitwise combination of the enumeration members that ", // used as first starting phrase to be in-sync with the non-flags version
                                                                                     "A bitwise combination of the enumeration values that ",
                                                                                     "A bitwise combination of the enumeration members which ",
                                                                                     "A bitwise combination of the enumeration values which ",
                                                                                     "A bitwise combination of enumeration values that ",
                                                                                     "A bitwise combination of enumeration members that ",
                                                                                     "A bitwise combination of enumeration values which ",
                                                                                     "A bitwise combination of enumeration members which ",
                                                                                     "A bitwise combination of values that ",
                                                                                     "A bitwise combination of members that ",
                                                                                     "A bitwise combination of values which ",
                                                                                     "A bitwise combination of members which ",
                                                                                     "A bitwise combination of the values that ",
                                                                                     "A bitwise combination of the members that ",
                                                                                     "A bitwise combination of the values which ",
                                                                                     "A bitwise combination of the members which ",
                                                                                     @"A bitwise combination of <see cref=""{0}""/> enumeration values that ",
                                                                                     @"A bitwise combination of <see cref=""{0}""/> enumeration members that ",
                                                                                     @"A bitwise combination of <see cref=""{0}""/> enumeration values which ",
                                                                                     @"A bitwise combination of <see cref=""{0}""/> enumeration members which ",
                                                                                     @"A bitwise combination of <see cref=""{0}""/> values that ",
                                                                                     @"A bitwise combination of <see cref=""{0}""/> members that ",
                                                                                     @"A bitwise combination of <see cref=""{0}""/> values which ",
                                                                                     @"A bitwise combination of <see cref=""{0}""/> members which ",
                                                                                     @"A bitwise combination of <see cref=""{0}"" /> enumeration values that ",
                                                                                     @"A bitwise combination of <see cref=""{0}"" /> enumeration members that ",
                                                                                     @"A bitwise combination of <see cref=""{0}"" /> enumeration values which ",
                                                                                     @"A bitwise combination of <see cref=""{0}"" /> enumeration members which ",
                                                                                     @"A bitwise combination of <see cref=""{0}"" /> values that ",
                                                                                     @"A bitwise combination of <see cref=""{0}"" /> members that ",
                                                                                     @"A bitwise combination of <see cref=""{0}"" /> values which ",
                                                                                     @"A bitwise combination of <see cref=""{0}"" /> members which ",
                                                                                     @"A bitwise combination of the <see cref=""{0}""/> enumeration values that ",
                                                                                     @"A bitwise combination of the <see cref=""{0}""/> enumeration members that ",
                                                                                     @"A bitwise combination of the <see cref=""{0}""/> enumeration values which ",
                                                                                     @"A bitwise combination of the <see cref=""{0}""/> enumeration members which ",
                                                                                     @"A bitwise combination of the <see cref=""{0}""/> values that ",
                                                                                     @"A bitwise combination of the <see cref=""{0}""/> members that ",
                                                                                     @"A bitwise combination of the <see cref=""{0}""/> values which ",
                                                                                     @"A bitwise combination of the <see cref=""{0}""/> members which ",
                                                                                     @"A bitwise combination of the <see cref=""{0}"" /> enumeration values that ",
                                                                                     @"A bitwise combination of the <see cref=""{0}"" /> enumeration members that ",
                                                                                     @"A bitwise combination of the <see cref=""{0}"" /> enumeration values which ",
                                                                                     @"A bitwise combination of the <see cref=""{0}"" /> enumeration members which ",
                                                                                     @"A bitwise combination of the <see cref=""{0}"" /> values that ",
                                                                                     @"A bitwise combination of the <see cref=""{0}"" /> members that ",
                                                                                     @"A bitwise combination of the <see cref=""{0}"" /> values which ",
                                                                                     @"A bitwise combination of the <see cref=""{0}"" /> members which ",
                                                                                 };

            internal static readonly string[] CancellationTokenParameterPhrase = { "The token to monitor for cancellation requests." };

            internal static readonly string[] MeaninglessStartingPhrase =
                                                                          {
                                                                              "A ",
                                                                              "Abstract ",
                                                                              "Action",
                                                                              "Adapter",
                                                                              "An ",
                                                                              "Attribute",
                                                                              "Base",
                                                                              "Builder",
                                                                              "Called ",
                                                                              "Class",
                                                                              Names.Command,
                                                                              "Component",
                                                                              "Constructor",
                                                                              "Converter",
                                                                              "Creator",
                                                                              "Ctor",
                                                                              "C'tor",
                                                                              "C-tor",
                                                                              "Default impl ",
                                                                              "Default implementation for ",
                                                                              "Default implementation of ",
                                                                              "Default implementation class for ",
                                                                              "Default implementation class of ",
                                                                              "Default-Impl ",
                                                                              "Default-Implementation for ",
                                                                              "Default-Implementation of ",
                                                                              "Default-Implementation class for ",
                                                                              "Default-Implementation class of ",
                                                                              "Delegate",
                                                                              "Does implement ",
                                                                              "Dtor", // typo
                                                                              "D'tor", // typo
                                                                              "D-tor", // typo
                                                                              Entity,
                                                                              "Event",
                                                                              "Extension class of",
                                                                              "Extension of",
                                                                              "Extension method ",
                                                                              Names.Factory,
                                                                              "Fake ",
                                                                              "Field",
                                                                              "For ",
                                                                              "Func",
                                                                              "Function",
                                                                              "Handler ",
                                                                              "Help ",
                                                                              "Helper ",
                                                                              "Impl ",
                                                                              "Implement ",
                                                                              "Implementation for ",
                                                                              "Implementation of ",
                                                                              "Implementation class for ",
                                                                              "Implementation class of ",
                                                                              "Implements ",
                                                                              "Interaction logic",
                                                                              "Interface",
                                                                              "Internal ",
                                                                              "Is ",
                                                                              "It ",
                                                                              "Its ",
                                                                              "It's ",
                                                                              "Method",
                                                                              "Mock ",
                                                                              "Model",
                                                                              "Private ",
                                                                              "Property",
                                                                              "Protected ",
                                                                              "Proxy ",
                                                                              "Public ",
                                                                              "Stub ",
                                                                              "Testclass ",
                                                                              "That ",
                                                                              "The ",
                                                                              "This ",
                                                                              "To ",
                                                                              "Use ",
                                                                              "Used ",
                                                                              "Uses ",
                                                                              "View", // includes 'ViewModel'
                                                                              "Which ",
                                                                              "Wrapper",
                                                                          };

            internal static readonly string[] MeaninglessTypeStartingPhrase = MeaninglessStartingPhrase.ConcatenatedWith("Contains", "Contain", "Has").OrderBy(_ => _.Length).ToArray();

            internal static readonly string[] MeaninglessPhrase =
                                                                  {
                                                                      "does implement",
                                                                      "implements",
                                                                      "that is called",
                                                                      "that is capable",
                                                                      "that is used",
                                                                      "that's called",
                                                                      "that's capable",
                                                                      "that's used",
                                                                      "that can be used",
                                                                      "that could be used",
                                                                      "that may be used",
                                                                      "that might be used",
                                                                      "that shall be used",
                                                                      "that should be used",
                                                                      "that will be used",
                                                                      "that would be used",
                                                                      "used for",
                                                                      "used to",
                                                                      "capable to",
                                                                      "able to",
                                                                      "which is called",
                                                                      "which is capable",
                                                                      "which is used",
                                                                      "which can be used",
                                                                      "which could be used",
                                                                      "which may be used",
                                                                      "which might be used",
                                                                      "which shall be used",
                                                                      "which should be used",
                                                                      "which will be used",
                                                                      "which would be used",

                                                                      // boolean properties made worse by StyleCop fix
                                                                      "whether specify whether",
                                                                      "whether specifies whether",
                                                                      "whether describe whether",
                                                                      "whether describes whether",
                                                                      "whether specify if",
                                                                      "whether specifies if",
                                                                      "whether describe if",
                                                                      "whether describes if",
                                                                      "whether specify that",
                                                                      "whether specifies that",
                                                                      "whether describe that",
                                                                      "whether describes that",
                                                                      "indicating whether a value indicating",
                                                                      "indicating whether a bool indicating",
                                                                      "indicating whether a boolean indicating",
                                                                      "indicating whether the value indicating",
                                                                      "indicating whether the bool indicating",
                                                                      "indicating whether the boolean indicating",
                                                                      "indicating whether value indicating",
                                                                      "indicating whether bool indicating",
                                                                      "indicating whether boolean indicating",
                                                                      "indicating whether indicat",
                                                                      "Value indicating whether",
                                                                      "Value indicating if",
                                                                      "Value that indicates whether",
                                                                      "Value that indicates if",
                                                                      "Value which indicates whether",
                                                                      "Value which indicates if",
                                                                  };

            internal static readonly string[] MeaninglessFieldStartingPhrase = MeaninglessStartingPhrase.Except(FieldStartingPhrase).OrderBy(_ => _.Length).ToArray();

            internal static readonly string[] WhenAnyTaskReturnTypeStartingPhrase =
                                                                                    {
                                                                                        WhenAnyTaskReturnTypeStartingPhraseTemplate.FormatWith("task", "<see cref=\"Task{TResult}.Result\"/>"), // this is just to have a proposal how to optimize
                                                                                        WhenAnyTaskReturnTypeStartingPhraseTemplate.FormatWith("task", "<see cref=\"System.Threading.Tasks.Task`1.Result\"/>"),
                                                                                        WhenAnyTaskReturnTypeStartingPhraseTemplate.FormatWith("task", "<see cref=\"System.Threading.Tasks.Task`1.Result\" />"),
                                                                                        WhenAnyTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1\" />", "<see cref=\"System.Threading.Tasks.Task`1.Result\" />"),
                                                                                        WhenAnyTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1\" />", "<see cref=\"System.Threading.Tasks.Task`1.Result\"/>"),
                                                                                        WhenAnyTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1\"/>", "<see cref=\"System.Threading.Tasks.Task`1.Result\" />"),
                                                                                        WhenAnyTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1\"/>", "<see cref=\"System.Threading.Tasks.Task`1.Result\"/>"),
                                                                                    };

            internal static readonly string[] NonGenericTaskReturnTypePhrase =
                                                                               {
                                                                                   NonGenericTaskReturnTypeStartingPhraseTemplate.FormatWith("task"),
                                                                                   NonGenericTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task\"/>"),
                                                                                   NonGenericTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task\" />"),
                                                                               };

            internal static readonly string[] GenericTaskReturnTypeStartingPhrase =
                                                                                    {
                                                                                        GenericTaskReturnTypeStartingPhraseTemplate.FormatWith("task", "<see cref=\"Task{TResult}.Result\"/>"), // this is just to have a proposal how to optimize
                                                                                        GenericTaskReturnTypeStartingPhraseTemplate.FormatWith("task", "<see cref=\"System.Threading.Tasks.Task`1.Result\"/>"),
                                                                                        GenericTaskReturnTypeStartingPhraseTemplate.FormatWith("task", "<see cref=\"System.Threading.Tasks.Task`1.Result\" />"),
                                                                                        GenericTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1\"/>", "<see cref=\"System.Threading.Tasks.Task`1.Result\"/>"),
                                                                                        GenericTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1\"/>", "<see cref=\"System.Threading.Tasks.Task`1.Result\" />"),
                                                                                        GenericTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1\" />", "<see cref=\"System.Threading.Tasks.Task`1.Result\"/>"),
                                                                                        GenericTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1\" />", "<see cref=\"System.Threading.Tasks.Task`1.Result\" />"),
                                                                                    };

            internal static readonly string[] BooleanReturnTypeStartingPhrase =
                                                                                {
                                                                                    BooleanReturnTypeStartingPhraseTemplate.FormatWith("<see langword=\"true\"/>"),
                                                                                    BooleanReturnTypeStartingPhraseTemplate.FormatWith("<see langword=\"true\" />"),
                                                                                };

            internal static readonly string[] BooleanReturnTypeEndingPhrase =
                                                                              {
                                                                                  BooleanReturnTypeEndingPhraseTemplate.FormatWith("<see langword=\"false\"/>"),
                                                                                  BooleanReturnTypeEndingPhraseTemplate.FormatWith("<see langword=\"false\" />"),
                                                                              };

            internal static readonly string[] BooleanParameterStartingPhrase =
                                                                               {
                                                                                   BooleanParameterStartingPhraseTemplate.FormatWith("<see langword=\"true\"/>"),
                                                                                   BooleanParameterStartingPhraseTemplate.FormatWith("<see langword=\"true\" />"),
                                                                               };

            internal static readonly string[] BooleanParameterEndingPhrase =
                                                                             {
                                                                                 BooleanParameterEndingPhraseTemplate.FormatWith("<see langword=\"false\"/>"),
                                                                                 BooleanParameterEndingPhraseTemplate.FormatWith("<see langword=\"false\" />"),
                                                                             };

            internal static readonly string[] BooleanPropertySetterReturnTypeStartingPhrase = BooleanReturnTypeStartingPhrase.Union(BooleanParameterStartingPhrase).ToArray();

            internal static readonly string[] BooleanTaskReturnTypeStartingPhrase =
                                                                                    {
                                                                                        BooleanTaskReturnTypeStartingPhraseTemplate.FormatWith("<see langword=\"true\"/>"),
                                                                                        BooleanTaskReturnTypeStartingPhraseTemplate.FormatWith("<see langword=\"true\" />"),
                                                                                    };

            internal static readonly string[] BooleanTaskReturnTypeEndingPhrase =
                                                                                  {
                                                                                      BooleanTaskReturnTypeEndingPhraseTemplate.FormatWith("<see langword=\"false\"/>"),
                                                                                      BooleanTaskReturnTypeEndingPhraseTemplate.FormatWith("<see langword=\"false\" />"),
                                                                                  };

            internal static readonly string[] TypedCollectionReturnTypeStartingPhrases =
                                                                                         {
                                                                                             "A <see cref=\"{0}\"/> that contains ",
                                                                                             "A <see cref=\"{0}\"/> of <see cref=\"{1}\"/> that contains ",
                                                                                             "A <see cref=\"{0}\"/> of <see cref=\"{1}\" /> that contains ",
                                                                                             "A <see cref=\"{0}\" /> that contains ",
                                                                                             "A <see cref=\"{0}\" /> of <see cref=\"{1}\"/> that contains ",
                                                                                             "A <see cref=\"{0}\" /> of <see cref=\"{1}\" /> that contains ",
                                                                                             "A <see cref=\"{0}\"/> containing ",
                                                                                             "A <see cref=\"{0}\"/> of <see cref=\"{1}\"/> containing ",
                                                                                             "A <see cref=\"{0}\"/> of <see cref=\"{1}\" /> containing ",
                                                                                             "A <see cref=\"{0}\" /> containing ",
                                                                                             "A <see cref=\"{0}\" /> of <see cref=\"{1}\"/> containing ",
                                                                                             "A <see cref=\"{0}\" /> of <see cref=\"{1}\" /> containing ",
                                                                                             "A <see cref=\"{0}\"/> whose elements are the result of ",
                                                                                             "A <see cref=\"{0}\" /> whose elements are the result of ",
                                                                                             "An <see cref=\"{0}\"/> that contains ",
                                                                                             "An <see cref=\"{0}\"/> of <see cref=\"{1}\" /> that contains ",
                                                                                             "An <see cref=\"{0}\"/> of <see cref=\"{1}\"/> that contains ",
                                                                                             "An <see cref=\"{0}\" /> that contains ",
                                                                                             "An <see cref=\"{0}\" /> of <see cref=\"{1}\"/> that contains ",
                                                                                             "An <see cref=\"{0}\" /> of <see cref=\"{1}\" /> that contains ",
                                                                                             "An <see cref=\"{0}\"/> containing ",
                                                                                             "An <see cref=\"{0}\"/> of <see cref=\"{1}\"/> containing ",
                                                                                             "An <see cref=\"{0}\"/> of <see cref=\"{1}\" /> containing ",
                                                                                             "An <see cref=\"{0}\" /> containing ",
                                                                                             "An <see cref=\"{0}\" /> of <see cref=\"{1}\"/> containing ",
                                                                                             "An <see cref=\"{0}\" /> of <see cref=\"{1}\" /> containing ",
                                                                                             "An <see cref=\"{0}\"/> whose elements are the result of ",
                                                                                             "An <see cref=\"{0}\" /> whose elements are the result of ",
                                                                                         };

            internal static readonly string[] CollectionReturnTypeStartingPhrases = new[] { CollectionReturnTypeStartingPhrase }.Concat(TypedCollectionReturnTypeStartingPhrases).ToArray();

            internal static readonly string[] StringReturnTypeStartingPhrase =
                                                                               {
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\"/>", ThatContainsTerm), // this is just to have a proposal how to optimize
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\" />", ThatContainsTerm),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\"/>", ThatContainsTerm),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\" />", ThatContainsTerm),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\"/>", "containing"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\" />", "containing"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\"/>", "containing"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\" />", "containing"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\"/>", "that consists of"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\" />", "that consists of"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\"/>", "that consists of"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\" />", "that consists of"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\"/>", "that represents"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\" />", "that represents"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\"/>", "that represents"),
                                                                                   StringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\" />", "that represents"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\"/>", "where"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\" />", "where"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\"/>", "where"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\" />", "where"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\"/>", ThatContainsTerm),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\" />", ThatContainsTerm),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\"/>", ThatContainsTerm),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\" />", ThatContainsTerm),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\"/>", "containing"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\" />", "containing"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\"/>", "containing"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\" />", "containing"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\"/>", "that consists of"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\" />", "that consists of"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\"/>", "that consists of"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\" />", "that consists of"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\"/>", "that represents"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"string\" />", "that represents"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\"/>", "that represents"),
                                                                                   AlternativeStringReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.String\" />", "that represents"),
                                                                               };

            internal static readonly string StringTaskReturnTypeStartingPhraseTemplate = NonGenericTaskReturnTypeStartingPhraseTemplate.FormatWith("task") + " The value of the {0} parameter returns a {1} that {2} ";

            internal static readonly string[] StringTaskReturnTypeStartingPhrase =
                                                                                   {
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"Task{TResult}.Result\"/>", "<see cref=\"string\"/>", "contains"), // this is just to have a proposal how to optimize
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1.Result\"/>", "<see cref=\"System.String\"/>", "contains"),
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1.Result\" />", "<see cref=\"System.String\" />", "contains"),
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1.Result\" />", "<see cref=\"System.String\"/>", "contains"),
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1.Result\"/>", "<see cref=\"System.String\" />", "contains"),
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"Task{TResult}.Result\"/>", "<see cref=\"string\"/>", "consists of"),
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1.Result\"/>", "<see cref=\"System.String\"/>", "consists of"),
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1.Result\" />", "<see cref=\"System.String\" />", "consists of"),
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1.Result\" />", "<see cref=\"System.String\"/>", "consists of"),
                                                                                       StringTaskReturnTypeStartingPhraseTemplate.FormatWith("<see cref=\"System.Threading.Tasks.Task`1.Result\"/>", "<see cref=\"System.String\" />", "consists of"),
                                                                                   };

            internal static readonly string[] EnumReturnTypeStartingPhrase = { EnumReturnTypeStartingPhraseTemplate, };

            internal static readonly string[] EnumTaskReturnTypeStartingPhrase = GenericTaskReturnTypeStartingPhrase.ToArray(_ => _ + EnumTaskReturnTypeContinuePhraseTemplate);

            internal static readonly string[] EnumerableReturnTypeStartingPhrases = new[] { EnumerableReturnTypeStartingPhrase, "A sequence of " }.Concat(CollectionReturnTypeStartingPhrases).ToArray();

            internal static readonly string[] EnumerableTaskReturnTypeStartingPhrase = GenericTaskReturnTypeStartingPhrase.ToArray(_ => _ + CollectionReturnTypeStartingPhraseLowerCase);

            internal static readonly string[] ArrayReturnTypeStartingPhrase = { ArrayReturnTypeStartingPhraseA, "The array of " };

            internal static readonly string[] ByteArrayReturnTypeStartingPhrase = { ByteArrayReturnTypeStartingPhraseA, "The byte array containing " };

            internal static readonly string[] ArrayTaskReturnTypeStartingPhrase = GenericTaskReturnTypeStartingPhrase.ToArray(_ => _ + ArrayReturnTypeStartingPhraseALowerCase);

            internal static readonly string[] ByteArrayTaskReturnTypeStartingPhrase = GenericTaskReturnTypeStartingPhrase.ToArray(_ => _ + ByteArrayReturnTypeStartingPhraseALowerCase);

            internal static readonly string[] DependencyPropertyFieldSummaryPhrase =
                                                                                     {
                                                                                         DependencyPropertyFieldSummaryPhraseTemplate.FormatWith("<see cref=\"{0}\"/>"),
                                                                                         DependencyPropertyFieldSummaryPhraseTemplate.FormatWith("<see cref=\"{0}\" />"),
                                                                                     };

            internal static readonly string[] DependencyPropertyFieldValuePhrase =
                                                                                   {
                                                                                       DependencyPropertyFieldValuePhraseTemplate.FormatWith("<see cref=\"{0}\"/>"),
                                                                                       DependencyPropertyFieldValuePhraseTemplate.FormatWith("<see cref=\"{0}\" />"),
                                                                                   };

            internal static readonly string[] RoutedEventFieldSummaryPhrase =
                                                                              {
                                                                                  RoutedEventFieldSummaryPhraseTemplate.FormatWith("<see cref=\"{0}\"/>"),
                                                                                  RoutedEventFieldSummaryPhraseTemplate.FormatWith("<see cref=\"{0}\" />"),
                                                                              };

            internal static readonly string[] RoutedEventFieldValuePhrase =
                                                                            {
                                                                                RoutedEventFieldValuePhraseTemplate.FormatWith("<see cref=\"{0}\"/>"),
                                                                                RoutedEventFieldValuePhraseTemplate.FormatWith("<see cref=\"{0}\" />"),
                                                                            };

            internal static readonly string[] EventHandlerSummaryPhrase =
                                                                          {
                                                                              EventHandlerSummaryStartingPhrase + "<see cref=\"{0}\"/> event",
                                                                              EventHandlerSummaryStartingPhrase + "<see cref=\"{0}\" /> event",
                                                                          };

            internal static readonly string[] DefaultCrefPhrases =
                                                                   {
                                                                       DefaultCrefPhrase,
                                                                       DefaultStartingPhrase + "<see cref=\"{0}\" />.",
                                                                       DefaultStartingPhraseAlternative + "<see cref=\"{0}\" />.",
                                                                   };

            internal static readonly string[] DefaultBooleanLangwordPhrases =
                                                                              {
                                                                                  DefaultStartingPhrase + "<see langword=\"true\"/>.",
                                                                                  DefaultStartingPhrase + "<see langword=\"false\"/>.",
                                                                                  DefaultStartingPhrase + "<see langword=\"true\" />.",
                                                                                  DefaultStartingPhrase + "<see langword=\"false\" />.",
                                                                                  DefaultStartingPhraseAlternative + "<see langword=\"true\"/>.",
                                                                                  DefaultStartingPhraseAlternative + "<see langword=\"false\"/>.",
                                                                                  DefaultStartingPhraseAlternative + "<see langword=\"true\" />.",
                                                                                  DefaultStartingPhraseAlternative + "<see langword=\"false\" />.",
                                                                              };

            internal static readonly ISet<string> InvalidSummaryCrefXmlTags = new HashSet<string>(StringComparer.Ordinal)
                                                                                  {
                                                                                      XmlTag.Content,
                                                                                      XmlTag.Example,
                                                                                      XmlTag.Exception,
                                                                                      XmlTag.Include,
                                                                                      XmlTag.Inheritdoc,
                                                                                      XmlTag.Overloads,
                                                                                      XmlTag.Param,
                                                                                      XmlTag.ParamRef,
                                                                                      XmlTag.Permission,
                                                                                      XmlTag.Remarks,
                                                                                      XmlTag.Returns,
                                                                                      XmlTag.SeeAlso,
                                                                                      XmlTag.Summary,
                                                                                      XmlTag.TypeParam,
                                                                                      XmlTag.Value,
                                                                                  };

            internal static readonly string[] ExceptionCtorSummaryStartingPhrase =
                                                                                   {
                                                                                       ExceptionCtorSummaryStartingPhraseTemplate.FormatWith("<see cref=\"{0}\"/>"),
                                                                                       ExceptionCtorSummaryStartingPhraseTemplate.FormatWith("<see cref=\"{0}\" />"),
                                                                                   };

            internal static readonly string[] CtorSerializationInfoParamPhrase = { "The object that holds the serialized object data." };
            internal static readonly string[] CtorStreamingContextParamPhrase = { "The contextual information about the source or destination." };

            internal static readonly string[] ExceptionCtorMessageParamPhrase = { "The error message that explains the reason for the exception." };

            internal static readonly string[] ExceptionCtorExceptionParamPhrase =
                                                                                  {
                                                                                      ExceptionCtorExceptionParamPhraseTemplate.FormatWith(SingleSpace, @"<paramref name=""innerException""/>", @"<see langword=""null""/>", "<b>catch</b>"),
                                                                                      ExceptionCtorExceptionParamPhraseTemplate.FormatWith(SingleSpace, @"<paramref name=""innerException"" />", @"<see langword=""null"" />", "<b>catch</b>"),
                                                                                      ExceptionCtorExceptionParamPhraseTemplate.FormatWith(SingleSpace, @"<paramref name=""innerException"" />", @"<see langword=""null""/>", "<b>catch</b>"),
                                                                                      ExceptionCtorExceptionParamPhraseTemplate.FormatWith(SingleSpace, @"<paramref name=""innerException""/>", @"<see langword=""null"" />", "<b>catch</b>"),
                                                                                  };

            internal static readonly string[] FactoryCreateMethodSummaryStartingPhrase =
                                                                                         {
                                                                                             FactoryCreateMethodSummaryStartingPhraseTemplate.FormatWith("<see cref=\"{0}\"/>"),
                                                                                             FactoryCreateMethodSummaryStartingPhraseTemplate.FormatWith("<see cref=\"{0}\" />"),
                                                                                         };

            internal static readonly string[] FactoryCreateCollectionMethodSummaryStartingPhrase =
                                                                                                   {
                                                                                                       FactoryCreateCollectionMethodSummaryStartingPhraseTemplate.FormatWith("<see cref=\"{0}\"/>"),
                                                                                                       FactoryCreateCollectionMethodSummaryStartingPhraseTemplate.FormatWith("<see cref=\"{0}\" />"),
                                                                                                   };

            internal static readonly string[] ExtensionMethodClassStartingPhrase =
                                                                                   {
                                                                                       ExtensionMethodClassStartingPhraseTemplate.FormatWith("<see langword=\"static\"/>"),
                                                                                       ExtensionMethodClassStartingPhraseTemplate.FormatWith("<see langword=\"static\" />"),
                                                                                   };

            internal static readonly string[] ArgumentNullExceptionStartingPhrase =
                                                                                    {
                                                                                        ParamRefBeginningPhrase + "/> is <see langword=\"null\"/>.",
                                                                                        ParamRefBeginningPhrase + " /> is <see langword=\"null\"/>.",
                                                                                        ParamRefBeginningPhrase + "/> is <see langword=\"null\" />.",
                                                                                        ParamRefBeginningPhrase + " /> is <see langword=\"null\" />.",
                                                                                    };

            internal static readonly string[] ArgumentExceptionStartingPhrase =
                                                                                {
                                                                                    ParamRefBeginningPhrase + "/> is ",
                                                                                    ParamRefBeginningPhrase + " /> is ",
                                                                                    ParamRefBeginningPhrase + "/> contains ",
                                                                                    ParamRefBeginningPhrase + " /> contains ",
                                                                                    ParamRefBeginningPhrase + "/> does ",
                                                                                    ParamRefBeginningPhrase + " /> does ",
                                                                                    ParamRefBeginningPhrase + "/> has ",
                                                                                    ParamRefBeginningPhrase + " /> has ",
                                                                                };

            internal static readonly string[] ArgumentOutOfRangeExceptionStartingPhrase = ArgumentExceptionStartingPhrase;

            internal static readonly string[] ExceptionSplittingPhrase = { SpecialOrPhrase };

            internal static readonly string[] ExceptionForbiddenStartingPhrase =
                                                                                 {
                                                                                     "A exception ",
                                                                                     "An exception ",
                                                                                     "Can be thrown ",
                                                                                     "Exception ",
                                                                                     "Fired ",
                                                                                     "Gets thrown ",
                                                                                     "If ",
                                                                                     "In case ",
                                                                                     "Is fired ",
                                                                                     "Is thrown ",
                                                                                     "Should be thrown ",
                                                                                     "The exception ",
                                                                                     "This exception ",
                                                                                     "Throw ",
                                                                                     "Thrown ",
                                                                                     "Throws ",
                                                                                     "When ",
                                                                                     "Will be thrown ",
                                                                                 };

            internal static readonly string[] CommandPropertyGetterSetterSummaryStartingPhrase =
                                                                                                 {
                                                                                                     CommandPropertyGetterSetterSummaryStartingPhraseTemplate.FormatWith(@"<see cref=""ICommand""/>"),
                                                                                                     CommandPropertyGetterSetterSummaryStartingPhraseTemplate.FormatWith(@"<see cref=""ICommand"" />"),
                                                                                                     CommandPropertyGetterSetterSummaryStartingPhraseTemplate.FormatWith(@"<see cref=""System.Windows.Input.ICommand""/>"),
                                                                                                     CommandPropertyGetterSetterSummaryStartingPhraseTemplate.FormatWith(@"<see cref=""System.Windows.Input.ICommand"" />"),
                                                                                                 };

            internal static readonly string[] CommandPropertyGetterOnlySummaryStartingPhrase =
                                                                                               {
                                                                                                   CommandPropertyGetterOnlySummaryStartingPhraseTemplate.FormatWith(@"<see cref=""ICommand""/>"),
                                                                                                   CommandPropertyGetterOnlySummaryStartingPhraseTemplate.FormatWith(@"<see cref=""ICommand"" />"),
                                                                                                   CommandPropertyGetterOnlySummaryStartingPhraseTemplate.FormatWith(@"<see cref=""System.Windows.Input.ICommand""/>"),
                                                                                                   CommandPropertyGetterOnlySummaryStartingPhraseTemplate.FormatWith(@"<see cref=""System.Windows.Input.ICommand"" />"),
                                                                                               };

            internal static readonly string[] CommandPropertySetterOnlySummaryStartingPhrase =
                                                                                               {
                                                                                                   CommandPropertySetterOnlySummaryStartingPhraseTemplate.FormatWith(@"<see cref=""ICommand""/>"),
                                                                                                   CommandPropertySetterOnlySummaryStartingPhraseTemplate.FormatWith(@"<see cref=""ICommand"" />"),
                                                                                                   CommandPropertySetterOnlySummaryStartingPhraseTemplate.FormatWith(@"<see cref=""System.Windows.Input.ICommand""/>"),
                                                                                                   CommandPropertySetterOnlySummaryStartingPhraseTemplate.FormatWith(@"<see cref=""System.Windows.Input.ICommand"" />"),
                                                                                               };

            internal static readonly string[] AttributeSummaryStartingPhrase =
                                                                               {
                                                                                   "Specifies ",
                                                                                   "Indicates ",
                                                                                   "Defines ",
                                                                                   "Provides ",
                                                                                   "Allows ",
                                                                                   "Represents ",
                                                                                   "Marks ",
                                                                               };

            internal static readonly string[] NotContractionPhrase =
                                                                     {
                                                                         "n't",
                                                                         "n’t",
                                                                         "cant",
                                                                         "dont",
                                                                         "wont",
                                                                         "couldnt",
                                                                         "shouldnt",
                                                                         "wouldnt",
                                                                         "doesnt",
                                                                         "didnt",
                                                                         "isnt",
                                                                         "hasnt",
                                                                         "havent",
                                                                         "hadnt",
                                                                         "wasnt",
                                                                         "werent",
                                                                         "darent",
                                                                         "neednt",
                                                                     };

            internal static readonly Pair[] NotContractionReplacementMap =
                                                                           {
                                                                               new Pair("adnt", "ad not"),
                                                                               new Pair("an't", "annot"),
                                                                               new Pair("an’t", "annot"),
                                                                               new Pair("arent", "are not"),
                                                                               new Pair("Arent", "Are not"),
                                                                               new Pair("asnt", "as not"),
                                                                               new Pair("avent", "ave not"),
                                                                               new Pair("cant", "cannot"),
                                                                               new Pair("Cant", "Cannot"),
                                                                               new Pair("dont", "do not"),
                                                                               new Pair("Dont", "Do not"),
                                                                               new Pair("eednt", "eed not"),
                                                                               new Pair("erent", "ere not"),
                                                                               new Pair("idnt", "id not"),
                                                                               new Pair("oesnt", "oes not"),
                                                                               new Pair("ouldnt", "ould not"),
                                                                               new Pair("snt", "s not"),
                                                                               new Pair("wont", "will not"),
                                                                               new Pair("won't", "will not"),
                                                                               new Pair("won’t", "will not"),
                                                                               new Pair("Wont", "Will not"),
                                                                               new Pair("Won't", "Will not"),
                                                                               new Pair("Won’t", "Will not"),
                                                                               new Pair("n't", " not"),
                                                                               new Pair("n’t", " not"),
                                                                           };

            internal static readonly string[] IntentionallyPhrase =
                                                                    {
                                                                        "intentionally",
                                                                        "intentionaly", // be able to detect typos
                                                                        "by intention",
                                                                        "with intention",
                                                                        "by intent",
                                                                        "with intent",
                                                                        "indentionally", // be able to detect typos
                                                                        "indentionaly", // be able to detect typos
                                                                        "by indention", // be able to detect typos
                                                                        "with indention", // be able to detect typos
                                                                        "by indent", // be able to detect typos
                                                                        //// to not use "with indent" because "with indentation" is a correct phrase that has no reference to "intentionally"
                                                                        "on purpose",
                                                                        "purposely",
                                                                        "purposly", // be able to detect typos
                                                                        "does not matter",
                                                                        "doesn't matter",
                                                                        "doesnt matter", // be able to detect typos
                                                                    };

            internal static readonly string[] ReasoningPhrases =
                                                                 {
                                                                     "because", "reason", "so that",
                                                                     "to ensure", "ensuring",
                                                                     "to avoid", "avoiding",
                                                                     "for efficient",
                                                                     "verify", "for verification",
                                                                     "otherwise", "just", "since",
                                                                     "exactly", "why", "do not support",
                                                                     "overwritten", "overridden", "to take care", "there are no",
                                                                 };

            internal static readonly string[] LangwordReferences = { "true", "false", "null" };

            internal static readonly HashSet<string> LangwordWrongAttributes = new HashSet<string>(StringComparer.Ordinal)
                                                                                   {
                                                                                       XmlTag.Attribute.Langref,
                                                                                       "langowrd", // be able to detect typos
                                                                                       "langwrod", // be able to detect typos
                                                                                       "langwowd", // be able to detect typos
                                                                                   };

            internal static readonly string[] TryWords = { "Try", "Tries" };
            internal static readonly string[] ReturnWords = { "Return", "Returns" };
            internal static readonly string[] ActionTerms = { "action", "Action", "function", "Function", "func", "Func" };
            internal static readonly string[] IdTerms = { IdTerm, IdsTerm };
            internal static readonly string[] IdTermsWithDelimiters = IdTerms.WithDelimiters();
            internal static readonly string[] IdentTermWithDelimiters = IdentTerm.WithDelimiters();
            internal static readonly string[] InfoTermWithDelimiters = InfoTerm.WithDelimiters();
            internal static readonly string[] EventArgsTermsWithDelimiters = new[] { "event args", "event arg" }.WithDelimiters();
            internal static readonly string[] FindTerms = { "to find", "to inspect for", "to look for", "to test for" };
            internal static readonly string[] FlagTermsWithDelimiters = new[] { "flag", "flags" }.WithDelimiters();
            internal static readonly string[] Guids = { "guid", "Guid", "GUID", "guids", "Guids", "GUIDs", "GUIDS" };
            internal static readonly string[] GuidTermsWithDelimiters = Guids.WithDelimiters();

            internal static readonly string[] InstanceOfPhrases =
                                                                  {
                                                                      "An instance of ",
                                                                      "an instance of ",
                                                                      "A instance of ",
                                                                      "a instance of ",
                                                                      "The instance of ",
                                                                      "the instance of ",
                                                                      "An object of ",
                                                                      "an object of ",
                                                                      "A object of ",
                                                                      "a object of ",
                                                                      "The object of ",
                                                                      "the object of ",
                                                                      "An instance if ",
                                                                      "an instance if ",
                                                                      "A instance if ",
                                                                      "a instance if ",
                                                                      "The instance if ",
                                                                      "the instance if ",
                                                                  };

            internal static readonly string[] EnumMemberWrongStartingWords =
                                                                             {
                                                                                 "Defines",
                                                                                 "Indicates",
                                                                                 "Represents",
                                                                                 "Specifies",
                                                                                 "Enum",
                                                                             };

            internal static readonly string[] WhichIsToTerms =
                                                               {
                                                                   ", that's to have to ",
                                                                   ", that's to ",
                                                                   " that's to have to ",
                                                                   " that's to ",
                                                                   ", that is to have to ",
                                                                   ", that is to ",
                                                                   " that is to have to ",
                                                                   " that is to ",
                                                                   ", which is to have to ",
                                                                   ", which is to ",
                                                                   " which is to have to ",
                                                                   " which is to ",
                                                               };
        }

        internal static class XmlTag
        {
            internal const string C = "c";
            internal const string Code = "code";
            internal const string Content = "content"; // suggested by StyleCop analyzer rule SA1653 (https://dotnetanalyzers.github.io/StyleCopAnalyzers/SA1653.html) for partial types
            internal const string Description = "description";
            internal const string Example = "example";
            internal const string Exception = "exception";
            internal const string FilterPriority = "filterpriority";
            internal const string Include = "include";
            internal const string Inheritdoc = "inheritdoc";
            internal const string Item = "item";
            internal const string List = "list";
            internal const string ListHeader = "listheader";
            internal const string Note = "note";
            internal const string Overloads = "overloads";
            internal const string Para = "para";
            internal const string Param = "param";
            internal const string ParamRef = "paramref";
            internal const string Permission = "permission";
            internal const string Remarks = "remarks";
            internal const string Response = "response"; // used e.g. for Swagger
            internal const string Returns = "returns";
            internal const string See = "see";
            internal const string SeeAlso = "seealso";
            internal const string Summary = "summary";
            internal const string Term = "term";
            internal const string TypeParam = "typeparam";
            internal const string TypeParamRef = "typeparamref";
            internal const string Value = "value";

            internal static class Attribute
            {
                internal const string Cref = "cref";
                internal const string Langword = "langword";
                internal const string Langref = "langref";
                internal const string Name = "name";
                internal const string Type = "type";
            }

            internal static class ListType
            {
                internal const string Bullet = "bullet";
                internal const string Number = "number";
                internal const string Table = "table";
            }
        }

        internal static class DependencyProperty
        {
            internal const string FieldSuffix = "Property";
            internal const string TypeName = "DependencyProperty";
            internal const string FullyQualifiedTypeName = "System.Windows." + TypeName;

            internal const string Register = TypeName + ".Register";
            internal const string RegisterAttached = TypeName + ".RegisterAttached";
            internal const string RegisterReadOnly = TypeName + ".RegisterReadOnly";
            internal const string RegisterAttachedReadOnly = TypeName + ".RegisterAttachedReadOnly";
        }

        internal static class DependencyPropertyKey
        {
            internal const string FieldSuffix = "Key";
            internal const string TypeName = "DependencyPropertyKey";
            internal const string FullyQualifiedTypeName = "System.Windows." + TypeName;

            internal const string DependencyProperty = "DependencyProperty";
        }

        internal static class EventManager
        {
            internal const string FieldSuffix = "Event";
            internal const string TypeName = "EventManager";
            internal const string FullyQualifiedTypeName = "System.Windows." + TypeName;

            internal const string RegisterRoutedEvent = TypeName + ".RegisterRoutedEvent";
        }

        internal static class LambdaIdentifiers
        {
            internal const string Default = "ˍ";
            internal const string FallbackUnderscores2 = "ˍˍ";
            internal const string FallbackUnderscores3 = "ˍˍˍ";
            internal const string FallbackUnderscores4 = "ˍˍˍˍ";
            internal const string Fallback0 = "ˍ0";
            internal const string Fallback1 = "ˍ1";
            internal const string Fallback2 = "ˍ2";
            internal const string Fallback3 = "ˍ3";
            internal const string Fallback4 = "ˍ4";
            internal const string Fallback5 = "ˍ5";
        }

        internal static class Names
        {
#pragma warning disable SA1303 // Const field names should begin with upper-case letter
            internal const string callback = "callback";
#pragma warning restore SA1303 // Const field names should begin with upper-case letter
            internal const string Callback = "Callback";
#pragma warning disable SA1303 // Const field names should begin with upper-case letter
            internal const string command = "command";
#pragma warning restore SA1303 // Const field names should begin with upper-case letter
            internal const string Command = "Command";
            internal const string Counter = "Counter";
            internal const string Create = "Create";
            internal const string Factory = "Factory";

            internal const string DefaultNUnitNamespace = "NUnit.Framework";
            internal const string DefaultXUnitNamespace = "Xunit";

            internal const string DefaultPropertyParameterName = "value";

            internal const string IComponentConnector = "IComponentConnector";
            internal const string IComponentConnectorFullName = "System.Windows.Markup.IComponentConnector";

            internal const string IMultiValueConverter = "IMultiValueConverter";
            internal const string IMultiValueConverterFullName = "System.Windows.Data.IMultiValueConverter";

            internal const string IValueConverter = "IValueConverter";
            internal const string IValueConverterFullName = "System.Windows.Data.IValueConverter";

            internal const string On = "On";
            internal const string Event = "Event";

            internal const string FactAttribute = "Fact";
            internal const string FactAttributeFullName = "FactAttribute";

            internal const string TestAttribute = "Test";
            internal const string TestAttributeFullName = "TestAttribute";

            internal const string TestCaseAttribute = "TestCase";
            internal const string TestCaseAttributeFullName = "TestCaseAttribute";

            internal const string TestMethodAttribute = "TestMethod";
            internal const string TestMethodAttributeFullName = "TestMethodAttribute";

            internal const string TheoryAttribute = "Theory";
            internal const string TheoryAttributeFullName = "TheoryAttribute";

            internal static readonly string[] DefaultPropertyParameterNames = { DefaultPropertyParameterName };

            internal static readonly ISet<string> FlagsAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                            {
                                                                                "Flags",
                                                                                nameof(FlagsAttribute),
                                                                            };

            internal static readonly ISet<string> LinqMethodNames = typeof(Enumerable).GetMethods()
                                                                                      .ToHashSet(_ => _.Name)
                                                                                      .Except(nameof(Equals), nameof(ToString), nameof(GetHashCode), nameof(GetType));

            internal static readonly ISet<string> GeneratedAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                {
                                                                                    "CompilerGenerated",
                                                                                    "CompilerGeneratedAttribute",
                                                                                    "DebuggerNonUserCode",
                                                                                    "DebuggerNonUserCodeAttribute",
                                                                                    "GeneratedCode",
                                                                                    "GeneratedCodeAttribute",
                                                                                };

            internal static readonly ISet<string> TestMethodAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                 {
                                                                                     TestAttribute,
                                                                                     TestAttributeFullName,
                                                                                     TestCaseAttribute,
                                                                                     TestCaseAttributeFullName,
                                                                                     "TestCaseSource",
                                                                                     "TestCaseSourceAttribute",
                                                                                     TheoryAttribute,
                                                                                     TheoryAttributeFullName,
                                                                                     FactAttribute,
                                                                                     FactAttributeFullName,
                                                                                     TestMethodAttribute,
                                                                                     TestMethodAttributeFullName,
                                                                                 };

            internal static readonly ISet<string> TestClassAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                {
                                                                                    "TestFixture",
                                                                                    "TestFixtureAttribute",
                                                                                    "TestClass",
                                                                                    "TestClassAttribute",
                                                                                };

            internal static readonly ISet<string> TestSetupAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                {
                                                                                    "SetUp",
                                                                                    "SetUpAttribute",
                                                                                    "TestInitialize",
                                                                                    "TestInitializeAttribute",
                                                                                };

            internal static readonly ISet<string> TestTearDownAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                   {
                                                                                       "TearDown",
                                                                                       "TearDownAttribute",
                                                                                       "TestCleanup",
                                                                                       "TestCleanupAttribute",
                                                                                   };

            internal static readonly ISet<string> TestOneTimeSetupAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                       {
                                                                                           "OneTimeSetUp",
                                                                                           "OneTimeSetUpAttribute",
                                                                                           "TestFixtureSetUp", // deprecated NUnit 2.6
                                                                                           "TestFixtureSetUpAttribute", // deprecated NUnit 2.6
                                                                                           "ClassInitialize", // MSTest
                                                                                           "ClassInitializeAttribute", // MSTest
                                                                                       };

            internal static readonly ISet<string> TestOneTimeTearDownAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                          {
                                                                                              "OneTimeTearDown",
                                                                                              "OneTimeTearDownAttribute",
                                                                                              "TestFixtureTearDown", // deprecated NUnit 2.6
                                                                                              "TestFixtureTearDownAttribute", // deprecated NUnit 2.6
                                                                                              "ClassCleanup", // MSTest
                                                                                              "ClassCleanupAttribute", // MSTest
                                                                                          };

            internal static readonly ISet<string> TestAssemblyWideSetupAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                            {
                                                                                                "AssemblyInitialize", // MSTest
                                                                                                "AssemblyInitializeAttribute", // MSTest
                                                                                            };

            internal static readonly ISet<string> TestAssemblyWideTearDownAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                               {
                                                                                                   "AssemblyCleanup", // MSTest
                                                                                                   "AssemblyCleanupAttribute", // MSTest
                                                                                               };

            internal static readonly ISet<string> ImportAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                             {
                                                                                 "Import",
                                                                                 "ImportAttribute",
                                                                                 "ImportMany",
                                                                                 "ImportManyAttribute",
                                                                             };

            internal static readonly ISet<string> ImportingConstructorAttributeNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                           {
                                                                                               "ImportingConstructor",
                                                                                               "ImportingConstructorAttribute",
                                                                                           };

            internal static readonly IEnumerable<string> TypeUnderTestRawFieldNames = new[]
                                                                                          {
                                                                                              "ObjectUnderTest",
                                                                                              "objectUnderTest",
                                                                                              "ObjectToTest",
                                                                                              "objectToTest",
                                                                                              "SubjectToTest",
                                                                                              "subjectToTest",
                                                                                              "SubjectUnderTest",
                                                                                              "subjectUnderTest",
                                                                                              "Sut",
                                                                                              "sut",
                                                                                              "SystemToTest",
                                                                                              "systemToTest",
                                                                                              "SystemUnderTest",
                                                                                              "systemUnderTest",
                                                                                              "UnitToTest",
                                                                                              "unitToTest",
                                                                                              "UnitUnderTest",
                                                                                              "unitUnderTest",
                                                                                              "Uut",
                                                                                              "uut",
                                                                                              "TestCandidate",
                                                                                              "testCandidate",
                                                                                              "TestObject",
                                                                                              "testObject",
                                                                                              "candidateToTest",
                                                                                              "candidateUnderTest",
                                                                                          };

            internal static readonly ISet<string> TypeUnderTestFieldNames = Markers.FieldPrefixes.SelectMany(_ => TypeUnderTestRawFieldNames, string.Concat).ToHashSet();

            internal static readonly ISet<string> TypeUnderTestPropertyNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                   {
                                                                                       "ObjectUnderTest",
                                                                                       "ObjectToTest",
                                                                                       "Sut",
                                                                                       "SuT",
                                                                                       "SUT",
                                                                                       "SubjectToTest",
                                                                                       "SubjectUnderTest",
                                                                                       "UnitToTest",
                                                                                       "UnitUnderTest",
                                                                                       "Uut",
                                                                                       "UuT",
                                                                                       "UUT",
                                                                                       "TestCandidate",
                                                                                       "TestObject",
                                                                                       "Testee",
                                                                                   };

            internal static readonly ISet<string> TypeUnderTestMethodNames = new[] { "Create", "Get" }.SelectMany(_ => TypeUnderTestPropertyNames, string.Concat).ToHashSet();

            internal static readonly ISet<string> TypeUnderTestVariableNames = new HashSet<string>(StringComparer.Ordinal)
                                                                                   {
                                                                                       "objectUnderTest",
                                                                                       "objectToTest",
                                                                                       "sut",
                                                                                       "subjectToTest",
                                                                                       "subjectUnderTest",
                                                                                       "unitToTest",
                                                                                       "unitUnderTest",
                                                                                       "uut",
                                                                                       "testCandidate",
                                                                                       "testObject",
                                                                                       "testee",
                                                                                       "candidateToTest",
                                                                                       "candidateUnderTest",
                                                                                   };

            internal static readonly ISet<string> ObjectUnderTestNames = Array.Empty<string>()
                                                                              .Concat(TypeUnderTestFieldNames)
                                                                              .Concat(TypeUnderTestVariableNames)
                                                                              .Concat(TypeUnderTestPropertyNames)
                                                                              .ToHashSet();

            internal static readonly ISet<string> AssertionTypes = new HashSet<string>(StringComparer.Ordinal)
                                                                       {
                                                                           // TODO RKN: What about "Assume", ?
                                                                           "Assert",
                                                                           "ClassicAssert", // NUnit 4 Legacy namespace
                                                                           "CollectionAssert",
                                                                           "DirectoryAssert",
                                                                           "FileAssert",
                                                                           "StringAssert",
                                                                       };

            internal static readonly ISet<string> AssertionNamespaces = new HashSet<string>(StringComparer.Ordinal)
                                                                            {
                                                                                DefaultNUnitNamespace,
                                                                                DefaultNUnitNamespace + ".Constraints",
                                                                                DefaultNUnitNamespace + ".Legacy",
                                                                            };

            internal static readonly ISet<string> KnownWindowsEventHandlers = new HashSet<string>(StringComparer.Ordinal)
                                                                                  {
                                                                                      "AnnotationAuthorChangedEventHandler",
                                                                                      "AnnotationResourceChangedEventHandler",
                                                                                      "BamlLocalizerErrorNotifyEventHandler",
                                                                                      "BindingCompleteEventHandler",
                                                                                      "BindingManagerDataErrorEventHandler",
                                                                                      "CacheVirtualItemsEventHandler",
                                                                                      "CleanUpVirtualizedItemEventHandler",
                                                                                      "ColumnClickEventHandler",
                                                                                      "ColumnReorderedEventHandler",
                                                                                      "ColumnWidthChangedEventHandler",
                                                                                      "ColumnWidthChangingEventHandler",
                                                                                      "ContentsResizedEventHandler",
                                                                                      "ContextMenuEventHandler",
                                                                                      "ControlEventHandler",
                                                                                      "ConvertEventHandler",
                                                                                      "DataGridSortingEventHandler",
                                                                                      "DataGridViewAutoSizeColumnModeEventHandler",
                                                                                      "DataGridViewAutoSizeColumnsModeEventHandler",
                                                                                      "DataGridViewAutoSizeModeEventHandler",
                                                                                      "DataGridViewBindingCompleteEventHandler",
                                                                                      "DataGridViewCellCancelEventHandler",
                                                                                      "DataGridViewCellContextMenuStripNeededEventHandler",
                                                                                      "DataGridViewCellErrorTextNeededEventHandler",
                                                                                      "DataGridViewCellEventHandler",
                                                                                      "DataGridViewCellFormattingEventHandler",
                                                                                      "DataGridViewCellMouseEventHandler",
                                                                                      "DataGridViewCellPaintingEventHandler",
                                                                                      "DataGridViewCellParsingEventHandler",
                                                                                      "DataGridViewCellStateChangedEventHandler",
                                                                                      "DataGridViewCellStyleContentChangedEventHandler",
                                                                                      "DataGridViewCellToolTipTextNeededEventHandler",
                                                                                      "DataGridViewCellValidatingEventHandler",
                                                                                      "DataGridViewCellValueEventHandler",
                                                                                      "DataGridViewColumnDividerDoubleClickEventHandler",
                                                                                      "DataGridViewColumnEventHandler",
                                                                                      "DataGridViewColumnStateChangedEventHandler",
                                                                                      "DataGridViewDataErrorEventHandler",
                                                                                      "DataGridViewEditingControlShowingEventHandler",
                                                                                      "DataGridViewRowCancelEventHandler",
                                                                                      "DataGridViewRowContextMenuStripNeededEventHandler",
                                                                                      "DataGridViewRowDividerDoubleClickEventHandler",
                                                                                      "DataGridViewRowErrorTextNeededEventHandler",
                                                                                      "DataGridViewRowEventHandler",
                                                                                      "DataGridViewRowHeightInfoNeededEventHandler",
                                                                                      "DataGridViewRowHeightInfoPushedEventHandler",
                                                                                      "DataGridViewRowPostPaintEventHandler",
                                                                                      "DataGridViewRowPrePaintEventHandler",
                                                                                      "DataGridViewRowsAddedEventHandler",
                                                                                      "DataGridViewRowsRemovedEventHandler",
                                                                                      "DataGridViewRowStateChangedEventHandler",
                                                                                      "DataGridViewSortCompareEventHandler",
                                                                                      "DateBoldEventHandler",
                                                                                      "DateRangeEventHandler",
                                                                                      "DpiChangedEventHandler",
                                                                                      "DragCompletedEventHandler",
                                                                                      "DragDeltaEventHandler",
                                                                                      "DragEventHandler",
                                                                                      "DragStartedEventHandler",
                                                                                      "DrawItemEventHandler",
                                                                                      "DrawListViewColumnHeaderEventHandler",
                                                                                      "DrawListViewItemEventHandler",
                                                                                      "DrawListViewSubItemEventHandler",
                                                                                      "DrawToolTipEventHandler",
                                                                                      "DrawTreeNodeEventHandler",
                                                                                      "ExitEventHandler",
                                                                                      "FilterEventHandler",
                                                                                      "FormClosedEventHandler",
                                                                                      "FormClosingEventHandler",
                                                                                      "FragmentNavigationEventHandler",
                                                                                      "GetPageRootCompletedEventHandler",
                                                                                      "GiveFeedbackEventHandler",
                                                                                      "HelpEventHandler",
                                                                                      "HtmlElementErrorEventHandler",
                                                                                      "HtmlElementEventHandler",
                                                                                      "InitializingNewItemEventHandler",
                                                                                      "InkCanvasGestureEventHandler",
                                                                                      "InkCanvasSelectionChangingEventHandler",
                                                                                      "InkCanvasSelectionEditingEventHandler",
                                                                                      "InkCanvasStrokeCollectedEventHandler",
                                                                                      "InkCanvasStrokeErasingEventHandler",
                                                                                      "InkCanvasStrokesReplacedEventHandler",
                                                                                      "InputLanguageChangedEventHandler",
                                                                                      "InputLanguageChangingEventHandler",
                                                                                      "InvalidateEventHandler",
                                                                                      "ItemChangedEventHandler",
                                                                                      "ItemCheckedEventHandler",
                                                                                      "ItemCheckEventHandler",
                                                                                      "ItemDragEventHandler",
                                                                                      "ItemsChangedEventHandler",
                                                                                      "KeyEventHandler",
                                                                                      "KeyPressEventHandler",
                                                                                      "LabelEditEventHandler",
                                                                                      "LayoutEventHandler",
                                                                                      "LinkClickedEventHandler",
                                                                                      "LinkLabelLinkClickedEventHandler",
                                                                                      "ListControlConvertEventHandler",
                                                                                      "ListViewItemMouseHoverEventHandler",
                                                                                      "ListViewItemSelectionChangedEventHandler",
                                                                                      "ListViewVirtualItemsSelectionRangeChangedEventHandler",
                                                                                      "LoadCompletedEventHandler",
                                                                                      "MaskInputRejectedEventHandler",
                                                                                      "MeasureItemEventHandler",
                                                                                      "MouseEventHandler",
                                                                                      "NavigatedEventHandler",
                                                                                      "NavigateEventHandler",
                                                                                      "NavigatingCancelEventHandler",
                                                                                      "NavigationFailedEventHandler",
                                                                                      "NavigationProgressEventHandler",
                                                                                      "NavigationStoppedEventHandler",
                                                                                      "NodeLabelEditEventHandler",
                                                                                      "PaintEventHandler",
                                                                                      "PopupEventHandler",
                                                                                      "PreviewKeyDownEventHandler",
                                                                                      "PropertyTabChangedEventHandler",
                                                                                      "PropertyValueChangedEventHandler",
                                                                                      "QueryAccessibilityHelpEventHandler",
                                                                                      "QueryContinueDragEventHandler",
                                                                                      "QuestionEventHandler",
                                                                                      "RequestBringIntoViewEventHandler",
                                                                                      "RequestNavigateEventHandler",
                                                                                      "RetrieveVirtualItemEventHandler",
                                                                                      "ScrollChangedEventHandler",
                                                                                      "ScrollEventHandler",
                                                                                      "SearchForVirtualItemEventHandler",
                                                                                      "SelectedCellsChangedEventHandler",
                                                                                      "SelectedGridItemChangedEventHandler",
                                                                                      "SelectionChangedEventHandler",
                                                                                      "SessionEndingCancelEventHandler",
                                                                                      "SizeChangedEventHandler",
                                                                                      "SplitterCancelEventHandler",
                                                                                      "SplitterEventHandler",
                                                                                      "StartupEventHandler",
                                                                                      "StatusBarDrawItemEventHandler",
                                                                                      "StatusBarPanelClickEventHandler",
                                                                                      "StoreContentChangedEventHandler",
                                                                                      "TabControlCancelEventHandler",
                                                                                      "TabControlEventHandler",
                                                                                      "TableLayoutCellPaintEventHandler",
                                                                                      "TextChangedEventHandler",
                                                                                      "ToolBarButtonClickEventHandler",
                                                                                      "ToolStripArrowRenderEventHandler",
                                                                                      "ToolStripContentPanelRenderEventHandler",
                                                                                      "ToolStripDropDownClosedEventHandler",
                                                                                      "ToolStripDropDownClosingEventHandler",
                                                                                      "ToolStripGripRenderEventHandler",
                                                                                      "ToolStripItemClickedEventHandler",
                                                                                      "ToolStripItemEventHandler",
                                                                                      "ToolStripItemImageRenderEventHandler",
                                                                                      "ToolStripItemRenderEventHandler",
                                                                                      "ToolStripItemTextRenderEventHandler",
                                                                                      "ToolStripPanelRenderEventHandler",
                                                                                      "ToolStripRenderEventHandler",
                                                                                      "ToolStripSeparatorRenderEventHandler",
                                                                                      "ToolTipEventHandler",
                                                                                      "TreeNodeMouseClickEventHandler",
                                                                                      "TreeNodeMouseHoverEventHandler",
                                                                                      "TreeViewCancelEventHandler",
                                                                                      "TreeViewEventHandler",
                                                                                      "TypeValidationEventHandler",
                                                                                      "UICuesEventHandler",
                                                                                      "UpDownEventHandler",
                                                                                      "WebBrowserDocumentCompletedEventHandler",
                                                                                      "WebBrowserNavigatedEventHandler",
                                                                                      "WebBrowserNavigatingEventHandler",
                                                                                      "WebBrowserProgressChangedEventHandler",
                                                                                      "WritingCancelledEventHandler",
                                                                                      "WritingCompletedEventHandler",
                                                                                      "WritingPrintTicketRequiredEventHandler",
                                                                                      "WritingProgressChangedEventHandler",
                                                                                  };

            internal static readonly IReadOnlyDictionary<string, string> StructuralDesignPatternNames = new ConcurrentDictionary<string, string>(
                                                                                                                                             new[]
                                                                                                                                                 {
                                                                                                                                                     new KeyValuePair<string, string>("Adapter", "adapted"),
                                                                                                                                                     new KeyValuePair<string, string>("Wrapper", "wrapped"),
                                                                                                                                                     new KeyValuePair<string, string>("Decorator", "decorated"),
                                                                                                                                                 },
                                                                                                                                             StringComparer.Ordinal);

            internal static readonly string[] IntentPrefixes =
                                                               {
                                                                   "should",
                                                                   "shall",
                                                                   "will",
                                                                   "would",
                                                                   "could",
                                                               };
        }

        internal static class AnalyzerCodeFixSharedData
        {
            internal const string BetterName = nameof(BetterName);

            internal const string AddSpaceAfter = nameof(AddSpaceAfter);
            internal const string AddSpaceBefore = nameof(AddSpaceBefore);

            internal const string NoLineBefore = nameof(NoLineBefore);
            internal const string NoLineAfter = nameof(NoLineAfter);

            internal const string LineNumber = nameof(LineNumber);
            internal const string CharacterPosition = nameof(CharacterPosition);
            internal const string Spaces = nameof(Spaces);
            internal const string AdditionalSpaces = nameof(AdditionalSpaces);

            internal const string StartingPhrase = nameof(StartingPhrase);
            internal const string EndingPhrase = nameof(EndingPhrase);
            internal const string Phrase = nameof(Phrase);

            internal const string IsBoolean = nameof(IsBoolean);

            internal const string DefaultSeeLangwordValue = nameof(DefaultSeeLangwordValue);
            internal const string DefaultSeeCrefValue = nameof(DefaultSeeCrefValue);
            internal const string DefaultCodeValue = nameof(DefaultCodeValue);

            internal const string TextKey = nameof(TextKey);
            internal const string TextReplacementKey = nameof(TextReplacementKey);

            internal const string GetPropertyName = nameof(GetPropertyName); // Cinch, use nameof()
            internal const string CreateArgs = nameof(CreateArgs); // Cinch, use new PropertyChanged(nameof())
            internal const string PropertyTypeName = nameof(PropertyTypeName);
            internal const string PropertyName = nameof(PropertyName);

            internal const string Position = nameof(Position);
            internal const string IsFlagged = nameof(IsFlagged);

            internal const string ParameterValue = nameof(ParameterValue);

            internal const string Marker = nameof(Marker);
            internal const string CommentTags = nameof(CommentTags);

            internal const string NUnitReplacement = nameof(NUnitReplacement);
        }
    }
}
