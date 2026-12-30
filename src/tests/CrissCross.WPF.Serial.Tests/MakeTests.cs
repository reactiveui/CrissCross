// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Exercises the single instance guard. Named events are process-wide, so every name is unique.</summary>
public sealed class MakeTests
{
    /// <summary>Verifies an activation request is safe without a main window, with one, and without an application.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TestExecutor<STAThreadExecutor>]
    public async Task OnActivationRequested_BeforeAndAfterTheMainWindow_DoesNotFail()
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        var failures = 0;
        app.DispatcherUnhandledException += (_, args) =>
        {
            failures++;
            args.Handled = true;
        };

        Make.OnActivationRequested(null, false);
        app.MainWindow = null;
        Make.OnActivationRequested(app, false);
        WpfTestPump.Drain();

        var window = new Window();
        window.Show();
        app.MainWindow = window;
        Make.OnActivationRequested(app, false);
        WpfTestPump.Drain();

        // The application stays alive: shutting it down would stop later tests from showing windows.
        window.Close();

        await Assert.That(failures).IsEqualTo(0);
    }
}
