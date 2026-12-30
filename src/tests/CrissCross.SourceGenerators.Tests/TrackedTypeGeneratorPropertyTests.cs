// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Checks the settings generator over generated types, using direct code as the model the accessors must match.</summary>
public sealed class TrackedTypeGeneratorPropertyTests
{
    /// <summary>The types to compile and run.</summary>
    private const int Types = 200;

    /// <summary>The edits to try.</summary>
    private const int Edits = 30;

    /// <summary>The most settings one type has.</summary>
    private const int MaximumSettings = 5;

    /// <summary>The attributes, as the WPF package declares them.</summary>
    private const string Attributes =
        """
        using System;
        using CrissCross.WPF.UI.Configuration.Attributes;
        namespace CrissCross.WPF.UI.Configuration.Attributes
        {
            public sealed class TrackableAttribute : Attribute { }
            public sealed class TrackingIdAttribute : Attribute { }
        }
        public enum Signed : long { Low = long.MinValue, High = long.MaxValue }
        public enum Unsigned : ulong { None, All = ulong.MaxValue }

        """;

    /// <summary>Text without lone surrogates. Metadata stores attribute strings as UTF-8, which cannot hold one.</summary>
    private static readonly Gen<string> ValidText = Gen.String[Gen.Char[char.MinValue, char.MaxValue].Where(static value => !char.IsSurrogate(value)), 0, 8];

    /// <summary>A setting: its type, and the source of its default if it declares one.</summary>
    private static readonly Gen<SettingSource> Setting = Gen.OneOf(
        WithDefault("int", Gen.Int.Select(static value => $"(int)({Text(value)})")),
        WithDefault("long", Gen.Long.Select(static value => $"{Text(value)}L")),
        WithDefault("ulong", Gen.ULong.Select(static value => $"{Text(value)}UL")),
        WithDefault("uint", Gen.UInt.Select(static value => $"{Text(value)}U")),
        WithDefault("short", Gen.Short.Select(static value => $"(short)({Text(value)})")),
        WithDefault("ushort", Gen.UShort.Select(static value => $"(ushort){Text(value)}")),
        WithDefault("byte", Gen.Byte.Select(static value => $"(byte){Text(value)}")),
        WithDefault("sbyte", Gen.SByte.Select(static value => $"(sbyte)({Text(value)})")),
        WithDefault("bool", Gen.Bool.Select(static value => value ? "true" : "false")),
        WithDefault("char", Gen.Char[char.MinValue, char.MaxValue].Select(static value => SymbolDisplay.FormatLiteral(value, true))),
        WithDefault("double", Gen.Double.Where(double.IsFinite).Select(static value => $"{value.ToString("R", CultureInfo.InvariantCulture)}D")),
        WithDefault("float", Gen.Float.Where(float.IsFinite).Select(static value => $"{value.ToString("R", CultureInfo.InvariantCulture)}F")),
        WithDefault("float", Gen.OneOf("float.MaxValue", "float.MinValue", "float.Epsilon")),
        WithDefault("double", Gen.OneOf("double.MaxValue", "double.MinValue", "double.Epsilon", "-0.0")),
        WithDefault("string", ValidText.Select(static value => SymbolDisplay.FormatLiteral(value, true))),
        WithDefault("string", Gen.Const("\"\\U0001F3A8\"")),
        WithDefault("string?", Gen.OneOf("null", "(string?)null", "\"{0}\"")),
        WithDefault("int?", Gen.OneOf("null", "7")),
        WithDefault("object", Gen.OneOf("Signed.Low", "Unsigned.All", "(Signed)5", "(byte)4", "\"text\"")),
        WithDefault("Signed", Gen.OneOf("Signed.Low", "Signed.High", "(Signed)(-3)")),
        WithDefault("Unsigned", Gen.OneOf("Unsigned.All", "Unsigned.None")),
        WithDefault("System.Collections.Generic.List<string?>?", Gen.Const("null")),
        WithDefault("(int Number, string? Text)", Gen.Const("null")));

