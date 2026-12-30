// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="ApplicationFile"/>.</summary>
public sealed class ApplicationFilePropertyTests
{
    /// <summary>The longest name drawn.</summary>
    private const int Longest = 12;

    /// <summary>Names of assemblies that no folder holds.</summary>
    private static readonly Gen<string> Names = Gen.String[Gen.Char['a', 'z'], 1, Longest];

    /// <summary>Whatever the name, the choice is the assembly when it is there and the file of the process when it is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_IsTheAssemblyOrTheProcess() =>
        await Assert.That(static () => Gen.Select(Names, Names, Drawn.Of).Sample(static (name, process) =>
        {
            var assembly = Path.Combine(AppContext.BaseDirectory, $"{name}.dll");
            return ApplicationFile.Choose(AppContext.BaseDirectory, name, process) == (File.Exists(assembly) ? assembly : process);
        })).ThrowsNothing();
}
