// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.SourceGenerators;

/// <summary>The attributes a generator puts on what it writes, so that tools can tell it from written code.</summary>
internal static class GeneratedMemberAttributes
{
    /// <summary>Keeps a generated member out of code coverage. An enum cannot have it.</summary>
    internal const string ExcludeFromCodeCoverage = "[global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]";

    /// <summary>Writes the attribute that names a generator and its version.</summary>
    /// <param name="generator">The generator.</param>
    /// <returns>The attribute.</returns>
    internal static string GeneratedCode(Type generator) =>
        $"[global::System.CodeDom.Compiler.GeneratedCode(\"{generator.FullName}\", \"{generator.Assembly.GetName().Version}\")]";
}
