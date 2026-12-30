// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Documents;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Markup;
#else
using CrissCross.WPF.UI.Markup;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the less used members of <c>Design</c>.</summary>
public sealed partial class DesignPropertyTests
{
    /// <summary>A design time brush reaches a text element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Mirror_ReachesATextElement()
    {
        Run text = new();
        Design.Mirror(text, "Background", Brushes.Red, true);
        Design.Mirror(text, "Foreground", Brushes.Blue, true);
        await Assert.That(ReferenceEquals(text.Background, Brushes.Red) && ReferenceEquals(text.Foreground, Brushes.Blue)).IsTrue();
    }
}
