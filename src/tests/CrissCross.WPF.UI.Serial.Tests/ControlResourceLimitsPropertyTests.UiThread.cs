// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Controls.Decoding;
#endif
using Image = System.Windows.Controls.Image;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that every limit holds at its value and refuses one past it.</summary>
/// <remarks>The tests that replace <see cref="ControlResourceLimits.Default"/> do not run beside others.</remarks>
public sealed partial class ControlResourceLimitsPropertyTests
{
    /// <summary>Verifies each limit keeps any positive value and refuses any other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_KeepOnlyPositiveValues()
    {
        Gen.Long.Sample(static value =>
            Keeps(value, static v => new() { MaximumAnimationPixels = v }, static l => l.MaximumAnimationPixels)
            && Keeps(value, static v => new() { MaximumImagePixels = v }, static l => l.MaximumImagePixels)
            && Keeps(value, static v => new() { MaximumImageBytes = v }, static l => l.MaximumImageBytes)
            && Keeps(value, static v => new() { MaximumDownloadBytes = v }, static l => l.MaximumDownloadBytes)
            && Keeps(value, static v => new() { MaximumFrameCacheBytes = v }, static l => l.MaximumFrameCacheBytes)
            && Keeps(value, static v => new() { MaximumDownloadCacheBytes = v }, static l => l.MaximumDownloadCacheBytes)
            && Keeps(value, static v => new() { MaximumSettingsFileBytes = v }, static l => l.MaximumSettingsFileBytes));
        Gen.Int.Sample(static value =>
            Keeps(value, static v => new() { MaximumTagLength = (int)v }, static l => l.MaximumTagLength)
            && Keeps(value, static v => new() { MaximumNestingDepth = (int)v }, static l => l.MaximumNestingDepth)
            && Keeps(value, static v => new() { MaximumQueuedMessages = (int)v }, static l => l.MaximumQueuedMessages)
            && Keeps(value, static v => new() { MaximumNavigationHistory = (int)v }, static l => l.MaximumNavigationHistory)
            && Keeps(value, static v => new() { MaximumGaugeTicks = (int)v }, static l => l.MaximumGaugeTicks));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the documented defaults.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_UsesTheDocumentedDefaults()
    {
        const long Pixels = 16_777_216;
        const long Download = 33_554_432;
        const long Cache = 268_435_456;
        const int TagLength = 2048;
        const int Depth = 32;
        const int Queued = 50;
        const int History = 32;
        const int GaugeTicks = 10_000;
        const long SettingsFile = 4_194_304;
        var limits = new ControlResourceLimits();

        await Assert.That(limits.MaximumAnimationPixels).IsEqualTo(Pixels);
        await Assert.That(limits.MaximumImagePixels).IsEqualTo(Pixels);
        await Assert.That(limits.MaximumImageBytes).IsEqualTo(Download);
        await Assert.That(limits.MaximumDownloadBytes).IsEqualTo(Download);
        await Assert.That(limits.MaximumFrameCacheBytes).IsEqualTo(Cache);
        await Assert.That(limits.MaximumDownloadCacheBytes).IsEqualTo(Cache);
        await Assert.That(limits.MaximumTagLength).IsEqualTo(TagLength);
        await Assert.That(limits.MaximumNestingDepth).IsEqualTo(Depth);
        await Assert.That(limits.MaximumQueuedMessages).IsEqualTo(Queued);
        await Assert.That(limits.MaximumNavigationHistory).IsEqualTo(History);
        await Assert.That(limits.MaximumGaugeTicks).IsEqualTo(GaugeTicks);
        await Assert.That(limits.MaximumSettingsFileBytes).IsEqualTo(SettingsFile);
    }

    /// <summary>Verifies each control keeps its own limits in its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResourceLimits_RoundTripThroughTheirDependencyProperties()
    {
        var limits = Gen.Int[1, int.MaxValue].Select(static depth => new ControlResourceLimits { MaximumNestingDepth = depth });

        await Assert.That(await UiProperty.RoundTrips(
            static () => new GifImage(),
            GifImage.ResourceLimitsProperty,
            limits,
            static (owner, value) => owner.ResourceLimits = value,
            static owner => owner.ResourceLimits!)).IsTrue();
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SnackbarPresenter(),
            SnackbarPresenter.ResourceLimitsProperty,
            limits,
            static (owner, value) => owner.ResourceLimits = value,
            static owner => owner.ResourceLimits!)).IsTrue();
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationView(),
            NavigationView.ResourceLimitsProperty,
            limits,
            static (owner, value) => owner.ResourceLimits = value,
            static owner => owner.ResourceLimits!)).IsTrue();
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Image(),
            AnimationBehavior.ResourceLimitsProperty,
            limits,
            AnimationBehavior.SetResourceLimits,
            static owner => AnimationBehavior.GetResourceLimits(owner)!)).IsTrue();
        await Assert.That(static () => AnimationBehavior.GetResourceLimits(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => AnimationBehavior.SetResourceLimits(null!, null)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies the GIF control hands its limits to the image in its template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GifImage_PassesItsLimitsToItsImage()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var limits = new ControlResourceLimits();
            var control = new GifImage { ResourceLimits = limits };
            var window = new Window { Content = control };
            try
            {
                window.Show();
                _ = control.ApplyTemplate();
                return control.Template.FindName("PART_Image", control) is Image image
                    && ReferenceEquals(AnimationBehavior.GetResourceLimits(image), limits);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies parsing and reading a very deep tree does not overflow the stack under a lifted limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumNestingDepth_Lifted_ReadsAVeryDeepTree()
    {
        const int Deep = 10_000;
        var limits = new ControlResourceLimits { MaximumNestingDepth = int.MaxValue, MaximumTagLength = int.MaxValue };

        await Assert.That(new BbCodeParser(Nested(Deep), limits).Parse().GetText()).IsEqualTo("x");
    }

    /// <summary>Verifies rendering a very deep tree under a lifted limit shows its word rather than overflowing the stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumNestingDepth_Lifted_RendersAVeryDeepTree()
    {
        const int Deep = 10_000;
        var limits = new ControlResourceLimits { MaximumNestingDepth = int.MaxValue, MaximumTagLength = int.MaxValue };
        await Assert.That(Rendered(Nested(Deep), limits).Contains('x')).IsTrue();
    }

    /// <summary>Verifies the depth setting alone decides how deep formatting goes, and deeper words still show.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rendering_FormatsAsDeepAsTheSettingSays()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Past = 40;

            // Each level of the tree holds its content in at most a span of its own.
            const int Extra = 2;
            Gen.Int[1, Past].Sample(
                static limit =>
                {
                    var block = new BBCodeBlock { ResourceLimits = new() { MaximumNestingDepth = limit }, BBCode = Nested(Past) };
                    var window = new Window { Content = block };
                    try
                    {
                        window.Show();
                        block.UpdateLayout();
                        DependencyObject? element = block.Inlines.FirstInline;
                        var levels = 0;
                        while (element is Span span)
                        {
                            levels++;
                            element = span.Inlines.FirstInline;
                        }

                        return levels >= limit
                            && levels <= limit + Extra
                            && new TextRange(block.ContentStart, block.ContentEnd).Text.Contains('x');
                    }
                    finally
                    {
                        window.Close();
                    }
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Gets whether a limit keeps a positive value and refuses any other.</summary>
    /// <param name="value">The value.</param>
    /// <param name="create">Makes limits with the value.</param>
    /// <param name="read">Reads the value back.</param>
    /// <returns>True when it does.</returns>
    private static bool Keeps(long value, Func<long, ControlResourceLimits> create, Func<ControlResourceLimits, long> read)
    {
        try
        {
            return read(create(value)) == value && value > 0;
        }
        catch (ArgumentOutOfRangeException)
        {
            return value <= 0;
        }
    }
}
