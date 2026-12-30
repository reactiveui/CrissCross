// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Checks which types on their own the settings generator can write.</summary>
public sealed class TrackedTypeReaderTests
{
    /// <summary>Checks pointers, function pointers and type parameters on their own.</summary>
    /// <param name="type">The type expression.</param>
    /// <param name="expected">Whether generated code can write it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("int*", false)]
    [Arguments("delegate*<void>", false)]
    [Arguments("T", true)]
    public async Task IsNameable_BareType(string type, bool expected) =>
        await Assert.That(TrackedTypeReader.IsNameable(GeneratorHarness.FieldType(type))).IsEqualTo(expected);
}
