// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
using CrissCross.Reactive.Avalonia.UI.Storage;
using BarControl = CrissCross.Reactive.Avalonia.UI.Controls.AppBar;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
using CrissCross.Avalonia.UI.Storage;
using BarControl = CrissCross.Avalonia.UI.Controls.AppBar;
#endif
using static CrissCross.Avalonia.UI.Tests.AbsentPartPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>MessageBox</c>.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>Checks a message box ignores a click from a button that is not part of its template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MessageBox_IgnoresClicksFromItsContent()
    {
        string[] names = ["PART_PrimaryButton", "PART_SecondaryButton", "PART_CloseButton"];

        Gen.Int[0, names.Length - 1].Sample(
            index =>
            {
                var button = new global::Avalonia.Controls.Button { Name = names[index] };
                var box = new ClickedBox { Content = button };
                using var host = new ControlHost(new global::Avalonia.Controls.Border());
                box.Show();
                Dispatcher.UIThread.RunJobs();
                button.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                var clicks = box.Clicks;
                box.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent, new object()));
                clicks += box.Clicks;
                box.Close();
                return clicks == 0;
            },
            iter: AbsentPartPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(names.Length).IsEqualTo(Enum.GetValues<MessageBoxButton>().Length);
    }
}
