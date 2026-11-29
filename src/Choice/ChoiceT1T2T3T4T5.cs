using System;

namespace Moonad
{
    public readonly struct Choice<T1, T2, T3, T4, T5> : IEquatable<Choice<T1, T2, T3, T4, T5>>
        where T1 : notnull where T2 : notnull where T3 : notnull where T4 : notnull where T5 : notnull
    {
        public readonly IChoice Chosen;

        public Choice(T1 choice) =>
            Chosen = new Choice<T1>(choice);

        public Choice(T2 choice) =>
            Chosen = new Choice<T2>(choice);

        public Choice(T3 choice) =>
            Chosen = new Choice<T3>(choice);

        public Choice(T4 choice) =>
            Chosen = new Choice<T4>(choice);

        public Choice(T5 choice) =>
            Chosen = new Choice<T5>(choice);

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

        public static implicit operator T1(Choice<T1, T2, T3, T4, T5> choice) =>
            choice.Chosen is Choice<T1> chosen
                ? chosen
                : throw new ChoiceValueException();

        public static implicit operator T2(Choice<T1, T2, T3, T4, T5> choice) =>
            choice.Chosen is Choice<T2> chosen
                ? chosen
                : throw new ChoiceValueException();

        public static implicit operator T3(Choice<T1, T2, T3, T4, T5> choice) =>
            choice.Chosen is Choice<T3> chosen
                ? chosen
                : throw new ChoiceValueException();

        public static implicit operator T4(Choice<T1, T2, T3, T4, T5> choice) =>
            choice.Chosen is Choice<T4> chosen
                ? chosen
                : throw new ChoiceValueException();

        public static implicit operator T5(Choice<T1, T2, T3, T4, T5> choice) =>
            choice.Chosen is Choice<T5> chosen
                ? chosen
                : throw new ChoiceValueException();

        public static bool operator ==(Choice<T1, T2, T3, T4, T5> left, Choice<T1, T2, T3, T4, T5> right) =>
            left.Equals(right);

        public static bool operator !=(Choice<T1, T2, T3, T4, T5> left, Choice<T1, T2, T3, T4, T5> right) =>
            !left.Equals(right);

        public bool Equals(Choice<T1, T2, T3, T4, T5> other)
        {
            if (Chosen is null)
                return other.Chosen is null;

            if (Chosen is Choice<T1> choice1 && other.Chosen is Choice<T1>)
                return choice1.Equals(other.Chosen);

            if (Chosen is Choice<T2> choice2 && other.Chosen is Choice<T2>)
                return choice2.Equals(other.Chosen);

            if (Chosen is Choice<T3> choice3 && other.Chosen is Choice<T3>)
                return choice3.Equals(other.Chosen);

            if (Chosen is Choice<T4> choice4 && other.Chosen is Choice<T4>)
                return choice4.Equals(other.Chosen);

            if (Chosen is Choice<T5> choice5 && other.Chosen is Choice<T5>)
                return choice5.Equals(other.Chosen);

            return false;
        }

        public override bool Equals(object? obj)
        {
            if (obj is null || obj is not Choice<T1, T2, T3, T4, T5> other)
                return false;

            return Equals(other);
        }

        public override int GetHashCode()
        {
            return Chosen switch
            {
                Choice<T1> choice => choice.GetHashCode(),
                Choice<T2> choice => choice.GetHashCode(),
                Choice<T3> choice => choice.GetHashCode(),
                Choice<T4> choice => choice.GetHashCode(),
                Choice<T5> choice => choice.GetHashCode(),
                _ => 0
            };
        }
    }
}
