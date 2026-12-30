// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Exercises <see cref="NavigationFormHosting"/> on a form of another type.</summary>
public sealed class NavigationFormHostingTests
{
    /// <summary>The client width of a new form.</summary>
    private const int Width = 800;

    /// <summary>The client height of a new form.</summary>
    private const int Height = 450;

    /// <summary>Verifies the defaults of a new navigation form and its frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Defaults_MatchANewNavigationForm()
    {
        using var frame = NavigationFormHosting.CreateFrame();

        var frameIsDefault = frame.NavigateBackIsEnabled == true && frame.Dock == DockStyle.Fill;

        await Assert.That(frameIsDefault).IsTrue();
        await Assert.That(NavigationFormHosting.DefaultTitle).IsEqualTo("NavigationForm");
        await Assert.That(NavigationFormHosting.DefaultClientSize).IsEqualTo(new(Width, Height));
    }

    /// <summary>Verifies a loading form names, registers and holds its frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Attach_OutsideTheDesigner_RegistersAndAddsTheFrame()
    {
        var name = $"Attached{Guid.NewGuid():N}";
        using var form = new PlainHostForm { Name = name };
        using var frame = NavigationFormHosting.CreateFrame();
        FormHostState state = default;

        NavigationFormHosting.Attach(form, frame, ref state, false);

        var held = form.Controls.Contains(frame)
            && frame.Name == name
            && state == new FormHostState(name, true)
            && TestPages.IsRegistered(name);

        await Assert.That(held).IsTrue();
    }

    /// <summary>Verifies a form in the designer holds its frame without registering it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Attach_InTheDesigner_DoesNotRegister()
    {
        var name = $"Designed{Guid.NewGuid():N}";
        using var form = new PlainHostForm();
        using var frame = NavigationFormHosting.CreateFrame();
        frame.Name = "Kept";
        FormHostState state = new(name, false);

        NavigationFormHosting.Attach(form, frame, ref state, true);

        var held = form.Controls.Contains(frame)
            && frame.Name == "Kept"
            && frame.HostName == name
            && state == new FormHostState(name, false)
            && !TestPages.IsRegistered(name);

        await Assert.That(held).IsTrue();
    }

    /// <summary>Verifies only a registered form that still exists registers its new name.</summary>
    /// <param name="registered">Whether the form has registered its frame.</param>
    /// <param name="disposed">Whether the form is disposed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, false)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task Rename_RegistersOnlyALiveRegisteredForm(bool registered, bool disposed)
    {
        var name = $"Renamed{Guid.NewGuid():N}";
        using var form = new PlainHostForm();
        using var frame = NavigationFormHosting.CreateFrame();
        FormHostState state = new(null, registered);
        if (disposed)
        {
            // Closing a form that has no window yet disposes it.
            form.Close();
        }

        NavigationFormHosting.Rename(form, frame, ref state, name);

        var found = frame.HostName == name && state.HostName == name && TestPages.IsRegistered(name);

        await Assert.That(found).IsEqualTo(registered && !disposed);
    }
}
