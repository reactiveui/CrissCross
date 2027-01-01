// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <see cref="Platform"/>.</summary>
public sealed class PlatformTests
{
    /// <summary>Each system the runtime reports has its own name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetOS_NamesTheSystemTheRuntimeReports()
    {
        using (Assert.Multiple())
        {
            await Assert.That(Platform.GetOS(static platform => platform == OSPlatform.Windows)).IsEqualTo(Platform.OS.Windows);
            await Assert.That(Platform.GetOS(static platform => platform == OSPlatform.Linux)).IsEqualTo(Platform.OS.Linux);
            await Assert.That(Platform.GetOS(static platform => platform == OSPlatform.OSX)).IsEqualTo(Platform.OS.MacOS);
            await Assert.That(Platform.GetOS(static _ => false)).IsEqualTo(Platform.OS.Other);
        }
    }

    /// <summary>The current system is the one this machine runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentOS_IsTheSystemOfThisMachine() =>
        await Assert.That(Platform.CurrentOS).IsEqualTo(Platform.GetOS(RuntimeInformation.IsOSPlatform));

    /// <summary>A file is opened by the system's own choice of application, from its full path.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateFileStartInfo_OpensTheFullPathWithTheShell()
    {
        const string Name = "chart.png";

        var start = Platform.CreateFileStartInfo(Name);

        await Assert.That(start.FileName).IsEqualTo(Path.GetFullPath(Name));
        await Assert.That(start.UseShellExecute).IsTrue();
    }
}
