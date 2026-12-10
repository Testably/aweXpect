using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using aweXpect.Reflection.Collections;
using aweXpect.Reflection.Helpers;

namespace aweXpect.Reflection;

public static partial class AssemblyFilters
{
	/// <summary>
	///     Filter for assemblies without attribute of type <typeparamref name="TAttribute" />.
	/// </summary>
	public static Filtered.Assemblies Without<TAttribute>(this Filtered.Assemblies @this)
		where TAttribute : Attribute
		=> @this.Which(Filter.Suffix<Assembly>(
			assembly => !assembly.HasAttribute<TAttribute>(),
			() => $" without {Formatter.Format(typeof(TAttribute))}"));

	/// <summary>
	///     Filter for assemblies without attribute of type <paramref name="attributeType" />.
	/// </summary>
	/// <exception cref="ArgumentException">Thrown if <paramref name="attributeType" /> is no attribute or an open generic type.</exception>
	public static Filtered.Assemblies Without(this Filtered.Assemblies @this, Type attributeType)
	{
		ThrowHelper.ThrowIfNoClosedAttributeType(attributeType);
		return @this.Which(Filter.Suffix<Assembly>(
			assembly => !assembly.HasAttribute(attributeType),
			() => $" without {Formatter.Format(attributeType)}"));
	}

	/// <summary>
	///     Filter for assemblies without attribute of type <typeparamref name="TAttribute" /> that
	///     matches the <paramref name="predicate" />.
	/// </summary>
	public static Filtered.Assemblies Without<TAttribute>(this Filtered.Assemblies @this,
		Func<TAttribute, bool> predicate,
		[CallerArgumentExpression("predicate")]
		string doNotPopulateThisValue = "")
		where TAttribute : Attribute
		=> @this.Which(Filter.Suffix<Assembly>(
			assembly => !assembly.HasAttribute(predicate),
			() => $" without {Formatter.Format(typeof(TAttribute))} matching {doNotPopulateThisValue.TrimExpression()}"));
}
