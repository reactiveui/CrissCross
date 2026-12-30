// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using Image = CrissCross.Reactive.WPF.UI.Controls.Image;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using Image = CrissCross.WPF.UI.Controls.Image;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>Image</c>.</summary>
public sealed partial class ImagePropertyTests
{
    /// <summary>A new image has square inner corners.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InnerCornerRadius_StartsSquare()
    {
        var picture = new CrissCross.
#if REACTIVELIST_REACTIVE
            Reactive.
#endif
            WPF.UI.Controls.Image();
        await Assert.That(picture.InnerCornerRadius == default).IsTrue();
    }
}
