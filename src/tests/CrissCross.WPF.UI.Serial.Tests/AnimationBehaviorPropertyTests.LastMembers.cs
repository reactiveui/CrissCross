// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>AnimationBehavior</c>.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>Verifies each identifier names the property its owner reads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Identifiers_NameTheirProperties()
    {
        await Assert.That(AnimationBehavior.AnimatorProperty.Name).IsEqualTo(nameof(Animator));
        await Assert.That(AnimationBehavior.RepeatBehaviorProperty.Name).IsEqualTo(nameof(RepeatBehavior));
        await Assert.That(AnimationBehavior.SourceStreamProperty.Name).IsEqualTo("SourceStream");
        await Assert.That(AnimationBehavior.SourceUriProperty.Name).IsEqualTo("SourceUri");
        await Assert.That(GifImage.InnerCornerRadiusProperty.Name).IsEqualTo("InnerCornerRadius");
        await Assert.That(GifImage.InnerCornerRadiusPropertyKey.DependencyProperty).IsSameReferenceAs(GifImage.InnerCornerRadiusProperty);
        await Assert.That(Controls.Image.InnerCornerRadiusProperty.Name).IsEqualTo("InnerCornerRadius");
        await Assert.That(Controls.Image.InnerCornerRadiusPropertyKey.DependencyProperty).IsSameReferenceAs(Controls.Image.InnerCornerRadiusProperty);
        await Assert.That(IconSource.ForegroundProperty.Name).IsEqualTo("Foreground");
        await Assert.That(PersonPicture.TemplateSettingsPropertyKey.DependencyProperty.Name).IsEqualTo("TemplateSettings");
        await Assert.That(PersonPictureTemplateSettings.ActualImageBrushPropertyKey.DependencyProperty.Name).IsEqualTo("ActualImageBrush");
        await Assert.That(PersonPictureTemplateSettings.ActualInitialsPropertyKey.DependencyProperty.Name).IsEqualTo("ActualInitials");
        await Assert.That(Snackbar.TemplateButtonCommandProperty.Name).IsEqualTo("TemplateButtonCommand");
        await Assert.That(VisualStateGroupListener.CurrentStateNamePropertyKey.DependencyProperty.Name).IsEqualTo("CurrentStateName");
        await Assert.That(VisualStateGroupListener.ListenerProperty.Name).IsEqualTo("Listener");
    }
}
