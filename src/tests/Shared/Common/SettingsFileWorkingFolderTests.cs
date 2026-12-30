// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CrissCross.SettingsStorage;

namespace CrissCross.ControlRules.Tests;

/// <content>The working folder.</content>
public sealed partial class SettingsFileTests
{
    /// <summary>Checks an empty folder stands for the working folder.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolveFilePath_WithoutAFolder_UsesTheWorkingFolder() =>
        await Assert.That(SettingsFile.ResolveFilePath(string.Empty, "settings")).IsEqualTo(Path.GetFullPath("settings.json"));
}
