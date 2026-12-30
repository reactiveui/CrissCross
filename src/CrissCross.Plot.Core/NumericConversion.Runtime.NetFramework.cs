// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <content>The .NET Framework has no optimization option.</content>
[ExcludeFromCodeCoverage]
public static partial class NumericConversion
{
    /// <summary>The method implementation options used by numeric conversion methods.</summary>
    internal const MethodImplOptions ImplOptions = MethodImplOptions.AggressiveInlining;
}
#endif
