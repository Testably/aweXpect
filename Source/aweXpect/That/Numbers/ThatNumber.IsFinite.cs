using aweXpect.Core;
using aweXpect.Results;
#if !NET8_0_OR_GREATER
using aweXpect.Helpers;
using aweXpect.SourceGenerators;
#endif

namespace aweXpect;

public static partial class ThatNumber
{
	private static readonly PredicateTexts FiniteTexts =
		new("is finite", "are finite", "is not finite", "are not finite");

#if NET8_0_OR_GREATER
	/// <summary>
	///     Verifies that the subject is finite.
	/// </summary>
	/// <remarks>
	///     Finite means neither infinity nor not a number (NaN).
	/// </remarks>
	public static AndOrResult<TNumber, IThat<TNumber>> IsFinite<TNumber>(this IThat<TNumber> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => !TNumber.IsInfinity(actual) && !TNumber.IsNaN(actual), FiniteTexts,
			false);

	/// <summary>
	///     Verifies that the subject is finite.
	/// </summary>
	/// <remarks>
	///     Finite means neither infinity nor not a number (NaN) nor <see langword="null" />.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsFinite<TNumber>(this IThat<TNumber?> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => !TNumber.IsInfinity(actual) && !TNumber.IsNaN(actual), FiniteTexts,
			false);

	/// <summary>
	///     Verifies that the subject is not finite.
	/// </summary>
	/// <remarks>
	///     Not finite means either infinity or not a number (NaN).
	/// </remarks>
	public static AndOrResult<TNumber, IThat<TNumber>> IsNotFinite<TNumber>(this IThat<TNumber> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => !TNumber.IsInfinity(actual) && !TNumber.IsNaN(actual), FiniteTexts,
			true);

	/// <summary>
	///     Verifies that the subject is not finite.
	/// </summary>
	/// <remarks>
	///     Not finite means either infinity or not a number (NaN). A <see langword="null" /> subject fails.
	/// </remarks>
	[GuaranteesNotNull]
	public static AndOrResult<TNumber, IThat<TNumber?>> IsNotFinite<TNumber>(this IThat<TNumber?> subject)
		where TNumber : struct, IFloatingPointIeee754<TNumber>
		=> Satisfies(subject, static actual => !TNumber.IsInfinity(actual) && !TNumber.IsNaN(actual), FiniteTexts,
			true);
#else
	private const string IsFiniteSummary = "Verifies that the subject is finite.";
	private const string IsNotFiniteSummary = "Verifies that the subject is not finite.";
	private const string FiniteRemarks = "Finite means neither infinity nor not a number (NaN).";
	private const string NotFiniteRemarks = "Not finite means either infinity or not a number (NaN).";

	[CreateExpectationFamily("Is{Not}Finite", Factory = typeof(FloatingPointNumberFactory),
		Summary = IsFiniteSummary, NegatedSummary = IsNotFiniteSummary,
		Remarks = FiniteRemarks, NegatedRemarks = NotFiniteRemarks)]
	internal static AndOrResult<TNumber, IThat<TNumber>> IsFiniteCore<TNumber>(
		IThat<TNumber> subject,
		FloatingPointTraits<TNumber> traits,
		bool negated)
		where TNumber : struct
		=> Satisfies(subject, traits.IsFinite, FiniteTexts, negated);

	[CreateExpectationFamily("Is{Not}Finite", Factory = typeof(FloatingPointNumberFactory), GuaranteesNotNull = true,
		Summary = IsFiniteSummary, NegatedSummary = IsNotFiniteSummary,
		Remarks = "Finite means neither infinity nor not a number (NaN) nor <see langword=\"null\" />.",
		NegatedRemarks = "Not finite means either infinity or not a number (NaN). A <see langword=\"null\" /> subject fails.")]
	internal static AndOrResult<TNumber, IThat<TNumber?>> IsFiniteForNullableCore<TNumber>(
		IThat<TNumber?> subject,
		FloatingPointTraits<TNumber> traits,
		bool negated)
		where TNumber : struct
		=> Satisfies(subject, traits.IsFinite, FiniteTexts, negated);
#endif
}
