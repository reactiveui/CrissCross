// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using CrissCross.SourceGenerators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace CrissCross.WPF.UI.SymbolGenerator;

/// <summary>Generates the Fluent symbol enums from their partitioned catalogs.</summary>
[Generator(LanguageNames.CSharp)]
public sealed class SymbolEnumGenerator : IIncrementalGenerator
{
    /// <summary>The expected number of values in each Fluent symbol enum.</summary>
    private const int ExpectedMemberCount = 7808;

    /// <summary>The expected generated source capacity, avoiding repeated buffer growth.</summary>
    private const int EstimatedSourceCapacity = 512_000;

    /// <summary>The length of the <c>0x</c> prefix of a hexadecimal value.</summary>
    private const int HexPrefixLength = 2;

    /// <summary>Reports a malformed catalog entry.</summary>
    private static readonly DiagnosticDescriptor InvalidCatalogEntry = new(
        "CCSG001",
        "Invalid symbol catalog entry",
        "Symbol catalog '{0}' contains the invalid entry '{1}'",
        "CrissCross.Symbols",
        DiagnosticSeverity.Error,
        true);

    /// <summary>Reports a catalog whose member count has drifted.</summary>
    private static readonly DiagnosticDescriptor IncorrectMemberCount = new(
        "CCSG002",
        "Incorrect symbol catalog member count",
        "Symbol catalog '{0}' contains {1} members; expected {2}",
        "CrissCross.Symbols",
        DiagnosticSeverity.Error,
        true);

    /// <summary>Reports a duplicate member name across catalog partitions.</summary>
    private static readonly DiagnosticDescriptor DuplicateMember = new(
        "CCSG003",
        "Duplicate symbol catalog member",
        "Symbol catalog '{0}' contains the duplicate member '{1}'",
        "CrissCross.Symbols",
        DiagnosticSeverity.Error,
        true);

    /// <inheritdoc />
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var catalogs = context
            .AdditionalTextsProvider.Where(static file =>
                file.Path.EndsWith(".symbols", StringComparison.OrdinalIgnoreCase))
            .Collect();
        var targetNamespace = context.ParseOptionsProvider.Select(
            static (options, _) => GetNamespace(((CSharpParseOptions)options).PreprocessorSymbolNames));

