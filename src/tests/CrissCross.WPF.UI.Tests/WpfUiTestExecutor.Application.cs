// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI.Builder;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Creates the application the control tests run under.</summary>
public sealed partial class WpfUiTestExecutor
{
    /// <summary>Creates an application with the library's control and theme dictionaries merged.</summary>
    /// <returns>The application.</returns>
    private static Application CreateApplication()
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.Resources.MergedDictionaries.Add(new Markup.ControlsDictionary());
        application.Resources.MergedDictionaries.Add(new Markup.ThemesDictionary());
        return application;
    }
}
