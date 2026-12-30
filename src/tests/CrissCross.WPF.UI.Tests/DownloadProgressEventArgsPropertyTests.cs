// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="DownloadProgressEventArgs"/>.</summary>
public sealed class DownloadProgressEventArgsPropertyTests
{
    /// <summary>The progress and the source are reported on the download progress event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Progress_IsThePercentageItWasGiven() =>
        await Assert.That(static () => Gen.Int[0, 100].Sample(static progress =>
        {
            object source = new();
            DownloadProgressEventArgs args = new(source, progress);
            return args.Progress == progress
                && ReferenceEquals(args.Source, source)
                && args.RoutedEvent == AnimationBehavior.DownloadProgressEvent;
        })).ThrowsNothing();
}
