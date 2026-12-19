using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using aweXpect.Chronology;
using aweXpect.Core.Constraints;
using aweXpect.Core.EvaluationContext;
using aweXpect.Core.Helpers;
using aweXpect.Core.Tests.TestHelpers;
using aweXpect.Customization;
using aweXpect.Delegates;
using aweXpect.Results;

namespace aweXpect.Core.Tests.Delegates;

public sealed partial class ThatDelegateTests
{
	public sealed class EventuallyTests
	{
		/// <summary>
		///     A timeout that is long enough to allow multiple check intervals, but short enough to keep the tests fast.
		/// </summary>
		private TimeSpan LowTimeout { get; } = TimeSpan.FromMilliseconds(500);

		/// <summary>
		///     A timeout for expectations that are expected to succeed. It has enough headroom to stay reliable on a
		///     loaded machine, but still fails reasonably fast when the retry logic breaks.
		/// </summary>
		private TimeSpan SuccessTimeout { get; } = TimeSpan.FromSeconds(5);

		/// <summary>
		///     A timeout that expires after a single check interval.
		/// </summary>
		private TimeSpan VeryLowTimeout { get; } = TimeSpan.FromMilliseconds(50);

		[Test]
		public async Task Because_ShouldBeIncludedInTheMessage()
		{
			Counter counter = new();

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime().Within(VeryLowTimeout)
					.IsEqualTo(1).Because("of reasons");

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 within 0:00.050, because of reasons,
				             but it was 0, which differs by -1
				             """);
		}

		[Test]
		public async Task Because_WhenCombinedWithOr_ShouldBeAppendedAfterTheTimeout()
		{
			Counter counter = new();

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime().Within(VeryLowTimeout)
					.IsEqualTo(1).Because("of reasons")
					.Or.IsEqualTo(2);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 or is equal to 2 within 0:00.050, because of reasons,
				             but it was 0, which differs by -1 and was 0, which differs by -2
				             """);
		}

		[Test]
		public async Task CheckEvery_ShouldOverrideTheDefaultCheckInterval()
		{
			Counter counter = new(2);

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultCheckInterval.Set(30.Seconds()))
			{
				async Task Act()
					=> await That(() => counter.Value).Eventually().OnVirtualTime().Within(SuccessTimeout)
						.CheckEvery(10.Milliseconds())
						.IsGreaterThan(3);

				await That(Act).DoesNotThrow()
					.Because("the default interval of 30 seconds would only allow two evaluations within the timeout");
			}

			await That(counter.EvaluationCount).IsEqualTo(4);
		}

		[Test]
		[Arguments(0)]
		[Arguments(-1)]
		[Arguments(-500)]
		public async Task CheckEvery_WhenNotPositive_ShouldThrowArgumentOutOfRangeException(int milliseconds)
		{
			Counter counter = new();

			async Task Act()
				=> await That(() => counter.Value).Eventually().CheckEvery(milliseconds.Milliseconds()).IsEqualTo(1);

			await That(Act).Throws<ArgumentOutOfRangeException>()
				.WithParamName("interval").And
				.WithMessage("The interval must be positive.").AsPrefix();
			await That(counter.EvaluationCount).IsEqualTo(0)
				.Because("the interval is validated when the expectation is built");
		}

		[Test]
		public async Task CheckEvery_WhenSetTwice_ShouldUseTheLastInterval()
		{
			Counter counter = new();

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime()
					.CheckEvery(100.Milliseconds()).CheckEvery(200.Milliseconds())
					.Within(1.Seconds()).IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 within 0:01,
				             but it was 0, which differs by -1
				             """);
			await That(counter.EvaluationCount).IsEqualTo(6)
				.Because("the later interval of 200ms results in evaluations at 0ms, 200ms, 400ms, 600ms, 800ms and 1000ms");
		}

		[Test]
		public async Task DefaultCheckInterval_ShouldDetermineTheNumberOfEvaluations()
		{
			Counter counter = new();

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultCheckInterval.Set(200.Milliseconds()))
			{
				async Task Act() => await That(() => counter.Value).Eventually().OnVirtualTime()
					.Within(1.Seconds()).IsEqualTo(1);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that () => counter.Value
					             eventually is equal to 1 within 0:01,
					             but it was 0, which differs by -1
					             """);
			}

			await That(counter.EvaluationCount).IsEqualTo(6)
				.Because("the check interval results in evaluations at 0ms, 200ms, 400ms, 600ms, 800ms and - because " +
				         "the last wait is shortened to the remaining budget - at 1000ms");
		}

		[Test]
		public async Task DefaultEventuallyTimeout_ShouldBeUsedWhenNoTimeoutIsSpecified()
		{
			Counter counter = new();
			MockTimeSystem timeSystem = new();
			TimeProvider time = timeSystem.ToTimeProvider();
			long start = time.GetTimestamp();

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultEventuallyTimeout.Set(VeryLowTimeout))
			{
				async Task Act() => await That(() => counter.Value).Eventually().OnVirtualTime(time).IsEqualTo(1);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that () => counter.Value
					             eventually is equal to 1 within 0:00.050,
					             but it was 0, which differs by -1
					             """);
			}

			await That(time.GetElapsedTime(start)).IsEqualTo(VeryLowTimeout);
		}

		[Test]
		public async Task Is_ShouldRetryUntilTheSubjectIsOfTheType()
		{
			Counter counter = new(2);
			object Subject() => counter.Value > 0 ? "foo" : 0;

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(SuccessTimeout).Is<string>();

			await That(Act).DoesNotThrow();
			await That(counter.EvaluationCount).IsEqualTo(3);
		}

		[Test]
		public async Task Is_WhenFollowedByAnExpectationOnTheValue_ShouldReevaluateTheSubject()
		{
			Counter counter = new(2);
			object Subject() => counter.Value > 0 ? 5 : 0;

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(SuccessTimeout).Is<int>()
					.And.IsEqualTo(5);

			await That(Act).DoesNotThrow()
				.Because("each attempt must read the subject again, not only re-check the first value");
			await That(counter.EvaluationCount).IsEqualTo(3);
		}

		[Test]
		public async Task Is_WhenFollowedByWhose_ShouldReevaluateTheSubject()
		{
			Counter counter = new(2);
			object Subject() => new Order(counter.Value > 0 ? "ready" : "starting");

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(SuccessTimeout).Is<Order>()
					.Whose(o => o.Status, status => status.IsEqualTo("ready"));

			await That(Act).DoesNotThrow()
				.Because("each attempt must read the subject again, not only access the member of the first value");
			await That(counter.EvaluationCount).IsEqualTo(3);
		}

		[Test]
		public async Task Is_WhenTheSubjectNeverHasTheType_ShouldFail()
		{
			async Task Act()
				=> await That(() => (object)0).Eventually().OnVirtualTime().Within(VeryLowTimeout).Is<string>();

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => (object)0
				             eventually is of type string within 0:00.050,
				             but it was int

				             Actual:
				             0
				             """);
		}

		[Test]
		public async Task IsExactly_ShouldRetryUntilTheSubjectIsExactlyOfTheType()
		{
			Counter counter = new(2);
			object Subject() => counter.Value > 0 ? "foo" : 0;

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(SuccessTimeout).IsExactly<string>();

			await That(Act).DoesNotThrow();
			await That(counter.EvaluationCount).IsEqualTo(3);
		}

		[Test]
		public async Task IsNot_ShouldRetryUntilTheSubjectIsNotOfTheType()
		{
			Counter counter = new(2);
			object Subject() => counter.Value > 0 ? "foo" : 0;

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(SuccessTimeout).IsNot<int>();

			await That(Act).DoesNotThrow();
			await That(counter.EvaluationCount).IsEqualTo(3);
		}

		[Test]
		public async Task IsNotExactly_ShouldRetryUntilTheSubjectIsNotExactlyOfTheType()
		{
			Counter counter = new(2);
			object Subject() => counter.Value > 0 ? "foo" : 0;

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(SuccessTimeout).IsNotExactly<int>();

			await That(Act).DoesNotThrow();
			await That(counter.EvaluationCount).IsEqualTo(3);
		}

		[Test]
		public async Task ShouldForwardTheCancellationTokenToTheSubject()
		{
			using CancellationTokenSource cts = new();
			cts.Cancel();
			bool? isCancellationRequested = null;

			int Subject(CancellationToken token)
			{
				isCancellationRequested = token.IsCancellationRequested;
				return 0;
			}

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(VeryLowTimeout).IsEqualTo(1)
					.WithCancellation(cts.Token);

			await That(Act).Throws<InconclusiveTestException>()
				.WithMessage("""
				             Expected that Subject
				             eventually is equal to 1 within 0:00.050,
				             but it could not be verified, because the evaluation was already canceled
				             """);
			await That(isCancellationRequested).IsTrue();
		}

