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
	///     Verifies that the subject is less than or equal to the <paramref name="expected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> <paramref name="expected" /> value throws an <see cref="System.ArgumentOutOfRangeException" />.
	/// </remarks>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsLessThanOrEqualTo<TNumber>(
		this IThat<TNumber> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, expected, new NumberTolerance<TNumber>(CalculateDifference),
			Comparison.LessThanOrEqualTo, false);

	/// <summary>
	///     Verifies that the subject is less than or equal to the <paramref name="expected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> <paramref name="expected" /> value throws an <see cref="System.ArgumentOutOfRangeException" />.
	/// </remarks>
	[GuaranteesNotNull]
	public static NumberToleranceResult<TNumber, IThat<TNumber?>> IsLessThanOrEqualTo<TNumber>(
		this IThat<TNumber?> subject, TNumber? expected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, expected, new NumberTolerance<TNumber>(CalculateDifference),
			Comparison.LessThanOrEqualTo, false);

	/// <summary>
	///     Verifies that the subject is not less than or equal to the <paramref name="unexpected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> subject is not less than or equal to any value, so it satisfies this expectation
	///     although it fails <c>IsGreaterThan</c>. A <c>NaN</c> <paramref name="unexpected" /> value throws an
	///     <see cref="System.ArgumentOutOfRangeException" />, while a <see langword="null" /> one fails this
	///     expectation as well as <c>IsLessThanOrEqualTo</c>.
	/// </remarks>
	public static NumberToleranceResult<TNumber, IThat<TNumber>> IsNotLessThanOrEqualTo<TNumber>(
		this IThat<TNumber> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference),
			Comparison.LessThanOrEqualTo, true);

	/// <summary>
	///     Verifies that the subject is not less than or equal to the <paramref name="unexpected" /> value.
	/// </summary>
	/// <remarks>
	///     A <c>NaN</c> subject is not less than or equal to any value, so it satisfies this expectation
	///     although it fails <c>IsGreaterThan</c>. A <c>NaN</c> <paramref name="unexpected" /> value throws an
	///     <see cref="System.ArgumentOutOfRangeException" />, while a <see langword="null" /> one fails this
	///     expectation as well as <c>IsLessThanOrEqualTo</c>.
	/// </remarks>
	[GuaranteesNotNull]
	public static NumberToleranceResult<TNumber, IThat<TNumber?>> IsNotLessThanOrEqualTo<TNumber>(
		this IThat<TNumber?> subject, TNumber? unexpected)
		where TNumber : struct, INumber<TNumber>
		=> Compare(subject, unexpected, new NumberTolerance<TNumber>(CalculateDifference),
			Comparison.LessThanOrEqualTo, true);
#else
	private const string IsLessThanOrEqualToSummary =
		"Verifies that the subject is less than or equal to the <paramref name=\"expected\" /> value.";

	private const string IsLessThanOrEqualToRemarks =
		"A <c>NaN</c> <paramref name=\"expected\" /> value throws an <see cref=\"System.ArgumentOutOfRangeException\" />.";

	private const string IsNotLessThanOrEqualToSummary =
		"Verifies that the subject is not less than or equal to the <paramref name=\"unexpected\" /> value.";

	private const string IsNotLessThanOrEqualToRemarks =
		"A <c>NaN</c> subject is not less than or equal to any value, so it satisfies this expectation\n" +
		"although it fails <c>IsGreaterThan</c>. A <c>NaN</c> <paramref name=\"unexpected\" /> value throws an\n" +
		"<see cref=\"System.ArgumentOutOfRangeException\" />, while a <see langword=\"null\" /> one fails this\n" +
		"expectation as well as <c>IsLessThanOrEqualTo</c>.";

	[CreateExpectationFamily("Is{Not}LessThanOrEqualTo", Factory = typeof(NumberToleranceFactory),
		Summary = IsLessThanOrEqualToSummary, NegatedSummary = IsNotLessThanOrEqualToSummary,
		Remarks = IsLessThanOrEqualToRemarks, NegatedRemarks = IsNotLessThanOrEqualToRemarks)]
	internal static NumberToleranceResult<TNumber, IThat<TNumber>> IsLessThanOrEqualToCore<TNumber>(
		IThat<TNumber> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Compare(subject, expected, initialOptions, Comparison.LessThanOrEqualTo, negated);

	[CreateExpectationFamily("Is{Not}LessThanOrEqualTo", Factory = typeof(NumberToleranceFactory), GuaranteesNotNull = true,
		Summary = IsLessThanOrEqualToSummary, NegatedSummary = IsNotLessThanOrEqualToSummary,
		Remarks = IsLessThanOrEqualToRemarks, NegatedRemarks = IsNotLessThanOrEqualToRemarks)]
	internal static NumberToleranceResult<TNumber, IThat<TNumber?>> IsLessThanOrEqualToForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		TNumber? expected,
		NumberTolerance<TNumber> initialOptions,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Compare(subject, expected, initialOptions, Comparison.LessThanOrEqualTo, negated);
#endif
}
