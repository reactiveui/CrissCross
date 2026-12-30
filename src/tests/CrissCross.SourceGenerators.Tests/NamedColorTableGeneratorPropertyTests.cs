// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Checks the color table generator over generated classes against a plain model of which members are colors.</summary>
public sealed class NamedColorTableGeneratorPropertyTests
{
    /// <summary>The tables to compile and run.</summary>
    private const int Tables = 200;

    /// <summary>The edits to try.</summary>
    private const int Edits = 30;

    /// <summary>The identifier of the color that a derived class adds.</summary>
    private const string DerivedColor = "Derived.Added";

    /// <summary>The names members can have, including keywords and the generated parameter names.</summary>
    private static readonly string[] Names = ["Dark", "Light", "lock", "class", "colors", "prefix"];

    /// <summary>A member of a class: its name's position and its kind.</summary>
    private static readonly Gen<Member> AnyMember = Gen.Select(
        Gen.Int[0, Names.Length - 1],
        Weighted.Choose(Weighted.Of(5, Gen.Const(Kind.Color)), Weighted.Of(5, Gen.Enum<Kind>())),
        static (name, kind) => new Member(name, kind));

    /// <summary>A table, with the namespace and the type around it.</summary>
    private static readonly Gen<Table> AnyTable = Gen.Select(
        AnyMember.Array[0, Names.Length],
        Gen.Bool,
        Gen.Bool,
        Gen.Bool,
        Gen.OneOf(string.Empty, "Sample", "Sample.@event"),
        Gen.OneOf(
            string.Empty,
            "public partial class Around",
            "public static partial class Around",
            "public partial class Around<TAround>",
            "public partial struct Around",
            "public partial record Around",
            "public partial record struct Around",
            "public partial interface Around"),
        static (members, generic, isSealed, forwards, space, around) => new Table(FirstOfEachName(members), generic, isSealed, forwards, space, around));

    /// <summary>What a member of a color table is.</summary>
    private enum Kind
    {
        /// <summary>A public static color.</summary>
        Color = 0,

        /// <summary>A public static color whose getter is private.</summary>
        PrivateGetter = 1,

        /// <summary>A public static color that cannot be read.</summary>
        WriteOnly = 2,

        /// <summary>An internal static color.</summary>
        Internal = 3,

        /// <summary>A private static color.</summary>
        Private = 4,

        /// <summary>A public static number.</summary>
        Number = 5,

        /// <summary>A public instance color.</summary>
        Instance = 6,

        /// <summary>A public static field.</summary>
        Field = 7,
    }