    /// <summary>Checks every generated accessor reads, writes and defaults as direct code over the same property does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialize_AccessorsMatchDirectAccess()
    {
        var checkedInputs = 0;
        var inputs = Gen.Select(Setting.Array[1, MaximumSettings], Gen.OneOf(string.Empty, "A", "A_b.@event"), Gen.Bool, Drawn.Of);
        inputs.Sample(
            input =>
            {
                var (settings, space, hasId) = input;
                _ = Interlocked.Increment(ref checkedInputs);
                return MatchesDirectAccess(settings, space, hasId);
            },
            iter: Types,
            threads: 1,
            print: static input => Write(input.First, input.Second, input.Third));

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks adding an unrelated type never writes a file again, under the tracked step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ModelStep_AfterAnyUnrelatedType_IsReused()
    {
        var checkedInputs = 0;
        Gen.Select(Setting.Array[1, MaximumSettings], Gen.Int.Positive, Drawn.Of).Sample(
            input =>
            {
                var (settings, number) = input;
                _ = Interlocked.Increment(ref checkedInputs);
                var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, Write(settings, "A", true));
                var driver = GeneratorHarness.CreateDriver(new TrackedTypeGenerator()).RunGenerators(compilation);

                driver = driver.RunGenerators(compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText($"internal sealed class Elsewhere{number};")));

                return GeneratorHarness.AllReused(GeneratorHarness.Reasons(driver, TrackedTypeGenerator.ModelStep))
                    && GeneratorHarness.AllReused(GeneratorHarness.OutputReasons(driver));
            },
            iter: Edits,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Writes a number in the invariant culture.</summary>
    /// <param name="value">The number.</param>
    /// <returns>The text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string Text(IFormattable value) => value.ToString(null, CultureInfo.InvariantCulture);

    /// <summary>Pairs a property type with a default that may be left out.</summary>
    /// <param name="type">The property type.</param>
    /// <param name="value">The source of the default.</param>
    /// <returns>The generator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Gen<SettingSource> WithDefault(string type, Gen<string> value) =>
        Gen.Select(value, Gen.Int[0, 3], (text, choice) => new SettingSource(type, choice == 0 ? null : text));

    /// <summary>Writes the source of a type with settings.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="space">The namespace, or an empty string.</param>
    /// <param name="hasId">Whether the type has an identifier.</param>
    /// <returns>The source text.</returns>
    private static string Write(SettingSource[] settings, string space, bool hasId)
    {
        var source = new StringBuilder(Attributes);
        if (space.Length != 0)
        {
            _ = source.Append("namespace ").Append(space).Append("\n{\n");
        }

        _ = source.Append("public class Settings_Type\n{\n");
        _ = source.Append(hasId ? "[TrackingId] public string Key => \"key\";\n" : string.Empty);
        for (var index = 0; index < settings.Length; index++)
        {
            var (type, value) = settings[index];
            _ = source.Append(value is null ? "[Trackable] " : $"[Trackable, System.ComponentModel.DefaultValue({value})] ");
            _ = source.Append("public ").Append(type).Append(" P").Append(index).Append(" { get; set; } = default!;\n");
        }

        return source.Append(space.Length == 0 ? "}\n" : "}\n}\n").ToString();
    }

    /// <summary>Writes a class that describes the settings of the generated type in typed code.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="space">The namespace, or an empty string.</param>
    /// <returns>The source text.</returns>
    private static string WriteSubject(SettingSource[] settings, string space)
    {
        var type = space.Length == 0 ? "global::Settings_Type" : $"global::{space}.Settings_Type";
        var source = new StringBuilder("internal sealed class GeneratedSubject : global::CrissCross.SourceGenerators.Tests.IGeneratedSettings\n{\n");
        _ = source.Append("public global::System.Type SettingsType => typeof(").Append(type).Append(");\n");
        _ = source.Append("public object Target { get; } = new ").Append(type).Append("();\n");
        _ = source.Append("public global::System.Collections.Generic.IReadOnlyList<global::CrissCross.SourceGenerators.Tests.GeneratedSetting> Settings { get; } =\n[\n");
        for (var index = 0; index < settings.Length; index++)
        {
            var (property, value) = settings[index];
            var declared = value is null ? "null" : $"new global::System.ComponentModel.DefaultValueAttribute({value})";
            _ = source.Append("global::CrissCross.SourceGenerators.Tests.GeneratedSetting.Of<").Append(property).Append(">(\"P").Append(index)
                .Append("\", ").Append(declared).Append(", target => ((").Append(type).Append(")target).P").Append(index).Append("),\n");
        }

        return source.Append("];\n}\n").ToString();
    }

    /// <summary>Compiles and runs a type, then compares its accessors with direct access.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="space">The namespace, or an empty string.</param>
    /// <param name="hasId">Whether the type has an identifier.</param>
    /// <returns>Whether they agree.</returns>
    private static bool MatchesDirectAccess(SettingSource[] settings, string space, bool hasId)
    {
        var source = Write(settings, space, hasId);
        var (result, output) = GeneratorHarness.Run(new TrackedTypeGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, source));
        if (result.Exception is not null || GeneratorHarness.Problems(output).Length != 0)
        {
            return false;
        }

        var subject = GeneratorHarness.Load<IGeneratedSettings>(output, WriteSubject(settings, space));
        return TrackedTypeRegistry.TryGet(subject.SettingsType, out var accessors) && AllMatch(subject, accessors, hasId ? "key" : null);
    }

