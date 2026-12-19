using aweXpect.Core;
using aweXpect.Core.Constraints;
using aweXpect.Core.Extending;
using aweXpect.Options;
using aweXpect.Results;
#if !NET8_0_OR_GREATER
using System;
using aweXpect.Helpers;
using aweXpect.SourceGenerators;
#endif

namespace aweXpect;

public static partial class ThatNumber
{
#if NET8_0_OR_GREATER
	/// <summary>
	///     Verifies that the subject is equal to the <paramref name="expected" /> value.
	/// </summary>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsEqualTo<TNumber>(
		this IThat<TNumber> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> EqualTo(subject, expected, new NumberTolerance<TNumber>(CalculateDifference), false);

	/// <summary>
	///     Verifies that the subject is equal to the <paramref name="expected" /> value.
	/// </summary>
	public static NullableNumberToleranceResult<TNumber, IThat<TNumber?>> IsEqualTo<TNumber>(
		this IThat<TNumber?> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> EqualTo(subject, expected, new NumberTolerance<TNumber>(CalculateDifference), false);

	/// <summary>
	///     Verifies that the subject is not equal to the <paramref name="unexpected" /> value.
	/// </summary>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsNotEqualTo<TNumber>(
		this IThat<TNumber> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> EqualTo(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference), true);

	/// <summary>
	///     Verifies that the subject is not equal to the <paramref name="unexpected" /> value.
	/// </summary>
	public static NullableNumberToleranceResult<TNumber, IThat<TNumber?>> IsNotEqualTo<TNumber>(
		this IThat<TNumber?> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> EqualTo(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference), true);
#else
	private const string IsEqualToSummary =
		"Verifies that the subject is equal to the <paramref name=\"expected\" /> value.";

	private const string IsNotEqualToSummary =
		"Verifies that the subject is not equal to the <paramref name=\"unexpected\" /> value.";

