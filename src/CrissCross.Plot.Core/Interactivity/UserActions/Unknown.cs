// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity.UserActions;

/// <summary>Represents a user action that has no recognized input type.</summary>
/// <param name="Device">The input device identifier.</param>
/// <param name="Description">An optional description of the action.</param>
[System.Diagnostics.DebuggerDisplay("Unknown: {Device}")]
public record struct Unknown(string Device, string? Description) : IUserAction
{
    /// <summary>Gets the input device identifier.</summary>
    public string Device { get; } = Device;

    /// <summary>Gets the action description, or an empty string when no description is available.</summary>
    public string Description { readonly get => field ?? string.Empty; private init; } = Description;

    /// <summary>Gets or sets the UTC time when this action was recorded.</summary>
    public DateTimeOffset DateTime { get; set; } = UserActionTimestamp.UtcNow;
}
