// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="ApplicationFolder"/>.</summary>
public sealed class ApplicationFolderPropertyTests
{
    /// <summary>The longest folder name drawn.</summary>
    private const int Longest = 12;

    /// <summary>Folder names, some of them missing.</summary>
    private static readonly Gen<string?> Names = Gen.OneOf(
        Gen.Const((string?)null),
        Gen.String[Gen.Char['a', 'z'], 1, Longest].Select(static name => (string?)name));

    /// <summary>The folder stays under its root and ends with the last name given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Combine_StaysUnderTheRoot() =>
        await Assert.That(static () => Gen.Select(Names, Names, Drawn.Of).Sample(static (company, title) =>
        {
            var folder = ApplicationFolder.Combine("root", company, title);
            return folder.StartsWith("root", StringComparison.Ordinal)
                && folder.EndsWith(title ?? company ?? "root", StringComparison.Ordinal);
        })).ThrowsNothing();

    /// <summary>Any application that is not a file leaves the root, whether asked by path or as the running one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForFile_AndForCurrentApplication_KeepTheirRoot() =>
        await Assert.That(static () => Gen.String[Gen.Char['a', 'z'], 1, Longest].Sample(static name =>
            ApplicationFolder.ForFile(name, Path.Combine(name, name)) == name
            && ApplicationFolder.ForCurrentApplication(name).StartsWith(name, StringComparison.Ordinal))).ThrowsNothing();
}
