using aweXpect.Reflection.Collections;

namespace aweXpect.Reflection.Tests.Filters;

public sealed partial class ConstructorFilters
{
	public sealed class Without
	{
		public sealed class AttributeTests
		{
			[Test]
			public async Task ShouldFilterForConstructorsWithoutAttribute()
			{
				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().Without<BarAttribute>();

				await That(constructors).IsNotEmpty()
					.And.Contains(typeof(Dummy).GetConstructor(Type.EmptyTypes))
					.And.DoesNotContain(typeof(Dummy).GetConstructor([typeof(string),]));
				await That(constructors.GetDescription())
					.IsEqualTo("constructors without ConstructorFilters.Without.AttributeTests.BarAttribute").AsPrefix();
			}

			[Test]
			public async Task WithPredicate_ShouldFilterForConstructorsWithoutMatchingAttribute()
			{
				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().Without<BarAttribute>(bar => bar.Value == 2);

				await That(constructors)
					.Contains(typeof(Dummy).GetConstructor(Type.EmptyTypes))
					.And.Contains(typeof(Dummy).GetConstructor([typeof(int),]))
					.And.DoesNotContain(typeof(Dummy).GetConstructor([typeof(string),]));
				await That(constructors.GetDescription())
					.IsEqualTo(
						"constructors without ConstructorFilters.Without.AttributeTests.BarAttribute matching bar => bar.Value == 2")
					.AsPrefix();
			}

			[Test]
			[Arguments(1)]
			[Arguments(2)]
			public async Task WithPredicate_WhenOneOfSeveralAttributesMatches_ShouldExcludeConstructor(int value)
			{
				Filtered.Constructors constructors = In.Type<Dummy>().Constructors()
					.Without<MultiAttribute>(multi => multi.Value == value);
				Filtered.Constructors notMatchingConstructors = In.Type<Dummy>().Constructors()
					.Without<MultiAttribute>(multi => multi.Value == 3);

				await That(constructors).DoesNotContain(typeof(Dummy).GetConstructor([typeof(bool),]))
					.Because("every attribute of the constructor counts, not only the first one");
				await That(notMatchingConstructors).Contains(typeof(Dummy).GetConstructor([typeof(bool),]))
					.Because("a constructor whose attributes all do not match the predicate is kept");
			}

			[Test]
			public async Task WithPredicate_WhenPredicateThrows_ShouldFail()
			{
				Filtered.Constructors constructors = In.Type<Dummy>().Constructors()
					.Which(constructor => constructor.GetParameters().Length == 1)
					.Without<BarAttribute>(_ => throw new InvalidOperationException("boom"));

				async Task Act()
				{
					await That(constructors).IsEmpty();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that constructors matching constructor => constructor.GetParameters().Length == 1 without ConstructorFilters.Without.AttributeTests.BarAttribute matching _ => throw new InvalidOperationException("boom") in type ConstructorFilters.Without.AttributeTests.Dummy
					             is empty,
					             but the predicate did throw an InvalidOperationException:
					               boom
					             """)
					.Because("an exception of the predicate must fail the expectation instead of aborting the evaluation");
			}

			[Test]
			public async Task WithType_ShouldFilterForConstructorsWithoutAttribute()
			{
				Type attributeType = typeof(BarAttribute);

				Filtered.Constructors constructors = In.AssemblyContaining<AssemblyFilters>()
					.Constructors().Without(attributeType);

				await That(constructors).IsNotEmpty()
					.And.Contains(typeof(Dummy).GetConstructor(Type.EmptyTypes))
					.And.DoesNotContain(typeof(Dummy).GetConstructor([typeof(string),]));
				await That(constructors.GetDescription())
					.IsEqualTo("constructors without ConstructorFilters.Without.AttributeTests.BarAttribute").AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Constructors().Without(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNull_ShouldThrowArgumentNullException()
			{
				void Act()
				{
					In.AssemblyContaining<AssemblyFilters>().Constructors().Without(null!);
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
					In.AssemblyContaining<AssemblyFilters>().Constructors().Without(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type ConstructorFilters.Without.AttributeTests.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the filter would keep every constructor");
			}

			[AttributeUsage(AttributeTargets.Constructor)]
			private class BarAttribute : Attribute
			{
				public int Value { get; set; }
			}

			[AttributeUsage(AttributeTargets.Constructor)]
			// ReSharper disable once UnusedTypeParameter
			private class GenericAttribute<T> : Attribute
			{
			}

			[AttributeUsage(AttributeTargets.Constructor, AllowMultiple = true)]
			private class MultiAttribute : Attribute
			{
				public int Value { get; set; }
			}

			// ReSharper disable UnusedMember.Local
			private class Dummy
			{
				public Dummy()
				{
				}

				[Bar(Value = 2)]
				// ReSharper disable once UnusedParameter.Local
				public Dummy(string value)
				{
				}

				[Bar(Value = 3)]
				// ReSharper disable once UnusedParameter.Local
				public Dummy(int value)
				{
				}

				[Multi(Value = 1)]
				[Multi(Value = 2)]
				// ReSharper disable once UnusedParameter.Local
				public Dummy(bool value)
				{
				}
			}
			// ReSharper restore UnusedMember.Local
		}
	}
}
