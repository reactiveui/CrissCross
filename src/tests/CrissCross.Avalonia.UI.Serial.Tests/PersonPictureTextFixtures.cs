// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the person picture text tests share.</summary>
internal static class PersonPictureTextFixtures
{
    /// <summary>A badge number too large to write in full.</summary>
    internal const int TooManyToWrite = 120;

    /// <summary>Puts the picture in a window so that its template is applied.</summary>
    /// <param name="picture">The picture.</param>
    /// <returns>The window.</returns>
    internal static global::Avalonia.Controls.Window Show(PersonPicture picture)
    {
        var window = new global::Avalonia.Controls.Window { Content = picture };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    /// <summary>Reads the text of a named part.</summary>
    /// <param name="picture">The picture.</param>
    /// <param name="name">The part name.</param>
    /// <returns>The text.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string? Text(PersonPicture picture, string name) =>
        Part<global::Avalonia.Controls.TextBlock>(picture, name).Text;

    /// <summary>Finds a named part of the template.</summary>
    /// <typeparam name="T">The part type.</typeparam>
    /// <param name="picture">The picture.</param>
    /// <param name="name">The part name.</param>
    /// <returns>The part.</returns>
    /// <exception cref="InvalidOperationException">The template has no such part.</exception>
    internal static T Part<T>(PersonPicture picture, string name)
        where T : StyledElement
    {
        foreach (var visual in picture.GetVisualDescendants())
        {
            if (visual is T part && part.Name == name)
            {
                return part;
            }
        }

        throw new InvalidOperationException(name);
    }
}
