// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NET
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System;

/// <summary>Adds the modern .NET members that shared code calls to .NET Framework types.</summary>
[ExcludeFromCodeCoverage]
internal static class FrameworkPolyfillExtensions
{
    /// <summary>Adds registration that does not capture the execution context.</summary>
    /// <param name="token">The token to watch.</param>
    extension(CancellationToken token)
    {
        /// <summary>Registers a cancellation callback. .NET Framework always captures the execution context.</summary>
        /// <param name="callback">The callback.</param>
        /// <param name="state">The value to pass to the callback.</param>
        /// <returns>The registration.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal CancellationTokenRegistration UnsafeRegister(Action<object?> callback, object? state) => token.Register(callback, state);
    }

    /// <summary>Adds asynchronous disposal to cancellation registrations.</summary>
    /// <param name="registration">The registration.</param>
    extension(CancellationTokenRegistration registration)
    {
        /// <summary>Disposes the registration. .NET Framework does it synchronously.</summary>
        /// <returns>A completed task.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task DisposeAsync()
        {
            registration.Dispose();
            return Task.CompletedTask;
        }
    }

    /// <summary>Adds asynchronous cancellation.</summary>
    /// <param name="source">The source to cancel.</param>
    extension(CancellationTokenSource source)
    {
        /// <summary>Cancels the source and runs its callbacks on the thread pool.</summary>
        /// <returns>A task that completes when the callbacks have run.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task CancelAsync() => Task.Run(source.Cancel);
    }

    /// <summary>Adds hex formatting to <see cref="Convert"/>.</summary>
    extension(Convert)
    {
        /// <summary>Writes bytes as upper case hex digits.</summary>
        /// <param name="bytes">The bytes.</param>
        /// <returns>The digits.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static string ToHexString(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", string.Empty);
    }

    /// <summary>Adds a conditional insert to dictionaries.</summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary to update.</param>
    extension<TKey, TValue>(Dictionary<TKey, TValue> dictionary)
        where TKey : notnull
    {
        /// <summary>Adds a value unless the key is present.</summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns>Whether the value was added.</returns>
        internal bool TryAdd(TKey key, TValue value)
        {
            if (dictionary.ContainsKey(key))
            {
                return false;
            }

            dictionary.Add(key, value);
            return true;
        }
    }

    /// <summary>Adds typed parsing to <see cref="Enum"/>.</summary>
    extension(Enum)
    {
        /// <summary>Parses the name or number of an enum member.</summary>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="value">The text.</param>
        /// <returns>The member.</returns>
        internal static TEnum Parse<TEnum>(string value)
            where TEnum : struct => (TEnum)Enum.Parse(typeof(TEnum), value);

        /// <summary>Gets every value of an enum.</summary>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <returns>The values.</returns>
        internal static TEnum[] GetValues<TEnum>()
            where TEnum : struct, Enum => (TEnum[])Enum.GetValues(typeof(TEnum));

        /// <summary>Tells whether an enum has a member for a value.</summary>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="value">The value.</param>
        /// <returns>Whether a member has the value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsDefined<TEnum>(TEnum value)
            where TEnum : struct, Enum => Enum.IsDefined(typeof(TEnum), value);
    }

    /// <summary>Adds replacing moves to <see cref="File"/>.</summary>
    extension(File)
    {
        /// <summary>Moves a file. Replacing is a delete and then a move, so it is not atomic on .NET Framework.</summary>
        /// <param name="sourceFileName">The file to move.</param>
        /// <param name="destFileName">Its new path.</param>
        /// <param name="overwrite">Whether to replace a file at the new path.</param>
        internal static void Move(string sourceFileName, string destFileName, bool overwrite)
        {
            if (overwrite)
            {
                File.Delete(destFileName);
            }

            File.Move(sourceFileName, destFileName);
        }
    }

    /// <summary>Adds clamping to <see cref="Math"/>.</summary>
    extension(Math)
    {
        /// <summary>Limits a value to a range.</summary>
        /// <param name="value">The value.</param>
        /// <param name="min">The lowest result.</param>
        /// <param name="max">The highest result.</param>
        /// <returns>The value, or the nearest bound.</returns>
        /// <exception cref="ArgumentException"><paramref name="min"/> is greater than <paramref name="max"/>.</exception>
        internal static double Clamp(double value, double min, double max)
        {
            ThrowIfReversed(min, max);
            if (value < min)
            {
                return min;
            }

            return value > max ? max : value;
        }

