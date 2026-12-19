using System;
using aweXpect.Core;
using aweXpect.Core.Constraints;
using aweXpect.Core.Extending;
using aweXpect.Results;

namespace aweXpect;

public static partial class ThatNumber
{
	private static AndOrResult<TNumber, IThat<TNumber>> Satisfies<TNumber>(
		IThat<TNumber> subject, Func<TNumber, bool> predicate, PredicateTexts texts, bool negated)
		where TNumber : struct
		=> new(subject.Get().ExpectationBuilder.AddConstraint(
				(Predicate: predicate, Texts: texts, Negated: negated),
				static (state, it, grammars) =>
					new PredicateConstraint<TNumber>(it, grammars, state.Predicate, state.Texts)
						.InvertIf(state.Negated)),
			subject);

	private static AndOrResult<TNumber, IThat<TNumber?>> Satisfies<TNumber>(
		IThat<TNumber?> subject, Func<TNumber, bool> predicate, PredicateTexts texts, bool negated)
		where TNumber : struct
		=> new(subject.Get().ExpectationBuilder.AddConstraint(
				(Predicate: predicate, Texts: texts, Negated: negated),
				static (state, it, grammars) =>
					new NullablePredicateConstraint<TNumber>(it, grammars, state.Predicate, state.Texts)
						.InvertIf(state.Negated)),
			subject);

	private sealed class PredicateTexts(string isText, string areText, string isNotText, string areNotText)
	{
		public string Expectation(ExpectationGrammars grammars) => grammars.Verb(isText, areText);

		public string NegatedExpectation(ExpectationGrammars grammars) => grammars.Verb(isNotText, areNotText);
	}

	private sealed class PredicateConstraint<TNumber>(
		string it,
		ExpectationGrammars grammars,
		Func<TNumber, bool> predicate,
		PredicateTexts texts)
		: ConstraintResult.WithValue<TNumber>(it, grammars),
			IValueConstraint<TNumber>
		where TNumber : struct
	{
		public ConstraintResult IsMetBy(TNumber actual)
		{
			Actual = actual;
			Outcome = predicate(actual) ? Outcome.Success : Outcome.Failure;
			return this;
		}

		protected override void AppendNormalExpectation(StringBuilder stringBuilder, string? indentation = null)
			=> stringBuilder.Append(texts.Expectation(Grammars));

		protected override void AppendNormalResult(StringBuilder stringBuilder, string? indentation = null)
		{
			stringBuilder.Append(It).Append(Grammars.SubjectVerb(It, " was ", " were "));
			Formatter.Format(stringBuilder, Actual);
		}

		protected override void AppendNegatedExpectation(StringBuilder stringBuilder, string? indentation = null)
			=> stringBuilder.Append(texts.NegatedExpectation(Grammars));
	}

	private sealed class NullablePredicateConstraint<TNumber>(
		string it,
		ExpectationGrammars grammars,
		Func<TNumber, bool> predicate,
		PredicateTexts texts)
		: ConstraintResult.WithNotNullValue<TNumber?>(it, grammars),
			IValueConstraint<TNumber?>
		where TNumber : struct
	{
		public ConstraintResult IsMetBy(TNumber? actual)
		{
			Actual = actual;
			Outcome = actual is not null && predicate(actual.Value) ? Outcome.Success : Outcome.Failure;
			return this;
		}

		protected override void AppendNormalExpectation(StringBuilder stringBuilder, string? indentation = null)
			=> stringBuilder.Append(texts.Expectation(Grammars));

		protected override void AppendNormalResult(StringBuilder stringBuilder, string? indentation = null)
		{
			stringBuilder.Append(It).Append(Grammars.SubjectVerb(It, " was ", " were "));
			Formatter.Format(stringBuilder, Actual);
		}

		protected override void AppendNegatedExpectation(StringBuilder stringBuilder, string? indentation = null)
			=> stringBuilder.Append(texts.NegatedExpectation(Grammars));
	}
}
