// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>AnimationBehavior</c>.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>Verifies a designer shows a still picture, or nothing for a broken one, unless told to animate.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckDesignMode_StopsAnimationOnlyInADesigner()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (designing, animate) =>
                {
                    var image = new System.Windows.Controls.Image();
                    System.ComponentModel.DesignerProperties.SetIsInDesignMode(image, designing);
                    AnimationBehavior.SetAnimateInDesignMode(image, animate);
                    using var broken = new MemoryStream("GIF89a"u8.ToArray());
                    var goOn = AnimationBehavior.CheckDesignMode(image, null, broken);
                    var nothing = AnimationBehavior.CheckDesignMode(image, null, null);
                    return goOn == (!designing || animate) && nothing == goOn && image.Source is null;
                },
                threads: 1);
            return true;
        }
    }
}
