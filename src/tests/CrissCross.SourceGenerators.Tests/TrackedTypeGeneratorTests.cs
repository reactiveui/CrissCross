// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Checks which types the settings generator writes accessors for, what they do, and when it writes them again.</summary>
public sealed class TrackedTypeGeneratorTests
{
    /// <summary>The attributes, as the WPF package declares them.</summary>
    private const string Attributes =
        """
        using System;
        using CrissCross.WPF.UI.Configuration.Attributes;
        namespace CrissCross.WPF.UI.Configuration.Attributes
        {
            public sealed class TrackableAttribute : Attribute { }
            public sealed class TrackingIdAttribute : Attribute { }
            public sealed class PersistOnAttribute : Attribute { }
            public sealed class StopTrackingOnAttribute : Attribute { }
        }

        """;

    /// <summary>The file written for the base class that several declarations share.</summary>
    private const string BasisFile = "Basis.Tracking.g.cs";

    /// <summary>A setting's name that is also a keyword.</summary>
    private const string Keyword = "class";

    /// <summary>The value written through a generated setter.</summary>
    private const int Written = 3;

    /// <summary>The identifier read back.</summary>
    private const int Identifier = 12;

    /// <summary>The number of the enum value used as a default.</summary>
    private const int HighLevel = 4;

    /// <summary>A type with one setting, whose name is a keyword.</summary>
    private const string Settings = "public class Settings { [Trackable] public int @class { get; set; } }";

    /// <summary>Lists types that generated code cannot name.</summary>
    /// <returns>The declarations.</returns>
    public static IEnumerable<string> UnsupportedTypes() =>
    [
        "public class Generic<T> { [Trackable] public T? Value { get; set; } }",
        "public class Holder<T> { public class Inner { [Trackable] public int Value { get; set; } } }",
        "public class Outer { private class Hidden { [Trackable] public int Value { get; set; } } }",
        "file class Local { [Trackable] public int Value { get; set; } }",
        "[Obsolete] public class Retired { [Trackable] public int Value { get; set; } }",
        "[Obsolete] public class Retired { public class Inner { [Trackable] public int Value { get; set; } } }",
        "public struct Plain { [Trackable] public int Value { get; set; } }",
        "public interface IPlain { [Trackable] int Value { get; set; } }",
    ];

    /// <summary>Lists members that only reflection handles correctly.</summary>
    /// <returns>The declarations.</returns>
    public static IEnumerable<string> UnsupportedMembers() =>
    [
        "public class PrivateSetter { [Trackable] public int Value { get; private set; } }",
        "public class PrivateGetter { [Trackable] public int Value { private get; set; } }",
        "public class InitOnly { [Trackable] public int Value { get; init; } }",
        "public class ReadOnly { [Trackable] public int Value => 1; }",
        "public class WriteOnly { [Trackable] public int Value { set { } } }",
        "public class ByReference { private int _value; [Trackable] public ref int Value => ref _value; }",
        "public class Static { [Trackable] public static int Value { get; set; } }",
        "public class Old { [Obsolete, Trackable] public int Value { get; set; } }",
        "public class Indexed { [Trackable] public int this[int index] { get => index; set { } } }",
        "public class TwoIds { [TrackingId] public int First => 1; [TrackingId] public int Second => 2; }",
        "public class Basis { public virtual int Value { get; set; } } public class Overrides : Basis { [Trackable] public override int Value { get; set; } }",
        """
        public class Basis { [Trackable] public virtual int Value { get; set; } }
        public class Overrides : Basis { public override int Value { get; set; } [Trackable] public int Other { get; set; } }
        """,
    ];

