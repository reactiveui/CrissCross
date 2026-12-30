// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Configuration;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>The key function, the save condition and the callbacks.</summary>
/// <param name="IdFunc">Builds the storage key for a tracked object.</param>
/// <param name="CanPersistFunc">Decides whether to save an object's settings.</param>
/// <param name="ApplyingProperty">The action to call before restoring a stored property value.</param>
/// <param name="PersistingProperty">The action to call before saving a property value.</param>
/// <param name="Applied">The action to call after applying settings or defaults.</param>
/// <param name="Persisted">The action to call after saving settings.</param>
internal readonly record struct TrackingState(
    Func<object, string>? IdFunc,
    Func<object, bool> CanPersistFunc,
    Action<object, PropertyOperationData>? ApplyingProperty,
    Action<object, PropertyOperationData>? PersistingProperty,
    Action<object>? Applied,
    Action<object>? Persisted);
