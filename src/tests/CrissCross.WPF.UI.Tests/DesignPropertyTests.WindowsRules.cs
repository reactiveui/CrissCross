// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.Win32;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.Win32;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Design</c>.</summary>
public sealed class DesignPropertyTests
{
    /// <summary>Verifies each designer signal is enough on its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsDesignerHost_TakesEitherSignal() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.String, Drawn.Of).Sample(
            static (flag, designerName, tail) =>
                Markup.Design.IsDesignerHost(flag, (designerName ? "devenv" : "app-") + tail) == (flag || designerName)))
            .ThrowsNothing();
}