    /// <summary>Lists settings whose types generated code cannot write.</summary>
    /// <returns>The declarations.</returns>
    public static IEnumerable<string> UnsupportedPropertyTypes() =>
    [
        "public class Dynamic { [Trackable] public dynamic? Value { get; set; } }",
        "public class Dynamics { [Trackable] public dynamic[]? Value { get; set; } }",
        "public unsafe class Pointer { [Trackable] public int* Value { get; set; } }",
        "public unsafe class Pointers { [Trackable] public int*[]? Value { get; set; } }",
        "public unsafe class Function { [Trackable] public delegate*<void> Value { get; set; } }",
        "public class RefStruct { [Trackable] public Span<int> Value { get => default; set { } } }",
        "public class DynamicList { [Trackable] public System.Collections.Generic.List<dynamic>? Value { get; set; } }",
        "public class DynamicPair { [Trackable] public (dynamic, int) Value { get; set; } }",
        "public unsafe class PointerList { [Trackable] public System.Collections.Generic.List<int*[]>? Value { get; set; } }",
        "[Obsolete] public class Gone { } public class Holds { [Trackable] public Gone? Value { get; set; } }",
        "[Obsolete] public class Gone { } public class HoldsMany { [Trackable] public System.Collections.Generic.List<Gone[]>? Value { get; set; } }",
        "[Obsolete] public class Gone { public class Inner { } } public class HoldsInner { [Trackable] public Gone.Inner? Value { get; set; } }",
    ];

    /// <summary>Lists defaults that cannot be written as constants.</summary>
    /// <returns>The declarations.</returns>
    public static IEnumerable<string> UnsupportedDefaults() =>
    [
        "public class Converted { [Trackable, System.ComponentModel.DefaultValue(typeof(TimeSpan), \"1\")] public TimeSpan Value { get; set; } }",
        "public class TypeDefault { [Trackable, System.ComponentModel.DefaultValue(typeof(int))] public Type? Value { get; set; } }",
        "public class ArrayDefault { [Trackable, System.ComponentModel.DefaultValue(new[] { 1 })] public int[]? Value { get; set; } }",
        "public class NotFinite { [Trackable, System.ComponentModel.DefaultValue(double.NaN)] public double Value { get; set; } }",
        "public class Endless { [Trackable, System.ComponentModel.DefaultValue(double.NegativeInfinity)] public double Value { get; set; } }",
        "public class NotFiniteSingle { [Trackable, System.ComponentModel.DefaultValue(float.PositiveInfinity)] public float Value { get; set; } }",
        "public class NotANumberSingle { [Trackable, System.ComponentModel.DefaultValue(float.NaN)] public float Value { get; set; } }",
        "public class Secretive { private enum Kind { One } [Trackable, System.ComponentModel.DefaultValue(Kind.One)] public object? Value { get; set; } }",
        "[Obsolete] public enum Gone { One } public class OldDefault { [Trackable, System.ComponentModel.DefaultValue((Gone)0)] public object? Value { get; set; } }",
        """
        public sealed class SevenAttribute : System.ComponentModel.DefaultValueAttribute { public SevenAttribute() : base(7) { } }
        public class Derived { [Trackable, Seven] public int Value { get; set; } }
        """,
    ];

    /// <summary>Lists events that generated code cannot subscribe to.</summary>
    /// <returns>The declarations.</returns>
    public static IEnumerable<string> UnsupportedEvents() =>
    [
        "public delegate int Ask(); public class Answers { [PersistOn] public event Ask? Asked; public void Raise() => Asked?.Invoke(); }",
        "public delegate void Change(ref int value); public class ByRef { [PersistOn] public event Change? Changed; public void Raise(ref int value) => Changed?.Invoke(ref value); }",
        "public unsafe delegate void Peek(int* value); public unsafe class Peeks { [PersistOn] public event Peek? Peeked; public void Raise() => Peeked?.Invoke(null); }",
        "public class StaticEvent { [PersistOn] public static event Action? Moved; public static void Raise() => Moved?.Invoke(); }",
        "[Obsolete] public class Gone { } public class Announces { [PersistOn] public event Action<Gone>? Told; public void Raise() => Told?.Invoke(null!); }",
        "public unsafe delegate void Peek(int*[] values); public class Looks { [PersistOn] public event Peek? Peeked; public unsafe void Raise() => Peeked?.Invoke([]); }",
    ];

