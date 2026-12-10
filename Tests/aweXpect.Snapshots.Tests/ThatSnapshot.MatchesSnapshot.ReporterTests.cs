using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using aweXpect.Customization;
using aweXpect.Snapshots.Tests.TestHelpers;

namespace aweXpect.Snapshots.Tests;

public sealed partial class ThatSnapshot
{
	public sealed partial class MatchesSnapshot
	{
		/// <remarks>
		///     The reporters are never called on a build server, so the tests clear its environment variables.
		/// </remarks>
		[NotInParallel]
		public sealed class ReporterTests : IDisposable
		{
			private readonly EnvironmentScope _environment = new();

			private SnapshotId Id { get; } = new($"/src/{Guid.NewGuid():N}/MyTests.cs", "MyTest");

			public void Dispose() => _environment.Dispose();

			[Test]
			public async Task DefaultReporter_ShouldDoNothing()
			{
				InMemorySnapshotStore store = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([new EmptyReporter(),]);

				async Task Act()
					=> await That("foo").MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that "foo"
					             matches the snapshot "MyTests.MyTest",
					             but the snapshot did not exist

					             Actual:
					             foo
					             """);
				store.Snapshots[Id] = "foo";
				await That(Act).DoesNotThrow();
				await That(store.Mismatches.Keys).IsEqualTo([Id,]);
			}

			[Test]
			[Arguments("CI")]
			[Arguments("TF_BUILD")]
			[Arguments("JENKINS_URL")]
			[Arguments("TEAMCITY_VERSION")]
			[Arguments("CODEBUILD_BUILD_ID")]
			public async Task OnBuildServer_ShouldNotReport(string buildServerVariable)
			{
				using EnvironmentScope environment = new((buildServerVariable, "true"));
				InMemorySnapshotStore store = new();
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);

				async Task Act()
					=> await That("foo").MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that "foo"
					             matches the snapshot "MyTests.MyTest",
					             but the snapshot did not exist

					             Actual:
					             foo
					             """);
				store.Snapshots[Id] = "foo";
				await That(Act).DoesNotThrow();
				await That(reporter.Mismatches.Concat<object>(reporter.Matches)).IsEmpty()
					.Because("no diff tool may open on a build server");
				await That(store.Mismatches.Keys).IsEqualTo([Id,])
					.Because("the mismatch is still recorded");
			}

#if NET8_0_OR_GREATER
			[Test]
			public async Task Reporters_ChangingTheReturnedList_ShouldThrowNotSupportedException()
			{
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				IReadOnlyList<SnapshotReporter> reporters = Customize.aweXpect.Snapshots().Reporters.Get();

				void Act() => ((IList<SnapshotReporter>)reporters)[0] = new RecordingReporter();

				await That(Act).Throws<NotSupportedException>()
					.WithMessage("Collection is read-only.");
				await That(Customize.aweXpect.Snapshots().Reporters.Get()).IsEqualTo([reporter,])
					.Because("changing the returned list must not bypass the scoping of the setting");
			}
#endif

			[Test]
			public async Task Reporters_ShouldCopyTheList()
			{
				List<SnapshotReporter> reporters = [new RecordingReporter(),];
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Reporters.Set(reporters);

				reporters.Add(new RecordingReporter());

				await That(Customize.aweXpect.Snapshots().Reporters.Get()).HasCount(1)
					.Because("changing the list afterwards must not change the setting");
			}

			[Test]
			public async Task Reporters_ShouldDefaultToNone()
			{
				IReadOnlyList<SnapshotReporter> reporters = Customize.aweXpect.Snapshots().Reporters.Get();

				await That(reporters).IsEmpty();
			}

			[Test]
			public async Task Reporters_WhenContainingNull_ShouldThrowArgumentException()
			{
				void Act()
					=> Customize.aweXpect.Snapshots().Reporters.Set([new RecordingReporter(), null!,]);

				await That(Act).Throws<ArgumentException>()
					.WithParamName("value").And
					.WithMessage("The 'value' cannot contain null.*").AsWildcard();
			}