#if NET8_0_OR_GREATER
		[Test]
		public async Task ShouldForwardTheCancellationTokenToTheValueTaskSubject()
		{
			using CancellationTokenSource cts = new();
			cts.Cancel();
			bool? isCancellationRequested = null;

			ValueTask<int> Subject(CancellationToken token)
			{
				isCancellationRequested = token.IsCancellationRequested;
				return new ValueTask<int>(0);
			}

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(VeryLowTimeout).IsEqualTo(1)
					.WithCancellation(cts.Token);

			await That(Act).Throws<InconclusiveTestException>()
				.WithMessage("""
				             Expected that Subject
				             eventually is equal to 1 within 0:00.050,
				             but it could not be verified, because the evaluation was already canceled
				             """);
			await That(isCancellationRequested).IsTrue();
		}
#endif

		[Test]
		public async Task ShouldReturnTheLastEvaluatedValue()
		{
			Counter counter = new(2);

			int result = await That(() => counter.Value).Eventually().OnVirtualTime().Within(SuccessTimeout)
				.IsGreaterThan(3);

			await That(result).IsEqualTo(4);
		}

		[Test]
		public async Task ShouldSupportAndChain()
		{
			Counter counter = new(2);

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime().Within(SuccessTimeout)
					.IsGreaterThan(3).And.IsLessThan(100);

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task ShouldSupportAsyncSubject()
		{
			Counter counter = new(2);

			Func<Task<int>> subject = async () =>
			{
				await Task.Yield();
				return counter.Value;
			};

			async Task Act()
				=> await That(subject).Eventually().OnVirtualTime().Within(SuccessTimeout).IsGreaterThan(3);

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task ShouldSupportCancellationTokenSubject()
		{
			Counter counter = new(2);

			async Task Act()
				=> await That(token => token.IsCancellationRequested ? -1 : counter.Value)
					.Eventually().OnVirtualTime().Within(SuccessTimeout).IsGreaterThan(3);

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task ShouldSupportCancellationTokenTaskSubject()
		{
			Counter counter = new(2);

			Func<CancellationToken, Task<int>> subject = async token =>
			{
				await Task.Yield();
				return token.IsCancellationRequested ? -1 : counter.Value;
			};

			async Task Act()
				=> await That(subject).Eventually().OnVirtualTime().Within(SuccessTimeout).IsGreaterThan(3);

			await That(Act).DoesNotThrow();
		}

#if NET8_0_OR_GREATER
		[Test]
		public async Task ShouldSupportCancellationTokenValueTaskSubject()
		{
			Counter counter = new(2);

			async Task Act()
				=> await That(token => new ValueTask<int>(token.IsCancellationRequested ? -1 : counter.Value))
					.Eventually().OnVirtualTime().Within(SuccessTimeout).IsGreaterThan(3);

			await That(Act).DoesNotThrow();
		}
#endif

		[Test]
		public async Task ShouldSupportOrChain()
		{
			Counter counter = new();

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime().Within(VeryLowTimeout)
					.IsEqualTo(1).Or.IsEqualTo(2);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 or is equal to 2 within 0:00.050,
				             but it was 0, which differs by -1 and was 0, which differs by -2
				             """);
		}

#if NET8_0_OR_GREATER
		[Test]
		public async Task ShouldSupportValueTaskSubject()
		{
			Counter counter = new(2);

			async Task Act()
				=> await That(() => new ValueTask<int>(counter.Value)).Eventually().OnVirtualTime()
					.Within(SuccessTimeout).IsGreaterThan(3);

			await That(Act).DoesNotThrow();
		}
#endif

		[Test]
		public async Task WhenAnAttemptDoesNotFinishWithinTheTimeout_AndExpectationIsNegated_ShouldFail()
		{
			Func<Task<int>> subject = () => new TaskCompletionSource<int>().Task;

			async Task Act()
				=> await That(subject).Eventually().Within(VeryLowTimeout).DoesNotComplyWith(it => it.IsEqualTo(1));

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is not equal to 1 within 0:00.050,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.WithTimeout(30.Seconds())
				.Because("a negation must not turn an attempt that never finished into a success");
		}

		[Test]
		public async Task WhenAnAttemptDoesNotFinishWithinTheTimeout_ShouldCancelItsToken()
		{
			CancellationToken? attemptToken = null;

			Task<int> Subject(CancellationToken token)
			{
				attemptToken = token;
				return new TaskCompletionSource<int>().Task;
			}

			async Task Act()
				=> await That(Subject).Eventually().Within(VeryLowTimeout).IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that Subject
				             eventually is equal to 1 within 0:00.050,
				             but it did not finish within 0:00.050
				             """)
				.WithTimeout(30.Seconds());
			await That(attemptToken?.IsCancellationRequested).IsTrue()
				.Because("an attempt that is abandoned must also be told to stop");
		}

		[Test]
		public async Task WhenAnAttemptDoesNotFinishWithinTheTimeout_OnTheVirtualClock_ShouldAbandonIt()
		{
			MockTimeSystem timeSystem = new();
			TimeProvider timeProvider = timeSystem.ToTimeProvider();
			Task<int>? attempt = null;

			Task<int> Subject(CancellationToken token)
			{
				timeSystem.TimeProvider.AdvanceBy(2.Hours());
				attempt = PendingTask.Of<int>();
				return attempt;
			}

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime(timeProvider).Within(1.Hours()).IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that Subject
				             eventually is equal to 1 within 1:00:00,
				             but it did not finish within 1:00:00
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 1:00:00."));
			await That(attempt?.IsCompleted).IsFalse()
				.Because("the limit of the attempt elapsed on the virtual clock, so the pending attempt was abandoned");
		}

		[Test]
		public async Task WhenAnAttemptDoesNotFinishWithinTheTimeout_ShouldFail()
		{
			Func<Task<int>> subject = () => new TaskCompletionSource<int>().Task;
			Stopwatch stopwatch = new();

			async Task Act()
				=> await That(subject).Eventually().Within(VeryLowTimeout).IsEqualTo(1);

			stopwatch.Start();
			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:00.050,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.WithTimeout(30.Seconds());
			stopwatch.Stop();

			await That(stopwatch.Elapsed).IsLessThan(30.Seconds())
				.Because("the timeout must abandon an attempt that never finishes instead of awaiting it");
		}

		[Test]
		public async Task WhenAnAttemptDoesNotFinishWithinTheTimeout_WithCancellation_ShouldFail()
		{
			using CancellationTokenSource cts = new(30.Seconds());
			Func<Task<int>> subject = () => new TaskCompletionSource<int>().Task;

			async Task Act()
				=> await That(subject).Eventually().Within(VeryLowTimeout).IsEqualTo(1)
					.WithCancellation(cts.Token);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:00.050,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.WithTimeout(20.Seconds())
				.Because("the timeout must still bound an attempt when a cancellation token is also given");
		}

		[Test]
		public async Task WhenAndChainFails_ShouldNotRepeatTheExpectationPerAttempt()
		{
			Counter counter = new();

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime().Within(LowTimeout)
					.IsGreaterThan(1).And.IsLessThan(0);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is greater than 1 and is less than 0 within 0:00.500,
				             but it was 0, which differs by -1 and was 0
				             """);
			await That(counter.EvaluationCount).IsGreaterThan(1);
		}

		[Test]
		public async Task WhenAnEarlierAttemptIsSlowButFinishesWithinTheTimeout_ShouldSucceed()
		{
			Counter counter = new(2);

			async Task<int> Subject()
			{
				int value = counter.Value;
				if (counter.EvaluationCount == 1)
				{
					await Task.Delay(50.Milliseconds());
				}

				return value;
			}

			async Task Act()
				=> await That(Subject).Eventually().Within(SuccessTimeout).IsGreaterThan(2);

			await That(Act).DoesNotThrow();
			await That(counter.EvaluationCount).IsEqualTo(3);
		}

		[Test]
		public async Task WhenAnAttemptTakesAlmostTheTimeout_ShouldEvaluateIt()
		{
			MockTimeSystem timeSystem = new();
			TimeProvider time = timeSystem.ToTimeProvider();
			Func<int> subject = () =>
			{
				timeSystem.TimeProvider.AdvanceBy(VeryLowTimeout - TimeSpan.FromTicks(1));
				return 1;
			};

			async Task Act()
				=> await That(subject).Eventually().OnVirtualTime(time).Within(VeryLowTimeout).IsEqualTo(1);

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task WhenAnAttemptTakesAsLongAsTheTimeout_ShouldFail()
		{
			MockTimeSystem timeSystem = new();
			TimeProvider time = timeSystem.ToTimeProvider();
			Func<int> subject = () =>
			{
				timeSystem.TimeProvider.AdvanceBy(VeryLowTimeout);
				return 1;
			};

			async Task Act()
				=> await That(subject).Eventually().OnVirtualTime(time).Within(VeryLowTimeout).IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:00.050,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."));
		}

		[Test]
		public async Task WhenAsyncSubjectBlocksBeyondTheTimeout_ShouldFail()
		{
			Func<Task<int>> subject = () =>
			{
				Block(100.Milliseconds());
				return Task.FromResult(1);
			};

			async Task Act()
				=> await That(subject).Eventually().Within(VeryLowTimeout).IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:00.050,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.Because("an attempt that returns after the timeout must fail like one that is abandoned");
		}

		[Test]
		public async Task WhenAsyncSubjectBlocksBeyondWithTimeout_ShouldFail()
		{
			Func<Task<int>> subject = () =>
			{
				Block(100.Milliseconds());
				return Task.FromResult(1);
			};

			async Task Act()
				=> await That(subject).Eventually().IsEqualTo(1).WithTimeout(VeryLowTimeout);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:30,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.Because("an attempt that returns after the timeout must fail like one that is abandoned");
		}

		[Test]
		public async Task WhenCancellationTokenIsCancelled_ShouldBeInconclusiveWithoutWaitingForTheTimeout()
		{
			using CancellationTokenSource cts = new();
			cts.Cancel();
			Counter counter = new();
			MockTimeSystem timeSystem = new();
			TimeProvider time = timeSystem.ToTimeProvider();
			long start = time.GetTimestamp();

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime(time).Within(30.Seconds()).IsEqualTo(1)
					.WithCancellation(cts.Token);

			await That(Act).Throws<InconclusiveTestException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 within 0:30,
				             but it could not be verified, because the evaluation was already canceled
				             """)
				.Because("a canceled evaluation names the retry budget like every other outcome of Eventually");

			await That(time.GetElapsedTime(start)).IsEqualTo(TimeSpan.Zero);
		}

		[Test]
		public async Task WhenCancelledDuringTheWaitThatConsumesTheTimeout_ShouldBeInconclusive()
		{
			MockTimeSystem timeSystem = new(o => o.EnableStrictTimerOrder());
			TimeProvider time = timeSystem.ToTimeProvider();
			long start = time.GetTimestamp();
			using CancellationTokenSource cts = new();
			time.CancelAfter(cts, 100.Milliseconds());
			Counter counter = new();

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultCheckInterval.Set(30.Seconds()))
			{
				async Task Act()
					=> await That(() => counter.Value).Eventually().OnVirtualTime(time).Within(SuccessTimeout)
						.IsEqualTo(1).WithCancellation(cts.Token);

				await That(Act).Throws<InconclusiveTestException>()
					.WithMessage("""
					             Expected that () => counter.Value
					             eventually is equal to 1 within 0:05,
					             but it could not be verified, because the evaluation was already canceled
					             """);
			}

			await That(time.GetElapsedTime(start)).IsEqualTo(100.Milliseconds())
				.Because("the cancellation ends the wait at once");
		}

		[Test]
		public async Task WhenCancelledWhileTheCheckIsPending_ShouldBeInconclusive()
		{
			using CancellationTokenSource cts = new();
			cts.CancelAfter(50.Milliseconds());
			Func<int> subject = () => 1;

			async Task Act()
				=> await Awaits(That(subject).Eventually().Within(60.Seconds()), (_, token) => UntilCanceled(token))
					.WithCancellation(cts.Token);

			await That(Act).Throws<InconclusiveTestException>()
				.WithMessage("""
				             Expected that subject
				             eventually awaits within 1:00,
				             but it could not be verified, because the evaluation was already canceled
				             """)
				.Because("a cancellation by the caller is not reported as a check that did not finish");
		}

		[Test]
		public async Task WhenCancelledWhileTheSubjectIsPending_ShouldBeInconclusive()
		{
			using CancellationTokenSource cts = new();
			MockTimeSystem timeSystem = new();
			TimeProvider time = timeSystem.ToTimeProvider();
			long start = time.GetTimestamp();
			time.CancelAfter(cts, 50.Milliseconds());
			Func<Task<int>> subject = () =>
			{
				timeSystem.TimeProvider.AdvanceBy(50.Milliseconds());
				return PendingTask.Of<int>();
			};

			async Task Act()
				=> await That(subject).Eventually().OnVirtualTime(time).Within(60.Seconds()).IsEqualTo(1)
					.WithCancellation(cts.Token);

			await That(Act).Throws<InconclusiveTestException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 1:00,
				             but it could not be verified, because the evaluation was already canceled
				             """);
			await That(time.GetElapsedTime(start)).IsEqualTo(50.Milliseconds())
				.Because("the cancellation must stop waiting for a subject that does not observe it");
		}

		[Test]
		public async Task WhenCreatedWithANullDelegate_ShouldThrowArgumentNullException()
		{
			ExpectationBuilder expectationBuilder =
				((IExpectThat<ThatDelegate.WithValue<int>>)That(() => 0)).ExpectationBuilder;

			void Act()
				=> _ = new ThatDelegate.WithValue<int>(expectationBuilder, null!);

			await That(Act).Throws<ArgumentNullException>()
				.WithParamName("subject").And
				.WithMessage("The 'subject' cannot be null.").AsPrefix();
		}

		[Test]
		public async Task WhenCreatedWithTheConstructor_ShouldReinvokeTheDelegate()
		{
			Counter counter = new(2);
			ExpectationBuilder expectationBuilder =
				((IExpectThat<ThatDelegate.WithValue<int>>)That(() => 0)).ExpectationBuilder;
			ThatDelegate.WithValue<int> subject = new(expectationBuilder, _ => Task.FromResult(counter.Value));

			async Task Act()
				=> await subject.Eventually().OnVirtualTime().Within(SuccessTimeout).IsGreaterThan(3);

			await That(Act).DoesNotThrow();
			await That(counter.EvaluationCount).IsEqualTo(4)
				.Because("Eventually() invokes the delegate passed to the constructor on every attempt");
		}

		[Test]
		public async Task WhenIntervalExceedsTheMaximumDelay_ShouldStillBeCancellable()
		{
			using CancellationTokenSource cts = new(VeryLowTimeout);
			Counter counter = new();

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultCheckInterval.Set(TimeSpan.FromDays(60)))
			{
				// Only the real `Task.Delay` rejects the interval, as the virtual clock never passes it to a timer.
				async Task Act()
					=> await That(() => counter.Value).Eventually()
						.Within(Timeout.InfiniteTimeSpan).IsEqualTo(1)
						.WithCancellation(cts.Token);

				await That(Act).Throws<InconclusiveTestException>()
					.WithMessage("""
					             Expected that () => counter.Value
					             eventually is equal to 1,
					             but it could not be verified, because the evaluation was already canceled
					             """)
					.WithTimeout(30.Seconds())
					.Because("an interval that `Task.Delay` cannot represent must not escape as an exception, " +
					         "especially when the retry budget does not limit it either");
			}
		}

		[Test]
		public async Task WhenIntervalIsLongerThanTheTimeout_ShouldEvaluateTwice()
		{
			MockTimeSystem timeSystem = new();
			TimeProvider time = timeSystem.ToTimeProvider();
			long start = time.GetTimestamp();
			Counter counter = new();

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultCheckInterval.Set(30.Seconds()))
			{
				async Task Act()
					=> await That(() => counter.Value).Eventually().OnVirtualTime(time).Within(LowTimeout).IsEqualTo(1);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that () => counter.Value
					             eventually is equal to 1 within 0:00.500,
					             but it was 0, which differs by -1
					             """);
			}

			await That(counter.EvaluationCount).IsEqualTo(2)
				.Because("the last wait is shortened to the remaining budget and ends the retries");
			await That(time.GetElapsedTime(start)).IsEqualTo(LowTimeout)
				.Because("the last wait must not last the whole interval");
		}

		[Test]
		public async Task WhenRetrying_ShouldReleaseTheMaterializedSourceOfEachAttempt()
		{
			List<DisposeTrackingEnumerable> sources = [];

			IEnumerable<int> Subject()
			{
				DisposeTrackingEnumerable source = new(null, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12);
				sources.Add(source);
				return source;
			}

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(LowTimeout).IsEmpty();

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that Subject
				             eventually is empty within 0:00.500,
				             but it was [
				               1,*
				               (… and maybe more)
				             ]
				             """).AsWildcard()
				.Because("the items that the released aweXpect package lists beyond the first one are not pinned");
			await That(sources).HasCount().GreaterThan(1);
			await That(sources).All().Satisfy(source => source.DisposeCount == 1)
				.Because("the source of each attempt is released, also the one of the last attempt");
		}

		[Test]
		public async Task WhenSubjectAlwaysThrows_AndExpectationIsNegated_ShouldRenderTheNegatedExpectation()
		{
			static int AlwaysThrows() => throw new MyException("always broken");

			async Task Act()
				=> await That(() => AlwaysThrows()).Eventually().OnVirtualTime().Within(VeryLowTimeout)
					.DoesNotComplyWith(it => it.IsEqualTo(1));

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => AlwaysThrows()
				             eventually is not equal to 1 within 0:00.050,
				             but it did throw a ThatDelegateTests.EventuallyTests.MyException:
				               always broken
				             """)
				.And.WithInner<MyException>(inner => inner.HasMessage("always broken"));
		}

		[Test]
		public async Task WhenSubjectAlwaysThrows_AndExpectationThrowsOnDefault_ShouldFailWithTheExceptionAsCause()
		{
			static int AlwaysThrows() => throw new MyException("always broken");

			async Task Act()
				=> await That(() => AlwaysThrows()).Eventually().OnVirtualTime().Within(VeryLowTimeout)
					.Satisfies(x => 10 / x > 1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => AlwaysThrows()
				             eventually satisfies x => 10 / x > 1 within 0:00.050,
				             but it did throw a ThatDelegateTests.EventuallyTests.MyException:
				               always broken
				             """)
				.And.WithInner<MyException>(inner => inner.HasMessage("always broken"));
		}

		[Test]
		public async Task WhenSubjectAlwaysThrows_ShouldFailWithTheExceptionAsCause()
		{
			static int AlwaysThrows() => throw new MyException("always broken");

			async Task Act()
				=> await That(() => AlwaysThrows()).Eventually().OnVirtualTime().Within(VeryLowTimeout).IsEqualTo(1);

			FailException exception = await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => AlwaysThrows()
				             eventually is equal to 1 within 0:00.050,
				             but it did throw a ThatDelegateTests.EventuallyTests.MyException:
				               always broken
				             """);
			await That(exception.InnerException).Is<MyException>()
				.Whose(e => e.Message, m => m.IsEqualTo("always broken"));
		}

		[Test]
		public async Task WhenSubjectBecomesValid_OnTheVirtualClock_ShouldReleaseAllTimers()
		{
			Counter counter = new(2);
			TimerTrackingTimeProvider timeProvider = new(new MockTimeSystem().ToTimeProvider());

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime(timeProvider).Within(1.Hours())
					.IsGreaterThan(3);

			await That(Act).DoesNotThrow();
			await That(timeProvider.ActiveTimers).IsEqualTo(0)
				.Because("disposing a source does not release its timer on the virtual clock, which would otherwise keep one timer per attempt until the hour elapsed");
		}

		[Test]
		public async Task WhenSubjectBecomesValid_ShouldSucceed()
		{
			Counter counter = new(2);

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime().Within(SuccessTimeout).IsGreaterThan(3);

			await That(Act).DoesNotThrow();
			await That(counter.EvaluationCount).IsEqualTo(4);
		}

		[Test]
		[Arguments("Func<TValue>")]
		[Arguments("Func<CancellationToken, TValue>")]
		[Arguments("Func<Task<TValue>>")]
		[Arguments("Func<CancellationToken, Task<TValue>>")]
