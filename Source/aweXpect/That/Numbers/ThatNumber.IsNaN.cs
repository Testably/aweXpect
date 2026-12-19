using aweXpect.Core;
using aweXpect.Results;
#if !NET8_0_OR_GREATER
using aweXpect.Helpers;
using aweXpect.SourceGenerators;
#endif

namespace aweXpect;

public static partial class ThatNumber
{
	private static readonly PredicateTexts NaNTexts = new("is NaN", "are NaN", "is not NaN", "are not NaN");

#if NET8_0_OR_GREATER
	/// <summary>
	///     Verifies that the subject is not a number (<see cref="double.IsNaN(double)">NaN</see>).
	/// </summary>
	public static AndOrResult<TNumber, IThat<TNumber>> IsNaN<TNumber>(this IThat<TNumber> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => TNumber.IsNaN(actual), NaNTexts, false);

	/// <summary>
	///     Verifies that the subject is not a number (<see cref="double.IsNaN(double)">NaN</see>).
	/// </summary>
	/// <remarks>
	///     <see langword="null" /> is not treated as NaN.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsNaN<TNumber>(this IThat<TNumber?> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => TNumber.IsNaN(actual), NaNTexts, false);

	/// <summary>
	///     Verifies that the subject is a number (not <see cref="double.IsNaN(double)">NaN</see>).
	/// </summary>
	public static AndOrResult<TNumber, IThat<TNumber>> IsNotNaN<TNumber>(this IThat<TNumber> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => TNumber.IsNaN(actual), NaNTexts, true);

	/// <summary>
	///     Verifies that the subject is a number (not <see cref="double.IsNaN(double)">NaN</see>).
	/// </summary>
	/// <remarks>
	///     <see langword="null" /> is neither treated as NaN nor as not NaN, so it fails.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsNotNaN<TNumber>(this IThat<TNumber?> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => TNumber.IsNaN(actual), NaNTexts, true);
#else
	private const string IsNaNSummary = "Verifies that the subject is not a number (<see cref=\"double.IsNaN(double)\">NaN</see>).";
	private const string IsNotNaNSummary = "Verifies that the subject is a number (not <see cref=\"double.IsNaN(double)\">NaN</see>).";

	[CreateExpectationFamily("Is{Not}NaN", Factory = typeof(FloatingPointNumberFactory),
		Summary = IsNaNSummary, NegatedSummary = IsNotNaNSummary)]
	internal static AndOrResult<TNumber, IThat<TNumber>> IsNaNCore<TNumber>(
		IThat<TNumber> subject,
		FloatingPointTraits<TNumber> traits,
		bool negated)
		where TNumber : struct
		=> Satisfies(subject, traits.IsNaN, NaNTexts, negated);

	[CreateExpectationFamily("Is{Not}NaN", Factory = typeof(FloatingPointNumberFactory), GuaranteesNotNull = true,
		Summary = IsNaNSummary, NegatedSummary = IsNotNaNSummary,
		Remarks = "<see langword=\"null\" /> is not treated as NaN.",
		NegatedRemarks = "<see langword=\"null\" /> is neither treated as NaN nor as not NaN, so it fails.")]
	internal static AndOrResult<TNumber, IThat<TNumber?>> IsNaNForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		FloatingPointTraits<TNumber> traits,
		bool negated)
		where TNumber : struct
		=> Satisfies(subject, traits.IsNaN, NaNTexts, negated);
#endif
}
