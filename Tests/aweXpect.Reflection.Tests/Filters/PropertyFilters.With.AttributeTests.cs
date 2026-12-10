using System.Collections.Generic;
using System.Reflection;
using aweXpect.Reflection.Collections;

namespace aweXpect.Reflection.Tests.Filters;

public sealed partial class PropertyFilters
{
	public sealed class With
	{
		public sealed class AttributeTests
		{
			[Test]
			public async Task ShouldFilterForPropertiesWithAttribute()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<BarAttribute>();

				await That(properties).IsEqualTo([
					typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty))!,
					typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty))!,
				]).InAnyOrder();
				await That(properties.GetDescription())
					.IsEqualTo("properties with PropertyFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WhenDirectly_ShouldFilterForPropertiesWithAttributeDirectlySet()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<BarAttribute>().Directly();

				await That(properties).HasSingle().Which
					.IsEqualTo(typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)));
				await That(properties.GetDescription())
					.IsEqualTo("properties with direct PropertyFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForPropertiesWithAttributeMatchingPredicate(int value,
				PropertyInfo?[] expectedProperties)
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<FooAttribute>(foo => foo.Value == value);

				await That(properties).IsEqualTo(expectedProperties).InAnyOrder();
				await That(properties.GetDescription())
					.IsEqualTo(
						"properties with PropertyFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenDirectly_ShouldFilterForPropertiesWithAttributeDirectlySet()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<FooAttribute>(foo => foo.Value == 2).Directly();

				await That(properties).HasSingle().Which
					.IsEqualTo(typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty2)));
				await That(properties.GetDescription())
					.IsEqualTo(
						"properties with direct PropertyFilters.With.FooAttribute matching foo => foo.Value == 2")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenPredicateThrows_ShouldFail()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>().Properties()
					.With<FooAttribute>(_ => throw new InvalidOperationException("boom"));

				async Task Act()
				{
					await That(properties).IsEmpty();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that properties with PropertyFilters.With.FooAttribute matching _ => throw new InvalidOperationException("boom") in assembly containing type AssemblyFilters
					             is empty,
					             but the predicate did throw an InvalidOperationException:
					               boom
					             """)
					.Because("an exception of the predicate must fail the expectation instead of aborting the evaluation");
			}

			[Test]
			public async Task WithType_ShouldFilterForPropertiesWithAttribute()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With(attributeType);

				await That(properties).IsEqualTo([
					typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty))!,
					typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty))!,
				]).InAnyOrder();
				await That(properties.GetDescription())
					.IsEqualTo("properties with PropertyFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Properties().With(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNull_ShouldThrowArgumentNullException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Properties().With(null!);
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
					In.AssemblyContaining<AssemblyFilters>().Properties().With(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type PropertyFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the filter would never match");
			}

			[Test]
			public async Task WithType_WhenDirectly_ShouldFilterForPropertiesWithAttributeDirectlySet()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With(attributeType).Directly();

				await That(properties).HasSingle().Which
					.IsEqualTo(typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)));
				await That(properties.GetDescription())
					.IsEqualTo("properties with direct PropertyFilters.With.BarAttribute")
					.AsPrefix();
			}

			public static IEnumerable<Func<(int, PropertyInfo?[])>> GetFooValues()
				=> new List<Func<(int, PropertyInfo?[])>>
				{
					() => (
						2, [
							typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty2)),
							typeof(DummyChild).GetProperty(nameof(DummyChild.MyFooProperty2)),
						]
					),
					() => (3, [typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty3)),]),
				};
		}

		public sealed class OrWithAttributeTests
		{
			[Test]
			public async Task ShouldFilterForPropertiesWithAttribute()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<BarAttribute>().OrWith<FooAttribute>();

				await That(properties).IsEqualTo([
					typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty))!,
					typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty2))!,
					typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty3))!,
					typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty))!,
					typeof(DummyChild).GetProperty(nameof(DummyChild.MyFooProperty2))!,
				]).InAnyOrder();
				await That(properties.GetDescription())
					.IsEqualTo(
						"properties with PropertyFilters.With.BarAttribute or with PropertyFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WhenDirectly_ShouldApplyToAllAttributes()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<BarAttribute>().OrWith<FooAttribute>().Directly();

				await That(properties).IsEqualTo([
					typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty))!,
					typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty2))!,
					typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty3))!,
				]).InAnyOrder();
				await That(properties.GetDescription())
					.IsEqualTo(
						"properties with direct PropertyFilters.With.BarAttribute or with direct PropertyFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForPropertiesWithAttributeMatchingPredicate(int value,
				PropertyInfo?[] expectedProperties)
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<BarAttribute>().OrWith<FooAttribute>(foo => foo.Value == value);

				await That(properties).IsEqualTo(expectedProperties).InAnyOrder();
				await That(properties.GetDescription())
					.IsEqualTo(
						"properties with PropertyFilters.With.BarAttribute or with PropertyFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenDirectly_ShouldApplyToAllAttributes()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<BarAttribute>(_ => false)
					.OrWith<FooAttribute>(foo => foo.Value == 2).Directly();

				await That(properties).HasSingle().Which
					.IsEqualTo(typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty2)));
				await That(properties.GetDescription())
					.IsEqualTo(
						"properties with direct PropertyFilters.With.BarAttribute matching _ => false or with direct PropertyFilters.With.FooAttribute matching foo => foo.Value == 2")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_ShouldFilterForPropertiesWithEitherAttribute()
			{
				Type barAttributeType = typeof(BarAttribute);
				Type fooAttributeType = typeof(FooAttribute);

				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With(barAttributeType).OrWith(fooAttributeType);

				await That(properties).IsEqualTo([
					typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty))!,
					typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty2))!,
					typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty3))!,
					typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty))!,
					typeof(DummyChild).GetProperty(nameof(DummyChild.MyFooProperty2))!,
				]).InAnyOrder();
				await That(properties.GetDescription())
					.IsEqualTo(
						"properties with PropertyFilters.With.BarAttribute or with PropertyFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				Reflection.PropertyFilters.PropertiesWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<BarAttribute>();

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
				Reflection.PropertyFilters.PropertiesWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<BarAttribute>();

				void Act()
				{
					withBar.OrWith(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type PropertyFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the alternative would never match");
			}

			[Test]
			public async Task WithType_WhenDirectly_ShouldApplyToAllAttributes()
			{
				Type attributeType = typeof(FooAttribute);

				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().With<BarAttribute>().OrWith(attributeType).Directly();

				await That(properties).IsEqualTo([
					typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty))!,
					typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty2))!,
					typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty3))!,
				]).InAnyOrder();
				await That(properties.GetDescription())
					.IsEqualTo(
						"properties with direct PropertyFilters.With.BarAttribute or with direct PropertyFilters.With.FooAttribute")
					.AsPrefix();
			}

			public static IEnumerable<Func<(int, PropertyInfo?[])>> GetFooValues()
				=> new List<Func<(int, PropertyInfo?[])>>
				{
					() => (
						2, [
							typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)),
							typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty)),
							typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty2)),
							typeof(DummyChild).GetProperty(nameof(DummyChild.MyFooProperty2)),
						]
					),
					() => (
						3, [
							typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)),
							typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty)),
							typeof(Dummy).GetProperty(nameof(Dummy.MyFooProperty3)),
						]
					),
				};
		}

		[AttributeUsage(AttributeTargets.Property)]
		private class BarAttribute : Attribute
		{
		}

		private class Dummy
		{
			[Bar] public virtual int MyBarProperty { get; set; }

			[Foo(Value = 2)] public virtual int MyFooProperty2 { get; set; }

			[Foo(Value = 3)] public virtual int MyFooProperty3 { get; set; }
		}

		private class DummyChild : Dummy
		{
			public override int MyBarProperty { get; set; }

			public override int MyFooProperty2 { get; set; }
		}

		[AttributeUsage(AttributeTargets.Property)]
		private class FooAttribute : Attribute
		{
			public int Value { get; set; }
		}

		[AttributeUsage(AttributeTargets.Property)]
		// ReSharper disable once UnusedTypeParameter
		private class GenericAttribute<T> : Attribute
		{
		}
	}
}
