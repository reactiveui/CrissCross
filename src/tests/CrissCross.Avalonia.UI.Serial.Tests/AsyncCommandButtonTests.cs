// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.VisualTree;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaWorkflowTemplateFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>AsyncCommandButton</c>.</summary>
public sealed class AsyncCommandButtonTests
{
    /// <summary>Verifies the command button has a template and shows its content.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AsyncCommandButton_RendersItsContent()
    {
        const string Caption = "Import telemetry";
        var button = new Controls.AsyncCommandButton { Content = Caption };
        var window = new Window { Content = button };
        try
        {
            window.Show();
            window.UpdateLayout();
            await Assert.That(button.Template).IsNotNull();
            await Assert.That(HasText(button, Caption)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }
}
