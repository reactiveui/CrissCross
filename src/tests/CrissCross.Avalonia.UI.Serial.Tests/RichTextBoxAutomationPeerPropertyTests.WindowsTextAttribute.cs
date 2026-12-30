// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsTextAttributePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBoxAutomationPeer</c>.</summary>
public sealed partial class RichTextBoxAutomationPeerPropertyTests
{
    /// <summary>Checks a value is read where it is uniform and searched for as runs of characters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Attributes_FollowTheMarkup()
    {
        Gen.Select(Gen.Int[0, Attributes.Count - 1], Gen.Bool.Array[1, Words], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            Reads,
            threads: 1);

        await Assert.That(Reads(0, [true, false, true], true, true)).IsTrue();
    }
}
