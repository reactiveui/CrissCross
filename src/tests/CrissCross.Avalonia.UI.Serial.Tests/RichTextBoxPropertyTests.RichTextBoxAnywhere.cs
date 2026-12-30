// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxAnywherePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks the same operations give the same document, selection and failures in every form of the editor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Edits_AreTheSameOnScreenAndOff()
    {
        Gen.Select(Gen.Int[0, Operations.Count - 1], Gen.Int[0, RichTextBoxAnywherePropertyFixtures.Largest], Drawn.Of).Array[1, Steps].Sample(
            Agrees,
            iter: RichTextBoxAnywherePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new RichTextBox().Text).IsEmpty();
    }
}