        context.RegisterSourceOutput(
            catalogs.Combine(targetNamespace),
            static (productionContext, input) =>
            {
                GenerateEnum(productionContext, input.Left, "SymbolRegular", "regular", input.Right);
                GenerateEnum(productionContext, input.Left, "SymbolFilled", "filled", input.Right);
            });
    }

    /// <summary>Selects the control namespace of the package being compiled.</summary>
    /// <param name="symbols">The compilation's preprocessor symbols.</param>
    /// <returns>The WPF or WinUI namespace, in its plain or System.Reactive form.</returns>
    internal static string GetNamespace(IEnumerable<string> symbols)
    {
        var isReactive = HasReactiveShim(symbols);
        if (HasSymbol(symbols, "CRISSCROSS_WINUI"))
        {
            return isReactive ? "CrissCross.Reactive.WinUI.UI.Controls" : "CrissCross.WinUI.UI.Controls";
        }

        return isReactive ? "CrissCross.Reactive.WPF.UI.Controls" : "CrissCross.WPF.UI.Controls";
    }

    /// <summary>Determines whether the preprocessor symbols select the reactive namespace shim.</summary>
    /// <param name="symbols">The compilation's preprocessor symbols.</param>
    /// <returns><see langword="true"/> when the reactive preprocessor symbol is defined; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool HasReactiveShim(IEnumerable<string> symbols) => HasSymbol(symbols, "REACTIVELIST_REACTIVE");

    /// <summary>Determines whether a preprocessor symbol is defined.</summary>
    /// <param name="symbols">The compilation's preprocessor symbols.</param>
    /// <param name="name">The symbol to find.</param>
    /// <returns><see langword="true"/> when the symbol is defined; otherwise, <see langword="false"/>.</returns>
    internal static bool HasSymbol(IEnumerable<string> symbols, string name)
    {
        foreach (var symbol in symbols)
        {
            if (string.Equals(symbol, name, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Reads one catalog line of the form <c>Name=Value</c>.</summary>
    /// <param name="entry">The line, without surrounding white space.</param>
    /// <param name="member">The member the line declares.</param>
    /// <returns><see langword="true"/> when the name is an identifier and the value a number that an enum member can take.</returns>
    internal static bool TryParseEntry(string entry, out SymbolMember? member)
    {
        member = null;
        var separatorIndex = entry.IndexOf('=');
        if (separatorIndex < 0)
        {
            return false;
        }

        var name = entry.AsSpan(0, separatorIndex).Trim().ToString();
        var value = entry.AsSpan(separatorIndex + 1).Trim().ToString();
        if (!SyntaxFacts.IsValidIdentifier(name) || SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None || !IsEnumValue(value))
        {
            return false;
        }

        member = new(name, value);
        return true;
    }

    /// <summary>Reads and validates the symbol members of one catalog partition.</summary>
    /// <param name="text">The partition's text.</param>
    /// <param name="path">The partition's path.</param>
    /// <param name="enumName">The enum name.</param>
    /// <param name="members">The collection to receive validated members.</param>
    /// <param name="memberNames">The set used to detect duplicate member names.</param>
    /// <param name="token">Cancels the read.</param>
    /// <returns>The first problem found, or <see langword="null"/> when the partition is valid.</returns>
    internal static Diagnostic? ReadEntries(
        SourceText text,
        string path,
        string enumName,
        List<SymbolMember> members,
        HashSet<string> memberNames,
        CancellationToken token)
    {
        foreach (var line in text.Lines)
        {
            token.ThrowIfCancellationRequested();
            var entry = line.ToString().Trim();
            if (entry.Length == 0)
            {
                continue;
            }

            if (!TryParseEntry(entry, out var member))
            {
                return Diagnostic.Create(InvalidCatalogEntry, Location.None, path, entry);
            }

            if (!memberNames.Add(member!.Name))
            {
                return Diagnostic.Create(DuplicateMember, Location.None, enumName, member.Name);
            }

            members.Add(member);
        }

        return null;
    }

    /// <summary>Writes the source of one Fluent symbol enum.</summary>
    /// <param name="enumName">The enum name.</param>
    /// <param name="style">The human-readable icon style.</param>
    /// <param name="generatedNamespace">The namespace for the generated enum.</param>
    /// <param name="members">The enum members, in order.</param>
    /// <returns>The source text.</returns>
    internal static string WriteEnum(string enumName, string style, string generatedNamespace, List<SymbolMember> members)
    {
        var source = new StringBuilder(EstimatedSourceCapacity);
        _ = source.AppendLine("// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.");
        _ = source.AppendLine("// ReactiveUI Association Incorporated licenses this file to you under the MIT license.");
        _ = source.AppendLine("// See the LICENSE file in the project root for full license information.");
        _ = source.AppendLine();
        _ = source.Append("namespace ").Append(generatedNamespace).AppendLine(";");
        _ = source.AppendLine();
        _ = source.AppendLine("/// <summary>");
        _ = source
            .Append("/// Represents a list of ")
            .Append(style)
            .AppendLine(" Fluent System Icons <c>v.1.1.233</c>.");
        _ = source.AppendLine(
            "/// <para>May be converted to <see langword=\"char\"/> using <c>GetGlyph()</c> or to <see langword=\"string\"/> using <c>GetString()</c>.</para>");
        _ = source.AppendLine("/// </summary>");
        _ = source.AppendLine(GeneratedMemberAttributes.GeneratedCode(typeof(SymbolEnumGenerator)));
        _ = source.Append("public enum ").AppendLine(enumName);
        _ = source.AppendLine("{");

        foreach (var member in members)
        {
            // The summary goes straight into the builder, so no string is made for each of the members.
            _ = source.Append("    /// <summary>");
            _ = member.Name == "Empty"
                ? source.Append("Actually, this icon is not empty, but makes it easier to navigate.")
                : source.Append("Represents the ").Append(member.Name).Append(" icon.");
            _ = source.AppendLine("</summary>");
            _ = source.Append("    ").Append(member.Name).Append(" = ").Append(member.Value).AppendLine(",");
        }

        _ = source.AppendLine("}");
        return source.ToString();
    }

    /// <summary>Determines whether text is a decimal or hexadecimal number that fits an enum member.</summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsEnumValue(string value) =>
        value.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            ? uint.TryParse(value.Substring(HexPrefixLength), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var hex) && hex <= int.MaxValue
            : int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out _);

    /// <summary>Generates one Fluent symbol enum.</summary>
    /// <param name="context">The source production context.</param>
    /// <param name="files">The available symbol catalog partitions.</param>
    /// <param name="enumName">The enum name.</param>
    /// <param name="style">The human-readable icon style.</param>
    /// <param name="generatedNamespace">The namespace for the generated enum.</param>
    private static void GenerateEnum(
        in SourceProductionContext context,
        ImmutableArray<AdditionalText> files,
        string enumName,
        string style,
        string generatedNamespace)
    {
        var members = ReadMembers(context, files, enumName);
        if (members is null)
        {
            return;
        }

        if (members.Count != ExpectedMemberCount)
        {
            context.ReportDiagnostic(
                Diagnostic.Create(IncorrectMemberCount, Location.None, enumName, members.Count, ExpectedMemberCount));
            return;
        }

        context.AddSource($"{enumName}.g.cs", SourceText.From(WriteEnum(enumName, style, generatedNamespace, members), Encoding.UTF8));
    }

    /// <summary>Reads, validates, and combines the partitions for one symbol enum.</summary>
    /// <param name="context">The source production context.</param>
    /// <param name="files">The available symbol catalog partitions.</param>
    /// <param name="enumName">The enum name.</param>
    /// <returns>The validated members, or <see langword="null"/> when validation fails.</returns>
    private static List<SymbolMember>? ReadMembers(
        in SourceProductionContext context,
        ImmutableArray<AdditionalText> files,
        string enumName)
    {
        var catalogFiles = new List<AdditionalText>(files.Length);
        foreach (var file in files)
        {
            if (Path.GetFileName(file.Path).StartsWith($"{enumName}.", StringComparison.Ordinal))
            {
                catalogFiles.Add(file);
            }
        }

        catalogFiles.Sort(static (left, right) => StringComparer.Ordinal.Compare(left.Path, right.Path));
        var members = new List<SymbolMember>(ExpectedMemberCount);
        var memberNames = new HashSet<string>(StringComparer.Ordinal);

        foreach (var file in catalogFiles)
        {
            if (file.GetText(context.CancellationToken) is not { } text)
            {
                continue;
            }

            if (ReadEntries(text, file.Path, enumName, members, memberNames, context.CancellationToken) is not { } problem)
            {
                continue;
            }

            context.ReportDiagnostic(problem);
            return null;
        }

        return members;
    }

    /// <summary>Represents one named symbol and its numeric value.</summary>
    /// <param name="name">The enum member name.</param>
    /// <param name="value">The enum member numeric value.</param>
    internal sealed class SymbolMember(string name, string value)
    {
        /// <summary>Gets the enum member name.</summary>
        public string Name { get; } = name;

        /// <summary>Gets the enum member numeric value.</summary>
        public string Value { get; } = value;
    }
}
