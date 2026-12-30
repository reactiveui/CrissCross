// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>The kind of value a chart setting holds, which decides how its text is read.</summary>
internal enum SettingKind
{
    /// <summary>Any text.</summary>
    Text = 0,

    /// <summary>On or off.</summary>
    Flag = 1,

    /// <summary>A finite number.</summary>
    Number = 2,

    /// <summary>A finite number that is not negative and fits a <see cref="float"/>, such as a line width.</summary>
    Size = 3,

    /// <summary>A whole number above zero.</summary>
    Count = 4,

    /// <summary>A whole number above zero, or nothing.</summary>
    OptionalCount = 5,

    /// <summary>One of a fixed set of values.</summary>
    Choice = 6,
}