			[Test]
			public async Task Reporters_WhenSetToNull_ShouldThrowArgumentNullException()
			{
				void Act()
					=> Customize.aweXpect.Snapshots().Reporters.Set(null!);

				await That(Act).Throws<ArgumentNullException>()
					.WithParamName("value").And
					.WithMessage("The 'value' cannot be null.*").AsWildcard();
			}

			[Test]
			public async Task WhenAccepting_AndAcceptingThrows_ShouldReportTheRecordedMismatch()
			{
				InMemorySnapshotStore store = new()
				{
					AcceptException = new IOException("read-only"),
				};
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName)
						.Accepting(SnapshotAcceptance.All);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but the snapshot did not exist

					             Actual:
					             foo

					             Accepted snapshot:
					             could not be written: read-only

					             Snapshot options:
					              - accept all snapshots
					             """);
				await That(reporter.Mismatches).HasSingle()
					.Because("the change was recorded for review instead");
			}

			[Test]
			public async Task WhenAccepting_ShouldNotReport()
			{
				InMemorySnapshotStore store = new();
				store.Snapshots[Id] = "bar";
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName)
						.Accepting(SnapshotAcceptance.All);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but it was "foo", which differs at index 0:
					                ↓ (actual)
					               "foo"
					               "bar"
					                ↑ (expected)

					             Accepted snapshot:
					             MyTests.MyTest

					             Snapshot options:
					              - accept all snapshots
					             """);
				await That(reporter.Mismatches).IsEmpty()
					.Because("an accepted change needs no review");
			}

			[Test]
			public async Task WhenAcceptingNew_AndSnapshotDiffers_ShouldReportTheRecordedMismatch()
			{
				InMemorySnapshotStore store = new();
				store.Snapshots[Id] = "bar";
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName)
						.Accepting(SnapshotAcceptance.New);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but it was "foo", which differs at index 0:
					                ↓ (actual)
					               "foo"
					               "bar"
					                ↑ (expected)

					             Snapshot options:
					              - accept new snapshots
					             """);
				await That(reporter.Mismatches).HasSingle()
					.Because("accepting new snapshots never replaces a different one, which is recorded for review");
			}

			[Test]
			public async Task WhenAcceptingNew_AndSnapshotIsMissing_ShouldNotReport()
			{
				InMemorySnapshotStore store = new();
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName)
						.Accepting(SnapshotAcceptance.New);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but the snapshot did not exist

					             Actual:
					             foo

					             Accepted snapshot:
					             MyTests.MyTest

					             Snapshot options:
					              - accept new snapshots
					             """);
				await That(reporter.Mismatches).IsEmpty()
					.Because("the missing snapshot was accepted");
			}

			[Test]
			public async Task WhenBinarySnapshotDiffers_ShouldReportTheBytesWithoutText()
			{
				SnapshotId id = Id with
				{
					Extension = "bin",
				};
				InMemorySnapshotStore store = new();
				store.SnapshotBytes[id] = [1, 2,];
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				byte[] subject = [1, 3,];

				async Task Act()
					=> await That(subject).MatchesSnapshot(id.SourceFile, id.MemberName).WithExtension("bin");

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but it differed at byte 1 (both have 2 bytes)
					             """);
				SnapshotMismatch mismatch = await That(reporter.Mismatches).HasSingle();
				await That(mismatch.Id).IsEqualTo(id);
				await That(mismatch.Actual.IsText).IsFalse();
				await That(mismatch.Actual.Text).IsNull();
				await That(mismatch.Actual.Bytes).IsEqualTo([1, 3,]);
				await That(mismatch.Snapshot!.IsText).IsFalse();
				await That(mismatch.Snapshot.Bytes).IsEqualTo([1, 2,]);
			}

			[Test]
			public async Task WhenComparerConsidersEqual_ShouldReportAMatch()
			{
				InMemorySnapshotStore store = new();
				store.Snapshots[Id] = "foo";
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "bar";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName)
						.Using(FakeSnapshotComparer.Equal());

				await That(Act).DoesNotThrow();
				await That(reporter.Matches).HasSingle()
					.Because("the comparer decides whether the snapshot matches");
				await That(reporter.Mismatches).IsEmpty();
			}

			[Test]
			public async Task WhenComparerReportsDifference_ShouldReportTheMismatch()
			{
				InMemorySnapshotStore store = new();
				store.Snapshots[Id] = "foo";
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName)
						.Using(FakeSnapshotComparer.Different("louder"));

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but it differed: louder

					             Actual:
					             foo

					             Snapshot:
					             foo

					             Snapshot options:
					              - compare with FakeSnapshotComparer
					             """);
				SnapshotMismatch mismatch = await That(reporter.Mismatches).HasSingle();
				await That(mismatch.Snapshot!.Text).IsEqualTo("foo");
				await That(mismatch.Actual.Text).IsEqualTo("foo");
				await That(reporter.Matches).IsEmpty();
			}

			[Test]
			public async Task WhenNegated_ShouldNotReport()
			{
				InMemorySnapshotStore store = new();
				store.Snapshots[Id] = "bar";
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).DoesNotComplyWith(it => it.MatchesSnapshot(Id.SourceFile, Id.MemberName));

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             does not match the snapshot "MyTests.MyTest",
					             but a snapshot cannot be negated
					             """);
				await That(reporter.Mismatches).IsEmpty()
					.Because("a negated snapshot records no mismatch");
			}

			[Test]
			public async Task WhenOrBranchIsMet_ShouldNotReport()
			{
				InMemorySnapshotStore store = new();
				store.Snapshots[Id] = "bar";
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName).Or.IsEqualTo("foo");

				await That(Act).DoesNotThrow();
				await That(reporter.Mismatches).IsEmpty()
					.Because("the whole expectation is met, so no mismatch is recorded");
			}

			[Test]
			public async Task WhenRecordingTheMismatchThrows_ShouldNotReport()
			{
				InMemorySnapshotStore store = new()
				{
					RecordMismatchException = new IOException("disk full"),
				};
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("*could not be written: disk full").AsWildcard();
				await That(reporter.Mismatches).IsEmpty()
					.Because("there is no recorded mismatch to review");
			}

			[Test]
			public async Task WhenReporterThrowsOnMatch_ShouldTraceAndIgnoreIt()
			{
				InMemorySnapshotStore store = new();
				store.Snapshots[Id] = "foo";
				InvalidOperationException exception = new("broken reporter");
				RecordingReporter throwingReporter = new()
				{
					Exception = exception,
				};
				RecordingReporter nextReporter = new();
				RecordingTraceWriter traceWriter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ =
					Customize.aweXpect.Snapshots().Reporters.Set([throwingReporter, nextReporter,]);
				using CustomizationLifetime ___ = Customize.aweXpect.EnableTracing(traceWriter);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).DoesNotThrow()
					.Because("a reporter never changes the result");
				await That(nextReporter.Matches).HasSingle();
				await That(store.Matches).IsEqualTo([Id,]);
				await That(traceWriter.Exceptions).Contains(exception);
			}

			[Test]
			public async Task WhenReporterThrowsOnMismatch_ShouldTraceAndIgnoreIt()
			{
				InMemorySnapshotStore store = new();
				InvalidOperationException exception = new("broken reporter");
				RecordingReporter throwingReporter = new()
				{
					Exception = exception,
				};
				RecordingReporter nextReporter = new();
				RecordingTraceWriter traceWriter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ =
					Customize.aweXpect.Snapshots().Reporters.Set([throwingReporter, nextReporter,]);
				using CustomizationLifetime ___ = Customize.aweXpect.EnableTracing(traceWriter);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but the snapshot did not exist

					             Actual:
					             foo
					             """)
					.Because("a reporter never changes the result");
				await That(nextReporter.Mismatches).HasSingle();
				await That(traceWriter.Exceptions).Contains(exception);
			}

			[Test]
			public async Task WhenSeveralReporters_ShouldCallThemInOrder()
			{
				InMemorySnapshotStore store = new();
				List<string> log = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([
					new RecordingReporter("first", log), new RecordingReporter("second", log),
				]);

				async Task Act()
					=> await That("foo").MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that "foo"
					             matches the snapshot "MyTests.MyTest",
					             but the snapshot did not exist

					             Actual:
					             foo
					             """);
				store.Snapshots[Id] = "foo";
				await That(Act).DoesNotThrow();
				await That(log).IsEqualTo(["first: mismatch", "second: mismatch", "first: match", "second: match",]);
			}

			[Test]
			public async Task WhenSnapshotDiffers_ShouldReportAfterTheMismatchWasRecorded()
			{
				InMemorySnapshotStore store = new();
				bool isRecorded = false;
				RecordingReporter reporter = new()
				{
					OnCall = () => isRecorded = store.MismatchBytes.ContainsKey(Id),
				};
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but the snapshot did not exist

					             Actual:
					             foo
					             """);
				await That(isRecorded).IsTrue()
					.Because("a diff tool needs the recorded mismatch, e.g. the pending file");
			}

			[Test]
			public async Task WhenSnapshotDiffers_ShouldReportTheSnapshotAndTheMaskedSubject()
			{
				InMemorySnapshotStore store = new();
				store.Snapshots[Id] = "bar";
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "id 2c1b7a3e-4a2f-4d4e-9a63-0e2b1b9d6f11";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName).For.Guids().Mask();

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but it was "id {Guid_1}", which differs at index 0:
					                ↓ (actual)
					               "id {Guid_1}"
					               "bar"
					                ↑ (expected)

					             Snapshot options:
					              - mask the Guids
					             """);
				SnapshotMismatch mismatch = await That(reporter.Mismatches).HasSingle();
				await That(mismatch.Actual.Text).IsEqualTo("id {Guid_1}")
					.Because("the reporter gets the value that was compared");
				await That(mismatch.Snapshot!.IsText).IsTrue();
				await That(mismatch.Snapshot.Text).IsEqualTo("bar");
				await That(mismatch.Snapshot.Bytes).IsSameAs(store.SnapshotBytes[Id]);
			}

			[Test]
			public async Task WhenSnapshotIsMissing_ShouldReportTheRecordedMismatchWithoutSnapshot()
			{
				InMemorySnapshotStore store = new();
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "MyTests.MyTest",
					             but the snapshot did not exist

					             Actual:
					             foo
					             """);
				SnapshotMismatch mismatch = await That(reporter.Mismatches).HasSingle();
				await That(mismatch.Id).IsEqualTo(Id);
				await That(mismatch.Store).IsSameAs(store);
				await That(mismatch.Snapshot).IsNull();
				await That(mismatch.Actual.IsText).IsTrue();
				await That(mismatch.Actual.Text).IsEqualTo("foo");
				await That(mismatch.Actual.Bytes).IsSameAs(store.MismatchBytes[Id])
					.Because("the reporter gets the bytes that the store recorded");
				await That(reporter.Matches).IsEmpty();
			}

			[Test]
			public async Task WhenSnapshotMatches_ShouldReportTheMatchBeforeTheStoreRecordsIt()
			{
				InMemorySnapshotStore store = new();
				store.Snapshots[Id] = "foo";
				bool isRecorded = true;
				RecordingReporter reporter = new()
				{
					OnCall = () => isRecorded = store.Matches.Contains(Id),
				};
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).DoesNotThrow();
				SnapshotMatch match = await That(reporter.Matches).HasSingle();
				await That(match.Id).IsEqualTo(Id);
				await That(match.Store).IsSameAs(store);
				await That(isRecorded).IsFalse()
					.Because("a diff tool is closed before the store deletes the files it shows");
				await That(store.Matches).IsEqualTo([Id,]);
				await That(reporter.Mismatches).IsEmpty();
			}

			[Test]
			public async Task WithDiskStore_ShouldReportTheFilesOfTheSnapshot()
			{
				using SnapshotDirectory directory = new();
				bool pendingFileExists = false;
				RecordingReporter reporter = new();
				reporter.OnCall = () => pendingFileExists = File.Exists(directory.PendingPath);
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(directory.TestFilePath, SnapshotDirectory.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "*MyTests.MyTest.awexpect-snapshot.txt",
					             but the snapshot did not exist

					             Actual:
					             foo

					             Pending snapshot:
					             *MyTests.MyTest.awexpect-snapshot.pending.txt
					             """).AsWildcard();
				SnapshotMismatch mismatch = await That(reporter.Mismatches).HasSingle();
				IFileSnapshotStore store = await That(mismatch.Store).Is<IFileSnapshotStore>();
				await That(store.GetPendingFile(mismatch.Id)).IsEqualTo(directory.PendingPath);
				await That(store.GetSnapshotFile(mismatch.Id)).IsEqualTo(directory.SnapshotPath);
				await That(pendingFileExists).IsTrue()
					.Because("the pending file is written before the reporters are called");
				await That(mismatch.Actual.Bytes).IsEqualTo(File.ReadAllBytes(directory.PendingPath));
			}

			[Test]
			public async Task WithDiskStore_SnapshotContent_ShouldHaveTheEncodingOfTheStore()
			{
				using SnapshotDirectory directory = new();
				directory.WriteSnapshot("bar");
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(directory.TestFilePath, SnapshotDirectory.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             matches the snapshot "*MyTests.MyTest.awexpect-snapshot.txt",
					             but it was "foo", which differs at index 0:
					                ↓ (actual)
					               "foo"
					               "bar"
					                ↑ (expected)

					             Pending snapshot:
					             *MyTests.MyTest.awexpect-snapshot.pending.txt
					             """).AsWildcard();
				SnapshotMismatch mismatch = await That(reporter.Mismatches).HasSingle();
				await That(mismatch.Actual.Bytes)
					.IsEqualTo(new UTF8Encoding(false).GetBytes("foo" + Environment.NewLine))
					.Because("the text is encoded as UTF-8 with an additional line break, like the store writes it");
				await That(mismatch.Snapshot!.Bytes).IsEqualTo(File.ReadAllBytes(directory.SnapshotPath));
				await That(mismatch.Snapshot.Text).IsEqualTo("bar");
			}

			[Test]
			public async Task WithDiskStore_WhenSnapshotMatches_ShouldReportBeforeThePendingFileIsDeleted()
			{
				using SnapshotDirectory directory = new();
				directory.WriteSnapshot("foo");
				directory.WritePending("bar");
				bool pendingFileExists = false;
				RecordingReporter reporter = new();
				reporter.OnCall = () => pendingFileExists = File.Exists(directory.PendingPath);
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);
				string subject = "foo";

				async Task Act()
					=> await That(subject).MatchesSnapshot(directory.TestFilePath, SnapshotDirectory.MemberName);

				await That(Act).DoesNotThrow();
				await That(pendingFileExists).IsTrue()
					.Because("a diff tool that shows the pending file is closed before it is deleted");
				await That(File.Exists(directory.PendingPath)).IsFalse();
			}

			[Test]
			public async Task WithoutBuildServer_ShouldReport()
			{
				using EnvironmentScope environment = new(("CI", "false"));
				InMemorySnapshotStore store = new();
				RecordingReporter reporter = new();
				using CustomizationLifetime _ = Customize.aweXpect.Snapshots().Store.Set(store);
				using CustomizationLifetime __ = Customize.aweXpect.Snapshots().Reporters.Set([reporter,]);

				async Task Act()
					=> await That("foo").MatchesSnapshot(Id.SourceFile, Id.MemberName);

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that "foo"
					             matches the snapshot "MyTests.MyTest",
					             but the snapshot did not exist

					             Actual:
					             foo
					             """);
				await That(reporter.Mismatches).HasSingle();
			}

			private sealed class EmptyReporter : SnapshotReporter;
		}
	}
}
