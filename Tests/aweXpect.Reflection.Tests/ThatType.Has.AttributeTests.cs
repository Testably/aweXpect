namespace aweXpect.Reflection.Tests;

public sealed partial class ThatType
{
	public sealed class Has
	{
		public sealed class AttributeTests
		{
			[Test]
			[Arguments(1)]
			[Arguments(2)]
			public async Task WhenOneOfSeveralAttributesMatches_ShouldSucceed(int value)
			{
				Type subject = typeof(MultiClass);

				async Task Act()
				{
					await That(subject).Has<MultiAttribute>(multi => multi.Value == value);
				}

				await That(Act).DoesNotThrow()
					.Because("every attribute of the type counts, not only the first one");
			}

			[Test]
			public async Task WhenPredicateThrows_ShouldFail()
			{
				Type subject = typeof(FooClass2);

				async Task Act()
				{
					await That(subject).Has<FooAttribute>(_ => throw new InvalidOperationException("boom"));
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             has ThatType.Has.AttributeTests.FooAttribute matching _ => throw new InvalidOperationException("boom"),
					             but the predicate did throw an InvalidOperationException:
					               boom
					             """)
					.Because("an exception of the predicate must fail the expectation instead of aborting the evaluation");
			}

			[Test]
			public async Task WhenTypeHasAttribute_ShouldSucceed()
			{
				Type subject = typeof(FooClass2);

				async Task Act()
				{
					await That(subject).Has<FooAttribute>();
				}

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenTypeHasAttributeIndirectly_Directly_ShouldFail()
			{
				Type subject = typeof(FooChildClass2);

				async Task Act()
				{
					await That(subject).Has<FooAttribute>().Directly();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             has direct ThatType.Has.AttributeTests.FooAttribute,
					             but it did not in ThatType.Has.AttributeTests.FooChildClass2
					             """);
			}