    /// <summary>Checks a generated table compiles cleanly and lists exactly the public static colors, for itself and for a class derived from it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialize_ListsThePublicStaticColors()
    {
        var checkedInputs = 0;
        AnyTable.Sample(
            table =>
            {
                _ = Interlocked.Increment(ref checkedInputs);
                return ListsTheExpectedColors(table);
            },
            iter: Tables,
            threads: 1,
            print: Write);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks adding an unrelated type never writes a table again, under the tracked step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ModelStep_AfterAnyUnrelatedType_IsReused()
    {
        var checkedInputs = 0;
        Gen.Select(AnyTable, Gen.Int.Positive, Drawn.Of).Sample(
            input =>
            {
                var (table, number) = input;
                _ = Interlocked.Increment(ref checkedInputs);
                var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, Write(table));
                var driver = GeneratorHarness.CreateDriver(new NamedColorTableGenerator()).RunGenerators(compilation);

                driver = driver.RunGenerators(compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText($"internal sealed class Elsewhere{number};")));

                return GeneratorHarness.AllReused(GeneratorHarness.OutputReasons(driver))
                    && GeneratorHarness.AllReused(GeneratorHarness.Reasons(driver, NamedColorTableGenerator.ModelStep));
            },
            iter: Edits,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Writes the source of a table.</summary>
    /// <param name="table">The table.</param>
    /// <returns>The source text.</returns>
    private static string Write(Table table)
    {
        var source = new StringBuilder(
            """
            namespace CrissCross.Plot { public struct Color { public string Id; public Color(string id) => Id = id; } public record struct NamedColor(string Name, Color Value); }
            namespace CrissCross.Plot.NamedColors
            {
                internal sealed class NamedColorTableAttribute : System.Attribute { public NamedColorTableAttribute() { } public NamedColorTableAttribute(System.Type source) { } }
                public interface INamedColors { global::CrissCross.Plot.Color[] GetAllColors(); }
            }

            """);
        if (table.Namespace.Length != 0)
        {
            _ = source.Append("namespace ").Append(table.Namespace).Append("\n{\n");
        }

        // The source class is outside the enclosing type, since a marker cannot name a type that uses a type parameter.
        if (table.Forwards)
        {
            _ = source.Append("public class Source\n{\n");
            WriteMembers(source, table.Members);
            _ = source.Append("}\n");
        }

        if (table.Around.Length != 0)
        {
            _ = source.Append(table.Around).Append("\n{\n");
        }

        _ = source.Append("[global::CrissCross.Plot.NamedColors.NamedColorTable").Append(table.Forwards ? "(typeof(Source))" : string.Empty).Append("]\n")
            .Append("public ").Append(table.Sealed ? "sealed " : string.Empty).Append("partial class Subject").Append(table.Generic ? "<T>" : string.Empty)
            .Append(" : global::CrissCross.Plot.NamedColors.INamedColors\n{\n");
        if (!table.Forwards)
        {
            WriteMembers(source, table.Members);
        }

        _ = source.Append("}\n");
        WriteReaders(source, table);
        _ = source.Append(table.Around.Length == 0 ? string.Empty : "}\n");
        return source.Append(table.Namespace.Length == 0 ? string.Empty : "}\n").ToString();
    }

    /// <summary>Writes the members of a class.</summary>
    /// <param name="source">The source text.</param>
    /// <param name="members">The members.</param>
    private static void WriteMembers(StringBuilder source, Member[] members)
    {
        foreach (var (position, kind) in members)
        {
            var name = Names[position];
            var value = $"new global::CrissCross.Plot.Color(\"{name}\")";
            const string Color = "static global::CrissCross.Plot.Color @";
            const string Public = "public ";
            _ = kind switch
            {
                Kind.Color => source.Append(Public).Append(Color).Append(name).Append(" => ").Append(value).Append(";\n"),
                Kind.PrivateGetter => source.Append(Public).Append(Color).Append(name).Append(" { private get => ").Append(value).Append("; set { } }\n"),
                Kind.WriteOnly => source.Append(Public).Append(Color).Append(name).Append(" { set { } }\n"),
                Kind.Internal => source.Append("internal ").Append(Color).Append(name).Append(" => ").Append(value).Append(";\n"),
                Kind.Private => source.Append("private ").Append(Color).Append(name).Append(" => ").Append(value).Append(";\n"),
                Kind.Number => source.Append("public static int @").Append(name).Append(" => 1;\n"),
                Kind.Instance => source.Append("public global::CrissCross.Plot.Color @").Append(name).Append(" => ").Append(value).Append(";\n"),
                _ => source.Append(Public).Append(Color).Append(name).Append(" = ").Append(value).Append(";\n"),
            };
        }
    }

    /// <summary>Writes the classes that read a table's generated members from beside it.</summary>
    /// <param name="source">The source text.</param>
    /// <param name="table">The table.</param>
    private static void WriteReaders(StringBuilder source, Table table)
    {
        var subject = table.Generic ? "Subject<int>" : "Subject";
        if (!table.Sealed)
        {
            _ = source.Append("public sealed class Derived : ").Append(subject)
                .Append("\n{\npublic static global::CrissCross.Plot.Color Added => new global::CrissCross.Plot.Color(\"").Append(DerivedColor).Append("\");\n}\n");
        }

        _ = source.Append("public static class Reader\n{\npublic static System.Collections.Generic.List<global::CrissCross.Plot.NamedColor> Read()\n{\n")
            .Append("var colors = new System.Collections.Generic.List<global::CrissCross.Plot.NamedColor>();\n");
        if (Expect(table).Length != 0)
        {
            _ = source.Append(subject).Append(".AddNamedColors(colors, \"p.\");\n");
        }

        _ = source.Append("return colors;\n}\n}\n");
    }

    /// <summary>Works out which colors a table should list: the public static properties with a public getter.</summary>
    /// <param name="table">The table.</param>
    /// <returns>The color names.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string[] Expect(Table table)
    {
        // A class can read its own private getter, but not the one of a class it forwards.
        var readsPrivate = !table.Forwards;
        return Array.ConvertAll(
            Array.FindAll(table.Members, member => member.Kind == Kind.Color || (readsPrivate && member.Kind == Kind.PrivateGetter)),
            static member => Names[member.Name]);
    }

    /// <summary>Compiles and runs a table, then compares it with the model.</summary>
    /// <param name="table">The table.</param>
    /// <returns>Whether it lists what it should.</returns>
    private static bool ListsTheExpectedColors(Table table)
    {
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, Write(table));
        var (result, output) = GeneratorHarness.Run(new NamedColorTableGenerator(), compilation);
        if (result.Exception is not null || Array.Exists(GeneratorHarness.Problems(output), IsFault))
        {
            return false;
        }

        var tables = GeneratorHarness.Load<IGeneratedColorTables>(output, WriteSubject(table));
        var expected = Expect(table);

        // A derived class that overrides nothing lists the table's colors, not its own.
        var derived = table.Sealed ? [] : expected;
        return tables.Identifiers().SequenceEqual(expected)
            && tables.DerivedIdentifiers().SequenceEqual(derived)
            && tables.Names().SequenceEqual(Array.ConvertAll(expected, static name => $"p.{name}"));
    }

