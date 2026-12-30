// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.WPF.UI.Gallery;

namespace CrissCross.WPF.UI.Tests;

/// <summary>Creates the gallery's own application, so its pages find their resources.</summary>
public sealed partial class WpfUiTestExecutor
{
    /// <summary>Creates the gallery application and loads its resources.</summary>
    /// <returns>The application.</returns>
    private static App CreateApplication()
    {
        var application = new App { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.InitializeComponent();
        return application;
    }
}
