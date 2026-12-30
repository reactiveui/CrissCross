// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Markup;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Markup;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>UiApplication</c>.</summary>
public sealed class UiApplicationPropertyTests
{
    /// <summary>Verifies the current wrapper uses the application that holds the library resources.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Current_UsesTheApplication()
    {
        var application = System.Windows.Application.Current;
        var current = UiApplication.Current;
        await Assert.That(ReferenceEquals(current, UiApplication.Current)
            && current.IsApplication
            && ReferenceEquals(current.Resources, application.Resources)).IsTrue();
    }

    /// <summary>Verifies only an application with the library's resources is wrapped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LibraryApplication_NeedsTheLibraryResources()
    {
        var application = System.Windows.Application.Current;
        var plain = new ResourceDictionary();
        plain.MergedDictionaries.Add(new());
        await Assert.That(UiApplication.LibraryApplication(application, plain) is null
            && UiApplication.LibraryApplication(application, null) is null
            && ReferenceEquals(UiApplication.LibraryApplication(application, application.Resources), application)).IsTrue();
    }

    /// <summary>Verifies resources that cannot be loaded do not stop the caller.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryFill_ReportsAFailureWithoutThrowing() =>
        await Assert.That(static () => UiApplication.TryFill([], static _ => throw new InvalidOperationException("No resources.")))
            .ThrowsNothing();

    /// <summary>A wrapper without an application keeps its own main window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MainWindow_WithoutAnApplication_IsKept()
    {
        var wrapper = new UiApplication(null!);
        var window = new System.Windows.Window();
        wrapper.MainWindow = window;
        var kept = ReferenceEquals(wrapper.MainWindow, window);
        window.Close();
        await Assert.That(kept).IsTrue();
    }

    /// <summary>The window of an application that uses the library is set on the application too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MainWindow_IsSetOnTheApplicationToo()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var application = System.Windows.Application.Current;
            var previous = application.MainWindow;
            var themes = new ThemesDictionary();
            application.Resources.MergedDictionaries.Add(themes);
            var window = new Window();
            try
            {
                var wrapper = new UiApplication(application) { MainWindow = window };
                return ReferenceEquals(application.MainWindow, window) && ReferenceEquals(wrapper.MainWindow, window);
            }
            finally
            {
                application.MainWindow = previous;
                _ = application.Resources.MergedDictionaries.Remove(themes);
                window.Close();
            }
        }
    }
}
