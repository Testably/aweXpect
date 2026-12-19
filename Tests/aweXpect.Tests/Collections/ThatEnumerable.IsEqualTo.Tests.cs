using System.Collections.Generic;
using System.Linq;
using aweXpect.Core;
using aweXpect.Customization;

// ReSharper disable PossibleMultipleEnumeration

namespace aweXpect.Tests;

public sealed partial class ThatEnumerable
{
	public sealed partial class IsEqualTo
	{
		public sealed class InSameOrderTests
		{
			[Test]
			public async Task CollectionWithMoreDeviationsThanTheCustomizedMaximum_ShouldFail()
			{
				IEnumerable<int> subject = ToEnumerable(Enumerable.Range(1, 21).ToArray());

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(Array.Empty<int>());
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection Array.Empty<int>() in order,
					             but it had more than 4 deviations:
					               contained item 1 at index 0 that was not expected,
					               contained item 2 at index 1 that was not expected,
					               (… and maybe more)

					             Collection:
					             [1, 2, (… and maybe more)]

					             Expected:
					             []
					             """)
					.Because("the listed deviations are capped by the maximum number of collection items");
			}

			[Test]
			public async Task CollectionWithMoreThan20Deviations_ShouldFail()
			{
				IEnumerable<int> subject = ToEnumerable(Enumerable.Range(1, 21).ToArray());

				async Task Act()
					=> await That(subject).IsEqualTo(Array.Empty<int>());

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection Array.Empty<int>() in order,
					             but it had more than 20 deviations:
					               contained item 1 at index 0 that was not expected,
					               contained item 2 at index 1 that was not expected,
					               contained item 3 at index 2 that was not expected,
					               contained item 4 at index 3 that was not expected,
					               contained item 5 at index 4 that was not expected,
					               contained item 6 at index 5 that was not expected,
					               contained item 7 at index 6 that was not expected,
					               contained item 8 at index 7 that was not expected,
					               contained item 9 at index 8 that was not expected,
					               contained item 10 at index 9 that was not expected,
					               (… and maybe more)

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and maybe more)
					             ]

					             Expected:
					             []
					             """);
			}

			[Test]
			public async Task CollectionWithMoreThan20Deviations_WhenSubjectIsAnArray_ShouldNameTheRemainingItems()
			{
				int[] subject = Enumerable.Range(1, 21).ToArray();

				async Task Act()
					=> await That(subject).IsEqualTo(Array.Empty<int>());

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection Array.Empty<int>() in order,
					             but it had more than 20 deviations:
					               contained item 1 at index 0 that was not expected,
					               contained item 2 at index 1 that was not expected,
					               contained item 3 at index 2 that was not expected,
					               contained item 4 at index 3 that was not expected,
					               contained item 5 at index 4 that was not expected,
					               contained item 6 at index 5 that was not expected,
					               contained item 7 at index 6 that was not expected,
					               contained item 8 at index 7 that was not expected,
					               contained item 9 at index 8 that was not expected,
					               contained item 10 at index 9 that was not expected,
					               (… and maybe more)

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and 11 more)
					             ]

