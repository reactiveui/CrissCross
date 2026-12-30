// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Names a navigation menu item that was given no page tag.</summary>
internal static class PageTags
{
    /// <summary>Gets the tag an item takes from its content.</summary>
    /// <param name="content">The content of the item.</param>
    /// <returns>Text content as it is; the lower-case, trimmed name of any other content; or an empty string.</returns>
    internal static string FromContent(object? content) =>
        content as string ?? $"{content}".ToLowerInvariant().Trim();
}
