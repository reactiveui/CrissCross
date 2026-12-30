// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Resources;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Looks up localized strings in a control's assembly resources.</summary>
/// <param name="controlType">The control type that identifies the assembly and resource name.</param>
/// <exception cref="ArgumentNullException"><paramref name="controlType"/> is null.</exception>
internal sealed partial class ResourceAccessor(Type controlType)
{
    /// <summary>Looks up a string using the current UI culture and its resource fallback.</summary>
    /// <param name="resourceName">The key to look up in the control's resource set.</param>
    /// <returns>The localized string, or null if no matching entry exists.</returns>
    internal string? GetLocalizedStringResource(string resourceName)
    {
        if (_state.ResourceManager is null)
        {
            var assembly = _controlType.Assembly;
            var assemblyName = assembly.GetName().Name;
            var baseName = $"{assemblyName}.Controls.{_controlType.Name}.Strings.Resources";
            ResourceManager? resourceManager = new(baseName, assembly);
            _state = _state with { ResourceManager = resourceManager };
        }

        return _state.ResourceManager.GetString(resourceName);
    }
}
