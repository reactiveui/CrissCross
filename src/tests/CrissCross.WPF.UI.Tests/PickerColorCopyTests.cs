// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the copies <c>PickerColorCopy</c> makes between the two kinds of color.</summary>
public sealed class PickerColorCopyTests
{
    /// <summary>A copy writes each channel to its own property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Copy_WritesEachChannel()
    {
        var picker = new NotifyableColor(new Storage());

        PickerColorCopy.Copy(Colors.Red, picker);

        await Assert.That(PickerColorCopy.ToColor(picker)).IsEqualTo(Colors.Red);
    }

    /// <summary>Holds a color state and nothing else.</summary>
    private sealed class Storage : IColorStateStorage
    {
        /// <inheritdoc/>
        public ColorState ColorState { get; set; }
    }
}
