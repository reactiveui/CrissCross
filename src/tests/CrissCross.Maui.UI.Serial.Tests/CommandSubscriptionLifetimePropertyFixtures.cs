// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>The setup the command subscription lifetime tests share.</summary>
internal static class CommandSubscriptionLifetimePropertyFixtures
{
    /// <summary>The most steps in one run.</summary>
    internal const int MostSteps = 16;

    /// <summary>The number of commands an app swaps between.</summary>
    internal const int Commands = 2;

    /// <summary>A step that raises the loaded event.</summary>
    internal const int Load = -3;

    /// <summary>A step that raises the unloaded event.</summary>
    internal const int Unload = -2;

    /// <summary>A step that takes the command away. Steps of zero and more set that command.</summary>
    internal const int Clear = -1;

    /// <summary>Drives a control and compares each command's listeners with what the steps allow.</summary>
    /// <param name="control">The control.</param>
    /// <param name="assign">Gives the control a command.</param>
    /// <param name="steps">The steps.</param>
    /// <returns>Whether only a loaded control's current command ever had a listener.</returns>
    internal static bool ListensOnlyWhileLoaded(View control, Action<RecordingCommand?> assign, int[] steps)
    {
        RecordingCommand[] commands = [new(), new()];
        RecordingCommand? current = null;
        var page = new ContentPage();
        _ = new Window(page) { Parent = new Application() };
        ((IPageController)page).SendAppearing();

        // A control that has not been shown yet listens, as one that is on screen does.
        var unloaded = false;
        foreach (var step in steps)
        {
            switch (step)
            {
                case Load:
                    {
                        page.Content = control;
                        unloaded = false;
                        break;
                    }

                case Unload:
                    {
                        unloaded |= page.Content is not null;
                        page.Content = null;
                        break;
                    }

                default:
                    {
                        current = step == Clear ? null : commands[step];
                        assign(current);
                        break;
                    }
            }

            foreach (var command in commands)
            {
                command.RaiseCanExecuteChanged();
                if (command.ListenerCount > 0 != (!unloaded && ReferenceEquals(command, current)))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