					             Expected:
					             []
					             """)
					.Because("the number of items of an array is known, although the comparison stops early");
			}

			[Test]
			public async Task CollectionWithMoreThan20IncorrectItems_ShouldFail()
			{
				IEnumerable<int> subject = ToEnumerable(Enumerable.Range(1, 21).ToArray());
				int[] expected = Enumerable.Range(101, 21).ToArray();

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it had more than 20 deviations:
					               contained item 1 at index 0 instead of 101,
					               contained item 2 at index 1 instead of 102,
					               contained item 3 at index 2 instead of 103,
					               contained item 4 at index 3 instead of 104,
					               contained item 5 at index 4 instead of 105,
					               contained item 6 at index 5 instead of 106,
					               contained item 7 at index 6 instead of 107,
					               contained item 8 at index 7 instead of 108,
					               contained item 9 at index 8 instead of 109,
					               contained item 10 at index 9 instead of 110,
					               (… and maybe more)

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and maybe more)
					             ]

					             Expected:
					             [
					               101,
					               102,
					               103,
					               104,
					               105,
					               106,
					               107,
					               108,
					               109,
					               110,
					               (… and 11 more)
					             ]
					             """)
					.Because("an item that differs from the expected item at its position is a deviation, too");
			}

			[Test]
			public async Task CompletelyDifferentCollections_ShouldFail()
			{
				IEnumerable<int> subject = Enumerable.Range(1, 11).ToArray();
				IEnumerable<int> expected = Enumerable.Range(100, 11).ToArray();

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it
					               contained item 1 at index 0 instead of 100 and
					               contained item 2 at index 1 instead of 101 and
					               contained item 3 at index 2 instead of 102 and
					               contained item 4 at index 3 instead of 103 and
					               contained item 5 at index 4 instead of 104 and
					               contained item 6 at index 5 instead of 105 and
					               contained item 7 at index 6 instead of 106 and
					               contained item 8 at index 7 instead of 107 and
					               contained item 9 at index 8 instead of 108 and
					               contained item 10 at index 9 instead of 109 and
					               contained item 11 at index 10 instead of 110

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and 1 more)
					             ]

					             Expected:
					             [
					               100,
					               101,
					               102,
					               103,
					               104,
					               105,
					               106,
					               107,
					               108,
					               109,
					               (… and 1 more)
					             ]
					             """);
			}

			[Test]
			public async Task EmptyCollection_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(Array.Empty<string>());
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it lacked all 3 expected items

					             Collection:
					             []

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task VeryDifferentCollections_ShouldFail()
			{
				IEnumerable<int> subject = Enumerable.Range(1, 10);
				IEnumerable<int> expected = Enumerable.Range(101, 10);

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it
					               contained item 1 at index 0 instead of 101 and
					               contained item 2 at index 1 instead of 102 and
					               contained item 3 at index 2 instead of 103 and
					               contained item 4 at index 3 instead of 104 and
					               contained item 5 at index 4 instead of 105 and
					               contained item 6 at index 5 instead of 106 and
					               contained item 7 at index 6 instead of 107 and
					               contained item 8 at index 7 instead of 108 and
					               contained item 9 at index 8 instead of 109 and
					               contained item 10 at index 9 instead of 110

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10
					             ]

					             Expected:
					             [
					               101,
					               102,
					               103,
					               104,
					               105,
					               106,
					               107,
					               108,
					               109,
					               110
					             ]
					             """);
			}

			[Test]
			public async Task WhenAnEarlierAttemptWasASetWithAComparer_ShouldNotNameItsComparerForANullSubject()
			{
				int calls = 0;
				Func<HashSet<string>?> subject = ()
					=> calls++ == 0
						? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
						{
							"a",
						}
						: null;

				async Task Act()
					=> await That(subject).Eventually().WithinTwoAttempts(5.Seconds())
						.IsEqualTo(["b",]).InAnyOrder().WithTimeProvider(new MockTimeSystem().ToTimeProvider());

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             eventually is equal to collection ["b",] in any order within 0:05,
					             but it was <null>
					             """);
			}

			[Test]
			public async Task WhenComparerIsSpecifiedTwice_ShouldUseTheLastComparer()
			{
				IEnumerable<int> subject = ToEnumerable([1, 2, 3,]);

				async Task Act()
					=> await That(subject).IsEqualTo([4, 5, 6,])
						.Using(new AllDifferentComparer()).Using(new AllEqualComparer());

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenComparerIsSpecifiedTwice_WhenNegated_ShouldUseTheLastComparer()
			{
				IEnumerable<int> subject = ToEnumerable([1, 2, 3,]);

				async Task Act()
					=> await That(subject).IsNotEqualTo([1, 2, 3,])
						.Using(new AllEqualComparer()).Using(new AllDifferentComparer());

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenExpectedIsNull_ShouldFail()
			{
				IEnumerable<int> subject = Enumerable.Range(1, 11).ToArray();
				IEnumerable<int>? expected = null;

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but the expected collection was <null>

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and 1 more)
					             ]
					             """);
			}

			[Test]
			public async Task WhenOnlyTheExpectedContextReadsTheThrowingCountOfTheExpectedCollection_ShouldFailWithoutIt()
			{
				int[] subject = [1, 2, 3,];
				ThrowingCollection<int> expected = new(new InvalidOperationException("boom"), ThrowingMembers.Count, 1, 2)
				{
					CountReadsBeforeThrowing = 1,
				};

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item 3 at index 2 that was not expected

					             Collection:
					             [1, 2, 3]
					             """);
			}

			[Test]
			public async Task WhenMaximumNumberOfCollectionItemsIsIntMaxValue_ShouldFailNormally()
			{
				int[] subject = [1, 2, 3,];

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(int.MaxValue))
					{
						await That(subject).IsEqualTo([1, 2, 4,]);
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection [1, 2, 4,] in order,
					             but it contained item 3 at index 2 instead of 4

					             Collection:
					             [1, 2, 3]

					             Expected:
					             [1, 2, 4]
					             """)
					.Because("int.MaxValue lists all items, so it must not overflow the limits derived from it");
			}

			[Test]
			[Arguments(100, 200)]
			[Arguments(127, 254)]
			[Arguments(128, 254)]
			[Arguments(200, 254)]
			[Arguments(int.MaxValue, 254)]
			public async Task WhenMoreEditsAreNeededThanAreTracked_ShouldReportTheExceededNumberOfDeviations(
				int maximumNumberOfCollectionItems, int expectedDeviations)
			{
				IEnumerable<int> subject = ToEnumerable(Enumerable.Range(1, 300).ToArray());
				int[] expected = Enumerable.Range(1001, 300).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems
						       .Set(maximumNumberOfCollectionItems))
					{
						await That(subject).IsEqualTo(expected);
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage($"*but it had more than {expectedDeviations} deviations:*").AsWildcard()
					.Because("at most 254 edits are tracked, whatever the maximum number of collection items is");
			}

			[Test]
			public async Task WhenReferenceTypeDoesNotMatchNullability_ShouldStillWork()
			{
				IEnumerable<string?> subject = ["foo", "bar", "baz",];

				async Task Act()
					=> await That(subject).IsEqualTo(["foo", "bar", "baz",]);

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenSubjectAndExpectedIsNull_ShouldSucceed()
			{
				IEnumerable<int>? subject = null;
				IEnumerable<int>? expected = null;

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenSubjectIsNull_ShouldFail()
			{
				IEnumerable<string>? subject = null;

				async Task Act()
					=> await That(subject).IsEqualTo(Array.Empty<string>());

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection Array.Empty<string>() in order,
					             but it was <null>
					             """);
			}

			[Test]
			public async Task WhenTheMatchTypeRejectsAnExpectedItem_ShouldThrowItsExceptionWhicheverItemsTheSubjectHas()
			{
				IEnumerable<int> subject = ToEnumerable(Array.Empty<int>());

				async Task Act()
					=> await That(subject).IsEqualTo(new[] { 1, 2, }).Rejecting(2);

				await That(Act).Throws<ArgumentException>()
					.WithParamName("expected").And
					.WithMessage("The 'expected' item 2 is rejected.").AsPrefix()
					.Because("the match type rejects the expected item before any item of the subject is compared");
			}

			[Test]
			public async Task WhenTypeDoesNotMatchNullabilityAndItemsDiffer_ShouldListTheExpectedItemsOnOneLine()
			{
				IEnumerable<double?> subject = [1.0, 2.0, 3.0,];
				List<double> expected = [1.0, 2.0, 4.0,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item 3.0 at index 2 instead of 4.0

					             Collection:
					             [1.0, 2.0, 3.0]

					             Expected:
					             [1.0, 2.0, 4.0]
					             """)
					.Because("casting the non-nullable expected items up keeps their count, which decides the layout");
			}

			[Test]
			public async Task WhenTypeDoesNotMatchNullability_ShouldStillWork()
			{
				IEnumerable<int?> subject = [1, 2, 3,];

				async Task Act()
					=> await That(subject).IsEqualTo([1, 2, 3,]);

				await That(Act).DoesNotThrow();
			}

			[Test]
			[Arguments(false, false)]
			[Arguments(false, true)]
			[Arguments(true, false)]
			[Arguments(true, true)]
			public async Task WhenUsingIsCombinedWithEquivalent_ShouldThrowInvalidOperationException(
				bool comparerFirst, bool negated)
			{
				IEnumerable<int> subject = ToEnumerable([1, 2, 3,]);

				async Task Act()
				{
					switch (comparerFirst, negated)
					{
						case (true, false):
							await That(subject).IsEqualTo([1, 2, 3,]).Using(new AllEqualComparer()).Equivalent();
							break;
						case (true, true):
							await That(subject).IsNotEqualTo([1, 2, 3,]).Using(new AllEqualComparer()).Equivalent();
							break;
						case (false, false):
							await That(subject).IsEqualTo([1, 2, 3,]).Equivalent().Using(new AllEqualComparer());
							break;
						case (false, true):
							await That(subject).IsNotEqualTo([1, 2, 3,]).Equivalent().Using(new AllEqualComparer());
							break;
					}
				}

				await That(Act).Throws<InvalidOperationException>()
					.WithMessage(comparerFirst
						? "Equivalent cannot be combined with Using."
						: "Using cannot be combined with Equivalent.")
					.Because("the second option would silently replace the comparison of the first one");
			}

			[Test]
			public async Task WithAdditionalAndMissingItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d", "e",]);
				string[] expected = ["a", "b", "c", "x", "y", "z",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it
					               contained item "d" at index 3 instead of "x" and
					               contained item "e" at index 4 instead of "y" and
					               lacked 1 of 6 expected items: "z"

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "x",
					               "y",
					               "z"
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalItem_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item "d" at index 3 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d", "e",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it
					               contained item "d" at index 3 that was not expected and
					               contained item "e" at index 4 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithCollectionInDifferentOrder_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "c", "b",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it
					               contained item "c" at index 1 instead of "b" and
					               contained item "b" at index 2 instead of "c"
					             (but the items match in a different order)

					             Collection:
					             [
					               "a",
					               "c",
					               "b"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithDeviationFollowedByMatchingItems_ShouldOnlyReportTheDeviation()
			{
				IEnumerable<int> subject = ToEnumerable([1, 4, 3,]);
				int[] expected = [1, 2, 3,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item 4 at index 1 instead of 2

					             Collection:
					             [1, 4, 3]

					             Expected:
					             [1, 2, 3]
					             """)
					.Because("the item after the deviation still matches the expectation it is aligned with");
			}

			[Test]
			public async Task WithDeviationFollowedByTheFirstExpectedItem_ShouldOnlyReportTheDeviation()
			{
				IEnumerable<int> subject = ToEnumerable([1, 4, 1,]);
				int[] expected = [1, 2, 1,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item 4 at index 1 instead of 2

					             Collection:
					             [1, 4, 1]

					             Expected:
					             [1, 2, 1]
					             """)
					.Because("each item is compared with the expected item at its position, so an item equal to the first expected item does not restart the comparison");
			}

			[Test]
			public async Task WithDuplicatesAtEndOfExpected_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it lacked 1 of 4 expected items: "c"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithDuplicatesAtEndOfSubject_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item "c" at index 3 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithDuplicatesInExpected_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it lacked 1 of 4 expected items: "a"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithDuplicatesInSubject_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "a", "b", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item "a" at index 0 that was not expected

					             Collection:
					             [
					               "a",
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithInfiniteSubject_ShouldFail()
			{
				IEnumerable<int> subject = CountUp();
				int[] expected = [1, 2, 3,];

				static IEnumerable<int> CountUp()
				{
					for (int i = 1; i < int.MaxValue; i++)
					{
						yield return i;
					}
				}

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it had more than 20 deviations:
					               contained item 4 at index 3 that was not expected,
					               contained item 5 at index 4 that was not expected,
					               contained item 6 at index 5 that was not expected,
					               contained item 7 at index 6 that was not expected,
					               contained item 8 at index 7 that was not expected,
					               contained item 9 at index 8 that was not expected,
					               contained item 10 at index 9 that was not expected,
					               contained item 11 at index 10 that was not expected,
					               contained item 12 at index 11 that was not expected,
					               contained item 13 at index 12 that was not expected,
					               (… and maybe more)

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and maybe more)
					             ]

					             Expected:
					             [1, 2, 3]
					             """)
					.Because("the enumeration stops once no alignment within the maximum number of deviations is left");
			}

			[Test]
			public async Task WithItemInsertedBeforeMoreThan20Items_ShouldOnlyReportTheInsertedItem()
			{
				IEnumerable<int> subject = Enumerable.Range(0, 25);
				int[] expected = Enumerable.Range(1, 24).ToArray();

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item 0 at index 0 that was not expected

					             Collection:
					             [
					               0,
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               (… and 15 more)
					             ]

					             Expected:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and 14 more)
					             ]
					             """)
					.Because("the failure reports the fewest edits that align the subject with the expected items, instead of every shifted item");
			}

			[Test]
			public async Task WithMissingItem_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "d",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it lacked 1 of 4 expected items: "d"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "d"
					             ]
					             """);
			}

			[Test]
			public async Task WithMissingItemInTheMiddle_ShouldOnlyReportTheMissingItem()
			{
				IEnumerable<int> subject = ToEnumerable([1, 2, 4, 5,]);
				int[] expected = [1, 2, 3, 4, 5,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it lacked 1 of 5 expected items: 3

					             Collection:
					             [1, 2, 4, 5]

					             Expected:
					             [1, 2, 3, 4, 5]
					             """)
					.Because("the failure reports the fewest edits that align the subject with the expected items, instead of every shifted item");
			}

			[Test]
			public async Task WithMissingItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "d", "e",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it lacked 2 of 5 expected items:
					               "d",
					               "e"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]
					             """);
			}

			[Test]
			public async Task WithMoreItemsInADifferentOrder_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "c", "b",]);
				string[] expected = ["a", "b",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item "c" at index 1 that was not expected

					             Collection:
					             [
					               "a",
					               "c",
					               "b"
					             ]

					             Expected:
					             [
					               "a",
					               "b"
					             ]
					             """)
					.Because("the additional item makes the collections differ in any order, too");
			}


			[Test]
			public async Task WithMovedItem_ShouldReportItInTheWrongOrder()
			{
				IEnumerable<int> subject = ToEnumerable([2, 3, 1,]);
				int[] expected = [1, 2, 3,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item 1 at index 2 in wrong order
					             (but the items match in a different order)

					             Collection:
					             [2, 3, 1]

					             Expected:
					             [1, 2, 3]
					             """)
					.Because("an item that the fewest edits remove at one position and insert at another was moved");
			}

			[Test]
			public async Task WithMissingAndOtherDeviationsAboveTheLimit_ShouldAlsoListTheMissingItems()
			{
				IEnumerable<int> subject = ToEnumerable([9, 1,]);
				int[] expected = Enumerable.Range(1, 8).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected);
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it had more than 4 deviations:
					               contained item 9 at index 0 instead of 1,
					               contained item 1 at index 1 instead of 2,
					               lacked 6 of 8 expected items:
					                 3,
					                 4,
					                 (… and 4 more)

					             Collection:
					             [9, 1]

					             Expected:
					             [1, 2, (… and 6 more)]
					             """)
					.Because("the run completed, so the missing items are known");
			}

			[Test]
			public async Task WithOnlyMissingItemsAboveTheDeviationLimit_ShouldListTheMissingItems()
			{
				IEnumerable<int> subject = ToEnumerable([1,]);
				int[] expected = Enumerable.Range(1, 6).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected);
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it lacked 5 of 6 expected items:
					               2,
					               3,
					               (… and 3 more)

					             Collection:
					             [1]

					             Expected:
					             [1, 2, (… and 4 more)]
					             """)
					.Because("the run completed, so the exact number of missing items is known");
			}

			[Test]
			public async Task WithOnlyMissingItemsAboveTheDeviationLimit_WhenSubjectIsEmpty_ShouldReportTheirNumber()
			{
				IEnumerable<int> subject = ToEnumerable(Array.Empty<int>());
				int[] expected = Enumerable.Range(1, 5).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected);
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it lacked all 5 expected items

					             Collection:
					             []

					             Expected:
					             [1, 2, (… and 3 more)]
					             """)
					.Because("the run completed, so the exact number of missing items is known");
			}

			[Test]
			public async Task WithSameCollection_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithSetInADifferentOrder_ShouldFail()
			{
				SortedSet<int> subject = [3, 2, 1,];
				int[] expected = [3, 2, 1,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it
					               contained item 1 at index 0 instead of 3 and
					               contained item 3 at index 2 instead of 1
					             (but the items match in a different order)

					             Collection:
					             [1, 2, 3]

					             Expected:
					             [3, 2, 1]
					             """);
			}

			[Test]
			public async Task WithSubsetAfterAbandonedPartialMatch_ShouldFail()
			{
				IEnumerable<int> subject = ToEnumerable([1, 2, 4, 2, 3,]);
				int[] expected = [2, 3,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it
					               contained item 1 at index 0 that was not expected and
					               contained item 2 at index 1 that was not expected and
					               contained item 4 at index 2 that was not expected

					             Collection:
					             [1, 2, 4, 2, 3]

					             Expected:
					             [2, 3]
					             """);
			}
		}

		public sealed class InSameOrderIgnoringDuplicatesTests
		{
			[Test]
			public async Task CollectionWithMoreThan20Deviations_ShouldFail()
			{
				IEnumerable<int> subject = ToEnumerable(Enumerable.Range(1, 21).ToArray());

				async Task Act()
					=> await That(subject).IsEqualTo(Array.Empty<int>()).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection Array.Empty<int>() in order ignoring duplicates,
					             but it had more than 20 deviations:
					               contained item 1 at index 0 that was not expected,
					               contained item 2 at index 1 that was not expected,
					               contained item 3 at index 2 that was not expected,
					               contained item 4 at index 3 that was not expected,
					               contained item 5 at index 4 that was not expected,
					               contained item 6 at index 5 that was not expected,
					               contained item 7 at index 6 that was not expected,
					               contained item 8 at index 7 that was not expected,
					               contained item 9 at index 8 that was not expected,
					               contained item 10 at index 9 that was not expected,
					               (… and maybe more)

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and maybe more)
					             ]

					             Expected:
					             []
					             """);
			}

			[Test]
			public async Task CompletelyDifferentCollections_ShouldFail()
			{
				IEnumerable<int> subject = Enumerable.Range(1, 11).ToArray();
				IEnumerable<int> expected = Enumerable.Range(100, 11).ToArray();

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it had more than 20 deviations:
					               contained item 1 at index 0 that was not expected,
					               contained item 2 at index 1 that was not expected,
					               contained item 3 at index 2 that was not expected,
					               contained item 4 at index 3 that was not expected,
					               contained item 5 at index 4 that was not expected,
					               contained item 6 at index 5 that was not expected,
					               contained item 7 at index 6 that was not expected,
					               contained item 8 at index 7 that was not expected,
					               contained item 9 at index 8 that was not expected,
					               contained item 10 at index 9 that was not expected,
					               (… and maybe more),
					               lacked all 11 unique expected items

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and 1 more)
					             ]

					             Expected:
					             [
					               100,
					               101,
					               102,
					               103,
					               104,
					               105,
					               106,
					               107,
					               108,
					               109,
					               (… and 1 more)
					             ]
					             """);
			}

			[Test]
			public async Task EmptyCollection_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(Array.Empty<string>());
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it lacked all 3 unique expected items

					             Collection:
					             []

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task EmptyCollectionWithDuplicatesInExpected_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(Array.Empty<string>());
				string[] expected = ["a", "a", "b",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it lacked all 2 unique expected items

					             Collection:
					             []

					             Expected:
					             [
					               "a",
					               "a",
					               "b"
					             ]
					             """);
			}

			[Test]
			public async Task VeryDifferentCollections_ShouldFail()
			{
				IEnumerable<int> subject = Enumerable.Range(1, 10);
				IEnumerable<int> expected = Enumerable.Range(101, 10);

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it
					               contained item 1 at index 0 that was not expected and
					               contained item 2 at index 1 that was not expected and
					               contained item 3 at index 2 that was not expected and
					               contained item 4 at index 3 that was not expected and
					               contained item 5 at index 4 that was not expected and
					               contained item 6 at index 5 that was not expected and
					               contained item 7 at index 6 that was not expected and
					               contained item 8 at index 7 that was not expected and
					               contained item 9 at index 8 that was not expected and
					               contained item 10 at index 9 that was not expected and
					               lacked all 10 unique expected items

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10
					             ]

					             Expected:
					             [
					               101,
					               102,
					               103,
					               104,
					               105,
					               106,
					               107,
					               108,
					               109,
					               110
					             ]
					             """);
			}

			[Test]
			public async Task WhenFalseIsSpecified_ShouldFailForDuplicates()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates(false);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item "c" at index 3 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """)
					.Because("the duplicates count, as without the option");
			}

			[Test]
			public async Task WhenFalseIsSpecified_ShouldSucceedForTheNegationWithDuplicates()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsNotEqualTo(expected).IgnoringDuplicates(false);

				await That(Act).DoesNotThrow()
					.Because("the duplicates count, as without the option");
			}

			[Test]
			[Arguments(true, true)]
			[Arguments(true, false)]
			[Arguments(false, true)]
			[Arguments(false, false)]
			public async Task WhenSpecifiedTwice_ShouldUseTheLastValue(bool first, bool second)
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates(first).IgnoringDuplicates(second);

				await That(Act).Throws<FailException>().OnlyIf(!second)
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item "c" at index 3 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalAndMissingItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d", "e",]);
				string[] expected = ["a", "b", "c", "x", "y", "z",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it
					               contained item "d" at index 3 that was not expected
					             and
					               contained item "e" at index 4 that was not expected
					             and
					               lacked 3 of 6 expected items:
					                 "x",
					                 "y",
					                 "z"

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "x",
					               "y",
					               "z"
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalItem_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it contained item "d" at index 3 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d", "e",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it
					               contained item "d" at index 3 that was not expected and
					               contained item "e" at index 4 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithCollectionInDifferentOrder_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "c", "b",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it contained item "b" at index 2 in wrong order
					             (but the items match in a different order)

					             Collection:
					             [
					               "a",
					               "c",
					               "b"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithDuplicateBeforeADeviation_ShouldReportTheIndexInTheSubject()
			{
				IEnumerable<int> subject = ToEnumerable([1, 1, 4, 2,]);
				int[] expected = [1, 2,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it contained item 4 at index 2 that was not expected

					             Collection:
					             [1, 1, 4, 2]

					             Expected:
					             [1, 2]
					             """)
					.Because("the index counts the position in the subject, not the distinct items");
			}

			[Test]
			public async Task WithDuplicatesAtEndOfExpected_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithDuplicatesAtEndOfSubject_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithDuplicatesInExpected_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithDuplicatesInSubject_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "a", "b", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithMissingItem_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "d",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it lacked 1 of 4 expected items: "d"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "d"
					             ]
					             """);
			}

			[Test]
			public async Task WithMissingItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "d", "e",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it lacked 2 of 5 expected items:
					               "d",
					               "e"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]
					             """);
			}

			[Test]
			public async Task WithMissingAndOtherDeviationsAboveTheLimit_ShouldAlsoListTheMissingItems()
			{
				IEnumerable<int> subject = ToEnumerable([9, 1,]);
				int[] expected = Enumerable.Range(1, 8).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected).IgnoringDuplicates();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it had more than 4 deviations:
					               contained item 9 at index 0 that was not expected,
					               lacked 7 of 8 expected items:
					                 2,
					                 3,
					                 (… and 5 more)

					             Collection:
					             [9, 1]

					             Expected:
					             [1, 2, (… and 6 more)]
					             """)
					.Because("the run completed, so the missing items are known");
			}

			[Test]
			public async Task WithOnlyMissingItemsAboveTheDeviationLimit_ShouldListTheMissingItems()
			{
				IEnumerable<int> subject = ToEnumerable([1,]);
				int[] expected = Enumerable.Range(1, 6).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected).IgnoringDuplicates();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it lacked 5 of 6 expected items:
					               2,
					               3,
					               (… and 3 more)

					             Collection:
					             [1]

					             Expected:
					             [1, 2, (… and 4 more)]
					             """)
					.Because("the run completed, so the exact number of missing items is known");
			}

			[Test]
			public async Task WithOnlyMissingItemsAboveTheDeviationLimit_WhenSubjectIsEmpty_ShouldReportTheirNumber()
			{
				IEnumerable<int> subject = ToEnumerable(Array.Empty<int>());
				int[] expected = Enumerable.Range(1, 5).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected).IgnoringDuplicates();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order ignoring duplicates,
					             but it lacked all 5 unique expected items

					             Collection:
					             []

					             Expected:
					             [1, 2, (… and 3 more)]
					             """)
					.Because("the run completed, so the exact number of missing items is known");
			}

			[Test]
			public async Task WithSameCollection_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}
		}

		public sealed class InAnyOrderTests
		{
			[Test]
			public async Task CollectionWithMoreThan20Deviations_ShouldFail()
			{
				IEnumerable<int> subject = ToEnumerable(Enumerable.Range(1, 21).ToArray());

				async Task Act()
					=> await That(subject).IsEqualTo(Array.Empty<int>()).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection Array.Empty<int>() in any order,
					             but it had more than 20 deviations:
					               contained item 1 at index 0 that was not expected,
					               contained item 2 at index 1 that was not expected,
					               contained item 3 at index 2 that was not expected,
					               contained item 4 at index 3 that was not expected,
					               contained item 5 at index 4 that was not expected,
					               contained item 6 at index 5 that was not expected,
					               contained item 7 at index 6 that was not expected,
					               contained item 8 at index 7 that was not expected,
					               contained item 9 at index 8 that was not expected,
					               contained item 10 at index 9 that was not expected,
					               (… and maybe more)

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and maybe more)
					             ]

					             Expected:
					             []
					             """);
			}

			[Test]
			public async Task CompletelyDifferentCollections_ShouldFail()
			{
				IEnumerable<int> subject = Enumerable.Range(1, 11).ToArray();
				IEnumerable<int> expected = Enumerable.Range(100, 11).ToArray();

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it had more than 20 deviations:
					               contained item 1 at index 0 that was not expected,
					               contained item 2 at index 1 that was not expected,
					               contained item 3 at index 2 that was not expected,
					               contained item 4 at index 3 that was not expected,
					               contained item 5 at index 4 that was not expected,
					               contained item 6 at index 5 that was not expected,
					               contained item 7 at index 6 that was not expected,
					               contained item 8 at index 7 that was not expected,
					               contained item 9 at index 8 that was not expected,
					               contained item 10 at index 9 that was not expected,
					               (… and maybe more),
					               lacked all 11 expected items

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and 1 more)
					             ]

					             Expected:
					             [
					               100,
					               101,
					               102,
					               103,
					               104,
					               105,
					               106,
					               107,
					               108,
					               109,
					               (… and 1 more)
					             ]
					             """);
			}

			[Test]
			public async Task EmptyCollection_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(Array.Empty<string>());
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it lacked all 3 expected items

					             Collection:
					             []

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task VeryDifferentCollections_ShouldFail()
			{
				IEnumerable<int> subject = Enumerable.Range(1, 10);
				IEnumerable<int> expected = Enumerable.Range(101, 10);

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it
					               contained item 1 at index 0 that was not expected and
					               contained item 2 at index 1 that was not expected and
					               contained item 3 at index 2 that was not expected and
					               contained item 4 at index 3 that was not expected and
					               contained item 5 at index 4 that was not expected and
					               contained item 6 at index 5 that was not expected and
					               contained item 7 at index 6 that was not expected and
					               contained item 8 at index 7 that was not expected and
					               contained item 9 at index 8 that was not expected and
					               contained item 10 at index 9 that was not expected and
					               lacked all 10 expected items

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10
					             ]

					             Expected:
					             [
					               101,
					               102,
					               103,
					               104,
					               105,
					               106,
					               107,
					               108,
					               109,
					               110
					             ]
					             """);
			}

			[Test]
			public async Task WhenEquivalentAndAnItemDiffers_ShouldFail()
			{
				IEnumerable<MyClass> subject = ToEnumerable(new MyClass(1), new MyClass(2), new MyClass(3));
				MyClass[] expected = [new(3), new(1), new(4),];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().Equivalent();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected using equivalency in any order,
					             but it
					               contained item MyClass {
					                 StringValue = "",
					                 Value = 2
					               } at index 1 that was not expected
					             and
					               lacked 1 of 3 expected items: MyClass {
					                 StringValue = "",
					                 Value = 4
					               }

					             Collection:
					             [
					               MyClass {
					                 StringValue = "",
					                 Value = 1
					               },
					               MyClass {
					                 StringValue = "",
					                 Value = 2
					               },
					               MyClass {
					                 StringValue = "",
					                 Value = 3
					               }
					             ]

					             Expected:
					             [
					               MyClass {
					                 StringValue = "",
					                 Value = 3
					               },
					               MyClass {
					                 StringValue = "",
					                 Value = 1
					               },
					               MyClass {
					                 StringValue = "",
					                 Value = 4
					               }
					             ]

					             Equivalency options:
					              - include public fields and properties
					             """);
			}

			[Test]
			public async Task WhenMaximumNumberOfCollectionItemsIsIntMaxValue_ShouldFailNormally()
			{
				int[] subject = [1, 2, 3,];

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(int.MaxValue))
					{
						await That(subject).IsEqualTo([1, 2, 4,]).InAnyOrder();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection [1, 2, 4,] in any order,
					             but it
					               contained item 3 at index 2 that was not expected and
					               lacked 1 of 3 expected items: 4

					             Collection:
					             [1, 2, 3]

					             Expected:
					             [1, 2, 4]
					             """)
					.Because("int.MaxValue lists all items, so it must not overflow the limits derived from it");
			}

			[Test]
			public async Task WithAdditionalAndMissingItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d", "e",]);
				string[] expected = ["a", "b", "c", "x", "y", "z",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it
					               contained item "d" at index 3 that was not expected
					             and
					               contained item "e" at index 4 that was not expected
					             and
					               lacked 3 of 6 expected items:
					                 "x",
					                 "y",
					                 "z"

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "x",
					               "y",
					               "z"
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalItem_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it contained item "d" at index 3 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d", "e",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it
					               contained item "d" at index 3 that was not expected and
					               contained item "e" at index 4 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithCollectionInDifferentOrder_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "c", "b",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithDuplicatesAtEndOfExpected_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it lacked 1 of 4 expected items: "c"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithDuplicatesAtEndOfSubject_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it contained item "c" at index 3 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithDuplicatesInExpected_AndSubjectAgainstTheExpectedOrder_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["c", "a",]);
				string[] expected = ["a", "b", "a", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it lacked 2 of 4 expected items:
					               "a",
					               "b"

					             Collection:
					             [
					               "c",
					               "a"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "a",
					               "c"
					             ]
					             """)
					.Because("the neighbour of the previous match is tried first, so the later \"a\" is matched and the earlier one is left over");
			}

			[Test]
			public async Task WithDuplicatesInExpected_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it lacked 1 of 4 expected items: "a"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithDuplicatesInReversedOrder_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["c", "b", "a", "a",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it contained item "a" at index 3 that was not expected

					             Collection:
					             [
					               "c",
					               "b",
					               "a",
					               "a"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """)
					.Because("the item next to the previous match is tried first, which must not change the reported item");
			}

			[Test]
			public async Task WithDuplicatesInSubject_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "a", "b", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it contained item "a" at index 1 that was not expected

					             Collection:
					             [
					               "a",
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithMissingItem_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "d",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it lacked 1 of 4 expected items: "d"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "d"
					             ]
					             """);
			}

			[Test]
			public async Task WithMissingItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "d", "e",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it lacked 2 of 5 expected items:
					               "d",
					               "e"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]
					             """);
			}


			[Test]
			public async Task WithMissingAndOtherDeviationsAboveTheLimit_ShouldAlsoListTheMissingItems()
			{
				IEnumerable<int> subject = ToEnumerable([9, 1,]);
				int[] expected = Enumerable.Range(1, 8).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected).InAnyOrder();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it had more than 4 deviations:
					               contained item 9 at index 0 that was not expected,
					               lacked 7 of 8 expected items:
					                 2,
					                 3,
					                 (… and 5 more)

					             Collection:
					             [9, 1]

					             Expected:
					             [1, 2, (… and 6 more)]
					             """)
					.Because("the run completed, so the missing items are known");
			}

			[Test]
			public async Task WithOnlyMissingItemsAboveTheDeviationLimit_ShouldListTheMissingItems()
			{
				IEnumerable<int> subject = ToEnumerable([1,]);
				int[] expected = Enumerable.Range(1, 6).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected).InAnyOrder();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it lacked 5 of 6 expected items:
					               2,
					               3,
					               (… and 3 more)

					             Collection:
					             [1]

					             Expected:
					             [1, 2, (… and 4 more)]
					             """)
					.Because("the run completed, so the exact number of missing items is known");
			}

			[Test]
			public async Task WithOnlyMissingItemsAboveTheDeviationLimit_WhenSubjectIsEmpty_ShouldReportTheirNumber()
			{
				IEnumerable<int> subject = ToEnumerable(Array.Empty<int>());
				int[] expected = Enumerable.Range(1, 5).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected).InAnyOrder();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order,
					             but it lacked all 5 expected items

					             Collection:
					             []

					             Expected:
					             [1, 2, (… and 3 more)]
					             """)
					.Because("the run completed, so the exact number of missing items is known");
			}

			[Test]
			public async Task WithSameCollection_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder();

				await That(Act).DoesNotThrow();
			}
		}

		public sealed class InAnyOrderIgnoringDuplicatesTests
		{
			[Test]
			public async Task CollectionWithMoreThan20Deviations_ShouldFail()
			{
				IEnumerable<int> subject = ToEnumerable(Enumerable.Range(1, 21).ToArray());

				async Task Act()
					=> await That(subject).IsEqualTo(Array.Empty<int>()).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection Array.Empty<int>() in any order ignoring duplicates,
					             but it had more than 20 deviations:
					               contained item 1 at index 0 that was not expected,
					               contained item 2 at index 1 that was not expected,
					               contained item 3 at index 2 that was not expected,
					               contained item 4 at index 3 that was not expected,
					               contained item 5 at index 4 that was not expected,
					               contained item 6 at index 5 that was not expected,
					               contained item 7 at index 6 that was not expected,
					               contained item 8 at index 7 that was not expected,
					               contained item 9 at index 8 that was not expected,
					               contained item 10 at index 9 that was not expected,
					               (… and maybe more)

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and maybe more)
					             ]

					             Expected:
					             []
					             """);
			}


			[Test]
			public async Task CompletelyDifferentCollections_ShouldFail()
			{
				IEnumerable<int> subject = Enumerable.Range(1, 11).ToArray();
				IEnumerable<int> expected = Enumerable.Range(100, 11).ToArray();

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it had more than 20 deviations:
					               contained item 1 at index 0 that was not expected,
					               contained item 2 at index 1 that was not expected,
					               contained item 3 at index 2 that was not expected,
					               contained item 4 at index 3 that was not expected,
					               contained item 5 at index 4 that was not expected,
					               contained item 6 at index 5 that was not expected,
					               contained item 7 at index 6 that was not expected,
					               contained item 8 at index 7 that was not expected,
					               contained item 9 at index 8 that was not expected,
					               contained item 10 at index 9 that was not expected,
					               (… and maybe more),
					               lacked all 11 unique expected items

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10,
					               (… and 1 more)
					             ]

					             Expected:
					             [
					               100,
					               101,
					               102,
					               103,
					               104,
					               105,
					               106,
					               107,
					               108,
					               109,
					               (… and 1 more)
					             ]
					             """);
			}

			[Test]
			public async Task EmptyCollection_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(Array.Empty<string>());
				string[] expected = ["a", "a", "b", "c", "a",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it lacked all 3 unique expected items

					             Collection:
					             []

					             Expected:
					             [
					               "a",
					               "a",
					               "b",
					               "c",
					               "a"
					             ]
					             """);
			}

			[Test]
			public async Task EmptyCollectionWithDuplicatesInExpected_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(Array.Empty<string>());
				string[] expected = ["a", "a", "b",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it lacked all 2 unique expected items

					             Collection:
					             []

					             Expected:
					             [
					               "a",
					               "a",
					               "b"
					             ]
					             """);
			}

			[Test]
			public async Task VeryDifferentCollections_ShouldFail()
			{
				IEnumerable<int> subject = Enumerable.Range(1, 10);
				IEnumerable<int> expected = Enumerable.Range(101, 10);

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it
					               contained item 1 at index 0 that was not expected and
					               contained item 2 at index 1 that was not expected and
					               contained item 3 at index 2 that was not expected and
					               contained item 4 at index 3 that was not expected and
					               contained item 5 at index 4 that was not expected and
					               contained item 6 at index 5 that was not expected and
					               contained item 7 at index 6 that was not expected and
					               contained item 8 at index 7 that was not expected and
					               contained item 9 at index 8 that was not expected and
					               contained item 10 at index 9 that was not expected and
					               lacked all 10 unique expected items

					             Collection:
					             [
					               1,
					               2,
					               3,
					               4,
					               5,
					               6,
					               7,
					               8,
					               9,
					               10
					             ]

					             Expected:
					             [
					               101,
					               102,
					               103,
					               104,
					               105,
					               106,
					               107,
					               108,
					               109,
					               110
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalAndMissingItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d", "e",]);
				string[] expected = ["a", "b", "c", "x", "y", "z",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it
					               contained item "d" at index 3 that was not expected
					             and
					               contained item "e" at index 4 that was not expected
					             and
					               lacked 3 of 6 expected items:
					                 "x",
					                 "y",
					                 "z"

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "x",
					               "y",
					               "z"
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalItem_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it contained item "d" at index 3 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithAdditionalItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "d", "e",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it
					               contained item "d" at index 3 that was not expected and
					               contained item "e" at index 4 that was not expected

					             Collection:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c"
					             ]
					             """);
			}

			[Test]
			public async Task WithCollectionInDifferentOrder_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "c", "b",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithDuplicateBeforeADeviation_ShouldReportTheIndexInTheSubject()
			{
				IEnumerable<int> subject = ToEnumerable([1, 1, 4, 2,]);
				int[] expected = [1, 2,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it contained item 4 at index 2 that was not expected

					             Collection:
					             [1, 1, 4, 2]

					             Expected:
					             [1, 2]
					             """)
					.Because("the index counts the position in the subject, not the distinct items");
			}

			[Test]
			public async Task WithDuplicatesAtEndOfExpected_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithDuplicatesAtEndOfSubject_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithDuplicatesInExpected_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithDuplicatesInSubject_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "a", "b", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WithMissingItem_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "d",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it lacked 1 of 4 expected items: "d"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "d"
					             ]
					             """);
			}

			[Test]
			public async Task WithMissingItems_ShouldFail()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c", "d", "e",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it lacked 2 of 5 expected items:
					               "d",
					               "e"

					             Collection:
					             [
					               "a",
					               "b",
					               "c"
					             ]

					             Expected:
					             [
					               "a",
					               "b",
					               "c",
					               "d",
					               "e"
					             ]
					             """);
			}

			[Test]
			public async Task WithMissingAndOtherDeviationsAboveTheLimit_ShouldAlsoListTheMissingItems()
			{
				IEnumerable<int> subject = ToEnumerable([9, 1,]);
				int[] expected = Enumerable.Range(1, 8).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it had more than 4 deviations:
					               contained item 9 at index 0 that was not expected,
					               lacked 7 of 8 expected items:
					                 2,
					                 3,
					                 (… and 5 more)

					             Collection:
					             [9, 1]

					             Expected:
					             [1, 2, (… and 6 more)]
					             """)
					.Because("the run completed, so the missing items are known");
			}

			[Test]
			public async Task WithOnlyMissingItemsAboveTheDeviationLimit_ShouldListTheMissingItems()
			{
				IEnumerable<int> subject = ToEnumerable([1,]);
				int[] expected = Enumerable.Range(1, 6).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it lacked 5 of 6 expected items:
					               2,
					               3,
					               (… and 3 more)

					             Collection:
					             [1]

					             Expected:
					             [1, 2, (… and 4 more)]
					             """)
					.Because("the run completed, so the exact number of missing items is known");
			}

			[Test]
			public async Task WithOnlyMissingItemsAboveTheDeviationLimit_WhenSubjectIsEmpty_ShouldReportTheirNumber()
			{
				IEnumerable<int> subject = ToEnumerable(Array.Empty<int>());
				int[] expected = Enumerable.Range(1, 5).ToArray();

				async Task Act()
				{
					using (Customize.aweXpect.Formatting().MaximumNumberOfCollectionItems.Set(2))
					{
						await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();
					}
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in any order ignoring duplicates,
					             but it lacked all 5 unique expected items

					             Collection:
					             []

					             Expected:
					             [1, 2, (… and 3 more)]
					             """)
					.Because("the run completed, so the exact number of missing items is known");
			}

			[Test]
			public async Task WithSameCollection_ShouldSucceed()
			{
				IEnumerable<string> subject = ToEnumerable(["a", "b", "c",]);
				string[] expected = ["a", "b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).InAnyOrder().IgnoringDuplicates();

				await That(Act).DoesNotThrow();
			}
		}

		public sealed class StringsTests
		{
			[Test]
			public async Task AsCaseFoldedWithContext_WhenAnItemDiffers_ShouldListTheContextOfTheMatchType()
			{
				IEnumerable<string> subject = ["a", "b",];
				string[] expected = ["A", "C",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).AsCaseFoldedWithContext();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected as case-folded in order,
					             but it contained item "b" at index 1 instead of "C"

					             Case folding:
					             invariant culture

					             Collection:
					             [
					               "a",
					               "b"
					             ]

					             Expected:
					             [
					               "A",
					               "C"
					             ]
					             """)
					.Because("the match type that compares the items explains the failure");
			}

			[Test]
			public async Task AsPrefix_WhenAnExpectedItemIsMissing_ShouldNameTheMatchType()
			{
				IEnumerable<string> subject = ["# Title",];
				string[] expected = ["# ", "### ",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).AsPrefix();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected as prefix in order,
					             but it lacked 1 of 2 expected items: prefix "### "

					             Collection:
					             [
					               "# Title"
					             ]

					             Expected:
					             [
					               "# ",
					               "### "
					             ]
					             """);
			}

			[Test]
			public async Task AsPrefix_WhenAnItemDoesNotMatchItsPattern_ShouldNameTheMatchType()
			{
				IEnumerable<string> subject = ["# Title", "## Intro", "text",];
				string[] expected = ["# ", "### ", "t",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).AsPrefix();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected as prefix in order,
					             but it contained item "## Intro" at index 1 instead of prefix "### "

					             Collection:
					             [
					               "# Title",
					               "## Intro",
					               "text"
					             ]

					             Expected:
					             [
					               "# ",
					               "### ",
					               "t"
					             ]
					             """);
			}

			[Test]
			public async Task AsRegex_WhenAnItemDoesNotMatchItsPattern_ShouldNameTheMatchType()
			{
				IEnumerable<string> subject = ["# Title", "## Intro", "text",];
				string[] expected = ["^# ", "^### ", "^t",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).AsRegex();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected as regex in order,
					             but it contained item "## Intro" at index 1 instead of regex "^### "

					             Collection:
					             [
					               "# Title",
					               "## Intro",
					               "text"
					             ]

					             Expected:
					             [
					               "^# ",
					               "^### ",
					               "^t"
					             ]
					             """);
			}

			[Test]
			public async Task AsSuffix_WhenAnItemDoesNotMatchItsPattern_ShouldNameTheMatchType()
			{
				IEnumerable<string> subject = ["# Title", "## Intro", "text",];
				string[] expected = ["Title", "Outro", "xt",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).AsSuffix();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected as suffix in order,
					             but it contained item "## Intro" at index 1 instead of suffix "Outro"

					             Collection:
					             [
					               "# Title",
					               "## Intro",
					               "text"
					             ]

					             Expected:
					             [
					               "Title",
					               "Outro",
					               "xt"
					             ]
					             """);
			}

			[Test]
			public async Task AsWildcard_InAnyOrder_WhenExpectedItemsAreMissing_ShouldNameTheMatchType()
			{
				IEnumerable<string> subject = ["# Title",];
				string[] expected = ["# *", "## *", "### *",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).AsWildcard().InAnyOrder();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected as wildcard in any order,
					             but it lacked 2 of 3 expected items:
					               wildcard "## *",
					               wildcard "### *"

					             Collection:
					             [
					               "# Title"
					             ]

					             Expected:
					             [
					               "# *",
					               "## *",
					               "### *"
					             ]
					             """);
			}

			[Test]
			public async Task AsWildcard_ShouldNotThrowWhenMatchingWildcard()
			{
				IEnumerable<string> subject = ["foo", "bar", "baz",];
				string[] expected = ["*oo", "*a?", "?a?",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).AsWildcard();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task AsWildcard_WhenAnItemDoesNotMatchItsPattern_ShouldNameTheMatchType()
			{
				IEnumerable<string> subject = ["# Title", "## Intro", "text",];
				string[] expected = ["# *", "### *", "t*",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).AsWildcard();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected as wildcard in order,
					             but it contained item "## Intro" at index 1 instead of wildcard "### *"

					             Collection:
					             [
					               "# Title",
					               "## Intro",
					               "text"
					             ]

					             Expected:
					             [
					               "# *",
					               "### *",
					               "t*"
					             ]
					             """);
			}

			[Test]
			public async Task
				IgnoringLeadingWhiteSpace_ShouldNotThrowWhenOnlyDifferenceIsInLeadingWhiteSpace()
			{
				IEnumerable<string> subject = [" a", "b", "\tc",];
				string[] expected = ["a", " b", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringLeadingWhiteSpace();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task
				IgnoringTrailingWhiteSpace_ShouldNotThrowWhenOnlyDifferenceIsInTrailingWhiteSpace()
			{
				IEnumerable<string> subject = ["a ", "b", "c\t",];
				string[] expected = ["a", "b ", "c",];

				async Task Act()
					=> await That(subject).IsEqualTo(expected).IgnoringTrailingWhiteSpace();

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenExpectedContainsNull_ShouldFail()
			{
				IEnumerable<string?> subject = ["a", "b",];
				string?[] expected = ["a", null,];

				async Task Act()
					=> await That(subject).IsEqualTo(expected);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is equal to collection expected in order,
					             but it contained item "b" at index 1 instead of <null>

					             Collection:
					             [
					               "a",
					               "b"
					             ]

					             Expected:
					             [
					               "a",
					               <null>
					             ]
					             """)
					.Because("a null item must be shown as null, not as an empty value");
			}
		}

		public sealed class NegatedTests
		{
			[Test]
			public async Task WhenSubjectHasDifferentItems_ShouldSucceed()
			{
				int[] subject = [1, 2, 3,];
				int[] expected = [1, 2, 4,];

				async Task Act()
					=> await That(subject).DoesNotComplyWith(it => it.IsEqualTo(expected));

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenSubjectHasTheSameItems_ShouldFail()
			{
				int[] subject = [1, 2, 3,];
				int[] expected = [1, 2, 3,];

				async Task Act()
					=> await That(subject).DoesNotComplyWith(it => it.IsEqualTo(expected));

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is not equal to collection expected in order,
					             but it was

					             Collection:
					             [1, 2, 3]

					             Expected:
					             [1, 2, 3]
					             """);
			}

			[Test]
			public async Task WhenSubjectHasTheSameItemsInAnyOrder_ShouldFail()
			{
				int[] subject = [1, 2, 3,];
				int[] expected = [3, 2, 1,];

				async Task Act()
					=> await That(subject).DoesNotComplyWith(it => it.IsEqualTo(expected).InAnyOrder());

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             is not equal to collection expected in any order,
					             but it was

					             Collection:
					             [1, 2, 3]

					             Expected:
					             [3, 2, 1]
					             """);
			}

			[Test]
			public async Task WhenSubjectHasTheSameItemsInDifferentOrder_ShouldSucceed()
			{
				int[] subject = [1, 2, 3,];
				int[] expected = [3, 2, 1,];

				async Task Act()
					=> await That(subject).DoesNotComplyWith(it => it.IsEqualTo(expected));

				await That(Act).DoesNotThrow();
			}
		}
	}
}
