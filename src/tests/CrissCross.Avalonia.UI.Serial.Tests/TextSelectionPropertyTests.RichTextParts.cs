// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextPartsPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TextSelection</c>.</summary>
public sealed partial class TextSelectionPropertyTests
{
    /// <summary>Checks a selection belongs to a document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Selection_BelongsToADocument()
    {
        Gen.Bool.Sample(
            static isAttached =>
            {
                var first = new FlowDocument();
                var selection = new TextSelection(first);
                var next = isAttached ? new FlowDocument() : first;
                selection.Attach(next);
                return ReferenceEquals(selection.Document, next) && selection.IsEmpty;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new TextSelection(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new TextSelection(new FlowDocument()).Attach(null!)).Throws<ArgumentNullException>();
    }
}