	[CreateExpectationFamily("Is{Not}EqualTo", Factory = typeof(NumberToleranceFactory),
		Summary = IsEqualToSummary, NegatedSummary = IsNotEqualToSummary)]
	internal static NumberToleranceResult<TNumber, IThat<TNumber>> IsEqualToCore<TNumber>(
		IThat<TNumber> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> EqualTo(subject, expected, initialOptions, negated);

	[CreateExpectationFamily("Is{Not}EqualTo", Factory = typeof(NumberToleranceFactory),
		Summary = IsEqualToSummary, NegatedSummary = IsNotEqualToSummary)]
	internal static NullableNumberToleranceResult<TNumber, IThat<TNumber?>> IsEqualToForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> EqualTo(subject, expected, initialOptions, negated);
#endif

	private static NumberToleranceResult<TNumber, IThat<TNumber>> EqualTo<TNumber>(
		IThat<TNumber> subject, TNumber? expected, NumberTolerance<TNumber> options, bool negated)
#if NET8_0_OR_GREATER
		where TNumber : struct, INumber<TNumber>
#else
		where TNumber : struct, IComparable<TNumber>
#endif
		=> new(subject.Get().ExpectationBuilder.AddConstraint(
				(Expected: expected, Options: options, Negated: negated),
				static (state, it, grammars) =>
					new IsEqualToConstraint<TNumber>(it, grammars, state.Expected, state.Options)
						.InvertIf(state.Negated),
				out IsEqualToConstraint<TNumber> constraint),
			subject,
			constraint);

	private static NullableNumberToleranceResult<TNumber, IThat<TNumber?>> EqualTo<TNumber>(
		IThat<TNumber?> subject, TNumber? expected, NumberTolerance<TNumber> options, bool negated)
#if NET8_0_OR_GREATER
		where TNumber : struct, INumber<TNumber>
#else
		where TNumber : struct, IComparable<TNumber>
#endif
		=> new(subject.Get().ExpectationBuilder.AddConstraint(
				(Expected: expected, Options: options, Negated: negated),
				static (state, it, grammars) =>
					new NullableIsEqualToConstraint<TNumber>(it, grammars, state.Expected, state.Options)
						.InvertIf(state.Negated),
				out NullableIsEqualToConstraint<TNumber> constraint),
			subject,
			constraint);

	private sealed class IsEqualToConstraint<TNumber>(
		string it,
		ExpectationGrammars grammars,
		TNumber? expected,
		NumberTolerance<TNumber> options)
		: IsEqualToConstraintBase<TNumber, TNumber>(it, grammars, expected, options),
			IValueConstraint<TNumber>
#if NET8_0_OR_GREATER
		where TNumber : struct, INumber<TNumber>
#else
		where TNumber : struct, IComparable<TNumber>
#endif
	{
		protected override TNumber? ActualNumber => Actual;

		public ConstraintResult IsMetBy(TNumber actual) => Evaluate(actual, actual);
	}

	private sealed class NullableIsEqualToConstraint<TNumber>(
		string it,
		ExpectationGrammars grammars,
		TNumber? expected,
		NumberTolerance<TNumber> options)
		: IsEqualToConstraintBase<TNumber?, TNumber>(it, grammars, expected, options),
			IValueConstraint<TNumber?>
#if NET8_0_OR_GREATER
		where TNumber : struct, INumber<TNumber>
#else
		where TNumber : struct, IComparable<TNumber>
#endif
	{
		protected override TNumber? ActualNumber => Actual;

		public ConstraintResult IsMetBy(TNumber? actual) => Evaluate(actual, actual);
	}

	private abstract class IsEqualToConstraintBase<TSubject, TNumber>(
		string it,
		ExpectationGrammars grammars,
		TNumber? expected,
		NumberTolerance<TNumber> options)
		: ConstraintResult.WithEqualToValue<TSubject>(it, grammars, expected is null),
			IOptionsHolderSource<NumberTolerance<TNumber>>
#if NET8_0_OR_GREATER
		where TNumber : struct, INumber<TNumber>
#else
		where TNumber : struct, IComparable<TNumber>
#endif
	{
		private OptionsHolder<NumberTolerance<TNumber>>? _optionsHolder;

		private NumberTolerance<TNumber> CurrentOptions => _optionsHolder is null ? options : _optionsHolder.Value;

		protected abstract TNumber? ActualNumber { get; }

		/// <inheritdoc cref="IOptionsHolderSource{TOptions}.Holder" />
		OptionsHolder<NumberTolerance<TNumber>> IOptionsHolderSource<NumberTolerance<TNumber>>.Holder
			=> _optionsHolder ??= new OptionsHolder<NumberTolerance<TNumber>>(options);

		protected IsEqualToConstraintBase<TSubject, TNumber> Evaluate(TSubject actual, TNumber? actualNumber)
		{
			Actual = actual;
			Outcome = CurrentOptions.IsWithinTolerance(actualNumber, expected) ? Outcome.Success : Outcome.Failure;
			return this;
		}

		protected override void AppendNormalExpectation(StringBuilder stringBuilder, string? indentation = null)
		{
			stringBuilder.Append(Grammars.Verb("is equal to ", "are equal to "));
			Formatter.Format(stringBuilder, expected);
			stringBuilder.Append(CurrentOptions);
		}

		protected override void AppendNormalResult(StringBuilder stringBuilder, string? indentation = null)
		{
			stringBuilder.Append(It).Append(Grammars.SubjectVerb(It, " was ", " were "));
			Formatter.Format(stringBuilder, Actual);
#if NET8_0_OR_GREATER
			AppendDifference(stringBuilder, ActualNumber, expected);
#else
			AppendDifference(stringBuilder, ActualNumber, expected, CurrentOptions);
#endif
		}

		protected override void AppendNegatedExpectation(StringBuilder stringBuilder, string? indentation = null)
		{
			stringBuilder.Append(Grammars.Verb("is not equal to ", "are not equal to "));
			Formatter.Format(stringBuilder, expected);
			stringBuilder.Append(CurrentOptions);
		}
	}
}
