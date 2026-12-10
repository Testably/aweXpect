using aweXpect.Reflection.Collections;

namespace aweXpect.Reflection.Tests.Filters;

public sealed partial class PropertyFilters
{
	public sealed class Without
	{
		public sealed class AttributeTests
		{
			[Test]
			public async Task ShouldFilterForPropertiesWithoutAttribute()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().Without<BarAttribute>();

				await That(properties).IsNotEmpty()
					.And.Contains(typeof(Dummy).GetProperty(nameof(Dummy.PlainProperty)))
					.And.DoesNotContain(typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)))
					.And.DoesNotContain(typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty)));
				await That(properties.GetDescription())
					.IsEqualTo("properties without PropertyFilters.Without.AttributeTests.BarAttribute").AsPrefix();
			}

			[Test]
			public async Task WhenDirectly_ShouldFilterForPropertiesWithoutAttributeDirectlySet()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().Without<BarAttribute>().Directly();

				await That(properties)
					.Contains(typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty)))
					.And.DoesNotContain(typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)));
				await That(properties.GetDescription())
					.IsEqualTo("properties without direct PropertyFilters.Without.AttributeTests.BarAttribute").AsPrefix();
			}

			[Test]
			public async Task WithPredicate_ShouldFilterForPropertiesWithoutMatchingAttribute()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().Without<BarAttribute>(bar => bar.Value == 2);

				await That(properties)
					.Contains(typeof(Dummy).GetProperty(nameof(Dummy.PlainProperty)))
					.And.Contains(typeof(Dummy).GetProperty(nameof(Dummy.OtherBarProperty)))
					.And.DoesNotContain(typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)))
					.And.DoesNotContain(typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty)));
				await That(properties.GetDescription())
					.IsEqualTo("properties without PropertyFilters.Without.AttributeTests.BarAttribute matching bar => bar.Value == 2")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_WhenDirectly_ShouldFilterForPropertiesWithoutMatchingAttributeDirectlySet()
			{
				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().Without<BarAttribute>(bar => bar.Value == 2).Directly();

				await That(properties)
					.Contains(typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty)))
					.And.DoesNotContain(typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)));
				await That(properties.GetDescription())
					.IsEqualTo(
						"properties without direct PropertyFilters.Without.AttributeTests.BarAttribute matching bar => bar.Value == 2")
					.AsPrefix();
			}

			[Test]
			[Arguments(1)]
			[Arguments(2)]
			public async Task WithPredicate_WhenOneOfSeveralAttributesMatches_ShouldExcludeProperty(int value)
			{
				Filtered.Properties properties = In.Type<Dummy>().Properties()
					.Without<MultiAttribute>(multi => multi.Value == value);
				Filtered.Properties notMatchingProperties = In.Type<Dummy>().Properties()
					.Without<MultiAttribute>(multi => multi.Value == 3);

				await That(properties).DoesNotContain(typeof(Dummy).GetProperty(nameof(Dummy.MultiProperty)))
					.Because("every attribute of the property counts, not only the first one");
				await That(notMatchingProperties).Contains(typeof(Dummy).GetProperty(nameof(Dummy.MultiProperty)))
					.Because("a property whose attributes all do not match the predicate is kept");
			}

			[Test]
			public async Task WithPredicate_WhenPredicateThrows_ShouldFail()
			{
				Filtered.Properties properties = In.Type<Dummy>().Properties()
					.Which(property => property.Name == nameof(Dummy.MyBarProperty))
					.Without<BarAttribute>(_ => throw new InvalidOperationException("boom"));

				async Task Act()
				{
					await That(properties).IsEmpty();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that properties matching property => property.Name == nameof(Dummy.MyBarProperty) without PropertyFilters.Without.AttributeTests.BarAttribute matching _ => throw new InvalidOperationException("boom") in type PropertyFilters.Without.AttributeTests.Dummy
					             is empty,
					             but the predicate did throw an InvalidOperationException:
					               boom
					             """)
					.Because("an exception of the predicate must fail the expectation instead of aborting the evaluation");
			}

			[Test]
			public async Task WithType_ShouldFilterForPropertiesWithoutAttribute()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().Without(attributeType);

				await That(properties).IsNotEmpty()
					.And.Contains(typeof(Dummy).GetProperty(nameof(Dummy.PlainProperty)))
					.And.DoesNotContain(typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)))
					.And.DoesNotContain(typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty)));
				await That(properties.GetDescription())
					.IsEqualTo("properties without PropertyFilters.Without.AttributeTests.BarAttribute").AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Properties().Without(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNull_ShouldThrowArgumentNullException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Properties().Without(null!);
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
					In.AssemblyContaining<AssemblyFilters>().Properties().Without(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type PropertyFilters.Without.AttributeTests.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the filter would keep every property");
			}

			[Test]
			public async Task WithType_WhenDirectly_ShouldFilterForPropertiesWithoutAttributeDirectlySet()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Properties properties = In.AssemblyContaining<AssemblyFilters>()
					.Properties().Without(attributeType).Directly();

				await That(properties)
					.Contains(typeof(DummyChild).GetProperty(nameof(DummyChild.MyBarProperty)))
					.And.DoesNotContain(typeof(Dummy).GetProperty(nameof(Dummy.MyBarProperty)));
				await That(properties.GetDescription())
					.IsEqualTo("properties without direct PropertyFilters.Without.AttributeTests.BarAttribute").AsPrefix();
			}

			[AttributeUsage(AttributeTargets.Property)]
			private class BarAttribute : Attribute
			{
				public int Value { get; set; }
			}

			[AttributeUsage(AttributeTargets.Property)]
			// ReSharper disable once UnusedTypeParameter
			private class GenericAttribute<T> : Attribute
			{
			}

			[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
			private class MultiAttribute : Attribute
			{
				public int Value { get; set; }
			}

			private class Dummy
			{
				[Bar(Value = 2)] public virtual int MyBarProperty { get; set; }

				[Multi(Value = 1)] [Multi(Value = 2)] public int MultiProperty { get; set; }

				[Bar(Value = 3)] public int OtherBarProperty { get; set; }

				public int PlainProperty { get; set; }
			}

			private class DummyChild : Dummy
			{
				public override int MyBarProperty { get; set; }
			}
		}
	}
}
