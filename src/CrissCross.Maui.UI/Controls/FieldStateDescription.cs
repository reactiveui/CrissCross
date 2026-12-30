// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>How a form field shows its validation state.</summary>
/// <param name="Text">The status text, empty for the normal state.</param>
/// <param name="Resource">The key of the color resource.</param>
internal readonly record struct FieldStateDescription(string Text, string Resource);
