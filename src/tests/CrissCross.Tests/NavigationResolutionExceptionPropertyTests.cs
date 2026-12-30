// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the failed lookup exception.</summary>
public sealed class NavigationResolutionExceptionPropertyTests
{
    /// <summary>The largest number of known contracts.</summary>
    private const int MaximumContracts = 4;

    /// <summary>Checks the exception describes the lookup, lists each known contract once and keeps its cause.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Exception_DescribesTheLookup()
    {
        var inputs = Gen.Select(Gen.Enum<NavigationSourceKind>(), Generators.OptionalText, Generators.OptionalText.Array[0, MaximumContracts], Generators.RequiredText, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (kind, contract, known, message) = input;
            var cause = new InvalidOperationException(message);
            var shown = string.IsNullOrWhiteSpace(contract) ? "<default>" : contract;
            var distinct = new List<string?>();
            foreach (var item in known)
            {
                var name = string.IsNullOrWhiteSpace(item) ? null : item;
                if (!distinct.Contains(name))
                {
                    distinct.Add(name);
                }
            }

            var resolution = new NavigationResolutionException(kind, typeof(string), contract, known);
            var wrapped = new NavigationResolutionException(message, cause);
            return resolution.SourceKind == kind
                && resolution.SourceKey == typeof(string)
                && resolution.Contract == (string.IsNullOrWhiteSpace(contract) ? null : contract)
                && resolution.Message == $"No {kind} navigation registration exists for 'System.String' with contract '{shown}'."
                && resolution.KnownContracts.SequenceEqual(distinct)
                && wrapped.Message == message
                && ReferenceEquals(wrapped.InnerException, cause)
                && wrapped is { Contract: null, KnownContracts.Count: 0 }
                && new NavigationResolutionException(message) is { InnerException: null } plain && plain.Message == message
                && new NavigationResolutionException().SourceKey == typeof(object);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the lookup details require a source key and the known contracts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullDetails_AreRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Enum<NavigationSourceKind>(), Generators.OptionalText, Drawn.Of), static input =>
        {
            var (kind, contract) = input;
            return Nulls.Rejected(() => _ = new NavigationResolutionException(kind, null!, contract, []), Nulls.SourceKey)
                && Nulls.Rejected(() => _ = new NavigationResolutionException(kind, typeof(string), contract, null!), Nulls.KnownContracts);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
