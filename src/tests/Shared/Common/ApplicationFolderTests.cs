// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ApplicationFolder"/>.</summary>
public sealed class ApplicationFolderTests
{
    /// <summary>The folder the others are made in.</summary>
    private const string Root = "root";

    /// <summary>A title.</summary>
    private const string Title = "title";

    /// <summary>The company and title name the folders, and a missing one is left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Combine_LeavesOutWhatIsMissing()
    {
        await Assert.That(ApplicationFolder.Combine(Root, "company", Title)).IsEqualTo(Path.Combine(Root, "company", Title));
        await Assert.That(ApplicationFolder.Combine(Root, null, Title)).IsEqualTo(Path.Combine(Root, Title));
        await Assert.That(ApplicationFolder.Combine(Root, null, null)).IsEqualTo(Root);
    }

    /// <summary>An application file that is not there leaves the root.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForFile_KeepsTheRootWithoutAFile() =>
        await Assert.That(ApplicationFolder.ForFile(Root, Path.Combine(AppContext.BaseDirectory, "missing.dll"))).IsEqualTo(Root);

    /// <summary>An application file names the folders from its version details.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForFile_UsesTheVersionDetails()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TUnit.Core.dll");
        var details = FileVersionInfo.GetVersionInfo(path);

        await Assert.That(ApplicationFolder.ForFile(Root, path))
            .IsEqualTo(ApplicationFolder.Combine(Root, details.CompanyName, details.FileDescription));
    }

    /// <summary>The running application names the folders from the version details of its own file.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForCurrentApplication_UsesTheRunningFile()
    {
        var details = FileVersionInfo.GetVersionInfo(ApplicationFile.Current());

        await Assert.That(ApplicationFolder.ForCurrentApplication(Root))
            .IsEqualTo(ApplicationFolder.Combine(Root, details.CompanyName, details.FileDescription));
    }
}