        /// <summary>Limits a value to a range.</summary>
        /// <param name="value">The value.</param>
        /// <param name="min">The lowest result.</param>
        /// <param name="max">The highest result.</param>
        /// <returns>The value, or the nearest bound.</returns>
        /// <exception cref="ArgumentException"><paramref name="min"/> is greater than <paramref name="max"/>.</exception>
        internal static int Clamp(int value, int min, int max)
        {
            ThrowIfReversed(min, max);
            if (value < min)
            {
                return min;
            }

            return value > max ? max : value;
        }
    }

    /// <summary>Adds a stack depth test that does not throw.</summary>
    extension(RuntimeHelpers)
    {
        /// <summary>Tells whether the thread has stack enough to go on.</summary>
        /// <returns>Whether it has.</returns>
        internal static bool TryEnsureSufficientExecutionStack()
        {
            // The .NET Framework only throws to say the stack is short.
            try
            {
                RuntimeHelpers.EnsureSufficientExecutionStack();
                return true;
            }
            catch (InsufficientExecutionStackException)
            {
                return false;
            }
        }
    }

    /// <summary>Adds one-call hashing to <see cref="SHA256"/>.</summary>
    extension(SHA256)
    {
        /// <summary>Hashes bytes.</summary>
        /// <param name="source">The bytes.</param>
        /// <returns>The hash.</returns>
        internal static byte[] HashData(byte[] source)
        {
            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(source);
        }
    }

    /// <summary>Adds asynchronous disposal to streams.</summary>
    /// <param name="stream">The stream.</param>
    extension(Stream stream)
    {
        /// <summary>Disposes the stream. .NET Framework does it synchronously.</summary>
        /// <returns>A completed task.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task DisposeAsync()
        {
            stream.Dispose();
            return Task.CompletedTask;
        }
    }

    /// <summary>Adds culture-aware interpolation to string builders.</summary>
    /// <param name="builder">The builder to add to.</param>
    extension(StringBuilder builder)
    {
        /// <summary>Appends an interpolated string formatted for a culture.</summary>
        /// <param name="provider">The culture.</param>
        /// <param name="value">The interpolated string.</param>
        /// <returns>The builder.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal StringBuilder Append(IFormatProvider provider, FormattableString value) => builder.Append(value.ToString(provider));
    }

    /// <summary>Adds single-character tests and culture-aware interpolation to strings.</summary>
    /// <param name="text">The string to test.</param>
    extension(string text)
    {
        /// <summary>Formats an interpolated string for a culture.</summary>
        /// <param name="provider">The culture.</param>
        /// <param name="value">The interpolated string.</param>
        /// <returns>The formatted text.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static string Create(IFormatProvider provider, FormattableString value) => value.ToString(provider);

        /// <summary>Tests the first character.</summary>
        /// <param name="value">The character to look for.</param>
        /// <returns>Whether the string starts with it.</returns>
        internal bool StartsWith(char value) => text.Length > 0 && text[0] == value;

        /// <summary>Tests the last character.</summary>
        /// <param name="value">The character to look for.</param>
        /// <returns>Whether the string ends with it.</returns>
        internal bool EndsWith(char value) => text.Length > 0 && text[^1] == value;

        /// <summary>Tests for a character.</summary>
        /// <param name="value">The character to look for.</param>
        /// <returns>Whether the string holds it.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Contains(char value) => text.IndexOf(value) >= 0;

        /// <summary>Tests for a substring.</summary>
        /// <param name="value">The text to look for.</param>
        /// <param name="comparisonType">How characters compare.</param>
        /// <returns>Whether the string holds it.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Contains(string value, StringComparison comparisonType) => text.IndexOf(value, comparisonType) >= 0;
    }

    /// <summary>Rejects a range whose bounds are the wrong way around.</summary>
    /// <param name="min">The lower bound.</param>
    /// <param name="max">The upper bound.</param>
    /// <exception cref="ArgumentException"><paramref name="min"/> is greater than <paramref name="max"/>.</exception>
    private static void ThrowIfReversed(double min, double max)
    {
        if (min <= max || double.IsNaN(min) || double.IsNaN(max))
        {
            return;
        }

        throw new ArgumentException($"'{min}' cannot be greater than {max}.");
    }
}
#endif
