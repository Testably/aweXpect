using aweXpect.Core;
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
	///     Verifies that the subject is less than the <paramref name="expected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> <paramref name="expected" /> value throws an <see cref="System.ArgumentOutOfRangeException" />.
	/// </remarks>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsLessThan<TNumber>(
		this IThat<TNumber> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, expected, new NumberTolerance<TNumber>(CalculateDifference), Comparison.LessThan,
			false);

	/// <summary>
	///     Verifies that the subject is less than the <paramref name="expected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> <paramref name="expected" /> value throws an <see cref="System.ArgumentOutOfRangeException" />.
	/// </remarks>
	[GuaranteesNotNull]
	public static NumberToleranceResult<TNumber, IThat<TNumber?>> IsLessThan<TNumber>(
		this IThat<TNumber?> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, expected, new NumberTolerance<TNumber>(CalculateDifference), Comparison.LessThan,
			false);

	/// <summary>
	///     Verifies that the subject is not less than the <paramref name="unexpected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> subject is not less than any value, so it satisfies this expectation
	///     although it fails <c>IsGreaterThanOrEqualTo</c>. A <c>NaN</c> <paramref name="unexpected" /> value throws an
	///     <see cref="System.ArgumentOutOfRangeException" />, while a <see langword="null" /> one fails this
	///     expectation as well as <c>IsLessThan</c>.
	/// </remarks>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsNotLessThan<TNumber>(
		this IThat<TNumber> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference), Comparison.LessThan,
			true);

	/// <summary>
	///     Verifies that the subject is not less than the <paramref name="unexpected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> subject is not less than any value, so it satisfies this expectation
	///     although it fails <c>IsGreaterThanOrEqualTo</c>. A <c>NaN</c> <paramref name="unexpected" /> value throws an
	///     <see cref="System.ArgumentOutOfRangeException" />, while a <see langword="null" /> one fails this
	///     expectation as well as <c>IsLessThan</c>.
	/// </remarks>
	[GuaranteesNotNull]
	public static NumberToleranceResult<TNumber, IThat<TNumber?>> IsNotLessThan<TNumber>(
		this IThat<TNumber?> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference), Comparison.LessThan,
			true);
#else
	private const string IsLessThanSummary =
		"Verifies that the subject is less than the <paramref name=\"expected\" /> value.";

	private const string IsLessThanRemarks =
		"A <c>NaN</c> <paramref name=\"expected\" /> value throws an <see cref=\"System.ArgumentOutOfRangeException\" />.";

	private const string IsNotLessThanSummary =
		"Verifies that the subject is not less than the <paramref name=\"unexpected\" /> value.";

	private const string IsNotLessThanRemarks =
		"A <c>NaN</c> subject is not less than any value, so it satisfies this expectation\n" +
		"although it fails <c>IsGreaterThanOrEqualTo</c>. A <c>NaN</c> <paramref name=\"unexpected\" /> value throws an\n" +
		"<see cref=\"System.ArgumentOutOfRangeException\" />, while a <see langword=\"null\" /> one fails this\n" +
		"expectation as well as <c>IsLessThan</c>.";

	[CreateExpectationFamily("Is{Not}LessThan", Factory = typeof(NumberToleranceFactory),
		Summary = IsLessThanSummary, NegatedSummary = IsNotLessThanSummary,
		Remarks = IsLessThanRemarks, NegatedRemarks = IsNotLessThanRemarks)]
	internal static NumberToleranceResult<TNumber, IThat<TNumber>> IsLessThanCore<TNumber>(
		IThat<TNumber> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Compare(subject, expected, initialOptions, Comparison.LessThan, negated);

	[CreateExpectationFamily("Is{Not}LessThan", Factory = typeof(NumberToleranceFactory), GuaranteesNotNull = true,
		Summary = IsLessThanSummary, NegatedSummary = IsNotLessThanSummary,
		Remarks = IsLessThanRemarks, NegatedRemarks = IsNotLessThanRemarks)]
	internal static NumberToleranceResult<TNumber, IThat<TNumber?>> IsLessThanForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Compare(subject, expected, initialOptions, Comparison.LessThan, negated);
#endif
}
