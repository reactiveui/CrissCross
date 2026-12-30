// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Properties of <see cref="NavigationWindowHosting"/>.</summary>
[TestExecutor<WpfNavigationTestExecutor>]
public sealed class NavigationWindowHostingPropertyTests
{
    /// <summary>Verifies the hosting style gives any window a frame, and no frame before it is applied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindFrame_AnyWindowName_FindsTheFrameOfTheHostStyle()
    {
        var checkedInputs = 0;
        Gen.String[Gen.Char['a', 'z'], 0, 8].Sample(
            windowName =>
            {
                checkedInputs++;
                var window = new PlainHostWindow { Name = windowName };
                var before = NavigationWindowHosting.FindFrame(window);
                window.Style = (System.Windows.Style)window.FindResource(NavigationWindowHosting.HostStyleKey);
                _ = window.ApplyTemplate();
                var after = NavigationWindowHosting.FindFrame(window);
                window.Close();

                return before is null && after is not null;
            },
            iter: 10,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the frame takes the stored name, else the window name, else a generated one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_AnyNames_NamesAndRegistersTheFrame()
    {
        var checkedInputs = 0;
        var names = Gen.OneOf(Gen.Const((string?)null), Gen.Const((string?)" "), Gen.String[Gen.Char['a', 'z'], 1, 8].Select(static x => (string?)x));
        Gen.Select(names, Gen.OneOf(Gen.Const(string.Empty), Gen.String[Gen.Char['a', 'z'], 1, 8]), Drawn.Of).Sample(
            (storedName, windowName) =>
            {
                checkedInputs++;
                var window = new PlainHostWindow { Name = windowName, RouteName = string.IsNullOrWhiteSpace(storedName) ? null : storedName };
                using var frame = new ViewModelRoutedViewHost();
                NavigationHostNameState state = new(storedName, false);

                NavigationWindowHosting.Register(window, frame, ref state);
                var registered = HostOwner.IsRegistered(frame.HostName);
                window.Close();

                var isStored = !string.IsNullOrWhiteSpace(storedName);
                var expected = isStored ? storedName! : windowName;
                var named = expected.Length == 0
                    ? frame.HostName.StartsWith("__crisscross_navhost_NavigationWindow_", StringComparison.Ordinal)
                    : frame.HostName == expected;
                return registered
                    && named
                    && state.Name == frame.HostName
                    && state.IsGenerated == (!isStored && windowName.Length == 0);
            },
            iter: 50,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
