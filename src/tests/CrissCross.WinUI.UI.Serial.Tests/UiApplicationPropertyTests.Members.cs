// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NativeWindow = Microsoft.UI.Xaml.Window;
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativeWindow = Microsoft.UI.Xaml.Window;
using UiApplication = CrissCross.WinUI.UI.UiApplication;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>UiApplication</c>.</summary>
public sealed class UiApplicationPropertyTests
{
    /// <summary>Each window is listed once, however often it is registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentAndWindowsAndRegisterWindow_ListEachWindowOnce() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[1, 3],
            static (_, times) =>
            {
                var application = UiApplication.Current;
                var window = OpenedWindows.Track(new NativeWindow());
                var before = application.Windows.Count;
                application.RegisterWindow(null);
                for (var index = 0; index < times; index++)
                {
                    application.RegisterWindow(window);
                }

                var added = application.Windows.Count == before + 1 && ReferenceEquals(application.Windows[^1], window)
                    && ReferenceEquals(application, UiApplication.Current);
                window.Close();
                return added;
            })).IsTrue();
}
