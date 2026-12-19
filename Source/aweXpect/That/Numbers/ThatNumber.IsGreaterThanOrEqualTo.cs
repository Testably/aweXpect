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
	///     Verifies that the subject is greater than or equal to the <paramref name="expected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> <paramref name="expected" /> value throws an <see cref="System.ArgumentOutOfRangeException" />.
	/// </remarks>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsGreaterThanOrEqualTo<TNumber>(
		this IThat<TNumber> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, expected, new NumberTolerance<TNumber>(CalculateDifference),
			Comparison.GreaterThanOrEqualTo, false);

	/// <summary>
	///     Verifies that the subject is greater than or equal to the <paramref name="expected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> <paramref name="expected" /> value throws an <see cref="System.ArgumentOutOfRangeException" />.
	/// </remarks>
	[GuaranteesNotNull]
	public static NumberToleranceResult<TNumber, IThat<TNumber?>> IsGreaterThanOrEqualTo<TNumber>(
		this IThat<TNumber?> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, expected, new NumberTolerance<TNumber>(CalculateDifference),
			Comparison.GreaterThanOrEqualTo, false);

	/// <summary>
	///     Verifies that the subject is not greater than or equal to the <paramref name="unexpected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> subject is not greater than or equal to any value, so it satisfies this expectation
	///     although it fails <c>IsLessThan</c>. A <c>NaN</c> <paramref name="unexpected" /> value throws an
	///     <see cref="System.ArgumentOutOfRangeException" />, while a <see langword="null" /> one fails this
	///     expectation as well as <c>IsGreaterThanOrEqualTo</c>.
	/// </remarks>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsNotGreaterThanOrEqualTo<TNumber>(
		this IThat<TNumber> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference),
			Comparison.GreaterThanOrEqualTo, true);

	/// <summary>
	///     Verifies that the subject is not greater than or equal to the <paramref name="unexpected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> subject is not greater than or equal to any value, so it satisfies this expectation
	///     although it fails <c>IsLessThan</c>. A <c>NaN</c> <paramref name="unexpected" /> value throws an
	///     <see cref="System.ArgumentOutOfRangeException" />, while a <see langword="null" /> one fails this
	///     expectation as well as <c>IsGreaterThanOrEqualTo</c>.
	/// </remarks>
	[GuaranteesNotNull]
	public static NumberToleranceResult<TNumber, IThat<TNumber?>> IsNotGreaterThanOrEqualTo<TNumber>(
		this IThat<TNumber?> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference),
			Comparison.GreaterThanOrEqualTo, true);
#else
	private const string IsGreaterThanOrEqualToSummary =
		"Verifies that the subject is greater than or equal to the <paramref name=\"expected\" /> value.";

	private const string IsGreaterThanOrEqualToRemarks =
		"A <c>NaN</c> <paramref name=\"expected\" /> value throws an <see cref=\"System.ArgumentOutOfRangeException\" />.";

	private const string IsNotGreaterThanOrEqualToSummary =
		"Verifies that the subject is not greater than or equal to the <paramref name=\"unexpected\" /> value.";

	private const string IsNotGreaterThanOrEqualToRemarks =
		"A <c>NaN</c> subject is not greater than or equal to any value, so it satisfies this expectation\n" +
		"although it fails <c>IsLessThan</c>. A <c>NaN</c> <paramref name=\"unexpected\" /> value throws an\n" +
		"<see cref=\"System.ArgumentOutOfRangeException\" />, while a <see langword=\"null\" /> one fails this\n" +
		"expectation as well as <c>IsGreaterThanOrEqualTo</c>.";

	[CreateExpectationFamily("Is{Not}GreaterThanOrEqualTo", Factory = typeof(NumberToleranceFactory),
		Summary = IsGreaterThanOrEqualToSummary, NegatedSummary = IsNotGreaterThanOrEqualToSummary,
		Remarks = IsGreaterThanOrEqualToRemarks, NegatedRemarks = IsNotGreaterThanOrEqualToRemarks)]
	internal static NumberToleranceResult<TNumber, IThat<TNumber>> IsGreaterThanOrEqualToCore<TNumber>(
		IThat<TNumber> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Compare(subject, expected, initialOptions, Comparison.GreaterThanOrEqualTo, negated);

	[CreateExpectationFamily("Is{Not}GreaterThanOrEqualTo", Factory = typeof(NumberToleranceFactory), GuaranteesNotNull = true,
		Summary = IsGreaterThanOrEqualToSummary, NegatedSummary = IsNotGreaterThanOrEqualToSummary,
		Remarks = IsGreaterThanOrEqualToRemarks, NegatedRemarks = IsNotGreaterThanOrEqualToRemarks)]
	internal static NumberToleranceResult<TNumber, IThat<TNumber?>> IsGreaterThanOrEqualToForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Compare(subject, expected, initialOptions, Comparison.GreaterThanOrEqualTo, negated);
#endif
}
