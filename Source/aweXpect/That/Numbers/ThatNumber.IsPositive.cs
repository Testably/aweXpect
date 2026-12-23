using aweXpect.Core;
using aweXpect.Results;
#if !NET8_0_OR_GREATER
using System;
using aweXpect.Helpers;
using aweXpect.SourceGenerators;
#endif

namespace aweXpect;

public static partial class ThatNumber
{
	private static readonly PredicateTexts PositiveTexts =
		new("is positive", "are positive", "is not positive", "are not positive");

#if NET8_0_OR_GREATER
	/// <summary>
	///     Verifies that the subject is positive.
	/// </summary>
	/// <remarks>
	///     Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>
	///     and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.
	/// </remarks>
	public static AndOrResult<TNumber, IThat<TNumber>> IsPositive<TNumber>(
		this IThat<TNumber> subject)
		where TNumber : struct, INumber<TNumber>
		=> Satisfies(subject, static actual => actual > default(TNumber), PositiveTexts, false);

	/// <summary>
	///     Verifies that the subject is positive.
	/// </summary>
	/// <remarks>
	///     Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>
	///     and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsPositive<TNumber>(
		this IThat<TNumber?> subject)
		where TNumber : struct, INumber<TNumber>
		=> Satisfies(subject, static actual => actual > default(TNumber), PositiveTexts, false);

	/// <summary>
	///     Verifies that the subject is not positive.
	/// </summary>
	/// <remarks>
	///     Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>
	///     and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.
	/// </remarks>
	public static AndOrResult<TNumber, IThat<TNumber>> IsNotPositive<TNumber>(
		this IThat<TNumber> subject)
		where TNumber : struct, INumber<TNumber>
		=> Satisfies(subject, static actual => actual > default(TNumber), PositiveTexts, true);

	/// <summary>
	///     Verifies that the subject is not positive.
	/// </summary>
	/// <remarks>
	///     Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>
	///     and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsNotPositive<TNumber>(
		this IThat<TNumber?> subject)
		where TNumber : struct, INumber<TNumber>
		=> Satisfies(subject, static actual => actual > default(TNumber), PositiveTexts, true);
#else
	private const string IsPositiveSummary = "Verifies that the subject is positive.";
	private const string IsNotPositiveSummary = "Verifies that the subject is not positive.";

	private const string IsPositiveRemarks =
		"Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>\n" +
		"and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.";

	[CreateExpectationFamily("Is{Not}Positive", Factory = typeof(SignedNumberFactory),
		Summary = IsPositiveSummary, NegatedSummary = IsNotPositiveSummary, Remarks = IsPositiveRemarks)]
	internal static AndOrResult<TNumber, IThat<TNumber>> IsPositiveCore<TNumber>(
		IThat<TNumber> subject,
		NumberSign<TNumber> sign,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Satisfies(subject, sign.IsPositive, PositiveTexts, negated);

	[CreateExpectationFamily("Is{Not}Positive", Factory = typeof(SignedNumberFactory), GuaranteesNotNull = true,
		Summary = IsPositiveSummary, NegatedSummary = IsNotPositiveSummary, Remarks = IsPositiveRemarks)]
	internal static AndOrResult<TNumber, IThat<TNumber?>> IsPositiveForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		NumberSign<TNumber> sign,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Satisfies(subject, sign.IsPositive, PositiveTexts, negated);
#endif
}
