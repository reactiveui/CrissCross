// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SnackbarServiceExtensions</c> against a service that records what it is asked.</summary>
public sealed class SnackbarServiceExtensionsPropertyTests
{
    /// <summary>Verifies each form of <c>Show</c> fills in the appearance and the time it was not given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_FillsInWhatWasNotGiven()
    {
        const int Longest = 1000;
        Gen.Select(Gen.String, Gen.String, Gen.Enum<ControlAppearance>(), Gen.Int[1, Longest], Gen.Int[1, Longest], Drawn.Of)
            .Sample(static (title, message, appearance, standard, given) =>
            {
                var service = new RecordingService { DefaultTimeOut = TimeSpan.FromSeconds(standard) };
                var timeout = TimeSpan.FromSeconds(given);
                service.Show(title, message);
                service.Show(title, message, appearance);
                service.Show(title, message, timeout);
                service.Show(title, message, appearance, timeout);
                service.Show(title, message, (IIconElement)null!);
                service.Show(title, message, (IIconElement)null!, timeout);
                Drawn<string, string, ControlAppearance, TimeSpan>[] expected =
                [
                    Drawn.Of(title, message, ControlAppearance.Secondary, service.DefaultTimeOut),
                    Drawn.Of(title, message, appearance, service.DefaultTimeOut),
                    Drawn.Of(title, message, ControlAppearance.Secondary, timeout),
                    Drawn.Of(title, message, appearance, timeout),
                    Drawn.Of(title, message, ControlAppearance.Secondary, service.DefaultTimeOut),
                    Drawn.Of(title, message, ControlAppearance.Secondary, timeout),
                ];
                return service.Shown.SequenceEqual(expected);
            });
        await Task.CompletedTask;
    }

    /// <summary>A snackbar service that keeps what it is asked to show.</summary>
    private sealed class RecordingService : ISnackbarService
    {
        /// <inheritdoc/>
        public TimeSpan DefaultTimeOut { get; set; }

        /// <summary>Gets what was shown, in order.</summary>
        internal List<Drawn<string, string, ControlAppearance, TimeSpan>> Shown { get; } = [];

        /// <inheritdoc/>
        public void SetSnackbarPresenter(SnackbarPresenter contentPresenter) => throw new NotSupportedException();

        /// <inheritdoc/>
        public SnackbarPresenter GetSnackbarPresenter() => throw new NotSupportedException();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Show(string title, string message, ControlAppearance appearance, IIconElement? icon, TimeSpan timeout) =>
            Shown.Add(Drawn.Of(title, message, appearance, timeout));
    }
}
