using aweXpect.Core;
using aweXpect.Core.Constraints;
using aweXpect.Core.Extending;
using aweXpect.Helpers;
using aweXpect.Options;
using aweXpect.Results;
#if !NET8_0_OR_GREATER
using System;
#endif

namespace aweXpect;

public static partial class ThatNumber
{
	private enum Comparison
	{
		GreaterThan,
		GreaterThanOrEqualTo,
		LessThan,
		LessThanOrEqualTo,
	}

	private static NumberToleranceResult<TNumber, IThat<TNumber>> Compare<TNumber>(
		IThat<TNumber> subject, TNumber? expected, NumberTolerance<TNumber> options, Comparison comparison,
		bool negated)
#if NET8_0_OR_GREATER
		where TNumber : struct, INumber<TNumber>
#else
		where TNumber : struct, IComparable<TNumber>
#endif
	{
		ThrowIfNaN(expected, negated);
		return new NumberToleranceResult<TNumber, IThat<TNumber>>(
			subject.Get().ExpectationBuilder.AddConstraint(
				(Expected: expected, Options: options, Comparison: comparison, Negated: negated),
				static (state, it, grammars) =>
					new ComparisonConstraint<TNumber>(it, grammars, state.Expected, state.Options, state.Comparison)
						.InvertIf(state.Negated),
				out ComparisonConstraint<TNumber> constraint),
			subject,
			constraint);
	}

	private static NumberToleranceResult<TNumber, IThat<TNumber?>> Compare<TNumber>(
		IThat<TNumber?> subject, TNumber? expected, NumberTolerance<TNumber> options, Comparison comparison,
		bool negated)
#if NET8_0_OR_GREATER
		where TNumber : struct, INumber<TNumber>
#else
		where TNumber : struct, IComparable<TNumber>
#endif
	{
		ThrowIfNaN(expected, negated);
		return new NumberToleranceResult<TNumber, IThat<TNumber?>>(
			subject.Get().ExpectationBuilder.AddConstraint(
				(Expected: expected, Options: options, Comparison: comparison, Negated: negated),
				static (state, it, grammars) =>
					new NullableComparisonConstraint<TNumber>(it, grammars, state.Expected, state.Options,
						state.Comparison).InvertIf(state.Negated),
				out NullableComparisonConstraint<TNumber> constraint),
			subject,
			constraint);
	}

	private sealed class ComparisonConstraint<TNumber>(
		string it,
		ExpectationGrammars grammars,
		TNumber? expected,
		NumberTolerance<TNumber> options,
		Comparison comparison)
		: ComparisonConstraintBase<TNumber, TNumber>(it, grammars, expected, options, comparison),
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

	private sealed class NullableComparisonConstraint<TNumber>(
		string it,
		ExpectationGrammars grammars,
		TNumber? expected,
		NumberTolerance<TNumber> options,
		Comparison comparison)
		: ComparisonConstraintBase<TNumber?, TNumber>(it, grammars, expected, options, comparison),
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

	private abstract class ComparisonConstraintBase<TSubject, TNumber>(
		string it,
		ExpectationGrammars grammars,
		TNumber? expected,
		NumberTolerance<TNumber> options,
		Comparison comparison)
		: OrderingConstraint<TSubject>(it, grammars, expected is null),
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

		protected ComparisonConstraintBase<TSubject, TNumber> Evaluate(TSubject actual, TNumber? actualNumber)
		{
			Actual = actual;
			if (IsIncomparable)
			{
				Outcome = Outcome.FailureBothWays;
				return this;
			}

			NumberTolerance<TNumber> currentOptions = CurrentOptions;
			bool isMet = comparison switch
			{
				Comparison.GreaterThan => currentOptions.IsGreaterThan(actualNumber, expected),
				Comparison.GreaterThanOrEqualTo => currentOptions.IsGreaterThanOrEqualTo(actualNumber, expected),
				Comparison.LessThan => currentOptions.IsLessThan(actualNumber, expected),
				_ => currentOptions.IsLessThanOrEqualTo(actualNumber, expected),
			};
			Outcome = isMet ? Outcome.Success : Outcome.Failure;
			return this;
		}

		protected override void AppendNormalExpectation(StringBuilder stringBuilder, string? indentation = null)
		{
			stringBuilder.Append(comparison switch
			{
				Comparison.GreaterThan => Grammars.Verb("is greater than ", "are greater than "),
				Comparison.GreaterThanOrEqualTo => Grammars.Verb("is greater than or equal to ",
					"are greater than or equal to "),
				Comparison.LessThan => Grammars.Verb("is less than ", "are less than "),
				_ => Grammars.Verb("is less than or equal to ", "are less than or equal to "),
			});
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
			stringBuilder.Append(comparison switch
			{
				Comparison.GreaterThan => Grammars.Verb("is not greater than ", "are not greater than "),
				Comparison.GreaterThanOrEqualTo => Grammars.Verb("is not greater than or equal to ",
					"are not greater than or equal to "),
				Comparison.LessThan => Grammars.Verb("is not less than ", "are not less than "),
				_ => Grammars.Verb("is not less than or equal to ", "are not less than or equal to "),
			});
			Formatter.Format(stringBuilder, expected);
			stringBuilder.Append(CurrentOptions);
		}
	}
}
