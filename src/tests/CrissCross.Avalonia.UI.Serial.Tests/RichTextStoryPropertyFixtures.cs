// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text story tests share.</summary>
internal static class RichTextStoryPropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 200;

    /// <summary>The most rows and cells a generated table has.</summary>
    internal const int MostCells = 6;

    /// <summary>The most of one colour.</summary>
    internal const int Full = 255;

    /// <summary>The whole of a percentage.</summary>
    internal const int Hundred = 100;

    /// <summary>The number of links in the story.</summary>
    internal const int StoryLinks = 2;

    /// <summary>A story with a link, an image, a table holding a link, and a blank run.</summary>
    internal const string Story =
        "<p><a href='https://e.com/'>link</a> <img src='data:image/png;base64,AA'><img src='data:image/png;base64,AA' alt='named'></p>"
        + "<table><tr><th><a href='https://e.com/2'>in</a></th><td colspan='2'>x</td></tr></table><p> </p>";

    /// <summary>Walks a story element and its children, invoking links.</summary>
    /// <param name="peer">The element.</param>
    /// <param name="isShown">Whether the window is shown.</param>
    /// <param name="links">The links invoked.</param>
    /// <returns><see langword="true"/> when every element answers for its role.</returns>
    internal static bool Answers(AutomationPeer peer, bool isShown, ref int links)
    {
        var role = peer.GetAutomationControlType();
        var isLink = role == AutomationControlType.Hyperlink;
        var story = (RichTextStoryAutomationPeer)peer;
        if (isLink)
        {
            story.Invoke();
            links++;
        }

        var result = (isLink || Refuses(story.Invoke))
            && Refuses(() => story.SetValue("x"))
            && story.IsReadOnly
            && DescribesItsRole(peer, role)
            && (isShown || peer.IsOffscreen());
        peer.SetFocus();
        _ = peer.GetBoundingRectangle();
        _ = peer.IsOffscreen();
        _ = peer.GetProvider<IValueProvider>();
        foreach (var child in peer.GetChildren())
        {
            result &= Answers(child, isShown, ref links);
        }

        return result;
    }

    /// <summary>Gets whether an element's help, status, providers and focus suit its role.</summary>
    /// <param name="peer">The element.</param>
    /// <param name="role">Its role.</param>
    /// <returns><see langword="true"/> when they do.</returns>
    internal static bool DescribesItsRole(AutomationPeer peer, AutomationControlType role)
    {
        var isLink = role == AutomationControlType.Hyperlink;
        return peer.GetHelpText() is { Length: > 0 } == isLink
            && (peer.GetItemStatus() is { Length: > 0 }) == (role == AutomationControlType.DataItem)
            && peer.GetProvider<IInvokeProvider>() is not null == isLink
            && peer.GetClassName() == "RichTextPageStory"
            && !peer.IsKeyboardFocusable()
            && !peer.HasKeyboardFocus();
    }

    /// <summary>Gets whether an action is refused.</summary>
    /// <param name="action">The action.</param>
    /// <returns><see langword="true"/> when it throws <see cref="InvalidOperationException"/>.</returns>
    internal static bool Refuses(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }
}
