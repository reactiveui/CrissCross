// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>SnackbarService</c> and its extension methods.</summary>
public sealed class SnackbarServicePropertyTests
{
    /// <summary>The longest generated display time in seconds. Zero selects the default.</summary>
    private const int LongestSeconds = 3600;

    /// <summary>The number of generated cases.</summary>
    private const int Cases = 25;

    /// <summary>Verifies every overload fills the snackbar with its arguments and the documented defaults.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_FillsTheSnackbar()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            // What each overload passes on: its display time, its appearance and its icon.
            Drawn<bool, bool, bool>[] passes =
            [
                Drawn.Of(false, false, false),
                Drawn.Of(false, true, false),
                Drawn.Of(false, false, true),
                Drawn.Of(true, false, false),
                Drawn.Of(true, true, false),
                Drawn.Of(true, false, true),
                Drawn.Of(true, true, true),
            ];
            Gen.Select(Gen.Int[0, passes.Length - 1], Gen.String, Gen.String, Gen.Enum<ControlAppearance>(), Gen.Int[0, LongestSeconds], Drawn.Of).Sample(
                (overload, title, message, appearance, seconds) =>
                {
                    using var presenter = new ExposedSnackbarPresenter();
                    var service = new SnackbarService { DefaultTimeOut = TimeSpan.FromHours(1) };
                    service.SetSnackbarPresenter(presenter);
                    var icon = new SymbolIcon { Symbol = SymbolRegular.Home24 };
                    var timeout = TimeSpan.FromSeconds(seconds);
                    Call(service, overload, title, message, appearance, icon, timeout);
                    var shown = presenter.OnScreen!;
                    var passed = passes[overload];
                    var expectedTimeout = passed.First && seconds != 0 ? timeout : service.DefaultTimeOut;
                    var expectedAppearance = passed.Second ? appearance : ControlAppearance.Secondary;
                    var expectedIcon = passed.Third ? icon : null;
                    return Equals(shown.Title, title) && Equals(shown.Content, message)
                        && shown.Appearance == expectedAppearance && ReferenceEquals(shown.Icon, expectedIcon)
                        && shown.Timeout == expectedTimeout;
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Calls one overload.</summary>
    /// <param name="service">The service.</param>
    /// <param name="overload">The overload to call.</param>
    /// <param name="title">The title.</param>
    /// <param name="message">The message.</param>
    /// <param name="appearance">The appearance.</param>
    /// <param name="icon">The icon.</param>
    /// <param name="timeout">The display time.</param>
    private static void Call(
        SnackbarService service,
        int overload,
        string title,
        string message,
        ControlAppearance appearance,
        IIconElement icon,
        TimeSpan timeout)
    {
        Action[] overloads =
        [
            () => service.Show(title, message),
            () => service.Show(title, message, appearance),
            () => service.Show(title, message, icon),
            () => service.Show(title, message, timeout),
            () => service.Show(title, message, appearance, timeout),
            () => service.Show(title, message, icon, timeout),
            () => service.Show(title, message, appearance, icon, timeout),
        ];
        overloads[overload]();
    }
}
