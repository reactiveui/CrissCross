// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Where the tokenizer is in the content of a script.</summary>
internal enum ScriptState
{
    /// <summary>Plain script.</summary>
    Data = 0,

    /// <summary>Inside a comment in the script.</summary>
    Escaped = 1,

    /// <summary>Inside a script tag inside such a comment, where an end tag does not end the script.</summary>
    DoubleEscaped = 2,
}
