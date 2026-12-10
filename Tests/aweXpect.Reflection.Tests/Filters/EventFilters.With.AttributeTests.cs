using System.Collections.Generic;
using System.Reflection;
using aweXpect.Reflection.Collections;

namespace aweXpect.Reflection.Tests.Filters;

public sealed partial class EventFilters
{
	public sealed class With
	{
		public sealed class AttributeTests
		{
			[Test]
			public async Task ShouldFilterForEventsWithAttribute()
			{
				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<BarAttribute>();

				await That(events).IsEqualTo([
					typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent))!,
				]).InAnyOrder();
				await That(events.GetDescription())
					.IsEqualTo("events with EventFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WhenDirectly_ShouldFilterForEventsWithAttributeDirectlySet()
			{
				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<BarAttribute>().Directly();

				await That(events).HasSingle().Which.IsEqualTo(typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent)));
				await That(events.GetDescription())
					.IsEqualTo("events with direct EventFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForEventsWithAttributeMatchingPredicate(int value,
				EventInfo?[] expectedEvents)
			{
				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<FooAttribute>(foo => foo.Value == value);

				await That(events).IsEqualTo(expectedEvents).InAnyOrder();
				await That(events.GetDescription())
					.IsEqualTo(
						"events with EventFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenDirectly_ShouldFilterForEventsWithAttributeDirectlySet()
			{
				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<FooAttribute>(foo => foo.Value == 2).Directly();

				await That(events).HasSingle().Which
					.IsEqualTo(typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent2)));
				await That(events.GetDescription())
					.IsEqualTo(
						"events with direct EventFilters.With.FooAttribute matching foo => foo.Value == 2")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenPredicateThrows_ShouldFail()
			{
				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>().Events()
					.With<FooAttribute>(_ => throw new InvalidOperationException("boom"));

				async Task Act()
				{
					await That(events).IsEmpty();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that events with EventFilters.With.FooAttribute matching _ => throw new InvalidOperationException("boom") in assembly containing type AssemblyFilters
					             is empty,
					             but the predicate did throw an InvalidOperationException:
					               boom
					             """)
					.Because("an exception of the predicate must fail the expectation instead of aborting the evaluation");
			}

			[Test]
			public async Task WithType_ShouldFilterForEventsWithAttribute()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With(attributeType);

				await That(events).IsEqualTo([
					typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent))!,
				]).InAnyOrder();
				await That(events.GetDescription())
					.IsEqualTo("events with EventFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Events().With(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNull_ShouldThrowArgumentNullException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Events().With(null!);
				}

				await That(Act).Throws<ArgumentNullException>()
					.WithParamName("attributeType").And
					.WithMessage("The 'attributeType' cannot be null.").AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsOpenGeneric_ShouldThrowArgumentException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Events().With(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type EventFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the filter would never match");
			}

			[Test]
			public async Task WithType_WhenDirectly_ShouldFilterForEventsWithAttributeDirectlySet()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With(attributeType).Directly();

				await That(events).HasSingle().Which.IsEqualTo(typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent)));
				await That(events.GetDescription())
					.IsEqualTo("events with direct EventFilters.With.BarAttribute")
					.AsPrefix();
			}

			public static IEnumerable<Func<(int, EventInfo?[])>> GetFooValues()
				=> new List<Func<(int, EventInfo?[])>>
				{
					() => (
						2, [
							typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent2)),
						]
					),
					() => (3, [typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent3)),]),
				};
		}

		public sealed class OrWithAttributeTests
		{
			[Test]
			public async Task ShouldFilterForEventsWithAttribute()
			{
				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<BarAttribute>().OrWith<FooAttribute>();

				await That(events).IsEqualTo([
					typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent))!,
					typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent2))!,
					typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent3))!,
				]).InAnyOrder();
				await That(events.GetDescription())
					.IsEqualTo(
						"events with EventFilters.With.BarAttribute or with EventFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WhenDirectly_ShouldApplyToAllAttributes()
			{
				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<BarAttribute>().OrWith<FooAttribute>().Directly();

				await That(events).IsEqualTo([
					typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent))!,
					typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent2))!,
					typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent3))!,
				]).InAnyOrder();
				await That(events.GetDescription())
					.IsEqualTo(
						"events with direct EventFilters.With.BarAttribute or with direct EventFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForEventsWithAttributeMatchingPredicate(int value,
				EventInfo?[] expectedEvents)
			{
				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<BarAttribute>().OrWith<FooAttribute>(foo => foo.Value == value);

				await That(events).IsEqualTo(expectedEvents).InAnyOrder();
				await That(events.GetDescription())
					.IsEqualTo(
						"events with EventFilters.With.BarAttribute or with EventFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenDirectly_ShouldApplyToAllAttributes()
			{
				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<BarAttribute>(_ => false)
					.OrWith<FooAttribute>(foo => foo.Value == 2).Directly();

				await That(events).HasSingle().Which
					.IsEqualTo(typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent2)));
				await That(events.GetDescription())
					.IsEqualTo(
						"events with direct EventFilters.With.BarAttribute matching _ => false or with direct EventFilters.With.FooAttribute matching foo => foo.Value == 2")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_ShouldFilterForEventsWithEitherAttribute()
			{
				Type barAttributeType = typeof(BarAttribute);
				Type fooAttributeType = typeof(FooAttribute);

				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With(barAttributeType).OrWith(fooAttributeType);

				await That(events).IsEqualTo([
					typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent))!,
					typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent2))!,
					typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent3))!,
				]).InAnyOrder();
				await That(events.GetDescription())
					.IsEqualTo(
						"events with EventFilters.With.BarAttribute or with EventFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				Reflection.EventFilters.EventsWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<BarAttribute>();

				void Act()
				{
					withBar.OrWith(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsOpenGeneric_ShouldThrowArgumentException()
			{
				Reflection.EventFilters.EventsWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<BarAttribute>();

				void Act()
				{
					withBar.OrWith(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type EventFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the alternative would never match");
			}

			[Test]
			public async Task WithType_WhenDirectly_ShouldApplyToAllAttributes()
			{
				Type attributeType = typeof(FooAttribute);

				Filtered.Events events = In.AssemblyContaining<AssemblyFilters>()
					.Events().With<BarAttribute>().OrWith(attributeType).Directly();

				await That(events).IsEqualTo([
					typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent))!,
					typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent2))!,
					typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent3))!,
				]).InAnyOrder();
				await That(events.GetDescription())
					.IsEqualTo(
						"events with direct EventFilters.With.BarAttribute or with direct EventFilters.With.FooAttribute")
					.AsPrefix();
			}

			public static IEnumerable<Func<(int, EventInfo?[])>> GetFooValues()
				=> new List<Func<(int, EventInfo?[])>>
				{
					() => (
						2, [
							typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent)),
							typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent2)),
						]
					),
					() => (
						3, [
							typeof(Dummy).GetEvent(nameof(Dummy.MyBarEvent)),
							typeof(Dummy).GetEvent(nameof(Dummy.MyFooEvent3)),
						]
					),
				};
		}

		[AttributeUsage(AttributeTargets.Event)]
		private class BarAttribute : Attribute
		{
		}

		private class Dummy
		{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor
			[Bar] public event EventHandler MyBarEvent;

			[Foo(Value = 2)] public event EventHandler MyFooEvent2;

			[Foo(Value = 3)] public event EventHandler MyFooEvent3;
#pragma warning restore CS8618
		}

		[AttributeUsage(AttributeTargets.Event)]
		private class FooAttribute : Attribute
		{
			public int Value { get; set; }
		}

		[AttributeUsage(AttributeTargets.Event)]
		// ReSharper disable once UnusedTypeParameter
		private class GenericAttribute<T> : Attribute
		{
		}
	}
}
