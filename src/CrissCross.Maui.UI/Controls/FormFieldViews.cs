// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>The views of the template of a form field.</summary>
/// <param name="Header">The view that holds the field header.</param>
/// <param name="HeaderText">The label that shows a header that is not a view.</param>
/// <param name="Required">The label that marks the field as required.</param>
/// <param name="Helper">The label that shows the helper text.</param>
/// <param name="Status">The label that states the validation state in words, so that it does not rely on color.</param>
/// <param name="Rail">The colored state bar beside the input.</param>
/// <param name="Messages">The layout that holds the validation messages.</param>
internal readonly record struct FormFieldViews(
    ContentView Header,
    Label HeaderText,
    Label Required,
    Label Helper,
    Label Status,
    BoxView Rail,
    VerticalStackLayout Messages);