			[Test]
			public async Task WhenTypeHasAttributeIndirectly_ShouldSucceed()
			{
				Type subject = typeof(FooChildClass2);

				async Task Act()
				{
					await That(subject).Has<FooAttribute>();
				}

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenTypeHasMatchingAttribute_ShouldSucceed()
			{
				Type subject = typeof(FooClass2);

				async Task Act()
				{
					await That(subject).Has<FooAttribute>(foo => foo.Value == 2);
				}

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenTypeHasMatchingAttributeIndirectly_Directly_ShouldFail()
			{
				Type subject = typeof(FooChildClass2);

				async Task Act()
				{
					await That(subject).Has<FooAttribute>(foo => foo.Value == 2).Directly();
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             has direct ThatType.Has.AttributeTests.FooAttribute matching foo => foo.Value == 2,
					             but it did not in ThatType.Has.AttributeTests.FooChildClass2
					             """);
			}

			[Test]
			public async Task WhenTypeHasMatchingAttributeIndirectly_ShouldSucceed()
			{
				Type subject = typeof(FooChildClass2);

				async Task Act()
				{
					await That(subject).Has<FooAttribute>(foo => foo.Value == 2);
				}

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenTypeHasNotMatchingAttribute_ShouldFail()
			{
				Type subject = typeof(FooClass2);

				async Task Act()
				{
					await That(subject).Has<FooAttribute>(foo => foo.Value == 3);
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             has ThatType.Has.AttributeTests.FooAttribute matching foo => foo.Value == 3,
					             but it did not in ThatType.Has.AttributeTests.FooClass2
					             """);
			}

			[Test]
			public async Task WhenTypeHasNotMatchingAttributeIndirectly_ShouldFail()
			{
				Type subject = typeof(FooChildClass2);

				async Task Act()
				{
					await That(subject).Has<FooAttribute>(foo => foo.Value == 3);
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             has ThatType.Has.AttributeTests.FooAttribute matching foo => foo.Value == 3,
					             but it did not in ThatType.Has.AttributeTests.FooChildClass2
					             """);
			}

			[Test]
			public async Task WhenTypeIsNull_ShouldFail()
			{
				Type? subject = null;

				async Task Act()
				{
					await That(subject).Has<FooAttribute>();
				}

				await That(Act).Throws()
					.WithMessage("""
					             Expected that subject
					             has ThatType.Has.AttributeTests.FooAttribute,
					             but it was <null>
					             """);
			}

			[Test]
			public async Task WithType_WhenTypeHasAttribute_ShouldSucceed()
			{
				Type subject = typeof(FooClass2);

				Type attributeType = typeof(FooAttribute);

				async Task Act()
				{
					await That(subject).Has(attributeType);
				}

				await That(Act).DoesNotThrow();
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

			private class FooChildClass2 : FooClass2
			{
			}

			[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
			private class MultiAttribute : Attribute
			{
				public int Value { get; set; }
			}

			[Multi(Value = 1)]
			[Multi(Value = 2)]
			private class MultiClass
			{
			}
		}

		public sealed class NegatedTests
		{
			[Test]
			public async Task WhenTypeDoesNotHaveAttribute_ShouldSucceed()
			{
				Type subject = typeof(FooClass2);

				async Task Act()
				{
					await That(subject).DoesNotComplyWith(it => it.Has<BarAttribute>());
				}

				await That(Act).DoesNotThrow();
			}

			[Test]
			public async Task WhenTypeHasAttribute_ShouldFail()
			{
				Type subject = typeof(FooClass2);

				async Task Act()
				{
					await That(subject).DoesNotComplyWith(it => it.Has<FooAttribute>());
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             has no ThatType.Has.NegatedTests.FooAttribute,
					             but it did in ThatType.Has.NegatedTests.FooClass2
					             """);
			}

			[Test]
			public async Task WhenTypeHasMatchingAttribute_ShouldFail()
			{
				Type subject = typeof(FooClass2);

				async Task Act()
				{
					await That(subject).DoesNotComplyWith(it => it.Has<FooAttribute>(foo => foo.Value == 2));
				}

				await That(Act).Throws<FailException>()
					.WithMessage("""
					             Expected that subject
					             has no ThatType.Has.NegatedTests.FooAttribute matching foo => foo.Value == 2,
					             but it did in ThatType.Has.NegatedTests.FooClass2
					             """);
			}

			[AttributeUsage(AttributeTargets.Class)]
			private class FooAttribute : Attribute
			{
				public int Value { get; set; }
			}

			[AttributeUsage(AttributeTargets.Class)]
			private class BarAttribute : Attribute
			{
			}

			[Foo(Value = 2)]
			private class FooClass2
			{
			}
		}

		public sealed class OrHas
		{
			public sealed class AttributeTests
			{
				[Test]
				public async Task OrHas_AfterBecause_ShouldApplyBoth()
				{
					Type subject = typeof(BazClass);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>().Because("we need one of them").OrHas<BarAttribute>();
					}

					await That(Act).Throws<FailException>()
						.WithMessage("""
						             Expected that subject
						             has ThatType.Has.OrHas.AttributeTests.FooAttribute or ThatType.Has.OrHas.AttributeTests.BarAttribute, because we need one of them,
						             but it did not in ThatType.Has.OrHas.AttributeTests.BazClass
						             """)
						.Because("Because(…) must return the result, so that the alternative attribute can still follow it");
				}

				[Test]
				public async Task WhenTypeHasBothAttributes_ShouldSucceed()
				{
					Type subject = typeof(FooBarClass);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>().OrHas<BarAttribute>();
					}

					await That(Act).DoesNotThrow();
				}

				[Test]
				public async Task WhenTypeHasFirstAttribute_ShouldSucceed()
				{
					Type subject = typeof(FooClass);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>().OrHas<BarAttribute>();
					}

					await That(Act).DoesNotThrow();
				}

				[Test]
				public async Task WhenTypeHasMatchingAttribute_ShouldSucceed()
				{
					Type subject = typeof(FooClass2);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>(foo => foo.Value == 2).OrHas<BarAttribute>();
					}

					await That(Act).DoesNotThrow();
				}

				[Test]
				public async Task WhenTypeHasMatchingSecondAttribute_ShouldSucceed()
				{
					Type subject = typeof(BarClass3);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>(foo => foo.Value == 5)
							.OrHas<BarAttribute>(bar => bar.Name == "test");
					}

					await That(Act).DoesNotThrow();
				}

				[Test]
				public async Task WhenTypeHasNeitherAttribute_ShouldFail()
				{
					Type subject = typeof(BazClass);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>().OrHas<BarAttribute>();
					}

