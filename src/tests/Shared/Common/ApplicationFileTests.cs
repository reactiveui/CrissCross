// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ApplicationFile"/>.</summary>
public sealed class ApplicationFileTests
{
    /// <summary>The file of a process.</summary>
    private const string ProcessFile = "process";

    /// <summary>The running application is the test assembly, which is beside its other files.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Current_IsTheAssemblyTheTestsStartIn()
    {
        var current = ApplicationFile.Current();

        await Assert.That(File.Exists(current)).IsTrue();
        await Assert.That(Path.GetExtension(current)).IsEqualTo(".dll");
        await Assert.That(Path.GetDirectoryName(current)).IsEqualTo(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory));
    }

    /// <summary>An assembly beside the application is chosen before the file of the process.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_TakesTheAssemblyBesideTheApplication() =>
        await Assert.That(ApplicationFile.Choose(AppContext.BaseDirectory, "TUnit.Core", ProcessFile))
            .IsEqualTo(Path.Combine(AppContext.BaseDirectory, "TUnit.Core.dll"));

    /// <summary>Without an assembly the file of the process is chosen, and without that nothing is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_FallsBackToTheProcess()
    {
        await Assert.That(ApplicationFile.Choose(AppContext.BaseDirectory, "missing", ProcessFile)).IsEqualTo(ProcessFile);
        await Assert.That(ApplicationFile.Choose(AppContext.BaseDirectory, "missing", null)).IsEqualTo(string.Empty);
    }
}