    /// <summary>Checks whether a diagnostic is an error, or a warning about a generated file.</summary>
    /// <param name="problem">The diagnostic.</param>
    /// <returns>Whether the generator is at fault.</returns>
    private static bool IsFault(Diagnostic problem) =>
        problem.Severity == DiagnosticSeverity.Error || problem.Location.SourceTree?.FilePath.EndsWith(".g.cs", StringComparison.Ordinal) == true;

    /// <summary>Keeps the first member of each name, since one class cannot declare a name twice.</summary>
    /// <param name="members">The members.</param>
    /// <returns>The members with distinct names.</returns>
    private static Member[] FirstOfEachName(Member[] members)
    {
        List<Member> distinct = [];
        foreach (var member in members)
        {
            if (!distinct.Exists(kept => kept.Name == member.Name))
            {
                distinct.Add(member);
            }
        }

        return [.. distinct];
    }

    /// <summary>Writes a class that runs the generated members.</summary>
    /// <param name="table">The table.</param>
    /// <returns>The source text.</returns>
    private static string WriteSubject(Table table)
    {
        var scope = table.Namespace.Length == 0 ? "global::" : $"global::{table.Namespace}.";
        if (table.Around.Length != 0)
        {
            scope += table.Around.EndsWith('>') ? "Around<int>." : "Around.";
        }

        var subject = scope + (table.Generic ? "Subject<int>" : "Subject");
        var derived = table.Sealed
            ? "global::System.Array.Empty<string>()"
            : $"global::System.Array.ConvertAll(new {scope}Derived().GetAllColors(), static color => color.Id)";
        const string List = "global::System.Collections.Generic.IReadOnlyList<string>";
        return "internal sealed class GeneratedSubject : global::CrissCross.SourceGenerators.Tests.IGeneratedColorTables\n{\n"
            + $"public {List} Identifiers() => global::System.Array.ConvertAll(new {subject}().GetAllColors(), static color => color.Id);\n"
            + $"public {List} DerivedIdentifiers() => {derived};\n"
            + $"public {List} Names() => {scope}Reader.Read().ConvertAll(static color => color.Name);\n}}\n";
    }

    /// <summary>A member of a table.</summary>
    /// <param name="Name">The position of its name.</param>
    /// <param name="Kind">What it is.</param>
    private sealed record Member(int Name, Kind Kind);

    /// <summary>A color table.</summary>
    /// <param name="Members">The members, with distinct names.</param>
    /// <param name="Generic">Whether the class has a type parameter.</param>
    /// <param name="Sealed">Whether the class is sealed.</param>
    /// <param name="Forwards">Whether the members are on another class that the marker names.</param>
    /// <param name="Namespace">The namespace, or an empty string.</param>
    /// <param name="Around">The declaration of the enclosing type, or an empty string.</param>
    private sealed record Table(Member[] Members, bool Generic, bool Sealed, bool Forwards, string Namespace, string Around);
}
