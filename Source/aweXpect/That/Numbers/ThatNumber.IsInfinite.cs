using aweXpect.Core;
using aweXpect.Results;
#if !NET8_0_OR_GREATER
using aweXpect.Helpers;
using aweXpect.SourceGenerators;
#endif

namespace aweXpect;

public static partial class ThatNumber
{
	private static readonly PredicateTexts InfiniteTexts =
		new("is infinite", "are infinite", "is not infinite", "are not infinite");

#if NET8_0_OR_GREATER
	/// <summary>
	///     Verifies that the subject is infinite.
	/// </summary>
	public static AndOrResult<TNumber, IThat<TNumber>> IsInfinite<TNumber>(this IThat<TNumber> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => TNumber.IsInfinity(actual), InfiniteTexts, false);

	/// <summary>
	///     Verifies that the subject is infinite.
	/// </summary>
	/// <remarks>
	///     <see langword="null" /> is not treated as infinite.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsInfinite<TNumber>(this IThat<TNumber?> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => TNumber.IsInfinity(actual), InfiniteTexts, false);

	/// <summary>
	///     Verifies that the subject is not infinite.
	/// </summary>
	public static AndOrResult<TNumber, IThat<TNumber>> IsNotInfinite<TNumber>(this IThat<TNumber> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => TNumber.IsInfinity(actual), InfiniteTexts, true);

	/// <summary>
	///     Verifies that the subject is not infinite.
	/// </summary>
	/// <remarks>
	///     <see langword="null" /> is neither treated as infinite nor as not infinite, so it fails.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsNotInfinite<TNumber>(this IThat<TNumber?> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => TNumber.IsInfinity(actual), InfiniteTexts, true);
#else
	private const string IsInfiniteSummary = "Verifies that the subject is infinite.";
	private const string IsNotInfiniteSummary = "Verifies that the subject is not infinite.";

	[CreateExpectationFamily("Is{Not}Infinite", Factory = typeof(FloatingPointNumberFactory),
		Summary = IsInfiniteSummary, NegatedSummary = IsNotInfiniteSummary)]
	internal static AndOrResult<TNumber, IThat<TNumber>> IsInfiniteCore<TNumber>(
		IThat<TNumber> subject,
		FloatingPointTraits<TNumber> traits,
		bool negated)
		where TNumber : struct
		=> Satisfies(subject, traits.IsInfinity, InfiniteTexts, negated);

	[CreateExpectationFamily("Is{Not}Infinite", Factory = typeof(FloatingPointNumberFactory),
		GuaranteesNotNull = true, Summary = IsInfiniteSummary, NegatedSummary = IsNotInfiniteSummary,
		Remarks = "<see langword=\"null\" /> is not treated as infinite.",
		NegatedRemarks = "<see langword=\"null\" /> is neither treated as infinite nor as not infinite, so it fails.")]
	internal static AndOrResult<TNumber, IThat<TNumber?>> IsInfiniteForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		FloatingPointTraits<TNumber> traits,
		bool negated)
		where TNumber : struct
		=> Satisfies(subject, traits.IsInfinity, InfiniteTexts, negated);
#endif
}
