// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using UiApplication = CrissCross.WinUI.UI.UiApplication;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Replaces one application resource until it is disposed.</summary>
internal sealed class ApplicationResourceOverride : IDisposable
{
    /// <summary>The key of the replaced resource.</summary>
    private readonly object _key;

    /// <summary>The resource that the key gave before, or null.</summary>
    private readonly object? _previous;

    /// <summary>Initializes a new instance of the <see cref="ApplicationResourceOverride"/> class.</summary>
    /// <param name="key">The key of the resource.</param>
    /// <param name="value">The replacement.</param>
    internal ApplicationResourceOverride(object key, object value)
    {
        _key = key;
        var resources = UiApplication.Current.Resources;
        _previous = resources.TryGetValue(key, out var previous) ? previous : null;
        resources[key] = value;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        var resources = UiApplication.Current.Resources;
        _ = resources.Remove(_key);

        // A resource of a merged dictionary shows again by itself, and one of the application is put back.
        if (_previous is null || resources.TryGetValue(_key, out _))
        {
            return;
        }

        resources[_key] = _previous;
    }
}
