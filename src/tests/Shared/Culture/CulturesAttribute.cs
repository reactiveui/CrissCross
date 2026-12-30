// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core;
using TUnit.Core.Interfaces;

namespace CrissCross.Testing;

/// <summary>
/// Runs a test once under each named culture. TUnit's <c>[Culture]</c> attribute is itself a test executor and only
/// one executor applies to a test, so it cannot name several cultures or share a test with a UI thread executor.
/// This attribute wraps whichever executor the test has, and sets the culture on the thread the body runs on.
/// </summary>
/// <param name="names">The culture names, where an empty name is the invariant culture. No names means
/// <see cref="Standard"/>.</param>
[AttributeUsage(AttributeTargets.Method)]
[System.Diagnostics.DebuggerDisplay("Cultures: {Names.Count}")]
public sealed class CulturesAttribute(params string[] names) : Attribute, ITestRegisteredEventReceiver, ITestStartEventReceiver
{
    /// <summary>The key of the registered test in the state of a test.</summary>
    private const string RegisteredTestKey = "CrissCross.Testing.Cultures";

    /// <summary>
    /// Gets the cultures a test runs under when it names none: dot and comma decimals, space grouping, dotless i
    /// casing, year first dates and the invariant culture.
    /// </summary>
    public static IReadOnlyList<string> Standard { get; } = (string[])["en-US", "de-DE", "fr-FR", "tr-TR", "ja-JP", string.Empty];

    /// <summary>Gets the cultures whose calendar and digits are not the Gregorian ones of <see cref="Standard"/>.</summary>
    public static IReadOnlyList<string> OtherCalendarCultures { get; } = (string[])["th-TH", "ar-SA"];

    /// <summary>Gets or sets a value indicating whether the test also runs under <see cref="OtherCalendarCultures"/>.</summary>
    public bool OtherCalendars { get; set; }

    /// <summary>Gets the cultures the test runs under.</summary>
    public IReadOnlyList<string> Names
    {
        get
        {
            var named = names.Length == 0 ? Standard : names;
            return OtherCalendars ? (string[])[.. named, .. OtherCalendarCultures] : named;
        }
    }

    /// <inheritdoc/>
    public int Order => 0;

    /// <inheritdoc/>
    public ValueTask OnTestRegistered(TestRegisteredContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.StateBag[RegisteredTestKey] = context.DiscoveredTest;
        return default;
    }

    /// <inheritdoc/>
    public ValueTask OnTestStart(TestContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        // The executor is replaced when the test starts, because executor attributes are applied after this one
        // during registration. A retried test starts again and is already wrapped.
        if (context.StateBag.Items.TryGetValue(RegisteredTestKey, out var state)
            && state is DiscoveredTest test
            && test.TestExecutor is not CulturesTestExecutor)
        {
            test.TestExecutor = new CulturesTestExecutor(test.TestExecutor, Names);
        }

        return default;
    }
}
