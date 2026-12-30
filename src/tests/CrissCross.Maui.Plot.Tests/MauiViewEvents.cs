// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Makes MAUI raise the events of a view that a platform raises.</summary>
internal static class MauiViewEvents
{
    /// <summary>Puts a view in a window, which raises its loaded event.</summary>
    /// <param name="view">The view. A view that is in a window already stays there.</param>
    internal static void Load(View view)
    {
        if (view.Parent is not null)
        {
            return;
        }

        _ = new Window(new ContentPage { Content = view });
    }

    /// <summary>Takes a view out of its window, which raises its unloaded event.</summary>
    /// <param name="view">The view. A view that is in no window is left alone.</param>
    internal static void Unload(View view)
    {
        if (view.Parent is not ContentPage page)
        {
            return;
        }

        page.Content = null;
    }

    /// <summary>Taps a view with a gesture of its own.</summary>
    /// <param name="view">The view.</param>
    /// <param name="position">Where the tap is, or null if the platform does not say.</param>
    internal static void Tap(View view, Point? position)
    {
        foreach (var recognizer in view.GestureRecognizers)
        {
            if (recognizer is TapGestureRecognizer { NumberOfTapsRequired: 1 } tap)
            {
                SendTapped(tap, view, position is { } point ? _ => point : null);
            }
        }
    }

    /// <summary>Raises the tapped event of a recognizer.</summary>
    /// <param name="recognizer">The recognizer.</param>
    /// <param name="sender">The view that was tapped.</param>
    /// <param name="getPosition">Gives the position of the tap.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "SendTapped")]
    private static extern void SendTapped(TapGestureRecognizer recognizer, View sender, Func<IElement?, Point?>? getPosition);
}
