using System.Collections.Generic;
using aweXpect.Reflection.Collections;

namespace aweXpect.Reflection.Tests.Filters;

public sealed partial class TypeFilters
{
	public sealed class With
	{
		public sealed class AttributeTests
		{
			[Test]
			public async Task ShouldFilterForTypesWithAttribute()
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>();

				await That(types).IsEqualTo([typeof(BarClass), typeof(BarChildClass),]).InAnyOrder();
				await That(types.GetDescription())
					.IsEqualTo("types with TypeFilters.With.BarAttribute").AsPrefix();
			}

			[Test]
			public async Task WhenDirectly_ShouldFilterForTypesWithAttributeDirectlySet()
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>().Directly();

				await That(types).HasSingle().Which.IsEqualTo(typeof(BarClass));
				await That(types.GetDescription())
					.IsEqualTo("types with direct TypeFilters.With.BarAttribute").AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForTypesWithAttributeMatchingPredicate(int value,
				Type[] expectedTypes)
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<FooAttribute>(foo => foo.Value == value);

				await That(types).IsEqualTo(expectedTypes).InAnyOrder();
				await That(types.GetDescription())
					.IsEqualTo(
						"types with TypeFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenDirectly_ShouldFilterForTypesWithAttributeDirectlySet()
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<FooAttribute>(foo => foo.Value == 2).Directly();

				await That(types).HasSingle().Which.IsEqualTo(typeof(FooClass2));
				await That(types.GetDescription())
					.IsEqualTo(
						"types with direct TypeFilters.With.FooAttribute matching foo => foo.Value == 2")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenPredicateThrows_ShouldFail()
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>().Types()
					.With<FooAttribute>(_ => throw new InvalidOperationException("boom"));

				async Task Act()
				{
					await That(types).IsEmpty();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that types with TypeFilters.With.FooAttribute matching _ => throw new InvalidOperationException("boom") in assembly containing type AssemblyFilters
					             is empty,
					             but the predicate did throw an InvalidOperationException:
					               boom
					             """)
					.Because("an exception of the predicate must fail the expectation instead of aborting the evaluation");
			}

			[Test]
			public async Task WithType_ShouldFilterForTypesWithAttribute()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With(attributeType);

				await That(types).IsEqualTo([typeof(BarClass), typeof(BarChildClass),]).InAnyOrder();
				await That(types.GetDescription())
					.IsEqualTo("types with TypeFilters.With.BarAttribute").AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Types().With(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNull_ShouldThrowArgumentNullException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Types().With(null!);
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
					In.AssemblyContaining<AssemblyFilters>().Types().With(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type TypeFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the filter would never match");
			}

			[Test]
			public async Task WithType_WhenDirectly_ShouldFilterForTypesWithAttributeDirectlySet()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With(attributeType).Directly();

				await That(types).HasSingle().Which.IsEqualTo(typeof(BarClass));
				await That(types.GetDescription())
					.IsEqualTo("types with direct TypeFilters.With.BarAttribute").AsPrefix();
			}

			public static IEnumerable<Func<(int, Type[])>> GetFooValues()
				=> new List<Func<(int, Type[])>>
				{
					() => (2, [typeof(FooClass2), typeof(FooChildClass2),]),
					() => (3, [typeof(FooClass3),]),
				};
		}

		public sealed class OrWithAttributeTests
		{
			[Test]
			public async Task ShouldFilterForTypesWithAttribute()
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>().OrWith<FooAttribute>();

				await That(types).IsEqualTo([
					typeof(BarClass), typeof(BarChildClass), typeof(FooClass2), typeof(FooClass3),
					typeof(FooChildClass2),
				]).InAnyOrder();
				await That(types.GetDescription())
					.IsEqualTo(
						"types with TypeFilters.With.BarAttribute or with TypeFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task ShouldNotChangeTheFilterItWasCalledOn()
			{
				Reflection.TypeFilters.TypesWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>();

				Filtered.Types withBarOrFoo = withBar.OrWith<FooAttribute>();

				await That(withBar).IsEqualTo([typeof(BarClass), typeof(BarChildClass),]).InAnyOrder()
					.Because("OrWith must return a new filter instead of changing the one it was called on");
				await That(withBar.GetDescription())
					.IsEqualTo("types with TypeFilters.With.BarAttribute in assembly").AsPrefix();
				await That(withBarOrFoo).IsEqualTo([
					typeof(BarClass), typeof(BarChildClass), typeof(FooClass2), typeof(FooClass3),
					typeof(FooChildClass2),
				]).InAnyOrder();
			}

			[Test]
			public async Task WhenDirectly_ShouldApplyAlsoToLaterAlternatives()
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>().Directly().OrWith<FooAttribute>();

				await That(types).IsEqualTo([
					typeof(BarClass), typeof(FooClass2), typeof(FooClass3),
				]).InAnyOrder().Because("the scope applies to all attributes, wherever it is set in the chain");
				await That(types.GetDescription())
					.IsEqualTo(
						"types with direct TypeFilters.With.BarAttribute or with direct TypeFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WhenDirectly_ShouldApplyToAllAttributes()
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>().OrWith<FooAttribute>().Directly();

				await That(types).IsEqualTo([
					typeof(BarClass), typeof(FooClass2), typeof(FooClass3),
				]).InAnyOrder();
				await That(types.GetDescription())
					.IsEqualTo(
						"types with direct TypeFilters.With.BarAttribute or with direct TypeFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForTypesWithAttributeMatchingPredicate(int value,
				Type[] expectedTypes)
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>().OrWith<FooAttribute>(foo => foo.Value == value);

				await That(types).IsEqualTo([typeof(BarClass), typeof(BarChildClass), ..expectedTypes,]).InAnyOrder();
				await That(types.GetDescription())
					.IsEqualTo(
						"types with TypeFilters.With.BarAttribute or with TypeFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenDirectly_ShouldApplyToAllAttributes()
			{
				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>(_ => false).OrWith<FooAttribute>(foo => foo.Value == 2).Directly();

				await That(types).HasSingle().Which.IsEqualTo(typeof(FooClass2));
				await That(types.GetDescription())
					.IsEqualTo(
						"types with direct TypeFilters.With.BarAttribute matching _ => false or with direct TypeFilters.With.FooAttribute matching foo => foo.Value == 2")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_ShouldFilterForTypesWithEitherAttribute()
			{
				Type barAttributeType = typeof(BarAttribute);
				Type fooAttributeType = typeof(FooAttribute);

				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With(barAttributeType).OrWith(fooAttributeType);

				await That(types).IsEqualTo([
					typeof(BarClass), typeof(BarChildClass), typeof(FooClass2), typeof(FooClass3),
					typeof(FooChildClass2),
				]).InAnyOrder();
				await That(types.GetDescription())
					.IsEqualTo(
						"types with TypeFilters.With.BarAttribute or with TypeFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				Reflection.TypeFilters.TypesWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>();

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
				Reflection.TypeFilters.TypesWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>();

				void Act()
				{
					withBar.OrWith(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type TypeFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the alternative would never match");
			}

			[Test]
			public async Task WithType_WhenDirectly_ShouldApplyToAllAttributes()
			{
				Type attributeType = typeof(FooAttribute);

				Filtered.Types types = In.AssemblyContaining<AssemblyFilters>()
					.Types().With<BarAttribute>().OrWith(attributeType).Directly();

				await That(types).IsEqualTo([
					typeof(BarClass), typeof(FooClass2), typeof(FooClass3),
				]).InAnyOrder();
				await That(types.GetDescription())
					.IsEqualTo(
						"types with direct TypeFilters.With.BarAttribute or with direct TypeFilters.With.FooAttribute")
					.AsPrefix();
			}

			public static IEnumerable<Func<(int, Type[])>> GetFooValues()
				=> new List<Func<(int, Type[])>>
				{
					() => (2, [typeof(FooClass2), typeof(FooChildClass2),]),
					() => (3, [typeof(FooClass3),]),
				};
		}

		[AttributeUsage(AttributeTargets.Class)]
		private class BarAttribute : Attribute
		{
		}

		[Bar]
		private class BarClass
		{
		}

		private class BarChildClass : BarClass
		{
		}

		[AttributeUsage(AttributeTargets.Class)]
		private class FooAttribute : Attribute
		{
			public int Value { get; set; }
		}

		[Foo(Value = 2)]
		private class FooClass2
		{
		}

		[Foo(Value = 3)]
		private class FooClass3
		{
		}

		private class FooChildClass2 : FooClass2
		{
		}

		[AttributeUsage(AttributeTargets.Class)]
		// ReSharper disable once UnusedTypeParameter
		private class GenericAttribute<T> : Attribute
		{
		}
	}
}
