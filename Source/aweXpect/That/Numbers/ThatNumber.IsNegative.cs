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
	private static readonly PredicateTexts NegativeTexts =
		new("is negative", "are negative", "is not negative", "are not negative");

#if NET8_0_OR_GREATER
	/// <summary>
	///     Verifies that the subject is negative.
	/// </summary>
	/// <remarks>
	///     Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>
	///     and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.
	/// </remarks>
	public static AndOrResult<TNumber, IThat<TNumber>> IsNegative<TNumber>(
		this IThat<TNumber> subject)
		where TNumber : struct, INumber<TNumber>
		=> Satisfies(subject, static actual => actual < default(TNumber), NegativeTexts, false);

	/// <summary>
	///     Verifies that the subject is negative.
	/// </summary>
	/// <remarks>
	///     Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>
	///     and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsNegative<TNumber>(
		this IThat<TNumber?> subject)
		where TNumber : struct, INumber<TNumber>
		=> Satisfies(subject, static actual => actual < default(TNumber), NegativeTexts, false);

	/// <summary>
	///     Verifies that the subject is not negative.
	/// </summary>
	/// <remarks>
	///     Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>
	///     and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.
	/// </remarks>
	public static AndOrResult<TNumber, IThat<TNumber>> IsNotNegative<TNumber>(
		this IThat<TNumber> subject)
		where TNumber : struct, INumber<TNumber>
		=> Satisfies(subject, static actual => actual < default(TNumber), NegativeTexts, true);

	/// <summary>
	///     Verifies that the subject is not negative.
	/// </summary>
	/// <remarks>
	///     Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>
	///     and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsNotNegative<TNumber>(
		this IThat<TNumber?> subject)
		where TNumber : struct, INumber<TNumber>
		=> Satisfies(subject, static actual => actual < default(TNumber), NegativeTexts, true);
#else
	private const string IsNegativeSummary = "Verifies that the subject is negative.";
	private const string IsNotNegativeSummary = "Verifies that the subject is not negative.";

	private const string IsNegativeRemarks =
		"Neither zero nor <c>NaN</c> is positive or negative, so both fail <c>IsPositive</c> and <c>IsNegative</c>\n" +
		"and satisfy <c>IsNotPositive</c> and <c>IsNotNegative</c>.";

	[CreateExpectationFamily("Is{Not}Negative", Factory = typeof(SignedNumberFactory),
		Summary = IsNegativeSummary, NegatedSummary = IsNotNegativeSummary, Remarks = IsNegativeRemarks)]
	internal static AndOrResult<TNumber, IThat<TNumber>> IsNegativeCore<TNumber>(
		IThat<TNumber> subject,
		NumberSign<TNumber> sign,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Satisfies(subject, sign.IsNegative, NegativeTexts, negated);

	[CreateExpectationFamily("Is{Not}Negative", Factory = typeof(SignedNumberFactory), GuaranteesNotNull = true,
		Summary = IsNegativeSummary, NegatedSummary = IsNotNegativeSummary, Remarks = IsNegativeRemarks)]
	internal static AndOrResult<TNumber, IThat<TNumber?>> IsNegativeForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		NumberSign<TNumber> sign,
		bool negated)
		where TNumber : struct, IComparable<TNumber>
		=> Satisfies(subject, sign.IsNegative, NegativeTexts, negated);
#endif
}
