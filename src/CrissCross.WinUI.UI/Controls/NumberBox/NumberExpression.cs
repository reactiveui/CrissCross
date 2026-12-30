// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Calculates the result of a sum such as "2 * (3 + 4)".</summary>
internal ref struct NumberExpression
{
    /// <summary>The deepest nesting of signs, powers and parentheses that is accepted.</summary>
    private const int MaximumDepth = 64;

    /// <summary>The text to read.</summary>
    private readonly ReadOnlySpan<char> _text;

    /// <summary>The culture that sets the separators.</summary>
    private readonly CultureInfo _culture;

    /// <summary>How far the reader has got.</summary>
    private NumberExpressionState _state;

    /// <summary>Initializes a new instance of the <see cref="NumberExpression"/> struct.</summary>
    /// <param name="text">The text to read.</param>
    /// <param name="culture">The culture that sets the separators.</param>
    private NumberExpression(ReadOnlySpan<char> text, CultureInfo culture)
    {
        _text = text;
        _culture = culture;
    }

    /// <summary>Calculates an expression with the operators +, -, *, / and ^, and parentheses.</summary>
    /// <param name="text">The expression.</param>
    /// <param name="culture">The culture that sets the decimal separator.</param>
    /// <returns>The result, or null if the text is not an expression or the result is not a finite number.</returns>
    internal static double? Evaluate(string? text, CultureInfo culture)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var expression = new NumberExpression(text, culture);
        if (!expression.TryReadSum(out var result))
        {
            return null;
        }

        _ = expression.Peek();
        return expression._state.Position == expression._text.Length && double.IsFinite(result) ? result : null;
    }

    /// <summary>Reads terms with plus or minus between them.</summary>
    /// <param name="result">The result.</param>
    /// <returns>True if the text is valid.</returns>
    private bool TryReadSum(out double result)
    {
        if (!TryReadProduct(out result))
        {
            return false;
        }

        while (Peek() is '+' or '-')
        {
            var isMinus = ReadSign() == '-';
            if (!TryReadProduct(out var term))
            {
                return false;
            }

            result += isMinus ? -term : term;
        }

        return true;
    }

    /// <summary>Reads factors with a multiply or divide sign between them.</summary>
    /// <param name="result">The result.</param>
    /// <returns>True if the text is valid.</returns>
    private bool TryReadProduct(out double result)
    {
        if (!TryReadFactor(out result))
        {
            return false;
        }

        while (Peek() is '*' or '/')
        {
            var isDivision = ReadSign() == '/';
            if (!TryReadFactor(out var factor))
            {
                return false;
            }

            result = isDivision ? result / factor : result * factor;
        }

        return true;
    }

    /// <summary>Reads a number or an expression in parentheses, with its sign and its power.</summary>
    /// <param name="result">The result.</param>
    /// <returns>True if the text is valid.</returns>
    private bool TryReadFactor(out double result)
    {
        result = 0D;
        _state = _state with { Depth = _state.Depth + 1 };
        if (_state.Depth > MaximumDepth)
        {
            return false;
        }

        var isValid = Peek() is '+' or '-' ? TryReadSigned(out result) : TryReadPower(out result);
        _state = _state with { Depth = _state.Depth - 1 };
        return isValid;
    }

    /// <summary>Reads a sign and the factor after it.</summary>
    /// <param name="result">The result.</param>
    /// <returns>True if the text is valid.</returns>
    private bool TryReadSigned(out double result)
    {
        var isMinus = ReadSign() == '-';
        if (!TryReadFactor(out result))
        {
            return false;
        }

        result = isMinus ? -result : result;
        return true;
    }

    /// <summary>Reads a value and an optional power. Powers group from the right.</summary>
    /// <param name="result">The result.</param>
    /// <returns>True if the text is valid.</returns>
    private bool TryReadPower(out double result)
    {
        if (!TryReadValue(out result))
        {
            return false;
        }

        if (Peek() != '^')
        {
            return true;
        }

        _state = _state with { Position = _state.Position + 1 };
        if (!TryReadFactor(out var power))
        {
            return false;
        }

        result = Math.Pow(result, power);
        return true;
    }

    /// <summary>Reads a number or an expression in parentheses.</summary>
    /// <param name="result">The result.</param>
    /// <returns>True if the text is valid.</returns>
    private bool TryReadValue(out double result)
    {
        if (Peek() != '(')
        {
            return TryReadNumber(out result);
        }

        _state = _state with { Position = _state.Position + 1 };
        if (!TryReadSum(out result) || Peek() != ')')
        {
            return false;
        }

        _state = _state with { Position = _state.Position + 1 };
        return true;
    }

    /// <summary>Reads a number without a sign.</summary>
    /// <param name="result">The result.</param>
    /// <returns>True if the text is valid.</returns>
    private bool TryReadNumber(out double result)
    {
        _ = Peek();
        var separator = _culture.NumberFormat.NumberDecimalSeparator;
        var start = _state.Position;
        while (_state.Position < _text.Length)
        {
            if (char.IsAsciiDigit(_text[_state.Position]))
            {
                _state = _state with { Position = _state.Position + 1 };
            }
            else if (_text[_state.Position..].StartsWith(separator, StringComparison.Ordinal))
            {
                _state = _state with { Position = _state.Position + separator.Length };
            }
            else
            {
                break;
            }
        }

        return double.TryParse(_text[start.._state.Position], NumberStyles.AllowDecimalPoint, _culture, out result);
    }

    /// <summary>Reads the current character.</summary>
    /// <returns>The character.</returns>
    private char ReadSign()
    {
        var sign = _text[_state.Position];
        _state = _state with { Position = _state.Position + 1 };
        return sign;
    }

    /// <summary>Skips spaces and gets the next character without reading it.</summary>
    /// <returns>The character, or a null character at the end of the text.</returns>
    private char Peek()
    {
        while (_state.Position < _text.Length && char.IsWhiteSpace(_text[_state.Position]))
        {
            _state = _state with { Position = _state.Position + 1 };
        }

        return _state.Position < _text.Length ? _text[_state.Position] : '\0';
    }
}
