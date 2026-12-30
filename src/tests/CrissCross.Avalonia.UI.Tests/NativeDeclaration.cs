// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.RegularExpressions;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>
/// Reads the declaration of a native interface from its source, which the build copies beside the tests. The generated vtable follows the
/// order of the declaration.
/// </summary>
internal static partial class NativeDeclaration
{
    /// <summary>Reads an interface.</summary>
    /// <param name="name">The name of the interface.</param>
    /// <returns>The declaration.</returns>
    internal static NativeInterface Read(string name)
    {
        var source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "NativeDeclarations", $"{name}.txt"));
        var code = Comments().Replace(source, string.Empty);
        var identifier = Identifier().Match(code).Groups["value"].Value;
        var body = code[(code.IndexOf('{', StringComparison.Ordinal) + 1)..code.LastIndexOf('}')];
        List<NativeMethod> methods = [];
        foreach (var statement in body.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var returned = ReturnAttribute().Match(statement).Value;
            var bare = MarshalAttribute().Replace(statement, string.Empty);
            var open = bare.IndexOf('(', StringComparison.Ordinal);
            var arguments = bare[(open + 1)..bare.LastIndexOf(')')];
            methods.Add(new(
                bare[..open].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)[^1],
                string.IsNullOrWhiteSpace(arguments) ? 0 : arguments.Split(',').Length,
                returned));
        }

        return new(identifier, methods);
    }

    /// <summary>Matches a comment line.</summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex(@"^\s*//.*$", RegexOptions.Multiline)]
    private static partial Regex Comments();

    /// <summary>Matches the identifier of an interface.</summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex("Guid\\(\"(?<value>[0-9a-f-]+)\"\\)")]
    private static partial Regex Identifier();

    /// <summary>Matches the marshalling of a returned value.</summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex(@"\[return: [^\]]*\]")]
    private static partial Regex ReturnAttribute();

    /// <summary>Matches any marshalling attribute.</summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex(@"\[(return: )?Marshal[^\]]*\]")]
    private static partial Regex MarshalAttribute();
}
