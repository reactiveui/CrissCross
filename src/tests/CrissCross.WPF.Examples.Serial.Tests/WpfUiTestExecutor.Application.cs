// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using ReactiveUI.Builder;

namespace CrissCross.WPF.UI.Tests;

/// <summary>Creates an application with the resources the examples merge in their own application files.</summary>
public sealed partial class WpfUiTestExecutor
{
    /// <summary>Creates the application.</summary>
    /// <returns>The application.</returns>
    private static Application CreateApplication()
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        var resources = application.Resources.MergedDictionaries;
        resources.Add(new Markup.ControlsDictionary());
        resources.Add(new Markup.ThemesDictionary());
        resources.Add(new CrissCrossWpfDictionary());
        resources.Add(new() { Source = new("pack://application:,,,/CrissCross.WPF.Example;component/SplitNavigationWindowStyle.xaml") });
        return application;
    }
}
