// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using DownloadProgressEventArgs = CrissCross.Reactive.WinUI.UI.Controls.DownloadProgressEventArgs;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DownloadProgressEventArgs = CrissCross.WinUI.UI.Controls.DownloadProgressEventArgs;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the members of <c>DownloadProgressEventArgs</c>.</summary>
public sealed class DownloadProgressEventArgsPropertyTests
{
    /// <summary>Verifies the source stays, and progress and handling are what were last set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_AndProgressAndHandled_FollowTheArgumentsAndTheLastSetting() =>
        await Assert.That(static () => Gen.Select(
                Gen.Int,
                Gen.Int,
                Gen.Int.Array,
                static (source, progress, later) => new SourceAndProgress(source, progress, later))
            .Sample(static input =>
            {
                object source = input.Source;
                var made = new DownloadProgressEventArgs(source, input.Progress);
                var starts = !made.Handled && made.Progress == input.Progress;
                var follows = Array.TrueForAll(input.Later, value =>
                {
                    made.Progress = value;
                    made.Handled = int.IsOddInteger(value);
                    return made.Progress == value && made.Handled == int.IsOddInteger(value);
                });
                return starts && follows && ReferenceEquals(made.Source, source);
            })).ThrowsNothing();

    /// <summary>The arguments and the values set in turn.</summary>
    /// <param name="Source">The source.</param>
    /// <param name="Progress">The first progress.</param>
    /// <param name="Later">The later values.</param>
    private readonly record struct SourceAndProgress(int Source, int Progress, int[] Later);
}