    /// <summary>Compares the identifier and every setting of a type with direct access.</summary>
    /// <param name="subject">The compiled type.</param>
    /// <param name="accessors">Its registered accessors.</param>
    /// <param name="expectedId">The identifier the type declares.</param>
    /// <returns>Whether they agree.</returns>
    private static bool AllMatch(IGeneratedSettings subject, TrackedTypeAccessors accessors, string? expectedId)
    {
        if (accessors.ReadId?.Invoke(subject.Target) != expectedId || subject.Settings.Count != accessors.Properties.Count)
        {
            return false;
        }

        var expected = new Dictionary<string, GeneratedSetting>(StringComparer.Ordinal);
        foreach (var setting in subject.Settings)
        {
            expected.Add(setting.Name, setting);
        }

        foreach (var accessor in accessors.Properties)
        {
            if (!expected.TryGetValue(accessor.Name, out var setting) || !Matches(accessor, setting, subject.Target))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks an accessor's default is the attribute's, boxed as the same type.</summary>
    /// <param name="accessor">The accessor.</param>
    /// <param name="setting">What the property declares.</param>
    /// <returns>Whether they agree.</returns>
    private static bool DeclaresSameDefault(TrackedPropertyAccessor accessor, GeneratedSetting setting) =>
        accessor.HasDefault == setting.HasDefault
        && Equals(accessor.DefaultValue, setting.DefaultValue)
        && accessor.DefaultValue?.GetType() == setting.DefaultValue?.GetType();

    /// <summary>Compares one accessor with its property.</summary>
    /// <param name="accessor">The accessor.</param>
    /// <param name="setting">What direct code says about the property.</param>
    /// <param name="target">The object.</param>
    /// <returns>Whether they agree.</returns>
    private static bool Matches(TrackedPropertyAccessor accessor, GeneratedSetting setting, object target)
    {
        if (accessor.Type != setting.Type || !DeclaresSameDefault(accessor, setting))
        {
            return false;
        }

        // A default of the property's own type is what the tracker stores without converting.
        if (setting.DefaultFits)
        {
            accessor.Setter(target, setting.DefaultValue);
            return Equals(setting.Read(target), setting.DefaultValue) && Equals(accessor.Getter(target), setting.DefaultValue);
        }

        return Equals(accessor.Getter(target), setting.Read(target));
    }
}