    /// <summary>Checks declarations that only reflection handles correctly are left to it.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(UnsupportedTypes))]
    [MethodDataSource(nameof(UnsupportedMembers))]
    [MethodDataSource(nameof(UnsupportedPropertyTypes))]
    [MethodDataSource(nameof(UnsupportedDefaults))]
    [MethodDataSource(nameof(UnsupportedEvents))]
    public async Task UnsupportedDeclaration_IsLeftToReflection(string declaration)
    {
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{declaration}");

        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), compilation);

        // A declaration that does not compile would be skipped for the wrong reason.
        await Assert.That(output.GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)).IsEmpty();

        // A base class that is itself supported still gets its own file.
        await Assert.That(result.GeneratedSources.Where(static file => file.HintName != BasisFile)).IsEmpty();
        await Assert.That(result.Exception).IsNull();
    }

    /// <summary>
    /// Checks a member whose type is less accessible than itself, as happens while code is being typed, is skipped without
    /// a second error on top of the compiler's own.
    /// </summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="compilerError">The error the compiler reports for it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("public class Leaks { private sealed class Secret { } [Trackable] public Secret? Value { get; set; } }", "CS0053")]
    [Arguments("public class Secretly { private delegate void Quiet(); [StopTrackingOn] public event Quiet? Done; }", "CS7025")]
    public async Task DeclarationTheCompilerRejects_GetsNoGeneratedCode(string declaration, string compilerError)
    {
        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{declaration}"));
        var errors = Array.ConvertAll(
            [.. output.GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)],
            static diagnostic => diagnostic.Id);

        await Assert.That(errors).IsEquivalentTo([compilerError]);
        await Assert.That(result.GeneratedSources).IsEmpty();
        await Assert.That(result.Exception).IsNull();
    }

    /// <summary>Checks a setting whose name is a keyword gives one file that compiles without warnings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeywordNamedSetting_CompilesWithoutDiagnostics()
    {
        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Settings}"));

        await Assert.That(result.GeneratedSources.Length).IsEqualTo(1);
        await Assert.That(output.GetDiagnostics()).IsEmpty();
    }

    /// <summary>Checks tools can tell the generated method from written code.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GeneratedMethod_IsMarked()
    {
        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Settings}"));

        await Assert.That(GeneratorHarness.MethodAttributes(result, output)).IsEquivalentTo(
        [
            "Register: System.CodeDom.Compiler.GeneratedCodeAttribute, System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverageAttribute, "
                + "System.Runtime.CompilerServices.ModuleInitializerAttribute",
        ]);
    }

    /// <summary>Checks a marked member that is not a property or an event of a type writes nothing.</summary>
    /// <param name="declaration">The type declaration.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[Trackable] public class OnTheType { public int Value { get; set; } }")]
    [Arguments("public class OnAParameter { public void Set([Trackable] int value) { } }")]
    public async Task MarkerThatNoMemberCarries_WritesNothing(string declaration)
    {
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{declaration}");

        var (result, _) = GeneratorHarness.Run(new TrackedTypeGenerator(), compilation);

        await Assert.That(result.GeneratedSources).IsEmpty();
        await Assert.That(result.Exception).IsNull();
    }

    /// <summary>Checks a type is left to reflection when a derived member hides a saved member from code but not from reflection.</summary>
    /// <param name="hiding">The member of the derived class that reuses the name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("public new string Value = \"\";")]
    [Arguments("public new void Value() { }")]
    [Arguments("public new class Value { }")]
    [Arguments("public new const int Value = 1;")]
    [Arguments("internal new string Value = \"\";")]
    public async Task HiddenSetting_IsLeftToReflection(string hiding)
    {
        var source = $$"""
            public class Basis { [Trackable] public int Value { get; set; } }
            public class Derived : Basis { [Trackable] public int Other { get; set; } {{hiding}} }
            """;
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{source}");

        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), compilation);

        await Assert.That(result.GeneratedSources.Select(static file => file.HintName)).IsEquivalentTo([BasisFile]);
        await Assert.That(output.GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)).IsEmpty();
    }

    /// <summary>Checks a private member of a derived class does not stop its type using the base class's settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrivateMemberOfTheSameName_DoesNotHideASetting()
    {
        const string Source =
            """
            public class Basis { [Trackable] public int Value { get; set; } }
            public class Derived : Basis { [Trackable] public int Other { get; set; } private new string Value = ""; public string Read() => Value; }
            """;
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Source}");

        var (_, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), compilation);
        var subject = GeneratorHarness.Load<IGeneratedHiding>(
            output,
            """
            internal sealed class GeneratedSubject : global::CrissCross.SourceGenerators.Tests.IGeneratedHiding
            {
                private readonly global::Derived _target = new();
                public global::System.Type DerivedType => typeof(global::Derived);
                public object Target => _target;
                public object BaseValue() => ((global::Basis)_target).Value;
            }
            """);
        var target = subject.Target;
        var registered = TrackedTypeRegistry.TryGet(subject.DerivedType, out var accessors);
        var properties = ByName(accessors!);
        properties["Value"].Setter(target, Written);

        await Assert.That(registered).IsTrue();
        await Assert.That(subject.BaseValue()).IsEqualTo(Written);
    }

    /// <summary>Checks a derived type with no marked member of its own is tracked through its base type's accessors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnmarkedDerivedType_UsesItsBaseAccessors()
    {
        const string Source =
            """
            public class Basis { [Trackable] public int Value { get; set; } }
            public class Derived : Basis { public int Other { get; set; } }
            """;
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Source}");

        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), compilation);
        var subject = GeneratorHarness.Load<IGeneratedHiding>(
            output,
            """
            internal sealed class GeneratedSubject : global::CrissCross.SourceGenerators.Tests.IGeneratedHiding
            {
                private readonly global::Derived _target = new();
                public global::System.Type DerivedType => typeof(global::Derived);
                public object Target => _target;
                public object BaseValue() => _target.Value;
            }
            """);
        var found = TrackedTypeRegistry.TryGetNearest(subject.DerivedType, null, out var accessors);
        ByName(accessors!)["Value"].Setter(subject.Target, Written);

        await Assert.That(result.GeneratedSources.Select(static file => file.HintName)).IsEquivalentTo([BasisFile]);
        await Assert.That(found).IsTrue();
        await Assert.That(subject.BaseValue()).IsEqualTo(Written);
    }

    /// <summary>Checks two types whose full names differ only in where a dot and an underscore fall can both be registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SimilarTypeNames_DoNotClash()
    {
        const string Source =
            """
            namespace N { public class A_B { [Trackable] public int Value { get; set; } } }
            namespace N.A { public class B { [Trackable] public int Value { get; set; } } }
            namespace N_A { public class B { [Trackable] public int Value { get; set; } } }
            """;
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Source}");

        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), compilation);

        await Assert.That(result.GeneratedSources.Length).IsEqualTo(Source.Split('\n').Length);
        await Assert.That(GeneratorHarness.Problems(output)).IsEmpty();
    }

    /// <summary>Checks the generated code of a type in a namespace, nested in another type, compiles and does what it says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GeneratedAccessors_ReachNestedInheritedAndKeywordMembers()
    {
        const string Source =
            """
            namespace App.@event
            {
                public class Basis { [StopTrackingOn] public event Action? @lock; public void Close() => @lock?.Invoke(); }
                public class Outer
                {
                    public class Window : Basis
                    {
                        [TrackingId] public object? Key { get; set; }
                        [Trackable] public string? @class { get; set; }
                        [Trackable, System.ComponentModel.DefaultValue(null)] public int? Optional { get; set; }
                        [Trackable, System.ComponentModel.DefaultValue(Kind.High)] public Kind Level { get; set; }
                        [PersistOn] public event Action<int, string>? Moved;
                        public void Move() => Moved?.Invoke(1, "a");
                    }
                }
                public enum Kind { Low = -1, High = 4 }
            }
            """;
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Source}");

        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), compilation);
        var subject = GeneratorHarness.Load<IGeneratedWindow>(
            output,
            """
            internal sealed class GeneratedSubject : global::CrissCross.SourceGenerators.Tests.IGeneratedWindow
            {
                private readonly global::App.@event.Outer.Window _target = new();
                public global::System.Type WindowType => typeof(global::App.@event.Outer.Window);
                public object Target => _target;
                public object Kind(int value) => (global::App.@event.Kind)value;
                public void SetKey(object key) => _target.Key = key;
                public void Move() => _target.Move();
                public void Close() => _target.Close();
            }
            """);
        var target = subject.Target;
        _ = TrackedTypeRegistry.TryGet(subject.WindowType, out var accessors);
        var emptyId = accessors!.ReadId!(target);
        subject.SetKey(Identifier);
        var properties = ByName(accessors);
        properties[Keyword].Setter(target, "saved");
        var moves = CountCalls(accessors.PersistEvents[0], target, subject.Move);
        var closes = CountCalls(accessors.StopEvents[0], target, subject.Close);

        await Assert.That(result.GeneratedSources.Select(static file => file.HintName)).IsEquivalentTo(["App.event.Basis.Tracking.g.cs", "App.event.Outer.Window.Tracking.g.cs"]);
        await Assert.That(GeneratorHarness.Problems(output)).IsEmpty();
        await Assert.That(emptyId).IsNull();
        await Assert.That(accessors.ReadId!(target)).IsEqualTo($"{Identifier}");
        await Assert.That(properties[Keyword].Getter(target)).IsEqualTo("saved");
        await Assert.That(properties["Optional"].HasDefault).IsTrue();
        await Assert.That(properties["Optional"].DefaultValue).IsNull();
        await Assert.That(properties[Keyword].HasDefault).IsFalse();
        await Assert.That(properties["Level"].DefaultValue).IsEqualTo(subject.Kind(HighLevel));
        await Assert.That(moves).IsEqualTo(1);
        await Assert.That(closes).IsEqualTo(1);
    }

    /// <summary>Checks nothing is generated for a language version without module initializers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OldLanguageVersion_IsLeftToReflection()
    {
        const string Source =
            """
            using System;
            namespace CrissCross.WPF.UI.Configuration.Attributes
            {
                public sealed class TrackableAttribute : Attribute { }
                public class Settings { [Trackable] public int Value { get; set; } }
            }
            """;

        var (result, _) = GeneratorHarness.Run(new TrackedTypeGenerator(), GeneratorHarness.Compile(LanguageVersion.CSharp7_3, Source));

        await Assert.That(result.GeneratedSources).IsEmpty();
    }

    /// <summary>Checks nothing is generated when the framework has no module initializer attribute the project can use.</summary>
    /// <param name="framework">The source of the only library the project references.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("namespace System.Runtime.CompilerServices { internal sealed class ModuleInitializerAttribute { } }")]
    public async Task MissingModuleInitializer_IsLeftToReflection(string framework)
    {
        var library = CSharpCompilation.Create(
            "Framework",
            [CSharpSyntaxTree.ParseText($"namespace System {{ public class Object {{ }} public class Attribute {{ }} }} {framework}")],
            options: new(OutputKind.DynamicallyLinkedLibrary));
        var compilation = CSharpCompilation.Create(
            "Input",
            [CSharpSyntaxTree.ParseText($"{Attributes}{Settings}")],
            [library.ToMetadataReference()],
            new(OutputKind.DynamicallyLinkedLibrary));

        var (result, _) = GeneratorHarness.Run(new TrackedTypeGenerator(), compilation);

        await Assert.That(result.GeneratedSources).IsEmpty();
        await Assert.That(result.Exception).IsNull();
    }

    /// <summary>Checks a type marked with another package's attributes registers with the library that the package uses.</summary>
    /// <param name="library">The namespace of the package.</param>
    /// <param name="registry">The registry of its library.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("CrissCross.Reactive.WPF.UI", "global::CrissCross.Reactive.TrackedTypeRegistry.Register(")]
    [Arguments("CrissCross.WinUI.UI", "global::CrissCross.TrackedTypeRegistry.Register(")]
    [Arguments("CrissCross.Reactive.WinUI.UI", "global::CrissCross.Reactive.TrackedTypeRegistry.Register(")]
    public async Task OtherPackageAttributes_UseTheRegistryOfTheirLibrary(string library, string registry)
    {
        var source = $"{Attributes}{Settings}".Replace("CrissCross.WPF.UI", library, StringComparison.Ordinal);

        var (result, _) = GeneratorHarness.Run(new TrackedTypeGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, source));

        await Assert.That(result.GeneratedSources[0].SourceText.ToString()).Contains(registry);
    }

    /// <summary>Checks attributes of the same names from another namespace are ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherAttributes_AreIgnored()
    {
        const string Source =
            """
            namespace Mine { public sealed class TrackableAttribute : Attribute { } public sealed class OtherAttribute : Attribute { } }
            public class Settings
            {
                [Mine.Trackable, Mine.Other] public int Skipped { get; set; }
                [Mine.Other, Trackable] public int Saved { get; set; }
            }
            """;

        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Source}"));
        var text = result.GeneratedSources.Single().SourceText.ToString();

        await Assert.That(text).Contains("new(\"Saved\"");
        await Assert.That(text).DoesNotContain("Skipped");
        await Assert.That(GeneratorHarness.Problems(output)).IsEmpty();
    }

    /// <summary>Checks a type with several marked members, over two files, is written once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PartialType_IsWrittenOnce()
    {
        var compilation = GeneratorHarness.Compile(
            LanguageVersion.Latest,
            $"{Attributes}public partial class Split {{ [Trackable] public int First {{ get; set; }} [TrackingId] public int Id => 1; }}",
            "public partial class Split { [CrissCross.WPF.UI.Configuration.Attributes.Trackable] public int Second { get; set; } }");

        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), compilation);
        var text = result.GeneratedSources.Single().SourceText.ToString();

        await Assert.That(text).Contains("new(\"First\"");
        await Assert.That(text).Contains("new(\"Second\"");
        await Assert.That(GeneratorHarness.Problems(output)).IsEmpty();
    }

    /// <summary>Checks an edit elsewhere reuses the earlier models and writes no file again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnrelatedEdit_ReusesTheOutput()
    {
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Settings}");
        var driver = GeneratorHarness.CreateDriver(new TrackedTypeGenerator()).RunGenerators(compilation);

        driver = driver.RunGenerators(compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText("internal sealed class Elsewhere;")));

        var models = GeneratorHarness.Reasons(driver, TrackedTypeGenerator.ModelStep);
        var outputs = GeneratorHarness.OutputReasons(driver);
        await Assert.That(models).IsNotEmpty();
        await Assert.That(GeneratorHarness.AllReused(models)).IsTrue();
        await Assert.That(outputs).IsNotEmpty();
        await Assert.That(GeneratorHarness.AllReused(outputs)).IsTrue();
    }

    /// <summary>Checks a new setting writes the file again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewSetting_WritesTheFileAgain()
    {
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Settings}");
        var driver = GeneratorHarness.CreateDriver(new TrackedTypeGenerator()).RunGenerators(compilation);
        var changed = CSharpSyntaxTree.ParseText(
            $"{Attributes}public class Settings {{ [Trackable] public int @class {{ get; set; }} [Trackable] public int Added {{ get; set; }} }}",
            new(LanguageVersion.Latest));

        driver = driver.RunGenerators(compilation.ReplaceSyntaxTree(compilation.SyntaxTrees[0], changed));

        await Assert.That(GeneratorHarness.Reasons(driver, TrackedTypeGenerator.ModelStep)).Contains(IncrementalStepRunReason.Modified);
        await Assert.That(driver.GetRunResult().GeneratedTrees.Single().ToString()).Contains("new(\"Added\"");
    }

    /// <summary>Checks settings whose type arguments may be null compile without warnings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullableTypeArguments_CompileCleanly()
    {
        const string Source =
            """
            public class Settings
            {
                [Trackable] public System.Collections.Generic.List<string?> Names { get; set; } = [];
                [Trackable] public System.Collections.Generic.Dictionary<string, object?>? Values { get; set; }
                [PersistOn] public event EventHandler<string?>? Told;
                public void Raise() => Told?.Invoke(this, null);
            }
            """;

        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Source}"));

        await Assert.That(result.GeneratedSources.Length).IsEqualTo(1);
        await Assert.That(GeneratorHarness.Problems(output)).IsEmpty();
    }

    /// <summary>Checks a type marked for both package families gets a file for each.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BothPackageFamilies_EachGetAFile()
    {
        const string Source =
            """
            namespace CrissCross.Reactive.WPF.UI.Configuration.Attributes { public sealed class TrackableAttribute : Attribute { } }
            public class Settings
            {
                [Trackable] public int Plain { get; set; }
                [CrissCross.Reactive.WPF.UI.Configuration.Attributes.Trackable] public int Shimmed { get; set; }
            }
            """;

        var (result, _) = GeneratorHarness.Run(new TrackedTypeGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Source}"));

        await Assert.That(result.Exception).IsNull();
        await Assert.That(result.GeneratedSources.Select(static file => file.HintName)).IsEquivalentTo(["Settings.Tracking.g.cs", "Settings.Reactive.Tracking.g.cs"]);
    }

    /// <summary>Checks reading a type stops when it is cancelled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_Cancelled_Throws()
    {
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, $"{Attributes}{Settings}");
        var type = compilation.GetTypeByMetadataName(nameof(Settings))!;
        var markers = compilation.GetTypeByMetadataName("CrissCross.WPF.UI.Configuration.Attributes.TrackableAttribute")!.ContainingNamespace;
        var reader = new TrackedTypeReader(compilation, markers);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.That(() => reader.Read(type, cancellation.Token)).Throws<OperationCanceledException>();
    }

    /// <summary>Indexes a type's settings by name.</summary>
    /// <param name="accessors">The type's accessors.</param>
    /// <returns>The settings.</returns>
    private static Dictionary<string, TrackedPropertyAccessor> ByName(TrackedTypeAccessors accessors)
    {
        Dictionary<string, TrackedPropertyAccessor> properties = [with(StringComparer.Ordinal)];
        foreach (var property in accessors.Properties)
        {
            properties.Add(property.Name, property);
        }

        return properties;
    }

    /// <summary>Raises an event while subscribed, and again after the subscription is disposed.</summary>
    /// <param name="accessor">The event's accessor.</param>
    /// <param name="target">The object that raises it.</param>
    /// <param name="raise">Raises the event.</param>
    /// <returns>The number of times the handler ran.</returns>
    private static int CountCalls(TrackedEventAccessor accessor, object target, Action raise)
    {
        var calls = 0;
        var subscription = accessor.Subscribe(target, () => calls++);
        raise();
        subscription.Dispose();
        subscription.Dispose();
        raise();
        return calls;
    }
}
