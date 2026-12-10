using System.Collections.Generic;
using System.Reflection;
using aweXpect.Reflection.Collections;

namespace aweXpect.Reflection.Tests.Filters;

public sealed partial class FieldFilters
{
	public sealed class With
	{
		public sealed class AttributeTests
		{
			[Test]
			public async Task ShouldFilterForFieldsWithAttribute()
			{
				Filtered.Fields fields = In.AssemblyContaining<AssemblyFilters>()
					.Fields().With<BarAttribute>();

				await That(fields).IsEqualTo([
					typeof(Dummy).GetField(nameof(Dummy.MyBarField))!,
				]).InAnyOrder();
				await That(fields.GetDescription())
					.IsEqualTo("fields with FieldFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForFieldsWithAttributeMatchingPredicate(int value,
				FieldInfo?[] expectedFields)
			{
				Filtered.Fields fields = In.AssemblyContaining<AssemblyFilters>()
					.Fields().With<FooAttribute>(foo => foo.Value == value);

				await That(fields).IsEqualTo(expectedFields).InAnyOrder();
				await That(fields.GetDescription())
					.IsEqualTo(
						"fields with FieldFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenPredicateThrows_ShouldFail()
			{
				Filtered.Fields fields = In.AssemblyContaining<AssemblyFilters>().Fields()
					.With<FooAttribute>(_ => throw new InvalidOperationException("boom"));

				async Task Act()
				{
					await That(fields).IsEmpty();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that fields with FieldFilters.With.FooAttribute matching _ => throw new InvalidOperationException("boom") in assembly containing type AssemblyFilters
					             is empty,
					             but the predicate did throw an InvalidOperationException:
					               boom
					             """)
					.Because("an exception of the predicate must fail the expectation instead of aborting the evaluation");
			}

			[Test]
			public async Task WithType_ShouldFilterForFieldsWithAttribute()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Fields fields = In.AssemblyContaining<AssemblyFilters>()
					.Fields().With(attributeType);

				await That(fields).IsEqualTo([
					typeof(Dummy).GetField(nameof(Dummy.MyBarField))!,
				]).InAnyOrder();
				await That(fields.GetDescription())
					.IsEqualTo("fields with FieldFilters.With.BarAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Fields().With(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNull_ShouldThrowArgumentNullException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Fields().With(null!);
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
					In.AssemblyContaining<AssemblyFilters>().Fields().With(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type FieldFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the filter would never match");
			}

			public static IEnumerable<Func<(int, FieldInfo?[])>> GetFooValues()
				=> new List<Func<(int, FieldInfo?[])>>
				{
					() => (
						2, [
							typeof(Dummy).GetField(nameof(Dummy.MyFooField2)),
						]
					),
					() => (3, [typeof(Dummy).GetField(nameof(Dummy.MyFooField3)),]),
				};
		}

		public sealed class OrWithAttributeTests
		{
			[Test]
			public async Task ShouldFilterForFieldsWithAttribute()
			{
				Filtered.Fields fields = In.AssemblyContaining<AssemblyFilters>()
					.Fields().With<BarAttribute>().OrWith<FooAttribute>();

				await That(fields).IsEqualTo([
					typeof(Dummy).GetField(nameof(Dummy.MyBarField))!,
					typeof(Dummy).GetField(nameof(Dummy.MyFooField2))!,
					typeof(Dummy).GetField(nameof(Dummy.MyFooField3))!,
				]).InAnyOrder();
				await That(fields.GetDescription())
					.IsEqualTo(
						"fields with FieldFilters.With.BarAttribute or with FieldFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			[MethodDataSource(nameof(GetFooValues))]
			public async Task WithPredicate_ShouldFilterForFieldsWithAttributeMatchingPredicate(int value,
				FieldInfo?[] expectedFields)
			{
				Filtered.Fields fields = In.AssemblyContaining<AssemblyFilters>()
					.Fields().With<BarAttribute>().OrWith<FooAttribute>(foo => foo.Value == value);

				await That(fields).IsEqualTo(expectedFields).InAnyOrder();
				await That(fields.GetDescription())
					.IsEqualTo(
						"fields with FieldFilters.With.BarAttribute or with FieldFilters.With.FooAttribute matching foo => foo.Value == value")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_ShouldFilterForFieldsWithEitherAttribute()
			{
				Type barAttributeType = typeof(BarAttribute);
				Type fooAttributeType = typeof(FooAttribute);

				Filtered.Fields fields = In.AssemblyContaining<AssemblyFilters>()
					.Fields().With(barAttributeType).OrWith(fooAttributeType);

				await That(fields).IsEqualTo([
					typeof(Dummy).GetField(nameof(Dummy.MyBarField))!,
					typeof(Dummy).GetField(nameof(Dummy.MyFooField2))!,
					typeof(Dummy).GetField(nameof(Dummy.MyFooField3))!,
				]).InAnyOrder();
				await That(fields.GetDescription())
					.IsEqualTo(
						"fields with FieldFilters.With.BarAttribute or with FieldFilters.With.FooAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				Reflection.FieldFilters.FieldsWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Fields().With<BarAttribute>();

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
				Reflection.FieldFilters.FieldsWith withBar = In.AssemblyContaining<AssemblyFilters>()
					.Fields().With<BarAttribute>();

				void Act()
				{
					withBar.OrWith(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type FieldFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the alternative would never match");
			}

			public static IEnumerable<Func<(int, FieldInfo?[])>> GetFooValues()
				=> new List<Func<(int, FieldInfo?[])>>
				{
					() => (
						2, [
							typeof(Dummy).GetField(nameof(Dummy.MyBarField)),
							typeof(Dummy).GetField(nameof(Dummy.MyFooField2)),
						]
					),
					() => (
						3, [
							typeof(Dummy).GetField(nameof(Dummy.MyBarField)),
							typeof(Dummy).GetField(nameof(Dummy.MyFooField3)),
						]
					),
				};
		}

		[AttributeUsage(AttributeTargets.Field)]
		private class BarAttribute : Attribute
		{
		}

		private class Dummy
		{
#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value
			[Bar] public int? MyBarField;

			[Foo(Value = 2)] public int? MyFooField2;

			[Foo(Value = 3)] public int? MyFooField3;
#pragma warning restore CS0649
		}

		private class DummyChild : Dummy
		{
#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value
			public new int? MyBarField;

			public new int? MyFooField2;

			public new int? MyFooField3;
#pragma warning restore CS0649
		}

		[AttributeUsage(AttributeTargets.Field)]
		private class FooAttribute : Attribute
		{
			public int Value { get; set; }
		}

		[AttributeUsage(AttributeTargets.Field)]
		// ReSharper disable once UnusedTypeParameter
		private class GenericAttribute<T> : Attribute
		{
		}
	}
}
