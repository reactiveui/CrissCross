// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Checks the attributes a generator puts on what it writes.</summary>
public sealed class GeneratedMemberAttributesTests
{
    /// <summary>The coverage attribute names the framework attribute in full.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExcludeFromCodeCoverage_NamesTheAttributeInFull()
    {
        var name = typeof(ExcludeFromCodeCoverageAttribute).FullName!;
        var expected = $"[global::{name[..^nameof(Attribute).Length]}]";

        await Assert.That(GeneratedMemberAttributes.ExcludeFromCodeCoverage).IsEqualTo(expected);
    }

    /// <summary>The generated code attribute names the generator and the version of its assembly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GeneratedCode_NamesTheGeneratorAndItsVersion()
    {
        var generator = typeof(NamedColorTableGenerator);
        var version = generator.Assembly.GetName().Version;
        var expected = $"[global::System.CodeDom.Compiler.GeneratedCode(\"CrissCross.SourceGenerators.NamedColorTableGenerator\", \"{version}\")]";

        await Assert.That(GeneratedMemberAttributes.GeneratedCode(generator)).IsEqualTo(expected);
    }
}
