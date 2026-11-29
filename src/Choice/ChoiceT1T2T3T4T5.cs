using System;
using System.Collections.Generic;

namespace Moonad
{
    /// <remarks>
    /// The chosen value is stored without boxing. When two type arguments are the same type,
    /// the constructors and the implicit conversions are ambiguous.
    /// </remarks>
    public readonly struct Choice<T1, T2, T3, T4, T5> : IEquatable<Choice<T1, T2, T3, T4, T5>>
        where T1 : notnull where T2 : notnull where T3 : notnull where T4 : notnull where T5 : notnull
    {
        private readonly byte _index;
        private readonly T1 _value1;
        private readonly T2 _value2;
        private readonly T3 _value3;
        private readonly T4 _value4;
        private readonly T5 _value5;

        public Choice(T1 choice)
        {
            _index = 1;
            _value1 = choice;
            _value2 = default!;
            _value3 = default!;
            _value4 = default!;
            _value5 = default!;
        }

        public Choice(T2 choice)
        {
            _index = 2;
            _value1 = default!;
            _value2 = choice;
            _value3 = default!;
            _value4 = default!;
            _value5 = default!;
        }

        public Choice(T3 choice)
        {
            _index = 3;
            _value1 = default!;
            _value2 = default!;
            _value3 = choice;
            _value4 = default!;
            _value5 = default!;
        }

        public Choice(T4 choice)
        {
            _index = 4;
            _value1 = default!;
            _value2 = default!;
            _value3 = default!;
            _value4 = choice;
            _value5 = default!;
        }

        public Choice(T5 choice)
        {
            _index = 5;
            _value1 = default!;
            _value2 = default!;
            _value3 = default!;
            _value4 = default!;
            _value5 = choice;
        }

        /// <summary>
        /// The chosen value wrapped in a <see cref="Choice{T}"/>, or <c>null</c> for a default instance.
        /// Each access boxes the value; prefer <see cref="Match{TResult}"/> on hot paths.
        /// </summary>
        public IChoice? Chosen => _index switch
        {
            1 => new Choice<T1>(_value1),
            2 => new Choice<T2>(_value2),
            3 => new Choice<T3>(_value3),
            4 => new Choice<T4>(_value4),
            5 => new Choice<T5>(_value5),
            _ => null
        };

        public TResult Match<TResult>(Func<T1, TResult> first, Func<T2, TResult> second, Func<T3, TResult> third, Func<T4, TResult> fourth, Func<T5, TResult> fifth) => _index switch
        {
            1 => first(_value1),
            2 => second(_value2),
            3 => third(_value3),
            4 => fourth(_value4),
            5 => fifth(_value5),
            _ => throw new ChoiceValueException()
        };

        public void Match(Action<T1> first, Action<T2> second, Action<T3> third, Action<T4> fourth, Action<T5> fifth)
        {
            switch (_index)
            {
                case 1: first(_value1); break;
                case 2: second(_value2); break;
                case 3: third(_value3); break;
                case 4: fourth(_value4); break;
                case 5: fifth(_value5); break;
                default: throw new ChoiceValueException();
            }
        }

        public static implicit operator Choice<T1, T2, T3, T4, T5>(T1 choice) =>
            new(choice);

        public static implicit operator Choice<T1, T2, T3, T4, T5>(T2 choice) =>
            new(choice);

        public static implicit operator Choice<T1, T2, T3, T4, T5>(T3 choice) =>
            new(choice);

        public static implicit operator Choice<T1, T2, T3, T4, T5>(T4 choice) =>
            new(choice);

        public static implicit operator Choice<T1, T2, T3, T4, T5>(T5 choice) =>
            new(choice);

        /// <exception cref="ChoiceValueException">When <typeparamref name="T1"/> is not the chosen type.</exception>
        public static explicit operator T1(Choice<T1, T2, T3, T4, T5> choice) =>
            choice._index == 1
                ? choice._value1
                : throw new ChoiceValueException();

        /// <exception cref="ChoiceValueException">When <typeparamref name="T2"/> is not the chosen type.</exception>
        public static explicit operator T2(Choice<T1, T2, T3, T4, T5> choice) =>
            choice._index == 2
                ? choice._value2
                : throw new ChoiceValueException();

        /// <exception cref="ChoiceValueException">When <typeparamref name="T3"/> is not the chosen type.</exception>
        public static explicit operator T3(Choice<T1, T2, T3, T4, T5> choice) =>
            choice._index == 3
                ? choice._value3
                : throw new ChoiceValueException();

        /// <exception cref="ChoiceValueException">When <typeparamref name="T4"/> is not the chosen type.</exception>
        public static explicit operator T4(Choice<T1, T2, T3, T4, T5> choice) =>
            choice._index == 4
                ? choice._value4
                : throw new ChoiceValueException();

        /// <exception cref="ChoiceValueException">When <typeparamref name="T5"/> is not the chosen type.</exception>
        public static explicit operator T5(Choice<T1, T2, T3, T4, T5> choice) =>
            choice._index == 5
                ? choice._value5
                : throw new ChoiceValueException();

        public static bool operator ==(Choice<T1, T2, T3, T4, T5> left, Choice<T1, T2, T3, T4, T5> right) =>
            left.Equals(right);

        public static bool operator !=(Choice<T1, T2, T3, T4, T5> left, Choice<T1, T2, T3, T4, T5> right) =>
            !left.Equals(right);

        public bool Equals(Choice<T1, T2, T3, T4, T5> other) =>
            _index == other._index && _index switch
            {
                1 => EqualityComparer<T1>.Default.Equals(_value1, other._value1),
                2 => EqualityComparer<T2>.Default.Equals(_value2, other._value2),
                3 => EqualityComparer<T3>.Default.Equals(_value3, other._value3),
                4 => EqualityComparer<T4>.Default.Equals(_value4, other._value4),
                5 => EqualityComparer<T5>.Default.Equals(_value5, other._value5),
                _ => true
            };

        public override bool Equals(object? obj) =>
            obj is Choice<T1, T2, T3, T4, T5> other && Equals(other);

        public override int GetHashCode() => _index switch
        {
            1 => HashCode.Combine(1, _value1),
            2 => HashCode.Combine(2, _value2),
            3 => HashCode.Combine(3, _value3),
            4 => HashCode.Combine(4, _value4),
            5 => HashCode.Combine(5, _value5),
            _ => 0
        };

        public override string ToString() => _index switch
        {
            1 => _value1.ToString() ?? string.Empty,
            2 => _value2.ToString() ?? string.Empty,
            3 => _value3.ToString() ?? string.Empty,
            4 => _value4.ToString() ?? string.Empty,
            5 => _value5.ToString() ?? string.Empty,
            _ => string.Empty
        };
    }
}
