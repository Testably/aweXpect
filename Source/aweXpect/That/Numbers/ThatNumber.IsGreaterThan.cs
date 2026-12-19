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
	///     Verifies that the subject is greater than the <paramref name="expected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> <paramref name="expected" /> value throws an <see cref="System.ArgumentOutOfRangeException" />.
	/// </remarks>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsGreaterThan<TNumber>(
		this IThat<TNumber> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, expected, new NumberTolerance<TNumber>(CalculateDifference), Comparison.GreaterThan,
			false);

	/// <summary>
	///     Verifies that the subject is greater than the <paramref name="expected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> <paramref name="expected" /> value throws an <see cref="System.ArgumentOutOfRangeException" />.
	/// </remarks>
	[GuaranteesNotNull]
	public static NumberToleranceResult<TNumber, IThat<TNumber?>> IsGreaterThan<TNumber>(
		this IThat<TNumber?> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, expected, new NumberTolerance<TNumber>(CalculateDifference), Comparison.GreaterThan,
			false);

	/// <summary>
	///     Verifies that the subject is not greater than the <paramref name="unexpected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> subject is not greater than any value, so it satisfies this expectation
	///     although it fails <c>IsLessThanOrEqualTo</c>. A <c>NaN</c> <paramref name="unexpected" /> value throws an
	///     <see cref="System.ArgumentOutOfRangeException" />, while a <see langword="null" /> one fails this
	///     expectation as well as <c>IsGreaterThan</c>.
	/// </remarks>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsNotGreaterThan<TNumber>(
		this IThat<TNumber> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference), Comparison.GreaterThan,
			true);

	/// <summary>
	///     Verifies that the subject is not greater than the <paramref name="unexpected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> subject is not greater than any value, so it satisfies this expectation
	///     although it fails <c>IsLessThanOrEqualTo</c>. A <c>NaN</c> <paramref name="unexpected" /> value throws an
	///     <see cref="System.ArgumentOutOfRangeException" />, while a <see langword="null" /> one fails this
	///     expectation as well as <c>IsGreaterThan</c>.
	/// </remarks>
	[GuaranteesNotNull]
	public static NumberToleranceResult<TNumber, IThat<TNumber?>> IsNotGreaterThan<TNumber>(
		this IThat<TNumber?> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference), Comparison.GreaterThan,
			true);
#else
	private const string IsGreaterThanSummary =
		"Verifies that the subject is greater than the <paramref name=\"expected\" /> value.";

	private const string IsGreaterThanRemarks =
		"A <c>NaN</c> <paramref name=\"expected\" /> value throws an <see cref=\"System.ArgumentOutOfRangeException\" />.";

	private const string IsNotGreaterThanSummary =
		"Verifies that the subject is not greater than the <paramref name=\"unexpected\" /> value.";

	private const string IsNotGreaterThanRemarks =
		"A <c>NaN</c> subject is not greater than any value, so it satisfies this expectation\n" +
		"although it fails <c>IsLessThanOrEqualTo</c>. A <c>NaN</c> <paramref name=\"unexpected\" /> value throws an\n" +
		"<see cref=\"System.ArgumentOutOfRangeException\" />, while a <see langword=\"null\" /> one fails this\n" +
		"expectation as well as <c>IsGreaterThan</c>.";

	[CreateExpectationFamily("Is{Not}GreaterThan", Factory = typeof(NumberToleranceFactory),
		Summary = IsGreaterThanSummary, NegatedSummary = IsNotGreaterThanSummary,
		Remarks = IsGreaterThanRemarks, NegatedRemarks = IsNotGreaterThanRemarks)]
	internal static NumberToleranceResult<TNumber, IThat<TNumber>> IsGreaterThanCore<TNumber>(
		IThat<TNumber> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Compare(subject, expected, initialOptions, Comparison.GreaterThan, negated);

	[CreateExpectationFamily("Is{Not}GreaterThan", Factory = typeof(NumberToleranceFactory), GuaranteesNotNull = true,
		Summary = IsGreaterThanSummary, NegatedSummary = IsNotGreaterThanSummary,
		Remarks = IsGreaterThanRemarks, NegatedRemarks = IsNotGreaterThanRemarks)]
	internal static NumberToleranceResult<TNumber, IThat<TNumber?>> IsGreaterThanForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Compare(subject, expected, initialOptions, Comparison.GreaterThan, negated);
#endif
}
