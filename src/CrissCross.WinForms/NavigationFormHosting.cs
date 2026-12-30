// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinForms;
#else
namespace CrissCross.WinForms;
#endif

/// <summary>What a navigation form does with its navigation frame.</summary>
public static class NavigationFormHosting
{
    /// <summary>The kind of owner named in a made-up host name.</summary>
    private const string OwnerKind = "NavigationForm";

    /// <summary>The client width of a new form.</summary>
    private const int DefaultWidth = 800;

    /// <summary>The client height of a new form.</summary>
    private const int DefaultHeight = 450;

    /// <summary>Gets the title of a new navigation form.</summary>
    public static string DefaultTitle => OwnerKind;

    /// <summary>Gets the client size of a new navigation form.</summary>
    public static Size DefaultClientSize => new(DefaultWidth, DefaultHeight);

    /// <summary>Creates a frame that fills the form and permits back navigation.</summary>
    /// <returns>The frame.</returns>
    public static ViewModelRoutedViewHost CreateFrame() => new() { NavigateBackIsEnabled = true, Dock = DockStyle.Fill };

    /// <summary>Stores a new host name and, on a loaded form, registers the frame under it.</summary>
    /// <typeparam name="TForm">The form type.</typeparam>
    /// <param name="form">The form.</param>
    /// <param name="frame">The form's frame.</param>
    /// <param name="state">The form's host state.</param>
    /// <param name="hostName">The new name. A blank name falls back to the form's control name.</param>
    public static void Rename<TForm>(TForm form, ViewModelRoutedViewHost frame, ref FormHostState state, string? hostName)
        where TForm : Form, ISetNavigation
    {
        ArgumentExceptionHelper.ThrowIfNull(form);
        ArgumentExceptionHelper.ThrowIfNull(frame);
        state = state with { HostName = string.IsNullOrWhiteSpace(hostName) ? null : hostName };
        frame.HostName = ChooseName(form, state.HostName);

        // Registration is by name, so a renamed host stops receiving requests until it registers again.
        if (!state.IsRegistered || form.IsDisposed)
        {
            return;
        }

        state = state with { HostName = frame.HostName };
        form.SetMainNavigationHost(frame);
    }

    /// <summary>Names the frame, registers it outside the designer and adds it to a form that is loading.</summary>
    /// <typeparam name="TForm">The form type.</typeparam>
    /// <param name="form">The form.</param>
    /// <param name="frame">The form's frame.</param>
    /// <param name="state">The form's host state.</param>
    /// <param name="isDesignMode">Whether the form is open in a designer.</param>
    public static void Attach<TForm>(TForm form, ViewModelRoutedViewHost frame, ref FormHostState state, bool isDesignMode)
        where TForm : Form, ISetNavigation
    {
        ArgumentExceptionHelper.ThrowIfNull(form);
        ArgumentExceptionHelper.ThrowIfNull(frame);
        var hostName = ChooseName(form, state.HostName);
        state = state with { HostName = hostName };
        frame.HostName = hostName;
        if (string.IsNullOrWhiteSpace(frame.Name))
        {
            frame.Name = hostName;
        }

        if (!isDesignMode)
        {
            state = state with { IsRegistered = true };
            form.SetMainNavigationHost(frame);
        }

        form.Controls.Add(frame);
    }

    /// <summary>Chooses the stored name, then the form's name, then a name made for this instance.</summary>
    /// <param name="form">The form.</param>
    /// <param name="storedName">The stored name.</param>
    /// <returns>The host name.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string ChooseName(Form form, string? storedName) =>
        NavigationHostNaming.Choose(storedName, form.Name, OwnerKind, RuntimeHelpers.GetHashCode(form));
}
