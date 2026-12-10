using System.Reflection;
using aweXpect.Reflection.Collections;

namespace aweXpect.Reflection.Tests.Filters;

public sealed partial class AssemblyFilters
{
	public sealed class With
	{
		/// <summary>
		///     A custom attribute that is never applied to any assembly, used to verify
		///     <c>OrWith</c> alternatives.
		/// </summary>
		[AttributeUsage(AttributeTargets.Assembly)]
		private sealed class NeverAppliedAssemblyAttribute : Attribute;

		[AttributeUsage(AttributeTargets.Assembly)]
		// ReSharper disable once UnusedTypeParameter
		private sealed class GenericAttribute<T> : Attribute;

		public sealed class AttributeTests
		{
			[Test]
			public async Task ShouldFilterForAssembliesWithAttribute()
			{
				Filtered.Assemblies assemblies = In.AllLoadedAssemblies()
					.With<AssemblyTitleAttribute>();

				await That(assemblies).HasCount().GreaterThanOrEqualTo(2);
				await That(assemblies.GetDescription())
					.IsEqualTo("in all loaded assemblies with AssemblyTitleAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithPredicate_ShouldFilterForAssembliesWithMatchingAttribute()
			{
				Filtered.Assemblies assemblies = In.AllLoadedAssemblies()
					.With<AssemblyTitleAttribute>(attribute => attribute.Title == "aweXpect.Reflection.Tests");

				await That(assemblies).HasSingle().Which.IsEqualTo(typeof(AssemblyFilters).Assembly);
				await That(assemblies.GetDescription())
					.IsEqualTo(
						"in all loaded assemblies with AssemblyTitleAttribute matching attribute => attribute.Title == \"aweXpect.Reflection.Tests\"");
			}

			[Test]
			public async Task WithPredicate_WhenPredicateThrows_ShouldFail()
			{
				Filtered.Assemblies assemblies = In.AssemblyContaining<AssemblyFilters>()
					.With<AssemblyTitleAttribute>(_ => throw new InvalidOperationException("boom"));

				async Task Act()
				{
					await That(assemblies).IsEmpty();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that in assembly containing type AssemblyFilters with AssemblyTitleAttribute matching _ => throw new InvalidOperationException("boom")
					             is empty,
					             but the predicate did throw an InvalidOperationException:
					               boom
					             """)
					.Because("an exception of the predicate must fail the expectation instead of aborting the evaluation");
			}

			[Test]
			public async Task WithType_ShouldFilterForAssembliesWithAttribute()
			{
				Type attributeType = typeof(AssemblyTitleAttribute);

				Filtered.Assemblies assemblies = In.AllLoadedAssemblies()
					.With(attributeType);

				await That(assemblies).HasCount().GreaterThanOrEqualTo(2)
					.And.Contains(typeof(AssemblyFilters).Assembly);
				await That(assemblies.GetDescription())
					.IsEqualTo("in all loaded assemblies with AssemblyTitleAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeIsNeverApplied_ShouldKeepNoAssembly()
			{
				Type attributeType = typeof(NeverAppliedAssemblyAttribute);

				Filtered.Assemblies assemblies = In.AllLoadedAssemblies()
					.With(attributeType);

				await That(assemblies).IsEmpty();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				void Act()
				{
					In.AllLoadedAssemblies().With(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNull_ShouldThrowArgumentNullException()
			{
				void Act()
				{
					In.AllLoadedAssemblies().With(null!);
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
					In.AllLoadedAssemblies().With(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type AssemblyFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the filter would never match");
			}
		}

		public sealed class OrWithAttributeTests
		{
			[Test]
			public async Task OrWithoutPredicate_ShouldDescribeBothAttributes()
			{
				Filtered.Assemblies assemblies = In.AllLoadedAssemblies()
					.With<AssemblyTitleAttribute>()
					.OrWith<NeverAppliedAssemblyAttribute>();

				await That(assemblies.GetDescription())
					.IsEqualTo(
						"in all loaded assemblies with AssemblyTitleAttribute or with AssemblyFilters.With.NeverAppliedAssemblyAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task OrWithoutPredicate_ShouldKeepAssembliesMatchingOnlyTheFirstAttribute()
			{
				Filtered.Assemblies assemblies = In.AllLoadedAssemblies()
					.With<AssemblyTitleAttribute>()
					.OrWith<NeverAppliedAssemblyAttribute>();

				// No assembly has the NeverAppliedAssemblyAttribute, so an "and" semantic would yield none.
				await That(assemblies).HasCount().GreaterThanOrEqualTo(2);
			}

			[Test]
			public async Task ShouldFilterForAssembliesWithEitherAttribute()
			{
				Filtered.Assemblies assemblies = In.AllLoadedAssemblies()
					.With<AssemblyTitleAttribute>(attribute => attribute.Title == "aweXpect.Reflection.Tests")
					.OrWith<AssemblyTitleAttribute>(attribute => attribute.Title == "aweXpect.Reflection");

				await That(assemblies).IsEqualTo([
					typeof(AssemblyFilters).Assembly,
					typeof(Filtered.Assemblies).Assembly,
				]).InAnyOrder();
				await That(assemblies.GetDescription())
					.IsEqualTo(
						"in all loaded assemblies with AssemblyTitleAttribute matching attribute => attribute.Title == \"aweXpect.Reflection.Tests\" or with AssemblyTitleAttribute matching attribute => attribute.Title == \"aweXpect.Reflection\"");
			}

			[Test]
			public async Task WithType_ShouldFilterForAssembliesWithEitherAttribute()
			{
				Type neverAppliedAssemblyAttributeType = typeof(NeverAppliedAssemblyAttribute);
				Type assemblyTitleAttributeType = typeof(AssemblyTitleAttribute);

				Filtered.Assemblies assemblies = In.AllLoadedAssemblies()
					.With(neverAppliedAssemblyAttributeType)
					.OrWith(assemblyTitleAttributeType);

				await That(assemblies).HasCount().GreaterThanOrEqualTo(2)
					.And.Contains(typeof(AssemblyFilters).Assembly)
					.Because("an assembly with only the alternative attribute is kept");
				await That(assemblies.GetDescription())
					.IsEqualTo(
						"in all loaded assemblies with AssemblyFilters.With.NeverAppliedAssemblyAttribute or with AssemblyTitleAttribute")
					.AsPrefix();
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
			{
				Reflection.AssemblyFilters.AssembliesWith withTitle = In.AllLoadedAssemblies()
					.With<AssemblyTitleAttribute>();

				void Act()
				{
					withTitle.OrWith(typeof(string));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The type must be an attribute, but it was string.");
			}

			[Test]
			public async Task WithType_WhenAttributeTypeIsOpenGeneric_ShouldThrowArgumentException()
			{
				Reflection.AssemblyFilters.AssembliesWith withTitle = In.AllLoadedAssemblies()
					.With<AssemblyTitleAttribute>();

				void Act()
				{
					withTitle.OrWith(typeof(GenericAttribute<>));
				}

				await That(Act).Throws<ArgumentException>()
					.WithMessage("The attribute type must be closed, but it was the open generic type AssemblyFilters.With.GenericAttribute<>.")
					.Because("no attribute instance is of an open generic type, so the alternative would never match");
			}
		}
	}
}
