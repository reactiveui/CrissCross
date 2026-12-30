// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Image = Microsoft.UI.Xaml.Controls.Image;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>The checks of <c>AnimationBehavior</c> that need WinUI.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>Verifies the address set from code or markup is the address read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>The address crosses into the native property system and comes back as an equal copy.</remarks>
    [Test]
    public async Task SetSourceUri_SetsThePropertyMarkupSets() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Image(),
            Gen.Int[0, int.MaxValue],
            static (image, number) =>
            {
                var address = new Uri($"https://example.com/{number}.gif");
                AnimationBehavior.SetSourceUri(image, address);
                var fromCode = Equals(image.GetValue(AnimationBehavior.SourceUriProperty), address);
                AnimationBehavior.SetSourceUri(image, null!);
                var cleared = AnimationBehavior.GetSourceUri(image) is null;
                image.SetValue(AnimationBehavior.SourceUriProperty, address);
                var fromMarkup = Equals(AnimationBehavior.GetSourceUri(image), address);
                image.ClearValue(AnimationBehavior.SourceUriProperty);
                return fromCode && cleared && fromMarkup;
            })).IsTrue();
}
