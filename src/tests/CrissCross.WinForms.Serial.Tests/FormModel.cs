// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>A form under test beside a plain description of the settings its frame should have.</summary>
internal sealed class FormModel : IDisposable
{
    /// <summary>The names the frame has been given.</summary>
    private readonly List<string> _names = [];

    /// <summary>The expected back setting.</summary>
    private bool _enabled = true;

    /// <summary>The expected dock setting.</summary>
    private DockStyle _dock = DockStyle.Fill;

    /// <summary>The name the form should remember.</summary>
    private string? _configured;

    /// <summary>The name the frame should have.</summary>
    private string _frameName = string.Empty;

    /// <summary>Whether the form has loaded.</summary>
    private bool _loaded;

    /// <summary>Whether the form has been disposed.</summary>
    private bool _disposed;

    /// <summary>Gets the form under test.</summary>
    internal TestForm Form { get; } = new();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => Form.Dispose();

    /// <summary>Applies one operation to the form and to the description.</summary>
    /// <param name="step">The operation.</param>
    /// <param name="enabled">The new back setting.</param>
    /// <param name="dock">The new dock setting.</param>
    /// <param name="name">The new host name.</param>
    /// <returns>Whether the form still matches.</returns>
    internal bool Apply(FormStep step, bool enabled, DockStyle dock, string? name)
    {
        switch (step)
        {
            case FormStep.Enable:
                {
                    _enabled = enabled;
                    Form.NavigateBackIsEnabled = enabled;
                    break;
                }

            case FormStep.Dock:
                {
                    _dock = dock;
                    Form.NavigationFrameDock = dock;
                    break;
                }

            case FormStep.Rename:
                {
                    Rename(string.IsNullOrWhiteSpace(name) ? name : $"{name}{Guid.NewGuid():N}");
                    break;
                }

            case FormStep.Load:
                {
                    Load();
                    break;
                }

            case FormStep.Visit:
                {
                    _ = TestPages.Visit(Form, 1);
                    break;
                }

            case FormStep.Release:
                {
                    Form.ReleaseUnmanaged();
                    break;
                }

            default:
                {
                    _disposed = true;
                    Form.Dispose();
                    break;
                }
        }

        return Matches();
    }

    /// <summary>Checks that a loaded form still routes to its frame under its current name.</summary>
    /// <returns>Whether it does; true for a form that never loaded.</returns>
    internal bool RoutesIfLoaded()
    {
        if (!_loaded)
        {
            return true;
        }

        var page = TestPages.Visit(Form, 1)[0];
        return ReferenceEquals(((IViewFor)Form.NavigationFrame.Content!).ViewModel, page)
            && TestPages.IsRegistered(_frameName);
    }

    /// <summary>Checks that no name the frame ever had is still registered, and that the frame is empty.</summary>
    /// <returns>Whether the disposed form let go of everything.</returns>
    internal bool IsReleased()
    {
        foreach (var name in _names)
        {
            if (TestPages.IsRegistered(name))
            {
                return false;
            }
        }

        return Form.NavigationFrame.IsDisposed && Form.NavigationFrame.Controls.Count == 0 && Form.Controls.Count == 0;
    }

    /// <summary>Changes the host name.</summary>
    /// <param name="name">The new name.</param>
    private void Rename(string? name)
    {
        Form.HostName = name;
        _configured = string.IsNullOrWhiteSpace(name) ? null : name;
        ResolveFrameName();

        // A loaded form registers again, and so keeps the resolved name.
        if (!_loaded || _disposed)
        {
            return;
        }

        _configured = _frameName;
    }

    /// <summary>Raises the load event, as the framework does at most once before disposal.</summary>
    private void Load()
    {
        if (_loaded || _disposed)
        {
            return;
        }

        _loaded = true;
        Form.RaiseLoad();
        ResolveFrameName();
        _configured = _frameName;
    }

    /// <summary>Works out the frame's name from the remembered one.</summary>
    private void ResolveFrameName()
    {
        _frameName = NavigationHostNaming.Choose(_configured, string.Empty, nameof(NavigationForm), RuntimeHelpers.GetHashCode(Form));
        _names.Add(_frameName);
    }

    /// <summary>Compares the form with the description.</summary>
    /// <returns>Whether they match.</returns>
    private bool Matches() =>
        Form.NavigateBackIsEnabled == _enabled
        && Form.NavigationFrame.NavigateBackIsEnabled == _enabled
        && Form.NavigationFrameDock == _dock
        && Form.NavigationFrame.Dock == _dock
        && Form.HostName == (_configured ?? string.Empty)
        && Form.NavigationFrame.HostName == _frameName
        && Form.NavigationFrame.IsDisposed == _disposed;
}
