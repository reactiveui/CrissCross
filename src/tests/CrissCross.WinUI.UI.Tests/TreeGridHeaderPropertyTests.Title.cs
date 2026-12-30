// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>TreeGridHeader</c>.</summary>
public sealed partial class TreeGridHeaderPropertyTests
{
    /// <summary>Each change of the title is reported once to its hook.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnTitleChanged_ReportsEachChange() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TitleProbe(),
            UiValues.Text,
            static (header, title) =>
            {
                var changes = header.Changes + (header.Title == title ? 0 : 1);
                header.Title = title;
                return header.Changes == changes && header.Title == title;
            })).IsTrue();

    /// <summary>Counts the changes.</summary>
    private sealed class TitleProbe : TreeGridHeader
    {
        /// <summary>Gets the number of changes.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnTitleChanged()
        {
            Changes++;
            base.OnTitleChanged();
        }
    }
}