					await That(Act).Throws<FailException>()
						.WithMessage("""
						             Expected that subject
						             has ThatType.Has.OrHas.AttributeTests.FooAttribute or ThatType.Has.OrHas.AttributeTests.BarAttribute,
						             but it did not in ThatType.Has.OrHas.AttributeTests.BazClass
						             """);
				}

				[Test]
				public async Task WhenTypeHasSecondAttribute_ShouldSucceed()
				{
					Type subject = typeof(BarClass);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>().OrHas<BarAttribute>();
					}

					await That(Act).DoesNotThrow();
				}

				[Test]
				public async Task WithDirectly_ShouldWorkCorrectly()
				{
					Type subject = typeof(FooChildClass);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>().OrHas<BarAttribute>().Directly();
					}

					await That(Act).Throws<FailException>()
						.WithMessage("""
						             Expected that subject
						             has direct ThatType.Has.OrHas.AttributeTests.FooAttribute or direct ThatType.Has.OrHas.AttributeTests.BarAttribute,
						             but it did not in ThatType.Has.OrHas.AttributeTests.FooChildClass
						             """);
				}

				[Test]
				public async Task WithInheritance_ShouldWorkCorrectly()
				{
					Type subject = typeof(FooChildClass);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>().OrHas<BarAttribute>();
					}

					await That(Act).DoesNotThrow();
				}

				[Test]
				public async Task WithPredicate_WhenTypeHasNotMatchingAttribute_ShouldFail()
				{
					Type subject = typeof(FooClass2);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>(foo => foo.Value == 5)
							.OrHas<BarAttribute>(bar => bar.Name == "test");
					}

					await That(Act).Throws<FailException>()
						.WithMessage("""
						             Expected that subject
						             has ThatType.Has.OrHas.AttributeTests.FooAttribute matching foo => foo.Value == 5 or ThatType.Has.OrHas.AttributeTests.BarAttribute matching bar => bar.Name == "test",
						             but it did not in ThatType.Has.OrHas.AttributeTests.FooClass2
						             """);
				}

				[Test]
				public async Task WithType_WhenAttributeTypeIsNoAttribute_ShouldThrowArgumentException()
				{
					Type subject = typeof(FooClass);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>().OrHas(typeof(string));
					}

					await That(Act).Throws<ArgumentException>()
						.WithMessage("The type must be an attribute, but it was string.");
				}

				[Test]
				public async Task WithType_WhenTypeHasNeitherAttribute_ShouldFail()
				{
					Type fooAttributeType = typeof(FooAttribute);
					Type barAttributeType = typeof(BarAttribute);

					Type subject = typeof(BazClass);

					async Task Act()
					{
						await That(subject).Has(fooAttributeType).OrHas(barAttributeType);
					}

					await That(Act).Throws<FailException>()
						.WithMessage("""
						             Expected that subject
						             has ThatType.Has.OrHas.AttributeTests.FooAttribute or ThatType.Has.OrHas.AttributeTests.BarAttribute,
						             but it did not in ThatType.Has.OrHas.AttributeTests.BazClass
						             """);
				}

				[Test]
				public async Task WithType_WhenTypeHasSecondAttribute_ShouldSucceed()
				{
					Type attributeType = typeof(BarAttribute);

					Type subject = typeof(BarClass);

					async Task Act()
					{
						await That(subject).Has<FooAttribute>().OrHas(attributeType);
					}

					await That(Act).DoesNotThrow();
				}

				[Test]
				public async Task WithType_WithDirectly_ShouldWorkCorrectly()
				{
					Type attributeType = typeof(FooAttribute);

					Type subject = typeof(FooChildClass);

					async Task Act()
					{
						await That(subject).Has<BazAttribute>().OrHas(attributeType).Directly();
					}

					await That(Act).Throws<FailException>()
						.WithMessage("""
						             Expected that subject
						             has direct ThatType.Has.OrHas.AttributeTests.BazAttribute or direct ThatType.Has.OrHas.AttributeTests.FooAttribute,
						             but it did not in ThatType.Has.OrHas.AttributeTests.FooChildClass
						             """)
						.Because("the FooAttribute is only inherited from the base class");
				}

				[Test]
				public async Task WithType_WithInheritance_ShouldWorkCorrectly()
				{
					Type attributeType = typeof(FooAttribute);

					Type subject = typeof(FooChildClass);

					async Task Act()
					{
						await That(subject).Has<BazAttribute>().OrHas(attributeType);
					}

					await That(Act).DoesNotThrow();
				}

				[AttributeUsage(AttributeTargets.Class)]
				private class FooAttribute : Attribute
				{
					public int Value { get; set; }
				}

				[AttributeUsage(AttributeTargets.Class)]
				private class BarAttribute : Attribute
				{
					public string? Name { get; set; }
				}

				[AttributeUsage(AttributeTargets.Class)]
				private class BazAttribute : Attribute
				{
				}

				[Foo]
				private class FooClass
				{
				}

				[Foo(Value = 2)]
				private class FooClass2
				{
				}

				[Bar]
				private class BarClass
				{
				}

				[Bar(Name = "test")]
				private class BarClass3
				{
				}

				[Foo]
				[Bar]
				private class FooBarClass
				{
				}

				[Baz]
				private class BazClass
				{
				}

				private class FooChildClass : FooClass
				{
				}
			}
		}
	}
}
