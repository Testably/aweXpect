using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using aweXpect.Reflection.Collections;
using aweXpect.Reflection.Helpers;

namespace aweXpect.Reflection;

public static partial class ConstructorFilters
{
	/// <summary>
	///     Filter for constructors with attribute of type <typeparamref name="TAttribute" />.
	/// </summary>
	public static ConstructorsWith With<TAttribute>(this Filtered.Constructors @this)
		where TAttribute : Attribute
	{
		Filter.GenericFilter<ConstructorInfo> filter = Filter.Suffix<ConstructorInfo>(
			constructorInfo => constructorInfo.HasAttribute<TAttribute>(),
			() => $"with {Formatter.Format(typeof(TAttribute))} ");
		return new ConstructorsWith(@this, filter);
	}

	/// <summary>
	///     Filter for constructors with attribute of type <paramref name="attributeType" />.
	/// </summary>
	/// <exception cref="ArgumentException">Thrown if <paramref name="attributeType" /> is no attribute or an open generic type.</exception>
	public static ConstructorsWith With(this Filtered.Constructors @this, Type attributeType)
	{
		ThrowHelper.ThrowIfNoClosedAttributeType(attributeType);
		Filter.GenericFilter<ConstructorInfo> filter = Filter.Suffix<ConstructorInfo>(
			constructorInfo => constructorInfo.HasAttribute(attributeType),
			() => $"with {Formatter.Format(attributeType)} ");
		return new ConstructorsWith(@this, filter);
	}

	/// <summary>
	///     Filter for constructors with attribute of type <typeparamref name="TAttribute" /> that
	///     match the <paramref name="predicate" />.
	/// </summary>
	public static ConstructorsWith With<TAttribute>(this Filtered.Constructors @this,
		Func<TAttribute, bool> predicate,
		[CallerArgumentExpression("predicate")]
		string doNotPopulateThisValue = "")
		where TAttribute : Attribute
	{
		Filter.GenericFilter<ConstructorInfo> filter = Filter.Suffix<ConstructorInfo>(
			constructorInfo => constructorInfo.HasAttribute(predicate),
			() => $"with {Formatter.Format(typeof(TAttribute))} matching {doNotPopulateThisValue.TrimExpression()} ");
		return new ConstructorsWith(@this, filter);
	}

	/// <summary>
	///     Additional filters on constructors with an attribute.
	/// </summary>
	public class ConstructorsWith : Filtered.Constructors
	{
		private readonly Filter.GenericFilter<ConstructorInfo> _filter;
		private readonly Filtered.Constructors _source;

		internal ConstructorsWith(Filtered.Constructors source, Filter.GenericFilter<ConstructorInfo> filter)
			: base(source.Which(filter))
		{
			_source = source;
			_filter = filter;
		}

		/// <summary>
		///     Allow an alternative attribute of type <typeparamref name="TAttribute" />.
		/// </summary>
		public ConstructorsWith OrWith<TAttribute>()
			where TAttribute : Attribute
			=> new(_source, _filter.Extend((result, constructorInfo) => result || constructorInfo.HasAttribute<TAttribute>(),
				description
					=> $"{description}or with {Formatter.Format(typeof(TAttribute))} "));

		/// <summary>
		///     Allow an alternative attribute of type <paramref name="attributeType" />.
		/// </summary>
		/// <exception cref="ArgumentException">Thrown if <paramref name="attributeType" /> is no attribute or an open generic type.</exception>
		public ConstructorsWith OrWith(Type attributeType)
		{
			ThrowHelper.ThrowIfNoClosedAttributeType(attributeType);
			return new ConstructorsWith(_source, _filter.Extend(
				(result, constructorInfo) => result || constructorInfo.HasAttribute(attributeType),
				description
					=> $"{description}or with {Formatter.Format(attributeType)} "));
		}

		/// <summary>
		///     Allow an alternative attribute of type <typeparamref name="TAttribute" /> that
		///     matches the <paramref name="predicate" />.
		/// </summary>
		public ConstructorsWith OrWith<TAttribute>(
			Func<TAttribute, bool> predicate,
			[CallerArgumentExpression("predicate")]
			string doNotPopulateThisValue = "")
			where TAttribute : Attribute
			=> new(_source, _filter.Extend(
				(result, constructorInfo) => result || constructorInfo.HasAttribute(predicate),
				description
					=> $"{description}or with {Formatter.Format(typeof(TAttribute))} matching {doNotPopulateThisValue.TrimExpression()} "));
	}
}