#if NET8_0_OR_GREATER
		[Arguments("Func<ValueTask<TValue>>")]
		[Arguments("Func<CancellationToken, ValueTask<TValue>>")]
#endif
		public async Task WhenSubjectIsNull_ShouldFail(string overload)
		{
			async Task Act()
			{
				switch (overload)
				{
					case "Func<CancellationToken, TValue>":
						await That((Func<CancellationToken, int>)null!).Eventually().IsEqualTo(1);
						break;
					case "Func<Task<TValue>>":
						await That((Func<Task<int>>)null!).Eventually().IsEqualTo(1);
						break;
					case "Func<CancellationToken, Task<TValue>>":
						await That((Func<CancellationToken, Task<int>>)null!).Eventually().IsEqualTo(1);
						break;
#if NET8_0_OR_GREATER
					case "Func<ValueTask<TValue>>":
						await That((Func<ValueTask<int>>)null!).Eventually().IsEqualTo(1);
						break;
					case "Func<CancellationToken, ValueTask<TValue>>":
						await That((Func<CancellationToken, ValueTask<int>>)null!).Eventually().IsEqualTo(1);
						break;
#endif
					case "Func<TValue>":
						await That((Func<int>)null!).Eventually().IsEqualTo(1);
						break;
					default:
						throw new ArgumentException($"Unknown overload: {overload}", nameof(overload));
				}
			}

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that *
				             eventually is equal to 1,
				             but it was <null>
				             """).AsWildcard();
		}

		[Test]
		public async Task WhenSubjectReturnsNullTask_ShouldFail()
		{
			Func<CancellationToken, Task<int>> subject = _ => null!;

			async Task Act()
				=> await That(subject).Eventually().OnVirtualTime().Within(VeryLowTimeout).IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:00.050,
				             but it returned <null> instead of a task
				             """).And
				.Whose(e => e.InnerException, i => i.IsNull())
				.Because("a null task is not an exception thrown by the subject");
		}

		[Test]
		public async Task WhenSubjectThrowsOnlyAtFirst_ShouldSucceed()
		{
			Counter counter = new(2);

			async Task Act()
				=> await That(() => counter.Value > 3 ? counter.Value : throw new MyException("not yet")).Eventually()
					.OnVirtualTime().Within(SuccessTimeout)
					.IsGreaterThan(3);

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task WhenSyncSubjectReturnsAfterTheTimeout_ShouldFail()
		{
			Func<int> subject = () =>
			{
				Block(100.Milliseconds());
				return 1;
			};

			async Task Act()
				=> await That(subject).Eventually().Within(VeryLowTimeout).IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:00.050,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.Because("a synchronous delegate that returns after the timeout must fail like an asynchronous one");
		}

		[Test]
		public async Task WhenSyncSubjectReturnsAfterWithTimeout_ShouldFail()
		{
			Func<int> subject = () =>
			{
				Block(100.Milliseconds());
				return 1;
			};

			async Task Act()
				=> await That(subject).Eventually().IsEqualTo(1).WithTimeout(VeryLowTimeout);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:30,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.Because("a synchronous delegate that returns after the timeout must fail like an asynchronous one");
		}

		[Test]
		public async Task WhenSyncSubjectThrowsAfterTheTimeout_ShouldFail()
		{
			Func<int> subject = () =>
			{
				Block(100.Milliseconds());
				throw new MyException("too late");
			};

			async Task Act()
				=> await That(subject).Eventually().Within(VeryLowTimeout).IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:00.050,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050.")
					.And.HasInner<MyException>(e => e.HasMessage("too late")))
				.Because("an exception thrown after the timeout must not decide, like the exception of an abandoned attempt");
		}

		[Test]
		public async Task WhenTestCancellationExpiresWithTheTimeout_ShouldFailAndNotBeInconclusive()
		{
			Counter counter = new();
			Exception? exception;

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultEventuallyTimeout.Set(VeryLowTimeout))
			using (IDisposable ___ = Customize.aweXpect.Settings().TestCancellation
				       .Set(TestCancellation.FromTimeout(VeryLowTimeout)))
			{
				async Task Act() => await That(() => counter.Value).Eventually().OnVirtualTime().IsEqualTo(1);

				exception = await Catch.ExceptionAsync(Act);
			}

			await That(exception).IsExactly<FailException>().And
				.HasMessage("""
				            Expected that () => counter.Value
				            eventually is equal to 1 within 0:00.050,
				            but it was 0, which differs by -1
				            """);
		}

		[Test]
		public async Task WhenTestCancellationTimeoutExceedsTheTimerRange_ShouldKeepRetrying()
		{
			Counter counter = new(2);

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultEventuallyTimeout.Set(SuccessTimeout))
			using (IDisposable ___ = Customize.aweXpect.Settings().TestCancellation
				       .Set(TestCancellation.FromTimeout(60.Days())))
			{
				async Task Act() => await That(() => counter.Value).Eventually().OnVirtualTime().IsGreaterThan(3);

				await That(Act).DoesNotThrow()
					.Because("a test cancellation beyond the range of the cancellation timer must not throw");
				await That(counter.EvaluationCount).IsEqualTo(4);
			}
		}

		[Test]
		public async Task WhenTestCancellationTimeoutExpires_ShouldFail()
		{
			Counter counter = new();
			MockTimeSystem timeSystem = new(o => o.EnableStrictTimerOrder());
			TimeProvider time = timeSystem.ToTimeProvider();
			long start = time.GetTimestamp();
			Exception? exception;

			using (IDisposable __ = Customize.aweXpect.Settings().TestCancellation
				       .Set(TestCancellation.FromTimeout(VeryLowTimeout)))
			{
				async Task Act() => await That(() => counter.Value).Eventually().OnVirtualTime(time).IsEqualTo(1);

				exception = await Catch.ExceptionAsync(Act);
			}

			await That(exception).IsExactly<FailException>().And
				.HasMessage("""
				            Expected that () => counter.Value
				            eventually is equal to 1 within *,
				            but it did not finish within 0:00.050
				            """).AsWildcard().And
				.HasInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."));
			await That(time.GetElapsedTime(start)).IsEqualTo(VeryLowTimeout)
				.Because("the timeout of the test cancellation ends the retries");
		}

		[Test]
		public async Task WhenTestCancellationTimeoutIsShorterThanTheTimeoutAndWithTimeoutIsLonger_ShouldFail()
		{
			Counter counter = new();
			Exception? exception;

			using (IDisposable __ = Customize.aweXpect.Settings().TestCancellation
				       .Set(TestCancellation.FromTimeout(VeryLowTimeout)))
			{
				async Task Act()
					=> await That(() => counter.Value).Eventually().Within(SuccessTimeout).IsEqualTo(1)
						.WithTimeout(10.Seconds());

				exception = await Catch.ExceptionAsync(Act);
			}

			await That(exception).IsExactly<FailException>().And
				.HasMessage("""
				            Expected that () => counter.Value
				            eventually is equal to 1 within 0:05,
				            but it did not finish within 0:00.050
				            """).And
				.HasInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.Because("the effective timeout is the tighter of WithTimeout and TestCancellation");
		}

		[Test]
		public async Task WhenTestCancellationTimeoutIsShorterThanTheTimeout_ShouldFail()
		{
			Counter counter = new();
			Exception? exception;

			using (IDisposable __ = Customize.aweXpect.Settings().TestCancellation
				       .Set(TestCancellation.FromTimeout(VeryLowTimeout)))
			{
				async Task Act()
					=> await That(() => counter.Value).Eventually().Within(SuccessTimeout).IsEqualTo(1);

				exception = await Catch.ExceptionAsync(Act);
			}

			await That(exception).IsExactly<FailException>().And
				.HasMessage("""
				            Expected that () => counter.Value
				            eventually is equal to 1 within 0:05,
				            but it did not finish within 0:00.050
				            """).And
				.HasInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.Because("the tighter limit wins, so the test cancellation also bounds an explicit timeout");
		}

		[Test]
		public async Task WhenTheCheckDoesNotFinishWithinTheTimeout_OnTheVirtualClock_ShouldFail()
		{
			MockTimeSystem timeSystem = new();
			TimeProvider timeProvider = timeSystem.ToTimeProvider();
			Func<int> subject = () => 1;

			async Task Act()
				=> await Awaits(That(subject).Eventually().OnVirtualTime(timeProvider).Within(1.Hours()), (_, token) =>
				{
					timeSystem.TimeProvider.AdvanceBy(2.Hours());
					return UntilCanceled(token);
				});

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually awaits within 1:00:00,
				             but it did not finish within 1:00:00
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 1:00:00."))
				.Because("the limit of the check elapsed on the virtual clock");
		}

		[Test]
		public async Task WhenTheCheckDoesNotFinishWithinTheTimeout_ShouldFail()
		{
			Func<int> subject = () => 1;

			async Task Act()
				=> await Awaits(That(subject).Eventually().Within(VeryLowTimeout), (_, token) => UntilCanceled(token));

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually awaits within 0:00.050,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.Because("the timeout bounds the check of an attempt like its subject");
		}

		[Test]
		public async Task WhenTheCheckDoesNotFinishWithinTheTimeout_WithCancellation_ShouldFail()
		{
			using CancellationTokenSource cts = new(60.Seconds());
			Func<int> subject = () => 1;

			async Task Act()
				=> await Awaits(That(subject).Eventually().Within(VeryLowTimeout), (_, token) => UntilCanceled(token))
					.WithCancellation(cts.Token);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually awaits within 0:00.050,
				             but it did not finish within 0:00.050
				             """);
		}

		[Test]
		[Arguments(50)]
		[Arguments(5000)]
		public async Task WhenTheCheckDoesNotFinishWithinTheTimeout_WithTimeoutThatIsNotShorter_ShouldFail(
			int timeoutInMilliseconds)
		{
			Func<int> subject = () => 1;

			async Task Act()
				=> await Awaits(That(subject).Eventually().Within(VeryLowTimeout), (_, token) => UntilCanceled(token))
					.WithTimeout(timeoutInMilliseconds.Milliseconds());

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually awaits within 0:00.050,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."))
				.Because("a timeout that is not shorter than the retry budget must not leave the check unbounded");
		}

		[Test]
		public async Task WhenTheCheckDoesNotFinishWithinWithTimeout_ShouldFail()
		{
			Func<int> subject = () => 1;

			async Task Act()
				=> await Awaits(That(subject).Eventually().Within(SuccessTimeout), (_, token) => UntilCanceled(token))
					.WithTimeout(VeryLowTimeout);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually awaits within 0:05,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."));
		}

		[Test]
		public async Task WhenTheCheckDoesNotFinishWithinTheTimeout_WithTestCancellationTimeout_ShouldFail()
		{
			Func<int> subject = () => 1;
			Exception? exception;

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultEventuallyTimeout.Set(VeryLowTimeout))
			using (IDisposable ___ = Customize.aweXpect.Settings().TestCancellation
				       .Set(TestCancellation.FromTimeout(60.Seconds())))
			{
				async Task Act() => await Awaits(That(subject).Eventually(), (_, token) => UntilCanceled(token));

				exception = await Catch.ExceptionAsync(Act);
			}

			await That(exception).IsExactly<FailException>().And
				.HasMessage("""
				            Expected that subject
				            eventually awaits within 0:00.050,
				            but it did not finish within 0:00.050
				            """);
		}

		[Test]
		public async Task WhenTheCheckFinishesInTheLastAttempt_ShouldDecide()
		{
			Counter counter = new();

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultCheckInterval.Set(30.Seconds()))
			{
				// The check completes asynchronously, so the real limit of its attempts must be out of reach.
				async Task Act()
					=> await Awaits(That(() => counter.Value).Eventually().OnVirtualTime().Within(SuccessTimeout),
						async (_, _) =>
						{
							await Task.Yield();
							return Outcome.Failure;
						}).WithTimeout(SuccessTimeout);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that () => counter.Value
					             eventually awaits within 0:05,
					             but it stopped awaiting
					             """)
					.Because("the check of the last attempt, made when the timeout is used up, must still decide");
			}

			await That(counter.EvaluationCount).IsEqualTo(2);
		}

		[Test]
		[Arguments(1)]
		[Arguments(100)]
		public async Task WhenTheCheckStopsUndecidedAtTheTimeout_ShouldFail(int timeoutInHours)
		{
			MockTimeSystem timeSystem = new();
			TimeProvider timeProvider = timeSystem.ToTimeProvider();
			Func<int> subject = () => 1;
			EvaluationCancellation? cancellation = null;

			async Task Act()
				=> await Awaits(That(subject).Eventually().OnVirtualTime(timeProvider).Within(1.Hours()), async (context, _) =>
				{
					cancellation = context.Cancellation;
					timeSystem.TimeProvider.AdvanceBy(2.Hours());
					try
					{
						return await UntilCanceled(context.Cancellation.Token);
					}
					catch (OperationCanceledException)
					{
						return Outcome.Undecided;
					}
				}).WithTimeout(timeoutInHours.Hours());

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually awaits within 1:00:00,
				             but it did not finish within 1:00:00
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 1:00:00."))
				.Because("a constraint that observes the cancellation of its context is bounded as well");
			await That(cancellation?.Reason).IsEqualTo(CancellationReason.Timeout)
				.Because("the constraint is told that it was a timeout which canceled it");
		}

		[Test]
		public async Task WhenTheConstraintAddsAContext_ShouldNotDuplicateItPerAttempt()
		{
			Counter counter = new();
			List<int> subject = [1, 2,];

			IEnumerable<int> Subject()
			{
				_ = counter.Value;
				return subject;
			}

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(LowTimeout).IsEqualTo([3, 4,]);

			FailException exception = await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that Subject
				             eventually is equal to collection [3, 4,] in order within 0:00.500,
				             but it*
				             """).AsWildcard();
			await That(counter.EvaluationCount).IsGreaterThan(1);
			await That(CountOccurrences(exception.Message, "Expected:")).IsEqualTo(1)
				.Because("the context must be added once, and not once per attempt");
		}

		[Test]
		public async Task WhenTheLastAttemptIsAsynchronous_ShouldStillEvaluateIt()
		{
			Counter counter = new();

			async Task<int> Subject()
			{
				await Task.Yield();
				return counter.Value;
			}

			using (IDisposable __ = Customize.aweXpect.Settings().DefaultCheckInterval.Set(30.Seconds()))
			{
				// The subject completes asynchronously, so the real limit of its attempts must be out of reach.
				async Task Act()
					=> await That(Subject).Eventually().OnVirtualTime().Within(SuccessTimeout).IsEqualTo(1);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that Subject
					             eventually is equal to 1 within 0:05,
					             but it was 0, which differs by -1
					             """)
					.Because("the last attempt, made when the timeout is used up, must not be abandoned at once");
			}

			await That(counter.EvaluationCount).IsEqualTo(2);
		}

		[Test]
		public async Task WhenTheLastAttemptThrows_ShouldNotShowTheContextsOfAnEarlierAttempt()
		{
			int calls = 0;

			IEnumerable<int> Subject()
				=> calls++ == 0 ? [1, 2,] : throw new MyException("broken");

			async Task Act()
				=> await That(Subject).Eventually().OnVirtualTime().Within(VeryLowTimeout)
					.CheckEvery(10.Milliseconds()).IsEqualTo([3, 4,]);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that Subject
				             eventually is equal to collection [3, 4,] in order within 0:00.050,
				             but it did throw a ThatDelegateTests.EventuallyTests.MyException:
				               broken
				             """)
				.Because("the constraints still hold what the first attempt saw, which the last attempt did not see");
		}

		[Test]
		public async Task WhenTheSubjectContentChanges_ShouldNotReuseTheCachedEnumerable()
		{
			List<int> subject = [];

			static IEnumerable<int> Lazy(List<int> items)
			{
				foreach (int item in items)
				{
					yield return item;
				}
			}

			async Task Act()
				=> await That(() =>
				{
					subject.Add(subject.Count + 1);
					return Lazy(subject);
				}).Eventually().OnVirtualTime().Within(SuccessTimeout).IsEqualTo([1, 2, 3,]);

			await That(Act).DoesNotThrow();
		}

		[Test]
		public async Task WhenTimeoutExceedsTheTimerRange_ShouldKeepRetrying()
		{
			Counter counter = new(2);

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime().Within(60.Days()).IsGreaterThan(3);

			await That(Act).DoesNotThrow()
				.WithTimeout(30.Seconds())
				.Because("a timeout beyond the range of the timers is still a valid retry budget");
			await That(counter.EvaluationCount).IsEqualTo(4);
		}

		[Test]
		public async Task WhenTimeoutExpires_ShouldFailWithTheLastObservedValue()
		{
			int observed = 0;

			async Task Act()
				=> await That(() => observed = Math.Min(observed + 1, 2)).Eventually()
					.OnVirtualTime().Within(LowTimeout).IsEqualTo(0);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => observed = Math.Min(observed + 1, 2)
				             eventually is equal to 0 within 0:00.500,
				             but it was 2, which differs by 2
				             """)
				.Because("a second evaluation always follows the first wait, while a busy machine can stretch that wait over the whole timeout");
		}

		[Test]
		public async Task WhenTimeoutIsInfinite_ShouldKeepRetrying()
		{
			Counter counter = new(2);
			using CancellationTokenSource cts = new(30.Seconds());

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime()
					.Within(Timeout.InfiniteTimeSpan).IsGreaterThan(3)
					.WithCancellation(cts.Token);

			await That(Act).DoesNotThrow();
			await That(counter.EvaluationCount).IsEqualTo(4);
		}

		[Test]
		public async Task WhenTimeoutIsInfinite_ShouldOnlyBoundAnAttemptByTheCancellation()
		{
			using CancellationTokenSource cts = new(VeryLowTimeout);
			Func<Task<int>> subject = () => new TaskCompletionSource<int>().Task;

			async Task Act()
				=> await That(subject).Eventually().Within(Timeout.InfiniteTimeSpan).IsEqualTo(1)
					.WithCancellation(cts.Token);

			await That(Act).Throws<InconclusiveTestException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1,
				             but it could not be verified, because the evaluation was already canceled
				             """)
				.WithTimeout(30.Seconds());
		}

		[Test]
		public async Task WhenTimeoutIsNegative_ShouldThrowArgumentOutOfRangeException()
		{
			Counter counter = new();

			async Task Act()
				=> await That(() => counter.Value).Eventually().Within(-500.Milliseconds()).IsEqualTo(1);

			await That(Act).Throws<ArgumentOutOfRangeException>()
				.WithParamName("timeout").And
				.WithMessage("The timeout must not be negative.").AsPrefix();
			await That(counter.EvaluationCount).IsEqualTo(0)
				.Because("the timeout is validated when the expectation is built");
		}

		[Test]
		public async Task WhenTimeoutIsSetTwice_ShouldUseTheLastTimeout()
		{
			Counter counter = new();
			MockTimeSystem timeSystem = new();
			TimeProvider time = timeSystem.ToTimeProvider();
			long start = time.GetTimestamp();

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime(time)
					.Within(VeryLowTimeout).Within(1.Seconds())
					.IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 within 0:01,
				             but it was 0, which differs by -1
				             """);
			await That(time.GetElapsedTime(start)).IsEqualTo(1.Seconds());
		}

		[Test]
		public async Task WhenTimeoutIsZero_AndSubjectIsAsynchronous_ShouldNotBoundTheEvaluation()
		{
			Func<Task<int>> subject = async () =>
			{
				await Task.Delay(50.Milliseconds());
				return 1;
			};

			async Task Act()
				=> await That(subject).Eventually().Within(TimeSpan.Zero).IsEqualTo(1);

			await That(Act).DoesNotThrow()
				.Because("a zero timeout makes a single evaluation that it does not bound, like for a synchronous subject");
		}

		[Test]
		public async Task WhenTimeoutIsZero_AndSubjectObservesTheToken_ShouldNotCancelIt()
		{
			CancellationToken? attemptToken = null;

			async Task<int> Subject(CancellationToken token)
			{
				attemptToken = token;
				await Task.Delay(50.Milliseconds(), token);
				return 1;
			}

			async Task Act()
				=> await That(Subject).Eventually().Within(TimeSpan.Zero).IsEqualTo(1);

			await That(Act).DoesNotThrow();
			await That(attemptToken?.IsCancellationRequested).IsFalse()
				.Because("a zero timeout must not cancel the single evaluation");
		}

		[Test]
		public async Task WhenTimeoutIsZero_AndSyncSubjectReturnsAfterWithTimeout_ShouldFail()
		{
			Func<int> subject = () =>
			{
				Block(100.Milliseconds());
				return 1;
			};

			async Task Act()
				=> await That(subject).Eventually().Within(TimeSpan.Zero).IsEqualTo(1).WithTimeout(VeryLowTimeout);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:00,
				             but it did not finish within 0:00.050
				             """)
				.Because("the single evaluation is still bounded by a tighter timeout");
		}

		[Test]
		public async Task WhenTimeoutIsZero_AndWithTimeoutIsShorterThanTheSubject_ShouldFail()
		{
			Func<Task<int>> subject = () => new TaskCompletionSource<int>().Task;

			async Task Act()
				=> await That(subject).Eventually().Within(TimeSpan.Zero).IsEqualTo(1).WithTimeout(VeryLowTimeout);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that subject
				             eventually is equal to 1 within 0:00,
				             but it did not finish within 0:00.050
				             """)
				.WithTimeout(30.Seconds())
				.Because("the evaluation is still bounded by a tighter timeout");
		}

		[Test]
		public async Task WhenTimeoutIsZero_ShouldOnlyEvaluateOnce()
		{
			Counter counter = new();

			async Task Act()
				=> await That(() => counter.Value).Eventually().Within(TimeSpan.Zero).IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 within 0:00,
				             but it was 0, which differs by -1
				             """);
			await That(counter.EvaluationCount).IsEqualTo(1);
		}

		[Test]
		[Arguments(true)]
		[Arguments(false)]
		public async Task WithinAndCheckEvery_ShouldBeCombinableInEitherOrder(bool withinFirst)
		{
			Counter counter = new();

			async Task Act()
				=> await (withinFirst
						? That(() => counter.Value).Eventually().OnVirtualTime()
							.Within(LowTimeout).CheckEvery(30.Seconds())
						: That(() => counter.Value).Eventually().OnVirtualTime()
							.CheckEvery(30.Seconds()).Within(LowTimeout))
					.IsEqualTo(1);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 within 0:00.500,
				             but it was 0, which differs by -1
				             """);
			await That(counter.EvaluationCount).IsEqualTo(2)
				.Because("an interval that is longer than the timeout results in exactly two evaluations");
		}

		[Test]
		public async Task WithTimeout_ShouldCancelTheRetries()
		{
			Counter counter = new();
			MockTimeSystem timeSystem = new(o => o.EnableStrictTimerOrder());
			TimeProvider time = timeSystem.ToTimeProvider();
			long start = time.GetTimestamp();

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime(time).IsEqualTo(1)
					.WithTimeout(VeryLowTimeout);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 within 0:30,
				             but it did not finish within 0:00.050
				             """).And
				.WithInner<TimeoutException>(inner => inner.HasMessage("The operation did not finish within 0:00.050."));

			await That(time.GetElapsedTime(start)).IsEqualTo(VeryLowTimeout)
				.Because("WithTimeout cancels the evaluation like everywhere else, instead of setting the retry budget");
		}

		[Test]
		public async Task WithTimeout_WhenLongerThanWithin_ShouldNotExtendTheRetries()
		{
			Counter counter = new();

			async Task Act()
				=> await That(() => counter.Value).Eventually().OnVirtualTime().Within(VeryLowTimeout).IsEqualTo(1)
					.WithTimeout(SuccessTimeout);

			await That(Act).Throws<FailException>()
				.WithMessage("""
				             Expected that () => counter.Value
				             eventually is equal to 1 within 0:00.050,
				             but it was 0, which differs by -1
				             """)
				.Because("the tighter limit wins");
		}

		private static ExpectationResult<int> Awaits(EventuallySubject<int> subject,
			Func<IEvaluationContext, CancellationToken, Task<Outcome>> check)
			=> new(((IExpectThat<int>)subject).ExpectationBuilder.AddConstraint((_, _)
				=> new AwaitingConstraint(check)));

		/// <remarks>
		///     It awaits until the <paramref name="cancellationToken" /> is canceled, or fails after half a minute, so
		///     that a regression fails the test instead of hanging the test run.
		/// </remarks>
		private static async Task<Outcome> UntilCanceled(CancellationToken cancellationToken)
		{
			await Task.Delay(30.Seconds(), cancellationToken);
			return Outcome.Failure;
		}

		private static int CountOccurrences(string value, string needle)
		{
			int count = 0;
			int index = value.IndexOf(needle, StringComparison.Ordinal);
			while (index >= 0)
			{
				count++;
				index = value.IndexOf(needle, index + needle.Length, StringComparison.Ordinal);
			}

			return count;
		}

		private sealed class AwaitingConstraint(Func<IEvaluationContext, CancellationToken, Task<Outcome>> check)
			: IAsyncContextConstraint<int>
		{
			public async ValueTask<ConstraintResult> IsMetBy(int actual, IEvaluationContext context,
				CancellationToken cancellationToken)
				=> new DummyConstraintResult(await check(context, cancellationToken), "awaits", "it stopped awaiting");

			public void AppendExpectation(StringBuilder stringBuilder, string? indentation = null)
				=> stringBuilder.Append("awaits");
		}

		private sealed class Counter(int validAfter = int.MaxValue)
		{
			private int _evaluationCount;

			public int EvaluationCount => _evaluationCount;

			public int Value
			{
				get
				{
					int count = Interlocked.Increment(ref _evaluationCount);
					return count > validAfter ? count : 0;
				}
			}
		}

		private sealed class MyException(string message) : Exception(message);

		private sealed class Order(string status)
		{
			public string Status { get; } = status;
		}
	}
}
