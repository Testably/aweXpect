using System;
using System.Runtime.CompilerServices;
using aweXpect.Core;
using aweXpect.Reflection.Helpers;
using aweXpect.Reflection.Options;
using aweXpect.Results;

namespace aweXpect.Reflection.Results;

/// <summary>
///     Allows chaining of multiple attributes.
/// </summary>
public sealed class HaveAttributeResult<TType, TMember>
	: AndOrResult<TType, IThat<TType?>, HaveAttributeResult<TType, TMember>>
{
	private readonly AttributeFilter<TMember> _attributeFilter;

	internal HaveAttributeResult(
		ExpectationBuilder expectationBuilder,
		IThat<TType?> subject,
		AttributeFilter<TMember> attributeFilter)
		: base(expectationBuilder, subject)
	{
		_attributeFilter = attributeFilter;
	}

	/// <summary>
	///     Allows an alternative attribute of type <typeparamref name="TAttribute" />.
	/// </summary>
	public HaveAttributeResult<TType, TMember> OrHave<TAttribute>()
		where TAttribute : Attribute
	{
		_attributeFilter.Options.Value = _attributeFilter.Options.Value.WithAttribute<TAttribute>();
		return this;
	}

	/// <summary>
	///     Allows an alternative attribute of type <paramref name="attributeType" />.
	/// </summary>
	/// <exception cref="ArgumentException">Thrown if <paramref name="attributeType" /> is no attribute or an open generic type.</exception>
	public HaveAttributeResult<TType, TMember> OrHave(Type attributeType)
	{
		_attributeFilter.Options.Value = _attributeFilter.Options.Value.WithAttribute(attributeType);
		return this;
	}

	/// <summary>
	///     Allows an alternative attribute of type <typeparamref name="TAttribute" /> that
	///     matches the <paramref name="predicate" />.
	/// </summary>
	public HaveAttributeResult<TType, TMember> OrHave<TAttribute>(
		Func<TAttribute, bool> predicate,
		[CallerArgumentExpression("predicate")]
		string doNotPopulateThisValue = "")
		where TAttribute : Attribute
	{
		_attributeFilter.Options.Value = _attributeFilter.Options.Value.WithAttribute(predicate, doNotPopulateThisValue.TrimExpression());
		return this;
	}

	/// <summary>
	///     Only considers the attributes declared directly on the member, not those inherited from a base type or an
	///     overridden member.
	/// </summary>
	/// <remarks>
	///     Applies to all attributes of the expectation, also to those added via <see cref="OrHave{TAttribute}()" />.
	/// </remarks>
	public HaveAttributeResult<TType, TMember> Directly()
	{
		_attributeFilter.Scope.Directly();
		return this;
	}
}
