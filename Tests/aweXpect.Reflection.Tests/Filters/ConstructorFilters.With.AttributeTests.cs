using System.Collections.Generic;
using System.Reflection;
using aweXpect.Reflection.Collections;

namespace aweXpect.Reflection.Tests.Filters;

public sealed partial class ConstructorFilters
{
	public sealed class With
	{
		public sealed class AttributeTests
		{
			[Test]
			public async Task ShouldFilterForConstructorsWithAttribute()
			{
				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().With<BarAttribute>();

				await That(constructors).IsEqualTo([
					typeof(Dummy).GetConstructor([])!,
				]).InAnyOrder();
				await That(constructors.GetDescription())
					.IsEqualTo("constructors with ConstructorFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForConstructorsWithAttributeMatchingPredicate(int value,
				ConstructorInfo?[] expectedConstructors)
			{
				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().With<FooAttribute>(foo => foo.Value == value);

				await That(constructors).IsEqualTo(expectedConstructors).InAnyOrder();
				await That(constructors.GetDescription())
					.IsEqualTo(
						"constructors with ConstructorFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenPredicateThrows_ShouldFail()
			{
				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>().Constructors()
					.With<FooAttribute>(_ => throw new InvalidOperationException("boom"));

				async Task Act()
				{
					await That(constructors).IsEmpty();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that constructors with ConstructorFilters.With.FooAttribute matching _ => throw new InvalidOperationException("boom") in assembly containing type AssemblyFilters
					             is empty,
					             but the predicate did throw an InvalidOperationException:
					               boom
					             """)
					.Because("an exception of the predicate must fail the expectation instead of aborting the evaluation");
			}

			[Test]
			public async Task WithType_ShouldFilterForConstructorsWithAttribute()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().With(attributeType);

				await That(constructors).IsEqualTo([
					typeof(Dummy).GetConstructor([])!,
				]).InAnyOrder();
				await That(constructors.GetDescription())
					.IsEqualTo("constructors with ConstructorFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Constructors().With(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNull_ShouldThrowArgumentNullException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Constructors().With(null!);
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
					In.AssemblyContaining<AssemblyFilters>().Constructors().With(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type ConstructorFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the filter would never match");
			}

			public static IEnumerable<Func<(int, ConstructorInfo?[])>> GetFooValues()
				=> new List<Func<(int, ConstructorInfo?[])>>
				{
					() => (
						2, [
							typeof(Dummy).GetConstructor([typeof(int),]),
						]
					),
					() => (3, [typeof(Dummy).GetConstructor([typeof(string),]),]),
				};
		}

		public sealed class OrWithAttributeTests
		{
			[Test]
			public async Task ShouldFilterForConstructorsWithAttribute()
			{
				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().With<BarAttribute>().OrWith<FooAttribute>();

				await That(constructors).IsEqualTo([
					typeof(Dummy).GetConstructor([])!,
					typeof(Dummy).GetConstructor([typeof(int),])!,
					typeof(Dummy).GetConstructor([typeof(string),])!,
				]).InAnyOrder();
				await That(constructors.GetDescription())
					.IsEqualTo(
						"constructors with ConstructorFilters.With.BarAttribute or with ConstructorFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForConstructorsWithAttributeMatchingPredicate(int value,
				ConstructorInfo?[] expectedConstructors)
			{
				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().With<BarAttribute>().OrWith<FooAttribute>(foo => foo.Value == value);

				await That(constructors).IsEqualTo(expectedConstructors).InAnyOrder();
				await That(constructors.GetDescription())
					.IsEqualTo(
						"constructors with ConstructorFilters.With.BarAttribute or with ConstructorFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_ShouldFilterForConstructorsWithEitherAttribute()
			{
				Type barAttributeType = typeof(BarAttribute);
				Type fooAttributeType = typeof(FooAttribute);

				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().With(barAttributeType).OrWith(fooAttributeType);

				await That(constructors).IsEqualTo([
					typeof(Dummy).GetConstructor([])!,
					typeof(Dummy).GetConstructor([typeof(int),])!,
					typeof(Dummy).GetConstructor([typeof(string),])!,
				]).InAnyOrder();
				await That(constructors.GetDescription())
					.IsEqualTo(
						"constructors with ConstructorFilters.With.BarAttribute or with ConstructorFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				Reflection.ConstructorFilters.ConstructorsWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().With<BarAttribute>();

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
				Reflection.ConstructorFilters.ConstructorsWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().With<BarAttribute>();

				void Act()
				{
					withBar.OrWith(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type ConstructorFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the alternative would never match");
			}

			public static IEnumerable<Func<(int, ConstructorInfo?[])>> GetFooValues()
				=> new List<Func<(int, ConstructorInfo?[])>>
				{
					() => (
						2, [
							typeof(Dummy).GetConstructor([]),
							typeof(Dummy).GetConstructor([typeof(int),]),
						]
					),
					() => (
						3, [
							typeof(Dummy).GetConstructor([]),
							typeof(Dummy).GetConstructor([typeof(string),]),
						]
					),
				};
		}

		[AttributeUsage(AttributeTargets.Constructor)]
		private class BarAttribute : Attribute
		{
		}

		private class Dummy
		{
			[Bar]
			public Dummy()
			{
			}

			[Foo(Value = 2)]
			public Dummy(int foo)
			{
				_ = foo;
			}

			[Foo(Value = 3)]
			public Dummy(string bar)
			{
				_ = bar;
			}
		}

		// ReSharper disable once UnusedType.Local
		private class DummyChild : Dummy
		{
			public DummyChild()
			{
			}

			public DummyChild(int foo) : base(foo)
			{
			}

			public DummyChild(string bar) : base(bar)
			{
			}
		}

		[AttributeUsage(AttributeTargets.Constructor)]
		private class FooAttribute : Attribute
		{
			public int Value { get; set; }
		}

		[AttributeUsage(AttributeTargets.Constructor)]
		// ReSharper disable once UnusedTypeParameter
		private class GenericAttribute<T> : Attribute
		{
		}
	}
}
