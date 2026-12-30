// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using ControlAppearance = CrissCross.Reactive.WinUI.UI.Controls.ControlAppearance;
using Snackbars = CrissCross.Reactive.WinUI.UI.Extensions.SnackbarServiceExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ControlAppearance = CrissCross.WinUI.UI.Controls.ControlAppearance;
using Snackbars = CrissCross.WinUI.UI.Extensions.SnackbarServiceExtensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>SnackbarServiceExtensions</c>.</summary>
public sealed class SnackbarServiceExtensionsPropertyTests
{
    /// <summary>The form that takes an appearance.</summary>
    private const int WithAppearance = 1;

    /// <summary>The form that takes an icon.</summary>
    private const int WithIcon = 2;

    /// <summary>The form that takes a time.</summary>
    private const int WithTime = 3;

    /// <summary>The form that takes an appearance and a time.</summary>
    private const int WithAppearanceAndTime = 4;

    /// <summary>Each form passes what it is given and fills the rest with the defaults.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_PassesTheArgumentsAndDefaults() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[0, 5], Gen.String[Gen.Char['a', 'z'], 0, 4], Gen.Enum<ControlAppearance>(), Gen.Int[1, 60], Drawn.Of),
            static (_, input) =>
            {
                var (form, title, appearance, seconds) = input;
                var service = new TestSnackbarService();
                var time = TimeSpan.FromSeconds(seconds);
                var icon = new SymbolIcon();
                var expected = new ShownSnackbar(title, "text", ControlAppearance.Secondary, service.DefaultTimeOut);
                switch (form)
                {
                    case 0:
                    {
                        Snackbars.Show(service, title, "text");
                        break;
                    }

                    case WithAppearance:
                    {
                        Snackbars.Show(service, title, "text", appearance);
                        expected = expected with { Appearance = appearance };
                        break;
                    }

                    case WithIcon:
                    {
                        Snackbars.Show(service, title, "text", icon);
                        break;
                    }

                    case WithTime:
                    {
                        Snackbars.Show(service, title, "text", time);
                        expected = expected with { Timeout = time };
                        break;
                    }

                    case WithAppearanceAndTime:
                    {
                        Snackbars.Show(service, title, "text", appearance, time);
                        expected = expected with { Appearance = appearance };
                        expected = expected with { Timeout = time };
                        break;
                    }

                    default:
                    {
                        Snackbars.Show(service, title, "text", icon, time);
                        expected = expected with { Timeout = time };
                        break;
                    }
                }

                return service.Shown == expected;
            })).IsTrue();
}
