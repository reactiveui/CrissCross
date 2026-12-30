// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using Border = System.Windows.Controls.Border;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the window commands and templates that lack parts.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>Verifies each window command is offered for the resize modes that allow it and does its work.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SystemCommands_FollowTheResizeMode()
    {
        await Assert.That(await ReadAsync()).IsEqualTo("done");

        static async Task<string> ReadAsync()
        {
            var window = new ModernWindow();
            var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            window.Closed += (_, _) => closed.TrySetResult();
            window.Show();
            foreach (var mode in Gen.Enum<ResizeMode>().Array[10].Single())
            {
                window.ResizeMode = mode;
                if (SystemCommands.MinimizeWindowCommand.CanExecute(null, window) == (mode != ResizeMode.NoResize)
                    && SystemCommands.MaximizeWindowCommand.CanExecute(null, window) == (mode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip))
                {
                    continue;
                }

                window.Close();
                return $"offered wrongly for {mode}";
            }

            window.ResizeMode = ResizeMode.CanResize;
            Drawn<RoutedCommand, WindowState>[] steps =
            [
                Drawn.Of(SystemCommands.MaximizeWindowCommand, WindowState.Maximized),
                Drawn.Of(SystemCommands.RestoreWindowCommand, WindowState.Normal),
                Drawn.Of(SystemCommands.MinimizeWindowCommand, WindowState.Minimized),
            ];
            foreach (var (command, state) in steps)
            {
                command.Execute(null, window);
                if (await UiWait.Until(window, () => window.WindowState == state, Window.WindowStateProperty))
                {
                    continue;
                }

                window.Close();
                return $"not {state}";
            }

            SystemCommands.CloseWindowCommand.Execute(null, window);
            return await UiWait.Within(closed.Task) ? "done" : "still open";
        }
    }

    /// <summary>Verifies templates that lack some or all of the window's parts are accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_AcceptsATemplateWithoutItsParts()
    {
        var plain = new FrameworkElementFactory(typeof(Border)) { Name = "WindowBorder" };
        System.Windows.Controls.ControlTemplate?[] templates =
        [
            null,
            new(typeof(ModernWindow)),
            new(typeof(ModernWindow)) { VisualTree = plain },
        ];
        await Assert.That(Array.TrueForAll(templates, static template =>
        {
            using var window = new ModernWindow { Template = template };
            try
            {
                _ = window.ApplyTemplate();
                window.OnApplyTemplate();
                return window.BrowseBack is not null;
            }
            finally
            {
                window.Close();
            }
        })).IsTrue();
    }
}
