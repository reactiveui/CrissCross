// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a <c>DateTimePicker</c> that no window shows.</summary>
public sealed partial class DateTimePickerTests
{
    /// <summary>A date and time picker outside a window takes its template.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DateTimePicker_TakesItsTemplate() => TemplateOutsideWindow.Apply(static () => new DateTimePicker());
}
