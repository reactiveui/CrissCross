// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System.Text.Json;

namespace CrissCross.ControlRules;

/// <summary>Reads JSON numbers. A number too large for a double reads as infinity.</summary>
internal static class JsonNumbers
{
    /// <summary>Reads a number that is not a whole number.</summary>
    /// <param name="element">A number element.</param>
    /// <returns>The <see cref="double"/>, or null when it fits none.</returns>
    internal static object? ReadDouble(JsonElement element) => element.GetDouble();
}
#endif
