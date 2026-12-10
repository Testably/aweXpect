[assembly: System.Reflection.AssemblyMetadata("IsAotCompatible", "True")]
[assembly: System.Reflection.AssemblyMetadata("IsTrimmable", "True")]
[assembly: System.Reflection.AssemblyMetadata("RepositoryUrl", "https://github.com/Testably/aweXpect.git")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("aweXpect.Reflection.Internal.Tests, PublicKey=002400000480000094000000060200000024000052534131000400000100010091e3b299f2a31c904fbc5c2150944568b101ba409f5ee4cd95561c0c8cf50c1960d74f682c7f462f792ab37fe315ece00775c5bdda68c06d3abb67c1d531bf8c40d85d3d36ecf19fb05cc890ca7a5f39904e04ff754a55463236c5884f41083fae1ea626eb1f9b8c5c33f7bada7e650bed6ced9f0a75413d7e919f94f804efc9")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
namespace aweXpect
{
    public static class ThatAssemblies
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> AreNotStrongNamed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> AreNotStrongNamed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> AreStrongNamed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> AreStrongNamed(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> AreStrongNamed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> AreStrongNamed(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreStrongNamed<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DependOn(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DependOn(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<TCollection, aweXpect.Core.IThat<TCollection>> DependOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, System.Collections.Generic.IEnumerable<string> expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, params string[] expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DependOnlyOn(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items, System.Collections.Generic.IEnumerable<string> expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DependOnlyOn(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items, params string[] expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, System.Collections.Generic.IEnumerable<string> expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, params string[] expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DependOnlyOn(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items, System.Collections.Generic.IEnumerable<string> expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DependOnlyOn(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items, params string[] expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<TCollection, aweXpect.Core.IThat<TCollection>> DependOnlyOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items, System.Collections.Generic.IEnumerable<string> expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
        public static aweXpect.Results.StringEqualityTypeResult<TCollection, aweXpect.Core.IThat<TCollection>> DependOnlyOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items, params string[] expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DoNotHaveName(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DoNotHaveName(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> DoNotTarget(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> DoNotTarget(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, System.Reflection.Assembly?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<TCollection, System.Reflection.Assembly?> Have<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items, System.Type attributeType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> HaveName(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, System.Func<System.Reflection.Assembly, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> HaveName(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> HaveName(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items, System.Func<System.Reflection.Assembly, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> HaveName(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> HaveName(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, System.Func<System.Reflection.Assembly, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> HaveName(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> HaveName(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items, System.Func<System.Reflection.Assembly, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> HaveName(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveName<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items, System.Func<System.Reflection.Assembly, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
        public static aweXpect.Results.StringEqualityTypeResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveName<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.VersionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>> HaveVersion(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject) { }
        public static aweXpect.Reflection.Results.VersionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>> HaveVersion(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.VersionResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>> HaveVersion(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject) { }
        public static aweXpect.Reflection.Results.VersionResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>> HaveVersion(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items) { }
        public static aweXpect.Reflection.Results.VersionResult<TCollection> HaveVersion<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> HaveVersion(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, System.Func<System.Version, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> HaveVersion(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items, System.Func<System.Version, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> HaveVersion(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, System.Func<System.Version, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> HaveVersion(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items, System.Func<System.Version, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveVersion<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items, System.Func<System.Version, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> Target(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?> subject, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.Assembly?>?>> Target(this aweXpect.IAsyncEnumerableItems<System.Reflection.Assembly?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> Target(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?> subject, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.Assembly?>?>> Target(this aweXpect.IEnumerableItems<System.Reflection.Assembly?> items, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<TCollection, aweXpect.Core.IThat<TCollection>> Target<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.Assembly?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> { }
    }
    public static class ThatAssembly
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> DependsOn(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> DependsOnlyOn(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, System.Collections.Generic.IEnumerable<string> expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> DependsOnlyOn(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, params string[] expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> DoesNotDependOn(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> DoesNotHave(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> DoesNotHaveName(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> DoesNotTarget(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<System.Reflection.Assembly, System.Reflection.Assembly?> Has(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<System.Reflection.Assembly, System.Reflection.Assembly?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<System.Reflection.Assembly, System.Reflection.Assembly?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> HasName(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.VersionResult<System.Reflection.Assembly> HasVersion(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> HasVersion(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, System.Func<System.Version, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> IsNotStrongNamed(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> IsStrongNamed(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Reflection.Assembly, aweXpect.Core.IThat<System.Reflection.Assembly?>> Targets(this aweXpect.Core.IThat<System.Reflection.Assembly?> subject, string expected) { }
    }
    public static class ThatConstructor
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.ConstructorInfo, aweXpect.Core.IThat<System.Reflection.ConstructorInfo?>> DoesNotHave(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.ConstructorInfo, aweXpect.Core.IThat<System.Reflection.ConstructorInfo?>> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.ConstructorInfo, aweXpect.Core.IThat<System.Reflection.ConstructorInfo?>> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> DoesNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> DoesNotHaveParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> DoesNotHaveParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> DoesNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> DoesNotHaveParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?> Has(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasInParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasInParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasInParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasInParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasInParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasInParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasInParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasInParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.ConstructorInfo, aweXpect.Core.IThat<System.Reflection.ConstructorInfo?>> HasNoParameters(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOptionalParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOptionalParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOptionalParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOptionalParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOptionalParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOptionalParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasOutParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOutParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOutParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasOutParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOutParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOutParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOutParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasOutParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.ConstructorInfo, aweXpect.Core.IThat<System.Reflection.ConstructorInfo?>> HasParameterCount(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, int expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParamsParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParamsParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParamsParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParamsParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParamsParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasParamsParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasRefParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasRefParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasRefParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasRefParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasRefParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasRefParameter(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasRefParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, TParameter> HasRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.ConstructorInfo, System.Reflection.ConstructorInfo?, object?> HasRefParameterExactly(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.ConstructorInfo, aweXpect.Core.IThat<System.Reflection.ConstructorInfo?>> IsNotStatic(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.ConstructorInfo, aweXpect.Core.IThat<System.Reflection.ConstructorInfo?>> IsStatic(this aweXpect.Core.IThat<System.Reflection.ConstructorInfo?> subject) { }
    }
    public static class ThatConstructors
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> AreStatic(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> AreStatic(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreStatic<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> DoNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> DoNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> DoNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> DoNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Reflection.ConstructorInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<TCollection, System.Reflection.ConstructorInfo?> Have<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type attributeType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveInParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveInParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveInParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveInParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveInParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveInParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveInParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> HaveNoParameters(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> HaveNoParameters(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> HaveNoParameters(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> HaveNoParameters(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveNoParameters<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveOutParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> HaveParameterCount(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, int expected) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?>> HaveParameterCount(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, int expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> HaveParameterCount(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, int expected) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?>> HaveParameterCount(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, int expected) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveParameterCount<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, int expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameter(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?>?, object?> HaveRefParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.ConstructorInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.ConstructorInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> { }
    }
    public static class ThatEvent
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Reflection.EventInfo, System.Reflection.EventInfo?> DoesNotHave(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Reflection.EventInfo, System.Reflection.EventInfo?> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Reflection.EventInfo, System.Reflection.EventInfo?> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> DoesNotOverride(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Reflection.EventInfo, System.Reflection.EventInfo?> Has(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Reflection.EventInfo, System.Reflection.EventInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Reflection.EventInfo, System.Reflection.EventInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsAbstract(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNotAbstract(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNotNullable(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNotOfExactType(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNotOfExactType<THandler>(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNotOfType(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNotOfType<THandler>(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNotSealed(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNotStatic(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNotVirtual(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsNullable(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.EventInfo> IsOfExactType(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.EventInfo> IsOfExactType<THandler>(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.EventInfo> IsOfType(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.EventInfo> IsOfType<THandler>(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsSealed(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsStatic(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> IsVirtual(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.EventInfo, aweXpect.Core.IThat<System.Reflection.EventInfo?>> Overrides(this aweXpect.Core.IThat<System.Reflection.EventInfo?> subject) { }
    }
    public static class ThatEvents
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreAbstract(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreAbstract(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreAbstract<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.EventInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNotAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNotAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNotNullable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNotNullable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNotOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNotOfExactType<THandler>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNotOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNotOfExactType<THandler>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNotOfType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNotOfType<THandler>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNotOfType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNotOfType<THandler>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNotSealed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNotSealed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNotVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNotVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNullable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreNullable(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNullable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreNullable(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreNullable<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.EventInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>> AreOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject, System.Type handlerType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>> AreOfExactType(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>> AreOfExactType<THandler>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>> AreOfExactType<THandler>(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>> AreOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject, System.Type handlerType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>> AreOfExactType(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>> AreOfExactType<THandler>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>> AreOfExactType<THandler>(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items) { }
        public static aweXpect.Reflection.Results.OfTypeResult<TCollection> AreOfExactType<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.EventInfo?> items, System.Type handlerType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>> AreOfType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject, System.Type handlerType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>> AreOfType(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>> AreOfType<THandler>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>> AreOfType<THandler>(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>> AreOfType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject, System.Type handlerType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>> AreOfType(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items, System.Type handlerType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>> AreOfType<THandler>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>> AreOfType<THandler>(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items) { }
        public static aweXpect.Reflection.Results.OfTypeResult<TCollection> AreOfType<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.EventInfo?> items, System.Type handlerType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreSealed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreSealed(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreSealed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreSealed(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreSealed<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.EventInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreStatic(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreStatic(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreStatic<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.EventInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> AreVirtual(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> AreVirtual(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreVirtual<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.EventInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> DoNotOverride(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> DoNotOverride(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, System.Reflection.EventInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<TCollection, System.Reflection.EventInfo?> Have<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.EventInfo?> items, System.Type attributeType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> Override(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.EventInfo?>?>> Override(this aweXpect.IAsyncEnumerableItems<System.Reflection.EventInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> Override(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?>?>> Override(this aweXpect.IEnumerableItems<System.Reflection.EventInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> Override<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.EventInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> { }
    }
    public static class ThatField
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> DoesNotHave(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<System.Reflection.FieldInfo, System.Reflection.FieldInfo?> Has(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<System.Reflection.FieldInfo, System.Reflection.FieldInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<System.Reflection.FieldInfo, System.Reflection.FieldInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsConstant(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNotConstant(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNotNullable(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNotOfExactType(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNotOfExactType<TField>(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNotOfType(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNotOfType<TField>(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNotReadOnly(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNotRequired(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNotStatic(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsNullable(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.FieldInfo> IsOfExactType(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.FieldInfo> IsOfExactType<TField>(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.FieldInfo> IsOfType(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.FieldInfo> IsOfType<TField>(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsReadOnly(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsRequired(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.FieldInfo, aweXpect.Core.IThat<System.Reflection.FieldInfo?>> IsStatic(this aweXpect.Core.IThat<System.Reflection.FieldInfo?> subject) { }
    }
    public static class ThatFields
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreConstant(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreConstant(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreConstant(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreConstant(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreConstant<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.FieldInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNotConstant(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNotConstant(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNotNullable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNotNullable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNotOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNotOfExactType<TField>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNotOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNotOfExactType<TField>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNotOfType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNotOfType<TField>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNotOfType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNotOfType<TField>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNotReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNotReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNotRequired(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNotRequired(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNullable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreNullable(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNullable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreNullable(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreNullable<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.FieldInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>> AreOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type fieldType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>> AreOfExactType(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>> AreOfExactType<TField>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>> AreOfExactType<TField>(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>> AreOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type fieldType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>> AreOfExactType(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>> AreOfExactType<TField>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>> AreOfExactType<TField>(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items) { }
        public static aweXpect.Reflection.Results.OfTypeResult<TCollection> AreOfExactType<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.FieldInfo?> items, System.Type fieldType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>> AreOfType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type fieldType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>> AreOfType(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>> AreOfType<TField>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>> AreOfType<TField>(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>> AreOfType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type fieldType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>> AreOfType(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items, System.Type fieldType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>> AreOfType<TField>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>> AreOfType<TField>(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items) { }
        public static aweXpect.Reflection.Results.OfTypeResult<TCollection> AreOfType<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.FieldInfo?> items, System.Type fieldType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreReadOnly(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreReadOnly(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreReadOnly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.FieldInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreRequired(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreRequired(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreRequired(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreRequired(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreRequired<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.FieldInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> AreStatic(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> AreStatic(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreStatic<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.FieldInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?>> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.FieldInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?>, System.Reflection.FieldInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.FieldInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<TCollection, System.Reflection.FieldInfo?> Have<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.FieldInfo?> items, System.Type attributeType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?> { }
    }
    public static class ThatMember
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<TMember, aweXpect.Core.IThat<TMember?>> DoesNotHaveName<TMember>(this aweXpect.Core.IThat<TMember?> subject, string unexpected) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<TMember, aweXpect.Core.IThat<TMember?>> HasName<TMember>(this aweXpect.Core.IThat<TMember?> subject, string expected) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> Is<TMember>(this aweXpect.Core.IThat<TMember?> subject, aweXpect.Reflection.AccessModifiers accessModifier) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsInternal<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsNot<TMember>(this aweXpect.Core.IThat<TMember?> subject, aweXpect.Reflection.AccessModifiers accessModifier) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsNotInternal<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsNotObsolete<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsNotPrivate<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsNotPrivateProtected<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsNotProtected<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsNotProtectedInternal<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsNotPublic<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsObsolete<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsPrivate<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsPrivateProtected<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsProtected<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsProtectedInternal<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<TMember, aweXpect.Core.IThat<TMember?>> IsPublic<TMember>(this aweXpect.Core.IThat<TMember?> subject) where TMember : System.Reflection.MemberInfo { }
    }
    public static class ThatMembers
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> Are<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject, aweXpect.Reflection.AccessModifiers accessModifier) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> Are<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items, aweXpect.Reflection.AccessModifiers accessModifier) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> Are<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject, aweXpect.Reflection.AccessModifiers accessModifier) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> Are<TMember>(this aweXpect.IEnumerableItems<TMember?> items, aweXpect.Reflection.AccessModifiers accessModifier) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> Are<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items, aweXpect.Reflection.AccessModifiers accessModifier) where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreInternal<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreInternal<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreInternal<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreInternal<TMember>(this aweXpect.IEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreInternal<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreNot<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject, aweXpect.Reflection.AccessModifiers accessModifier) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreNot<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject, aweXpect.Reflection.AccessModifiers accessModifier) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreNotInternal<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreNotInternal<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreNotObsolete<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreNotObsolete<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreNotPrivate<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreNotPrivate<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreNotPrivateProtected<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreNotPrivateProtected<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreNotProtected<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreNotProtected<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreNotProtectedInternal<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreNotProtectedInternal<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreNotPublic<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreNotPublic<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreObsolete<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreObsolete<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreObsolete<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreObsolete<TMember>(this aweXpect.IEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreObsolete<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> ArePrivate<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> ArePrivate<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> ArePrivate<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> ArePrivate<TMember>(this aweXpect.IEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> ArePrivate<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> ArePrivateProtected<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> ArePrivateProtected<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> ArePrivateProtected<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> ArePrivateProtected<TMember>(this aweXpect.IEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> ArePrivateProtected<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreProtected<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreProtected<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreProtected<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreProtected<TMember>(this aweXpect.IEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreProtected<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreProtectedInternal<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> AreProtectedInternal<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreProtectedInternal<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> AreProtectedInternal<TMember>(this aweXpect.IEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreProtectedInternal<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> ArePublic<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> ArePublic<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> ArePublic<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> ArePublic<TMember>(this aweXpect.IEnumerableItems<TMember?> items) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> ArePublic<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> DoNotHaveName<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject, string unexpected) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> DoNotHaveName<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject, string unexpected) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> HaveName<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject, System.Func<TMember, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> HaveName<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?> subject, string expected) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> HaveName<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items, System.Func<TMember, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<TMember?>?>> HaveName<TMember>(this aweXpect.IAsyncEnumerableItems<TMember?> items, string expected) where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> HaveName<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject, System.Func<TMember, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") where TMember : System.Reflection.MemberInfo { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> HaveName<TMember>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?> subject, string expected) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> HaveName<TMember>(this aweXpect.IEnumerableItems<TMember?> items, System.Func<TMember, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<TMember?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<TMember?>?>> HaveName<TMember>(this aweXpect.IEnumerableItems<TMember?> items, string expected) where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.StringEqualityTypeResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveName<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items, System.Func<TMember, string> expectedNameSelector, [System.Runtime.CompilerServices.CallerArgumentExpression("expectedNameSelector")] string doNotPopulateThisValue = "") where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
        public static aweXpect.Results.StringEqualityTypeResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveName<TCollection, TMember>(this aweXpect.IStructEnumerableItems<TCollection, TMember?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<TMember?> where TMember : System.Reflection.MemberInfo { }
    }
    public static class ThatMethod
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?> DoesNotHave(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> DoesNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> DoesNotHaveParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> DoesNotHaveParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> DoesNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> DoesNotHaveParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> DoesNotOverride(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> DoesNotReturn(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> DoesNotReturn<TReturn>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> DoesNotReturnExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> DoesNotReturnExactly<TReturn>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> DoesNotReturnVoid(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?> Has(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasInParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasInParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasInParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasInParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasInParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasInParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasInParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasInParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> HasNoParameters(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOptionalParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOptionalParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOptionalParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOptionalParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOptionalParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOptionalParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasOutParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOutParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOutParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasOutParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOutParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOutParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOutParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasOutParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> HasParameterCount(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, int expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParamsParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParamsParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParamsParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParamsParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParamsParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasParamsParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasRefParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasRefParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasRefParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasRefParameter<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasRefParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasRefParameter(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasRefParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, TParameter> HasRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?, object?> HasRefParameterExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsAbstract(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsAnExtensionMethod(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsAnOperator(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsAnOperator(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsAsync(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Reflection.MethodInfo, System.Reflection.MethodInfo?> IsGeneric(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsNotAbstract(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsNotAnExtensionMethod(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsNotAnOperator(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsNotAnOperator(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsNotAsync(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsNotGeneric(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsNotSealed(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsNotStatic(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsNotVirtual(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsSealed(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsStatic(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> IsVirtual(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.MethodInfo, aweXpect.Core.IThat<System.Reflection.MethodInfo?>> Overrides(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnsResult<System.Reflection.MethodInfo> Returns(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnsResult<System.Reflection.MethodInfo> Returns<TReturn>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnsResult<System.Reflection.MethodInfo> ReturnsExactly(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnsResult<System.Reflection.MethodInfo> ReturnsExactly<TReturn>(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnsResult<System.Reflection.MethodInfo> ReturnsVoid(this aweXpect.Core.IThat<System.Reflection.MethodInfo?> subject) { }
    }
    public static class ThatMethods
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreAbstract(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreAbstract(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreAbstract<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreAsync(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreAsync(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreAsync(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreAsync(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreAsync<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreExtensionMethods(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreExtensionMethods(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreExtensionMethods(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreExtensionMethods(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreExtensionMethods<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> AreGeneric(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> AreGeneric(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> AreGeneric(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> AreGeneric(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<TCollection, TCollection> AreGeneric<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreNotAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreNotAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreNotAsync(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreNotAsync(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreNotExtensionMethods(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreNotExtensionMethods(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreNotGeneric(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreNotGeneric(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreNotOperators(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreNotOperators(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreNotOperators(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreNotOperators(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreNotSealed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreNotSealed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreNotVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreNotVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreOperators(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreOperators(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreOperators(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreOperators(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreOperators(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreOperators(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreOperators(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreOperators(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreOperators<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreOperators<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, aweXpect.Reflection.Operator @operator) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreSealed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreSealed(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreSealed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreSealed(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreSealed<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreStatic(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreStatic(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreStatic<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> AreVirtual(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> AreVirtual(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreVirtual<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> DoNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> DoNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> DoNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> DoNotHaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> DoNotHaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> DoNotOverride(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> DoNotOverride(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturn<TReturn>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturn<TReturn>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturnExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturnExactly<TReturn>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturnExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturnExactly<TReturn>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturnVoid(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> DoNotReturnVoid(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Reflection.MethodInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<TCollection, System.Reflection.MethodInfo?> Have<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type attributeType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveInParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveInParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveInParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveInParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveInParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveInParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveInParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveInParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> HaveNoParameters(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> HaveNoParameters(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> HaveNoParameters(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> HaveNoParameters(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveNoParameters<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOptionalParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOptionalParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOptionalParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveOutParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveOutParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveOutParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> HaveParameterCount(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, int expected) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> HaveParameterCount(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, int expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> HaveParameterCount(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, int expected) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> HaveParameterCount(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, int expected) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveParameterCount<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, int expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveParamsParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveParamsParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveParamsParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameter<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameter(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.Results.NamedParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameterExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, TParameter> HaveRefParameterExactly<TParameter>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameterExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?, object?> HaveRefParameterExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type parameterType) { }
        public static aweXpect.Reflection.Results.ParameterCollectionResult<TCollection, TCollection, object?> HaveRefParameterExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type parameterType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> Override(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?>> Override(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> Override(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?>> Override(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> Override<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> Return(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type returnType) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> Return(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> Return<TReturn>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> Return<TReturn>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> Return(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type returnType) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> Return(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> Return<TReturn>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> Return<TReturn>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ReturnResult<TCollection> Return<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type returnType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> ReturnExactly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type returnType) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> ReturnExactly(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> ReturnExactly<TReturn>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> ReturnExactly<TReturn>(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> ReturnExactly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject, System.Type returnType) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> ReturnExactly(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items, System.Type returnType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> ReturnExactly<TReturn>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> ReturnExactly<TReturn>(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ReturnResult<TCollection> ReturnExactly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items, System.Type returnType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> ReturnVoid(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.MethodInfo?>> ReturnVoid(this aweXpect.IAsyncEnumerableItems<System.Reflection.MethodInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> ReturnVoid(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.ReturnResult<System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?>> ReturnVoid(this aweXpect.IEnumerableItems<System.Reflection.MethodInfo?> items) { }
        public static aweXpect.Reflection.Results.ReturnResult<TCollection> ReturnVoid<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.MethodInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> { }
    }
    public static class ThatProperties
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreAbstract(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreAbstract(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreAbstract<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreExtensionProperties(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreExtensionProperties(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreExtensionProperties(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreExtensionProperties(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreExtensionProperties<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreIndexers(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreIndexers(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreIndexers(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreIndexers(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreIndexers<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotExtensionProperties(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotExtensionProperties(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotIndexers(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotIndexers(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotNullable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotNullable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotOfExactType<TProperty>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotOfExactType<TProperty>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotOfType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotOfType<TProperty>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotOfType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotOfType<TProperty>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotRequired(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotRequired(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotSealed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotSealed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNotVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNotVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNullable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreNullable(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNullable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreNullable(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreNullable<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>> AreOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type propertyType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>> AreOfExactType(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>> AreOfExactType<TProperty>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>> AreOfExactType<TProperty>(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>> AreOfExactType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type propertyType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>> AreOfExactType(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>> AreOfExactType<TProperty>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>> AreOfExactType<TProperty>(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Reflection.Results.OfTypeResult<TCollection> AreOfExactType<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items, System.Type propertyType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>> AreOfType(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type propertyType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>> AreOfType(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>> AreOfType<TProperty>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>> AreOfType<TProperty>(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>> AreOfType(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type propertyType) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>> AreOfType(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>> AreOfType<TProperty>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Reflection.Results.OfTypeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>> AreOfType<TProperty>(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Reflection.Results.OfTypeResult<TCollection> AreOfType<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items, System.Type propertyType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreReadOnly(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreReadOnly(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreReadOnly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreReadWrite(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreReadWrite(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreReadWrite(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreReadWrite(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreReadWrite<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreReadable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreReadable(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreReadable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreReadable(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreReadable<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreRequired(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreRequired(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreRequired(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreRequired(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreRequired<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreSealed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreSealed(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreSealed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreSealed(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreSealed<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreStatic(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreStatic(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreStatic<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreVirtual(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreVirtual(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreVirtual(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreVirtual<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreWritable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreWritable(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreWritable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreWritable(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreWritable<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreWriteOnly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> AreWriteOnly(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreWriteOnly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> AreWriteOnly(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreWriteOnly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> DoNotHaveASetter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> DoNotHaveASetter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> DoNotHaveAnInitSetter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> DoNotHaveAnInitSetter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> DoNotOverride(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> DoNotOverride(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, System.Reflection.PropertyInfo?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<TCollection, System.Reflection.PropertyInfo?> Have<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items, System.Type attributeType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> HaveAGetter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> HaveAGetter(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> HaveAGetter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> HaveAGetter(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveAGetter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> HaveASetter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> HaveASetter(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> HaveASetter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> HaveASetter(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveASetter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> HaveAnInitSetter(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> HaveAnInitSetter(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> HaveAnInitSetter(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> HaveAnInitSetter(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveAnInitSetter<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> Override(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Reflection.PropertyInfo?>?>> Override(this aweXpect.IAsyncEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> Override(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?>?>> Override(this aweXpect.IEnumerableItems<System.Reflection.PropertyInfo?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> Override<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Reflection.PropertyInfo?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> { }
    }
    public static class ThatProperty
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Reflection.PropertyInfo, System.Reflection.PropertyInfo?> DoesNotHave(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Reflection.PropertyInfo, System.Reflection.PropertyInfo?> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Reflection.PropertyInfo, System.Reflection.PropertyInfo?> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> DoesNotHaveASetter(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> DoesNotHaveAnInitSetter(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> DoesNotOverride(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Reflection.PropertyInfo, System.Reflection.PropertyInfo?> Has(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Reflection.PropertyInfo, System.Reflection.PropertyInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Reflection.PropertyInfo, System.Reflection.PropertyInfo?> Has<TAttribute>(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> HasAGetter(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> HasASetter(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> HasAnInitSetter(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsAbstract(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsAnExtensionProperty(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsAnIndexer(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotAbstract(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotAnExtensionProperty(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotAnIndexer(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotNullable(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotOfExactType(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotOfExactType<TProperty>(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotOfType(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotOfType<TProperty>(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotRequired(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotSealed(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotStatic(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNotVirtual(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsNullable(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.PropertyInfo> IsOfExactType(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.PropertyInfo> IsOfExactType<TProperty>(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.PropertyInfo> IsOfType(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject, System.Type propertyType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OfTypeResult<System.Reflection.PropertyInfo> IsOfType<TProperty>(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsReadOnly(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsReadWrite(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsReadable(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsRequired(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsSealed(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsStatic(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsVirtual(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsWritable(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> IsWriteOnly(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Reflection.PropertyInfo, aweXpect.Core.IThat<System.Reflection.PropertyInfo?>> Overrides(this aweXpect.Core.IThat<System.Reflection.PropertyInfo?> subject) { }
    }
    public static class ThatType
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersResult<System.Type, System.Type?> ContainsConstructors(this aweXpect.Core.IThat<System.Type?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Constructors, aweXpect.Reflection.Collections.Filtered.Constructors> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Type, System.Type?> ContainsEvents(this aweXpect.Core.IThat<System.Type?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Events, aweXpect.Reflection.Collections.Filtered.Events> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Type, System.Type?> ContainsFields(this aweXpect.Core.IThat<System.Type?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Fields, aweXpect.Reflection.Collections.Filtered.Fields> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Type, System.Type?> ContainsMethods(this aweXpect.Core.IThat<System.Type?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Methods, aweXpect.Reflection.Collections.Filtered.Methods> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Type, System.Type?> ContainsProperties(this aweXpect.Core.IThat<System.Type?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Properties, aweXpect.Reflection.Collections.Filtered.Properties> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Type, System.Type?> DependsOn(this aweXpect.Core.IThat<System.Type?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Type, System.Type?> DependsOn(this aweXpect.Core.IThat<System.Type?> subject, params string[] namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Type, System.Type?> DependsOn(this aweXpect.Core.IThat<System.Type?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Type, System.Type?> DependsOn<T>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyResult<System.Type, System.Type?> DependsOn(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Type, System.Type?> DependsOnlyOn(this aweXpect.Core.IThat<System.Type?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Type, System.Type?> DependsOnlyOn(this aweXpect.Core.IThat<System.Type?> subject, params string[] namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyOnlyOnResult<System.Type, System.Type?> DependsOnlyOn(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Type, System.Type?> DoesNotDependOn(this aweXpect.Core.IThat<System.Type?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Type, System.Type?> DoesNotDependOn(this aweXpect.Core.IThat<System.Type?> subject, params string[] namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Type, System.Type?> DoesNotDependOn(this aweXpect.Core.IThat<System.Type?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Type, System.Type?> DoesNotDependOn<T>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyResult<System.Type, System.Type?> DoesNotDependOn(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHave(this aweXpect.Core.IThat<System.Type?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Type?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHave<TAttribute>(this aweXpect.Core.IThat<System.Type?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> DoesNotHaveADefaultConstructor(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHaveExplicitConversionOperator(this aweXpect.Core.IThat<System.Type?> subject, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHaveExplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHaveImplicitConversionOperator(this aweXpect.Core.IThat<System.Type?> subject, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHaveImplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Type, aweXpect.Core.IThat<System.Type?>> DoesNotHaveNamespace(this aweXpect.Core.IThat<System.Type?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHaveOperator(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHaveOperator(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotHaveOperator<TOperand>(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotImplement(this aweXpect.Core.IThat<System.Type?> subject, System.Type interfaceType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotImplement<TInterface>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotInheritFrom(this aweXpect.Core.IThat<System.Type?> subject, System.Type baseType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> DoesNotInheritFrom<TBaseType>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Type, System.Type?> Has(this aweXpect.Core.IThat<System.Type?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Type, System.Type?> Has<TAttribute>(this aweXpect.Core.IThat<System.Type?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HasAttributeResult<System.Type, System.Type?> Has<TAttribute>(this aweXpect.Core.IThat<System.Type?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> HasADefaultConstructor(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Type, System.Type?> HasDependenciesOutside(this aweXpect.Core.IThat<System.Type?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Type, System.Type?> HasDependenciesOutside(this aweXpect.Core.IThat<System.Type?> subject, params string[] namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyOutsideResult<System.Type, System.Type?> HasDependenciesOutside(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> HasExplicitConversionOperator(this aweXpect.Core.IThat<System.Type?> subject, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> HasExplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> HasImplicitConversionOperator(this aweXpect.Core.IThat<System.Type?> subject, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> HasImplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Type, aweXpect.Core.IThat<System.Type?>> HasNamespace(this aweXpect.Core.IThat<System.Type?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> HasOperator(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> HasOperator(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> HasOperator<TOperand>(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> Implements(this aweXpect.Core.IThat<System.Type?> subject, System.Type interfaceType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> Implements<TInterface>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> InheritsFrom(this aweXpect.Core.IThat<System.Type?> subject, System.Type baseType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Type, System.Type?> InheritsFrom<TBaseType>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAClass(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsADelegate(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsARecord(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsARecordStruct(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsARefStruct(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAStruct(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAbstract(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAnAttribute(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAnEnum(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAnException(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAnInterface(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAssignableFrom(this aweXpect.Core.IThat<System.Type?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAssignableFrom<TType>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAssignableTo(this aweXpect.Core.IThat<System.Type?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsAssignableTo<TType>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Type, System.Type?> IsGeneric(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsImmutable(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsInstantiable(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNested(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAClass(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotADelegate(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotARecord(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotARecordStruct(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotARefStruct(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAStruct(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAbstract(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAnAttribute(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAnEnum(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAnException(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAnInterface(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAssignableFrom(this aweXpect.Core.IThat<System.Type?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAssignableFrom<TType>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAssignableTo(this aweXpect.Core.IThat<System.Type?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotAssignableTo<TType>(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotGeneric(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotImmutable(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotInstantiable(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotNested(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotReadOnly(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotSealed(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotStatic(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsNotWithinNamespace(this aweXpect.Core.IThat<System.Type?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OnlyUsedByResult<aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>>> IsOnlyUsedBy(this aweXpect.Core.IThat<System.Type?> subject, aweXpect.Reflection.Collections.Filtered.Types users, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsReadOnly(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsSealed(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsStatic(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Type, aweXpect.Core.IThat<System.Type?>> IsWithinNamespace(this aweXpect.Core.IThat<System.Type?> subject, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Type, System.Type?> OnlyHasNonNullableMembers(this aweXpect.Core.IThat<System.Type?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Type, System.Type?> OnlyHasNullableMembers(this aweXpect.Core.IThat<System.Type?> subject) { }
    }
    public static class ThatTypes
    {
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAbstract(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAbstract(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreAbstract<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAssignableFrom(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type type) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAssignableFrom(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAssignableFrom<TType>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAssignableFrom<TType>(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAssignableFrom(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type type) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAssignableFrom(this aweXpect.IEnumerableItems<System.Type?> items, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAssignableFrom<TType>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAssignableFrom<TType>(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreAssignableFrom<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Type type) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAssignableTo(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type type) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAssignableTo(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAssignableTo<TType>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAssignableTo<TType>(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAssignableTo(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type type) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAssignableTo(this aweXpect.IEnumerableItems<System.Type?> items, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAssignableTo<TType>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAssignableTo<TType>(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreAssignableTo<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Type type) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAttributes(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreAttributes(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAttributes(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreAttributes(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreAttributes<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreClasses(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreClasses(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreClasses(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreClasses(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreClasses<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreDelegates(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreDelegates(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreDelegates(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreDelegates(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreDelegates<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreEnums(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreEnums(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreEnums(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreEnums(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreEnums<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreExceptions(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreExceptions(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreExceptions(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreExceptions(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreExceptions<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> AreGeneric(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> AreGeneric(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> AreGeneric(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> AreGeneric(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Reflection.Results.GenericArgumentCollectionResult<TCollection, TCollection> AreGeneric<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreImmutable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreImmutable(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreImmutable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreImmutable(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreImmutable<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreInstantiable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreInstantiable(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreInstantiable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreInstantiable(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreInstantiable<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreInterfaces(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreInterfaces(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreInterfaces(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreInterfaces(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreInterfaces<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNested(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNested(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNested(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNested(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreNested<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotAbstract(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotAssignableFrom(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotAssignableFrom<TType>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotAssignableFrom(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotAssignableFrom<TType>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotAssignableTo(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotAssignableTo<TType>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotAssignableTo(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotAssignableTo<TType>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotAttributes(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotAttributes(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotClasses(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotClasses(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotDelegates(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotDelegates(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotEnums(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotEnums(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotExceptions(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotExceptions(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotGeneric(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotGeneric(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotImmutable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotImmutable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotInstantiable(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotInstantiable(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotInterfaces(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotInterfaces(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotNested(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotNested(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotRecordStructs(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotRecordStructs(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotRecords(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotRecords(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotRefStructs(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotRefStructs(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotSealed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotSealed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotStructs(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotStructs(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreNotWithinNamespace(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreNotWithinNamespace(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OnlyUsedByResult<aweXpect.Reflection.Results.OnlyUsedByItemsResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreOnlyUsedBy(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types users, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.OnlyUsedByResult<aweXpect.Reflection.Results.OnlyUsedByItemsResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreOnlyUsedBy(this aweXpect.IAsyncEnumerableItems<System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types users, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.OnlyUsedByResult<aweXpect.Reflection.Results.OnlyUsedByItemsResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?>> AreOnlyUsedBy(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types users, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.OnlyUsedByResult<aweXpect.Reflection.Results.OnlyUsedByItemsResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?>> AreOnlyUsedBy(this aweXpect.IEnumerableItems<System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types users, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.OnlyUsedByResult<aweXpect.Reflection.Results.OnlyUsedByItemsResult<TCollection, TCollection>> AreOnlyUsedBy<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types users, params aweXpect.Reflection.Collections.Filtered.Types[] additional) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreReadOnly(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreReadOnly(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreReadOnly(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreReadOnly<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreRecordStructs(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreRecordStructs(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreRecordStructs(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreRecordStructs(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreRecordStructs<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreRecords(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreRecords(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreRecords(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreRecords(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreRecords<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreRefStructs(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreRefStructs(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreRefStructs(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreRefStructs(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreRefStructs<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreSealed(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreSealed(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreSealed(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreSealed(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreSealed<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreStatic(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreStatic(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreStatic(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreStatic<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreStructs(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreStructs(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreStructs(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreStructs(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreStructs<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreWithinNamespace(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, string expected) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> AreWithinNamespace(this aweXpect.IAsyncEnumerableItems<System.Type?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreWithinNamespace(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, string expected) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> AreWithinNamespace(this aweXpect.IEnumerableItems<System.Type?> items, string expected) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> AreWithinNamespace<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainConstructors(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Constructors, aweXpect.Reflection.Collections.Filtered.Constructors> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainConstructors(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Constructors, aweXpect.Reflection.Collections.Filtered.Constructors> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainConstructors(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Constructors, aweXpect.Reflection.Collections.Filtered.Constructors> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainConstructors(this aweXpect.IEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Constructors, aweXpect.Reflection.Collections.Filtered.Constructors> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersResult<TCollection, TCollection> ContainConstructors<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Constructors, aweXpect.Reflection.Collections.Filtered.Constructors> filter) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainEvents(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Events, aweXpect.Reflection.Collections.Filtered.Events> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainEvents(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Events, aweXpect.Reflection.Collections.Filtered.Events> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainEvents(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Events, aweXpect.Reflection.Collections.Filtered.Events> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainEvents(this aweXpect.IEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Events, aweXpect.Reflection.Collections.Filtered.Events> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<TCollection, TCollection> ContainEvents<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Events, aweXpect.Reflection.Collections.Filtered.Events> filter) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainFields(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Fields, aweXpect.Reflection.Collections.Filtered.Fields> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainFields(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Fields, aweXpect.Reflection.Collections.Filtered.Fields> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainFields(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Fields, aweXpect.Reflection.Collections.Filtered.Fields> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainFields(this aweXpect.IEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Fields, aweXpect.Reflection.Collections.Filtered.Fields> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<TCollection, TCollection> ContainFields<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Fields, aweXpect.Reflection.Collections.Filtered.Fields> filter) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainMethods(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Methods, aweXpect.Reflection.Collections.Filtered.Methods> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainMethods(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Methods, aweXpect.Reflection.Collections.Filtered.Methods> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainMethods(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Methods, aweXpect.Reflection.Collections.Filtered.Methods> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainMethods(this aweXpect.IEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Methods, aweXpect.Reflection.Collections.Filtered.Methods> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<TCollection, TCollection> ContainMethods<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Methods, aweXpect.Reflection.Collections.Filtered.Methods> filter) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainProperties(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Properties, aweXpect.Reflection.Collections.Filtered.Properties> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> ContainProperties(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Properties, aweXpect.Reflection.Collections.Filtered.Properties> filter) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainProperties(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Func<aweXpect.Reflection.Collections.Filtered.Properties, aweXpect.Reflection.Collections.Filtered.Properties> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> ContainProperties(this aweXpect.IEnumerableItems<System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Properties, aweXpect.Reflection.Collections.Filtered.Properties> filter) { }
        public static aweXpect.Reflection.Results.TypeContainingMembersScopeResult<TCollection, TCollection> ContainProperties<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Func<aweXpect.Reflection.Collections.Filtered.Properties, aweXpect.Reflection.Collections.Filtered.Properties> filter) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, params string[] namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn(this aweXpect.IAsyncEnumerableItems<System.Type?> items, params string[] namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, params string[] namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn(this aweXpect.IEnumerableItems<System.Type?> items, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn(this aweXpect.IEnumerableItems<System.Type?> items, params string[] namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<TCollection, TCollection> DependOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Collections.Generic.IEnumerable<string> namespaces) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<TCollection, TCollection> DependOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, params string[] namespaces) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type type) { }
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn<T>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn<T>(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type type) { }
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn(this aweXpect.IEnumerableItems<System.Type?> items, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn<T>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn<T>(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Reflection.Results.TypeDependencyResult<TCollection, TCollection> DependOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Type type) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.TypeSetDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOn(this aweXpect.IAsyncEnumerableItems<System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.TypeSetDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOn(this aweXpect.IEnumerableItems<System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.TypeSetDependencyResult<TCollection, TCollection> DependOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, params string[] namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.IAsyncEnumerableItems<System.Type?> items, params string[] namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, params string[] namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.IEnumerableItems<System.Type?> items, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.IEnumerableItems<System.Type?> items, params string[] namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<TCollection, TCollection> DependOnlyOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Collections.Generic.IEnumerable<string> namespaces) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<TCollection, TCollection> DependOnlyOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, params string[] namespaces) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyOnlyOnResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.TypeSetDependencyOnlyOnResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.IAsyncEnumerableItems<System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyOnlyOnResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.TypeSetDependencyOnlyOnResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DependOnlyOn(this aweXpect.IEnumerableItems<System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.TypeSetDependencyOnlyOnResult<TCollection, TCollection> DependOnlyOn<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, params string[] namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, params string[] namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotDependOn<T>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type type) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotDependOn<T>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotDependOn(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHave(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHave<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> DoNotHaveADefaultConstructor(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> DoNotHaveADefaultConstructor(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHaveExplicitConversionOperator(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHaveExplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHaveExplicitConversionOperator(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHaveExplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHaveImplicitConversionOperator(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHaveImplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHaveImplicitConversionOperator(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHaveImplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> DoNotHaveNamespace(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> DoNotHaveNamespace(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, string unexpected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHaveOperator(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHaveOperator(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotHaveOperator<TOperand>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHaveOperator(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHaveOperator(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotHaveOperator<TOperand>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotImplement(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type interfaceType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotImplement<TInterface>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotImplement(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type interfaceType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotImplement<TInterface>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotInheritFrom(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type baseType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> DoNotInheritFrom<TBaseType>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotInheritFrom(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type baseType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> DoNotInheritFrom<TBaseType>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Type?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Type?> Have(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Type?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Type?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Type?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Type?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Type?> Have<TAttribute>(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Type?> Have(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type attributeType) { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Type?> Have(this aweXpect.IEnumerableItems<System.Type?> items, System.Type attributeType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Type?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) where TAttribute : System.Attribute { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Type?> Have<TAttribute>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Type?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Type?> items) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Type?> Have<TAttribute>(this aweXpect.IEnumerableItems<System.Type?> items, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Results.HaveAttributeResult<TCollection, System.Type?> Have<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Type attributeType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> HaveADefaultConstructor(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> HaveADefaultConstructor(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> HaveADefaultConstructor(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Results.AndOrResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> HaveADefaultConstructor(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Results.AndOrResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveADefaultConstructor<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, params string[] namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.IAsyncEnumerableItems<System.Type?> items, params string[] namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Collections.Generic.IEnumerable<string> namespaces) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, params string[] namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.IEnumerableItems<System.Type?> items, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.IEnumerableItems<System.Type?> items, params string[] namespaces) { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<TCollection, TCollection> HaveDependenciesOutside<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Collections.Generic.IEnumerable<string> namespaces) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        public static aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<TCollection, TCollection> HaveDependenciesOutside<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, params string[] namespaces) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyOutsideResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.TypeSetDependencyOutsideResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.IAsyncEnumerableItems<System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.TypeSetDependencyOutsideResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.TypeSetDependencyOutsideResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveDependenciesOutside(this aweXpect.IEnumerableItems<System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Results.TypeSetDependencyOutsideResult<TCollection, TCollection> HaveDependenciesOutside<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveExplicitConversionOperator(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type source, System.Type target) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveExplicitConversionOperator(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveExplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveExplicitConversionOperator<TSource, TTarget>(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveExplicitConversionOperator(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type source, System.Type target) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveExplicitConversionOperator(this aweXpect.IEnumerableItems<System.Type?> items, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveExplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveExplicitConversionOperator<TSource, TTarget>(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<TCollection, TCollection> HaveExplicitConversionOperator<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Type source, System.Type target) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveImplicitConversionOperator(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type source, System.Type target) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveImplicitConversionOperator(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveImplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveImplicitConversionOperator<TSource, TTarget>(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveImplicitConversionOperator(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type source, System.Type target) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveImplicitConversionOperator(this aweXpect.IEnumerableItems<System.Type?> items, System.Type source, System.Type target) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveImplicitConversionOperator<TSource, TTarget>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveImplicitConversionOperator<TSource, TTarget>(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<TCollection, TCollection> HaveImplicitConversionOperator<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Type source, System.Type target) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> HaveNamespace(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?>> HaveNamespace(this aweXpect.IAsyncEnumerableItems<System.Type?> items, string expected) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> HaveNamespace(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<System.Collections.Generic.IEnumerable<System.Type?>, aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?>> HaveNamespace(this aweXpect.IEnumerableItems<System.Type?> items, string expected) { }
        public static aweXpect.Results.StringEqualityTypeResult<TCollection, aweXpect.Core.IThat<TCollection>> HaveNamespace<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, string expected) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.DependencyCyclesResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>> HaveNoDependencyCycles(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.DependencyCyclesResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>> HaveNoDependencyCycles(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, string sliceRoot) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.DependencyCyclesResult<System.Collections.Generic.IEnumerable<System.Type?>> HaveNoDependencyCycles(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.DependencyCyclesResult<System.Collections.Generic.IEnumerable<System.Type?>> HaveNoDependencyCycles(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, string sliceRoot) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveOperator(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveOperator(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveOperator(this aweXpect.IAsyncEnumerableItems<System.Type?> items, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveOperator(this aweXpect.IAsyncEnumerableItems<System.Type?> items, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveOperator<TOperand>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> HaveOperator<TOperand>(this aweXpect.IAsyncEnumerableItems<System.Type?> items, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveOperator(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveOperator(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveOperator(this aweXpect.IEnumerableItems<System.Type?> items, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveOperator(this aweXpect.IEnumerableItems<System.Type?> items, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveOperator<TOperand>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> HaveOperator<TOperand>(this aweXpect.IEnumerableItems<System.Type?> items, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<TCollection, TCollection> HaveOperator<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, aweXpect.Reflection.Operator @operator) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<TCollection, TCollection> HaveOperator<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, aweXpect.Reflection.Operator @operator, System.Type operand) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> Implement(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type interfaceType) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> Implement(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Type interfaceType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> Implement<TInterface>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> Implement<TInterface>(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> Implement(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type interfaceType) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> Implement(this aweXpect.IEnumerableItems<System.Type?> items, System.Type interfaceType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> Implement<TInterface>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> Implement<TInterface>(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<TCollection, TCollection> Implement<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Type interfaceType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> InheritFrom(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject, System.Type baseType) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> InheritFrom(this aweXpect.IAsyncEnumerableItems<System.Type?> items, System.Type baseType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> InheritFrom<TBaseType>(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> InheritFrom<TBaseType>(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> InheritFrom(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject, System.Type baseType) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> InheritFrom(this aweXpect.IEnumerableItems<System.Type?> items, System.Type baseType) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> InheritFrom<TBaseType>(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> InheritFrom<TBaseType>(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Reflection.Results.InheritanceScopeResult<TCollection, TCollection> InheritFrom<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items, System.Type baseType) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> OnlyHaveNonNullableMembers(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> OnlyHaveNonNullableMembers(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> OnlyHaveNonNullableMembers(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> OnlyHaveNonNullableMembers(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Reflection.Results.MemberScopeResult<TCollection, TCollection> OnlyHaveNonNullableMembers<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> OnlyHaveNullableMembers(this aweXpect.Core.IThat<System.Collections.Generic.IAsyncEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Collections.Generic.IAsyncEnumerable<System.Type?>, System.Collections.Generic.IAsyncEnumerable<System.Type?>?> OnlyHaveNullableMembers(this aweXpect.IAsyncEnumerableItems<System.Type?> items) { }
        [aweXpect.Core.GuaranteesNotNull]
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> OnlyHaveNullableMembers(this aweXpect.Core.IThat<System.Collections.Generic.IEnumerable<System.Type?>?> subject) { }
        public static aweXpect.Reflection.Results.MemberScopeResult<System.Collections.Generic.IEnumerable<System.Type?>, System.Collections.Generic.IEnumerable<System.Type?>?> OnlyHaveNullableMembers(this aweXpect.IEnumerableItems<System.Type?> items) { }
        public static aweXpect.Reflection.Results.MemberScopeResult<TCollection, TCollection> OnlyHaveNullableMembers<TCollection>(this aweXpect.IStructEnumerableItems<TCollection, System.Type?> items) where TCollection : struct, System.Collections.Generic.IEnumerable<System.Type?> { }
    }
}
namespace aweXpect.Reflection
{
    [System.Flags]
    public enum AccessModifiers
    {
        Internal = 1,
        Protected = 2,
        Private = 4,
        Public = 8,
        ProtectedInternal = 16,
        PrivateProtected = 32,
        Any = 63,
    }
    public static class AssemblyFilters
    {
        public static aweXpect.Reflection.Collections.Filtered.Assemblies Except(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, System.Func<System.Reflection.Assembly, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies Which(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, System.Func<System.Reflection.Assembly, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies WhichAreNotStrongNamed(this aweXpect.Reflection.Collections.Filtered.Assemblies @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies WhichAreStrongNamed(this aweXpect.Reflection.Collections.Filtered.Assemblies @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies.StringEqualityResult WhichDependOn(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, string expected) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies.StringEqualityResult WhichDependOnlyOn(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, System.Collections.Generic.IEnumerable<string> expected) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies.StringEqualityResult WhichDependOnlyOn(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, params string[] expected) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies.StringEqualityResult WhichDoNotDependOn(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, string unexpected) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies.StringEqualityResult WhichDoNotTarget(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, string unexpected) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies.StringEqualityResult WhichTarget(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, string expected) { }
        public static aweXpect.Reflection.AssemblyFilters.AssembliesWith With(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, System.Type attributeType) { }
        public static aweXpect.Reflection.AssemblyFilters.AssembliesWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Assemblies @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.AssemblyFilters.AssembliesWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies.StringEqualityResult WithName(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, string expected) { }
        public static aweXpect.Reflection.AssemblyFilters.AssembliesWithVersion WithVersion(this aweXpect.Reflection.Collections.Filtered.Assemblies @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies WithVersion(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, System.Func<System.Version, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies Without(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, System.Type attributeType) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Assemblies @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies.StringEqualityResult WithoutName(this aweXpect.Reflection.Collections.Filtered.Assemblies @this, string unexpected) { }
        public class AssembliesWith : aweXpect.Reflection.Collections.Filtered.Assemblies
        {
            public aweXpect.Reflection.AssemblyFilters.AssembliesWith OrWith(System.Type attributeType) { }
            public aweXpect.Reflection.AssemblyFilters.AssembliesWith OrWith<TAttribute>() where TAttribute : System.Attribute { }
            public aweXpect.Reflection.AssemblyFilters.AssembliesWith OrWith<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        }
        public class AssembliesWithVersion : aweXpect.Reflection.Collections.Filtered.Assemblies
        {
            public aweXpect.Reflection.AssemblyFilters.VersionComponentResult WithBuild { get; }
            public aweXpect.Reflection.AssemblyFilters.VersionComponentResult WithMajor { get; }
            public aweXpect.Reflection.AssemblyFilters.VersionComponentResult WithMinor { get; }
            public aweXpect.Reflection.AssemblyFilters.VersionComponentResult WithRevision { get; }
        }
        public sealed class VersionComponentResult : aweXpect.Results.IIntPropertyResult<aweXpect.Reflection.AssemblyFilters.AssembliesWithVersion>
        {
        }
    }
    [System.Flags]
    public enum CompilerGeneratedMembers
    {
        None = 0,
        Types = 1,
        Constructors = 2,
        Methods = 4,
        Properties = 8,
        Fields = 16,
        Events = 32,
        All = 63,
    }
    public static class ConstructorFilters
    {
        public static aweXpect.Reflection.Collections.Filtered.Constructors Except(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Func<System.Reflection.ConstructorInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors Which(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Func<System.Reflection.ConstructorInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAre(this aweXpect.Reflection.Collections.Filtered.Constructors @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreInternal(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreNot(this aweXpect.Reflection.Collections.Filtered.Constructors @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreNotInternal(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreNotObsolete(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreNotPrivate(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreNotPrivateProtected(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreNotProtected(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreNotProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreNotPublic(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreNotStatic(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreObsolete(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichArePrivate(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichArePrivateProtected(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreProtected(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichArePublic(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WhichAreStatic(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWith With(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type attributeType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithInParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithInParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithInParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithInParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithInParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithInParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithInParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithInParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithInParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithInParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WithNoParameters(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithOptionalParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithOptionalParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithOptionalParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithOptionalParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithOptionalParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithOptionalParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithOptionalParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithOptionalParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithOptionalParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithOptionalParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithOutParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithOutParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithOutParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithOutParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithOutParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithOutParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithOutParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithOutParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithOutParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithOutParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors WithParameterCount(this aweXpect.Reflection.Collections.Filtered.Constructors @this, int expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithParamsParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithParamsParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithParamsParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithParamsParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithParamsParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithParamsParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithParamsParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithParamsParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithParamsParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithParamsParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithRefParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithRefParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithRefParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithRefParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithRefParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithRefParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithRefParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithRefParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithRefParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithRefParameterExactly(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors Without(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type attributeType) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T> WithoutParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string unexpected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithoutParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType, string unexpected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<object?> WithoutParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, string unexpected) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithoutParameter<T>(this aweXpect.Reflection.Collections.Filtered.Constructors @this) { }
        public static aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<object?> WithoutParameter(this aweXpect.Reflection.Collections.Filtered.Constructors @this, System.Type parameterType) { }
        public class ConstructorsWith : aweXpect.Reflection.Collections.Filtered.Constructors
        {
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWith OrWith(System.Type attributeType) { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWith OrWith<TAttribute>() where TAttribute : System.Attribute { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWith OrWith<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        }
        public class ConstructorsWithNamedParameter<T> : aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T>, aweXpect.Core.ICopyOnOption<aweXpect.Options.CollectionIndexOptions, aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T>>, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.ConstructorFilters.ConstructorsWithNamedParameter<T>>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
        {
        }
        public class ConstructorsWithParameter<T> : aweXpect.Reflection.Collections.Filtered.Constructors, aweXpect.Core.ICopyOnOption<aweXpect.Options.CollectionIndexOptions, aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T>>, aweXpect.Core.IOptionsProvider<aweXpect.Options.CollectionIndexOptions>
        {
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> Matching(System.Func<System.Reflection.ParameterInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithDefaultValue() { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithDefaultValue<TValue>(TValue expected) where TValue : T { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithInModifier() { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithOptionalModifier() { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithOutModifier() { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithParamsModifier() { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithRefModifier() { }
            public aweXpect.Reflection.ConstructorFilters.ConstructorsWithParameter<T> WithoutDefaultValue() { }
        }
    }
    public static class EventFilters
    {
        public static aweXpect.Reflection.Collections.Filtered.Events Except(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Func<System.Reflection.EventInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Events Which(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Func<System.Reflection.EventInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAre(this aweXpect.Reflection.Collections.Filtered.Events @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreAbstract(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreInternal(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNot(this aweXpect.Reflection.Collections.Filtered.Events @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotAbstract(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotInternal(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotNullable(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotObsolete(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotOfExactType(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Type handlerType) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotOfExactType<THandler>(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotOfType(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Type handlerType) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotOfType<THandler>(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotPrivate(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotPrivateProtected(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotProtected(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotPublic(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotSealed(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotStatic(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNotVirtual(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreNullable(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreObsolete(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.EventFilters.EventsOfType WhichAreOfExactType(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Type handlerType) { }
        public static aweXpect.Reflection.EventFilters.EventsOfType WhichAreOfExactType<THandler>(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.EventFilters.EventsOfType WhichAreOfType(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Type handlerType) { }
        public static aweXpect.Reflection.EventFilters.EventsOfType WhichAreOfType<THandler>(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichArePrivate(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichArePrivateProtected(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreProtected(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichArePublic(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreSealed(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreStatic(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichAreVirtual(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichDoNotOverride(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Events WhichOverride(this aweXpect.Reflection.Collections.Filtered.Events @this) { }
        public static aweXpect.Reflection.EventFilters.EventsWith With(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Type attributeType) { }
        public static aweXpect.Reflection.EventFilters.EventsWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Events @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.EventFilters.EventsWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Events.StringEqualityResult WithName(this aweXpect.Reflection.Collections.Filtered.Events @this, string expected) { }
        public static aweXpect.Reflection.EventFilters.InheritanceScopeResult Without(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Type attributeType) { }
        public static aweXpect.Reflection.EventFilters.InheritanceScopeResult Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Events @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.EventFilters.InheritanceScopeResult Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Events @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Events.StringEqualityResult WithoutName(this aweXpect.Reflection.Collections.Filtered.Events @this, string unexpected) { }
        public class EventsOfType : aweXpect.Reflection.Collections.Filtered.Events
        {
            public aweXpect.Reflection.EventFilters.EventsOfType OrOfExactType(System.Type handlerType) { }
            public aweXpect.Reflection.EventFilters.EventsOfType OrOfExactType<THandler>() { }
            public aweXpect.Reflection.EventFilters.EventsOfType OrOfType(System.Type handlerType) { }
            public aweXpect.Reflection.EventFilters.EventsOfType OrOfType<THandler>() { }
        }
        public class EventsWith : aweXpect.Reflection.Collections.Filtered.Events
        {
            public aweXpect.Reflection.EventFilters.EventsWith Directly() { }
            public aweXpect.Reflection.EventFilters.EventsWith OrWith(System.Type attributeType) { }
            public aweXpect.Reflection.EventFilters.EventsWith OrWith<TAttribute>() where TAttribute : System.Attribute { }
            public aweXpect.Reflection.EventFilters.EventsWith OrWith<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        }
        public sealed class InheritanceScopeResult : aweXpect.Reflection.Collections.Filtered.Events
        {
            public aweXpect.Reflection.EventFilters.InheritanceScopeResult Directly() { }
        }
    }
    public static class FieldFilters
    {
        public static aweXpect.Reflection.Collections.Filtered.Fields Except(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Func<System.Reflection.FieldInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Fields Which(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Func<System.Reflection.FieldInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAre(this aweXpect.Reflection.Collections.Filtered.Fields @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreConstant(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreInternal(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNot(this aweXpect.Reflection.Collections.Filtered.Fields @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotConstant(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotInternal(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotNullable(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotObsolete(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotOfExactType(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Type fieldType) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotOfExactType<TField>(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotOfType(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Type fieldType) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotOfType<TField>(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotPrivate(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotPrivateProtected(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotProtected(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotPublic(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotReadOnly(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotRequired(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNotStatic(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreNullable(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreObsolete(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.FieldFilters.FieldsOfType WhichAreOfExactType(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Type fieldType) { }
        public static aweXpect.Reflection.FieldFilters.FieldsOfType WhichAreOfExactType<TField>(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.FieldFilters.FieldsOfType WhichAreOfType(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Type fieldType) { }
        public static aweXpect.Reflection.FieldFilters.FieldsOfType WhichAreOfType<TField>(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichArePrivate(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichArePrivateProtected(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreProtected(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichArePublic(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreReadOnly(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreRequired(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields WhichAreStatic(this aweXpect.Reflection.Collections.Filtered.Fields @this) { }
        public static aweXpect.Reflection.FieldFilters.FieldsWith With(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Type attributeType) { }
        public static aweXpect.Reflection.FieldFilters.FieldsWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Fields @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.FieldFilters.FieldsWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Fields.StringEqualityResult WithName(this aweXpect.Reflection.Collections.Filtered.Fields @this, string expected) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields Without(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Type attributeType) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Fields @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Fields Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Fields @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Fields.StringEqualityResult WithoutName(this aweXpect.Reflection.Collections.Filtered.Fields @this, string unexpected) { }
        public class FieldsOfType : aweXpect.Reflection.Collections.Filtered.Fields
        {
            public aweXpect.Reflection.FieldFilters.FieldsOfType OrOfExactType(System.Type fieldType) { }
            public aweXpect.Reflection.FieldFilters.FieldsOfType OrOfExactType<TField>() { }
            public aweXpect.Reflection.FieldFilters.FieldsOfType OrOfType(System.Type fieldType) { }
            public aweXpect.Reflection.FieldFilters.FieldsOfType OrOfType<TField>() { }
        }
        public class FieldsWith : aweXpect.Reflection.Collections.Filtered.Fields
        {
            public aweXpect.Reflection.FieldFilters.FieldsWith OrWith(System.Type attributeType) { }
            public aweXpect.Reflection.FieldFilters.FieldsWith OrWith<TAttribute>() where TAttribute : System.Attribute { }
            public aweXpect.Reflection.FieldFilters.FieldsWith OrWith<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        }
    }
    public static class In
    {
        public static aweXpect.Reflection.Collections.Filtered.Assemblies AllLoadedAssemblies() { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies Assemblies(System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> assemblies) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies Assemblies(params System.Reflection.Assembly?[] assemblies) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies AssemblyContaining(System.Type type) { }
        public static aweXpect.Reflection.Collections.Filtered.Assemblies AssemblyContaining<TType>() { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors Constructors(System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo?> constructors) { }
        public static aweXpect.Reflection.Collections.Filtered.Constructors Constructors(params System.Reflection.ConstructorInfo?[] constructors) { }
        public static aweXpect.Reflection.Collections.Filtered.Events Events(System.Collections.Generic.IEnumerable<System.Reflection.EventInfo?> events) { }
        public static aweXpect.Reflection.Collections.Filtered.Events Events(params System.Reflection.EventInfo?[] events) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields Fields(System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo?> fields) { }
        public static aweXpect.Reflection.Collections.Filtered.Fields Fields(params System.Reflection.FieldInfo?[] fields) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods Methods(System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo?> methods) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods Methods(params System.Reflection.MethodInfo?[] methods) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties Properties(System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo?> properties) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties Properties(params System.Reflection.PropertyInfo?[] properties) { }
        public static aweXpect.Reflection.Collections.Filtered.Types Type(System.Type type) { }
        public static aweXpect.Reflection.Collections.Filtered.Types Type<TType>() { }
        public static aweXpect.Reflection.Collections.Filtered.Types Types(System.Collections.Generic.IEnumerable<System.Type?> types) { }
        public static aweXpect.Reflection.Collections.Filtered.Types Types(params System.Type?[] types) { }
        public static aweXpect.Reflection.Collections.Filtered.Types Types<TType1, TType2, TType3>() { }
        public static aweXpect.Reflection.Collections.Filtered.Types Types<TType1, TType2>() { }
    }
    public static class MethodFilters
    {
        public static aweXpect.Reflection.Collections.Filtered.Methods Except(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Func<System.Reflection.MethodInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Methods Which(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Func<System.Reflection.MethodInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAre(this aweXpect.Reflection.Collections.Filtered.Methods @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreAbstract(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreAsync(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreExtensionMethods(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.GenericMethods WhichAreGeneric(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreInternal(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNot(this aweXpect.Reflection.Collections.Filtered.Methods @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotAbstract(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotAsync(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotExtensionMethods(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotGeneric(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotInternal(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotObsolete(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotOperators(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotOperators(this aweXpect.Reflection.Collections.Filtered.Methods @this, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotPrivate(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotPrivateProtected(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotProtected(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotPublic(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotSealed(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotStatic(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreNotVirtual(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreObsolete(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreOperators(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreOperators(this aweXpect.Reflection.Collections.Filtered.Methods @this, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichArePrivate(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichArePrivateProtected(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreProtected(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichArePublic(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreSealed(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreStatic(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichAreVirtual(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichDoNotOverride(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichDoNotReturn(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type returnType) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichDoNotReturn<TReturn>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichDoNotReturnExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type returnType) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichDoNotReturnExactly<TReturn>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichDoNotReturnVoid(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WhichOverride(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWhichReturn WhichReturn(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type returnType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWhichReturn WhichReturn<TReturn>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWhichReturn WhichReturnExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type returnType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWhichReturn WhichReturnExactly<TReturn>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWhichReturn WhichReturnVoid(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWith With(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type attributeType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Methods @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.MethodFilters.MethodsWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithInParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithInParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithInParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithInParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithInParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithInParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithInParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithInParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithInParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithInParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods.StringEqualityResult WithName(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WithNoParameters(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithOptionalParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithOptionalParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithOptionalParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithOptionalParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithOptionalParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithOptionalParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithOptionalParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithOptionalParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithOptionalParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithOptionalParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithOutParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithOutParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithOutParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithOutParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithOutParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithOutParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithOutParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithOutParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithOutParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithOutParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.Collections.Filtered.Methods WithParameterCount(this aweXpect.Reflection.Collections.Filtered.Methods @this, int expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithParamsParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithParamsParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithParamsParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithParamsParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithParamsParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithParamsParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithParamsParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithParamsParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithParamsParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithParamsParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithRefParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithRefParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithRefParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithRefParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithRefParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithRefParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithRefParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithRefParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string expected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithRefParameterExactly<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithRefParameterExactly(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public static aweXpect.Reflection.MethodFilters.InheritanceScopeResult Without(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type attributeType) { }
        public static aweXpect.Reflection.MethodFilters.InheritanceScopeResult Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Methods @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.MethodFilters.InheritanceScopeResult Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Methods.StringEqualityResult WithoutName(this aweXpect.Reflection.Collections.Filtered.Methods @this, string unexpected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T> WithoutParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this, string unexpected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithoutParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType, string unexpected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<object?> WithoutParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, string unexpected) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithoutParameter<T>(this aweXpect.Reflection.Collections.Filtered.Methods @this) { }
        public static aweXpect.Reflection.MethodFilters.MethodsWithParameter<object?> WithoutParameter(this aweXpect.Reflection.Collections.Filtered.Methods @this, System.Type parameterType) { }
        public class GenericMethods : aweXpect.Reflection.Collections.Filtered.Methods
        {
            public aweXpect.Reflection.MethodFilters.GenericMethodsWithArgument WithArgument<T>() { }
            public aweXpect.Reflection.MethodFilters.GenericMethodsWithNamedArgument WithArgument(string expected) { }
            public aweXpect.Reflection.MethodFilters.GenericMethodsWithNamedArgument WithArgument<T>(string expected) { }
            public aweXpect.Reflection.MethodFilters.GenericMethods WithArgumentCount(int expected) { }
        }
        public class GenericMethodsWithArgument : aweXpect.Reflection.MethodFilters.GenericMethods, aweXpect.Core.ICopyOnOption<aweXpect.Options.CollectionIndexOptions, aweXpect.Reflection.MethodFilters.GenericMethodsWithArgument>, aweXpect.Core.IOptionsProvider<aweXpect.Options.CollectionIndexOptions>
        {
        }
        public class GenericMethodsWithNamedArgument : aweXpect.Reflection.MethodFilters.GenericMethodsWithArgument, aweXpect.Core.ICopyOnOption<aweXpect.Options.CollectionIndexOptions, aweXpect.Reflection.MethodFilters.GenericMethodsWithNamedArgument>, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.MethodFilters.GenericMethodsWithNamedArgument>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
        {
        }
        public sealed class InheritanceScopeResult : aweXpect.Reflection.Collections.Filtered.Methods
        {
            public aweXpect.Reflection.MethodFilters.InheritanceScopeResult Directly() { }
        }
        public class MethodsWhichReturn : aweXpect.Reflection.Collections.Filtered.Methods
        {
            public aweXpect.Reflection.MethodFilters.MethodsWhichReturn OrReturn(System.Type returnType) { }
            public aweXpect.Reflection.MethodFilters.MethodsWhichReturn OrReturn<TReturn>() { }
            public aweXpect.Reflection.MethodFilters.MethodsWhichReturn OrReturnExactly(System.Type returnType) { }
            public aweXpect.Reflection.MethodFilters.MethodsWhichReturn OrReturnExactly<TReturn>() { }
        }
        public class MethodsWith : aweXpect.Reflection.Collections.Filtered.Methods
        {
            public aweXpect.Reflection.MethodFilters.MethodsWith Directly() { }
            public aweXpect.Reflection.MethodFilters.MethodsWith OrWith(System.Type attributeType) { }
            public aweXpect.Reflection.MethodFilters.MethodsWith OrWith<TAttribute>() where TAttribute : System.Attribute { }
            public aweXpect.Reflection.MethodFilters.MethodsWith OrWith<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        }
        public class MethodsWithNamedParameter<T> : aweXpect.Reflection.MethodFilters.MethodsWithParameter<T>, aweXpect.Core.ICopyOnOption<aweXpect.Options.CollectionIndexOptions, aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T>>, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.MethodFilters.MethodsWithNamedParameter<T>>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
        {
        }
        public class MethodsWithParameter<T> : aweXpect.Reflection.Collections.Filtered.Methods, aweXpect.Core.ICopyOnOption<aweXpect.Options.CollectionIndexOptions, aweXpect.Reflection.MethodFilters.MethodsWithParameter<T>>, aweXpect.Core.IOptionsProvider<aweXpect.Options.CollectionIndexOptions>
        {
            public aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> Matching(System.Func<System.Reflection.ParameterInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
            public aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithDefaultValue() { }
            public aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithDefaultValue<TValue>(TValue expected) where TValue : T { }
            public aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithInModifier() { }
            public aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithOptionalModifier() { }
            public aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithOutModifier() { }
            public aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithParamsModifier() { }
            public aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithRefModifier() { }
            public aweXpect.Reflection.MethodFilters.MethodsWithParameter<T> WithoutDefaultValue() { }
        }
    }
    public enum Operator
    {
        Implicit = 0,
        Explicit = 1,
        CheckedExplicit = 2,
        UnaryPlus = 3,
        UnaryNegation = 4,
        LogicalNot = 5,
        OnesComplement = 6,
        Increment = 7,
        Decrement = 8,
        True = 9,
        False = 10,
        Addition = 11,
        Subtraction = 12,
        Multiply = 13,
        Division = 14,
        Modulus = 15,
        BitwiseAnd = 16,
        BitwiseOr = 17,
        ExclusiveOr = 18,
        LeftShift = 19,
        RightShift = 20,
        UnsignedRightShift = 21,
        Equality = 22,
        Inequality = 23,
        LessThan = 24,
        GreaterThan = 25,
        LessThanOrEqual = 26,
        GreaterThanOrEqual = 27,
        CheckedAddition = 28,
        CheckedSubtraction = 29,
        CheckedMultiply = 30,
        CheckedDivision = 31,
        CheckedIncrement = 32,
        CheckedDecrement = 33,
        CheckedUnaryNegation = 34,
    }
    public static class PropertyFilters
    {
        public static aweXpect.Reflection.Collections.Filtered.Properties Except(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Func<System.Reflection.PropertyInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Properties Which(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Func<System.Reflection.PropertyInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAre(this aweXpect.Reflection.Collections.Filtered.Properties @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreAbstract(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreExtensionProperties(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreIndexers(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreInternal(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNot(this aweXpect.Reflection.Collections.Filtered.Properties @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotAbstract(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotExtensionProperties(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotIndexers(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotInternal(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotNullable(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotObsolete(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotOfExactType(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Type propertyType) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotOfExactType<TProperty>(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotOfType(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Type propertyType) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotOfType<TProperty>(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotPrivate(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotPrivateProtected(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotProtected(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotPublic(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotRequired(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotSealed(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotStatic(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNotVirtual(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreNullable(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreObsolete(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.PropertyFilters.PropertiesOfType WhichAreOfExactType(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Type propertyType) { }
        public static aweXpect.Reflection.PropertyFilters.PropertiesOfType WhichAreOfExactType<TProperty>(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.PropertyFilters.PropertiesOfType WhichAreOfType(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Type propertyType) { }
        public static aweXpect.Reflection.PropertyFilters.PropertiesOfType WhichAreOfType<TProperty>(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichArePrivate(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichArePrivateProtected(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreProtected(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichArePublic(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreReadOnly(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreReadWrite(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreReadable(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreRequired(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreSealed(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreStatic(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreVirtual(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreWritable(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichAreWriteOnly(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichDoNotHaveASetter(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichDoNotHaveAnInitSetter(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichDoNotOverride(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichHaveAGetter(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichHaveASetter(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichHaveAnInitSetter(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Properties WhichOverride(this aweXpect.Reflection.Collections.Filtered.Properties @this) { }
        public static aweXpect.Reflection.PropertyFilters.PropertiesWith With(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Type attributeType) { }
        public static aweXpect.Reflection.PropertyFilters.PropertiesWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Properties @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.PropertyFilters.PropertiesWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Properties.StringEqualityResult WithName(this aweXpect.Reflection.Collections.Filtered.Properties @this, string expected) { }
        public static aweXpect.Reflection.PropertyFilters.InheritanceScopeResult Without(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Type attributeType) { }
        public static aweXpect.Reflection.PropertyFilters.InheritanceScopeResult Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Properties @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.PropertyFilters.InheritanceScopeResult Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Properties @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Properties.StringEqualityResult WithoutName(this aweXpect.Reflection.Collections.Filtered.Properties @this, string unexpected) { }
        public sealed class InheritanceScopeResult : aweXpect.Reflection.Collections.Filtered.Properties
        {
            public aweXpect.Reflection.PropertyFilters.InheritanceScopeResult Directly() { }
        }
        public class PropertiesOfType : aweXpect.Reflection.Collections.Filtered.Properties
        {
            public aweXpect.Reflection.PropertyFilters.PropertiesOfType OrOfExactType(System.Type propertyType) { }
            public aweXpect.Reflection.PropertyFilters.PropertiesOfType OrOfExactType<TProperty>() { }
            public aweXpect.Reflection.PropertyFilters.PropertiesOfType OrOfType(System.Type propertyType) { }
            public aweXpect.Reflection.PropertyFilters.PropertiesOfType OrOfType<TProperty>() { }
        }
        public class PropertiesWith : aweXpect.Reflection.Collections.Filtered.Properties
        {
            public aweXpect.Reflection.PropertyFilters.PropertiesWith Directly() { }
            public aweXpect.Reflection.PropertyFilters.PropertiesWith OrWith(System.Type attributeType) { }
            public aweXpect.Reflection.PropertyFilters.PropertiesWith OrWith<TAttribute>() where TAttribute : System.Attribute { }
            public aweXpect.Reflection.PropertyFilters.PropertiesWith OrWith<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        }
    }
    public static class ReflectionCustomizationExtensions
    {
        public static aweXpect.Reflection.ReflectionCustomizationExtensions.ReflectionCustomization Reflection(this aweXpect.Customization.AwexpectCustomization awexpectCustomization) { }
        public class ReflectionCustomization
        {
            public aweXpect.Customization.ICustomizationValueSetter<System.Func<System.Type, System.Collections.Generic.IEnumerable<System.Type>>?> DependencyResolver { get; }
            public aweXpect.Customization.ICustomizationValueSetter<System.Collections.Generic.IReadOnlyList<string>> ExcludedAttributeTypes { get; }
            public aweXpect.Customization.ICustomizationValueSetter<aweXpect.Reflection.CompilerGeneratedMembers> IncludedCompilerGeneratedMembers { get; }
            public aweXpect.Customization.ICustomizationValueSetter<aweXpect.Reflection.SpecialNameMembers> IncludedSpecialNameMembers { get; }
        }
    }
    [System.Flags]
    public enum SpecialNameMembers
    {
        None = 0,
        Operators = 1,
        Accessors = 2,
        All = 3,
    }
    public static class TypeFilters
    {
        public static aweXpect.Reflection.Collections.Filtered.Types Except(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Func<System.Type, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Types Except<T>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types Which(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Func<System.Type, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAre(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreAbstract(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreAssignableFrom(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type type) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreAssignableFrom<TType>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreAssignableTo(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type type) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreAssignableTo<TType>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreAttributes(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreClasses(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreDelegates(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreEnums(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreExceptions(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.GenericTypes WhichAreGeneric(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreImmutable(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreInstantiable(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreInterfaces(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreInternal(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNested(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNot(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.AccessModifiers accessModifier) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotAbstract(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotAssignableFrom(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type type) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotAssignableFrom<TType>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotAssignableTo(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type type) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotAssignableTo<TType>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotAttributes(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotClasses(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotDelegates(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotEnums(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotExceptions(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotGeneric(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotImmutable(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotInstantiable(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotInterfaces(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotInternal(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotNested(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotObsolete(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotPrivate(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotPrivateProtected(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotProtected(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotPublic(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotReadOnly(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotRecordStructs(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotRecords(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotRefStructs(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotSealed(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotStatic(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotStructs(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreNotWithinNamespace(this aweXpect.Reflection.Collections.Filtered.Types @this, string unexpected) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreObsolete(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichArePrivate(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichArePrivateProtected(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreProtected(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreProtectedInternal(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichArePublic(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreReadOnly(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreRecordStructs(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreRecords(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreRefStructs(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreSealed(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreStatic(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreStructs(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichAreWithinNamespace(this aweXpect.Reflection.Collections.Filtered.Types @this, string expected) { }
        public static aweXpect.Reflection.TypeFilters.TypesContainingMembers WhichContainConstructors(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Func<aweXpect.Reflection.Collections.Filtered.Constructors, aweXpect.Reflection.Collections.Filtered.Constructors> filter) { }
        public static aweXpect.Reflection.TypeFilters.TypesContainingMembersScopeResult WhichContainEvents(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Func<aweXpect.Reflection.Collections.Filtered.Events, aweXpect.Reflection.Collections.Filtered.Events> filter) { }
        public static aweXpect.Reflection.TypeFilters.TypesContainingMembersScopeResult WhichContainFields(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Func<aweXpect.Reflection.Collections.Filtered.Fields, aweXpect.Reflection.Collections.Filtered.Fields> filter) { }
        public static aweXpect.Reflection.TypeFilters.TypesContainingMembersScopeResult WhichContainMethods(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Func<aweXpect.Reflection.Collections.Filtered.Methods, aweXpect.Reflection.Collections.Filtered.Methods> filter) { }
        public static aweXpect.Reflection.TypeFilters.TypesContainingMembersScopeResult WhichContainProperties(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Func<aweXpect.Reflection.Collections.Filtered.Properties, aweXpect.Reflection.Collections.Filtered.Properties> filter) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyFilterResult WhichDependOn(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyFilterResult WhichDependOn(this aweXpect.Reflection.Collections.Filtered.Types @this, params string[] namespaces) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.TypeDependencyFilterResult WhichDependOn(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type type) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.TypeDependencyFilterResult WhichDependOn<T>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.TypeSetDependencyFilterResult WhichDependOn(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOnlyOnFilterResult WhichDependOnlyOn(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOnlyOnFilterResult WhichDependOnlyOn(this aweXpect.Reflection.Collections.Filtered.Types @this, params string[] namespaces) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.TypeSetDependencyOnlyOnFilterResult WhichDependOnlyOn(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyFilterResult WhichDoNotDependOn(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyFilterResult WhichDoNotDependOn(this aweXpect.Reflection.Collections.Filtered.Types @this, params string[] namespaces) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.TypeDependencyFilterResult WhichDoNotDependOn(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type type) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.TypeDependencyFilterResult WhichDoNotDependOn<T>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.TypeSetDependencyFilterResult WhichDoNotDependOn(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichDoNotHaveADefaultConstructor(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotHaveExplicitConversionOperator(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type source, System.Type target) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotHaveExplicitConversionOperator<TSource, TTarget>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotHaveImplicitConversionOperator(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type source, System.Type target) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotHaveImplicitConversionOperator<TSource, TTarget>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotHaveOperator(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotHaveOperator(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotHaveOperator<TOperand>(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotImplement(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type interfaceType) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotImplement<TInterface>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotInheritFrom(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type baseType) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichDoNotInheritFrom<TBaseType>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types WhichHaveADefaultConstructor(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOutsideFilterResult WhichHaveDependenciesOutside(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Collections.Generic.IEnumerable<string> namespaces) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOutsideFilterResult WhichHaveDependenciesOutside(this aweXpect.Reflection.Collections.Filtered.Types @this, params string[] namespaces) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.TypeSetDependencyOutsideFilterResult WhichHaveDependenciesOutside(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Collections.Filtered.Types target, params aweXpect.Reflection.Collections.Filtered.Types[] additional) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichHaveExplicitConversionOperator(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type source, System.Type target) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichHaveExplicitConversionOperator<TSource, TTarget>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichHaveImplicitConversionOperator(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type source, System.Type target) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichHaveImplicitConversionOperator<TSource, TTarget>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichHaveOperator(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichHaveOperator(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Operator @operator, System.Type operand) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichHaveOperator<TOperand>(this aweXpect.Reflection.Collections.Filtered.Types @this, aweXpect.Reflection.Operator @operator) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichImplement(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type interfaceType) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichImplement<TInterface>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichInheritFrom(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type baseType) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult WhichInheritFrom<TBaseType>(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.MemberScopeResult WhichOnlyHaveNonNullableMembers(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.MemberScopeResult WhichOnlyHaveNullableMembers(this aweXpect.Reflection.Collections.Filtered.Types @this) { }
        public static aweXpect.Reflection.TypeFilters.TypesWith With(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type attributeType) { }
        public static aweXpect.Reflection.TypeFilters.TypesWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Types @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.TypeFilters.TypesWith With<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Types.StringEqualityResult WithName(this aweXpect.Reflection.Collections.Filtered.Types @this, string expected) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.StringEqualityResult WithNamespace(this aweXpect.Reflection.Collections.Filtered.Types @this, string expected) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult Without(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Type attributeType) { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Types @this) where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.TypeFilters.InheritanceScopeResult Without<TAttribute>(this aweXpect.Reflection.Collections.Filtered.Types @this, System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        public static aweXpect.Reflection.Collections.Filtered.Types.StringEqualityResult WithoutName(this aweXpect.Reflection.Collections.Filtered.Types @this, string unexpected) { }
        public static aweXpect.Reflection.Collections.Filtered.Types.StringEqualityResult WithoutNamespace(this aweXpect.Reflection.Collections.Filtered.Types @this, string unexpected) { }
        public class GenericTypes : aweXpect.Reflection.Collections.Filtered.Types
        {
            public aweXpect.Reflection.TypeFilters.GenericTypesWithArgument WithArgument<T>() { }
            public aweXpect.Reflection.TypeFilters.GenericTypesWithNamedArgument WithArgument(string expected) { }
            public aweXpect.Reflection.TypeFilters.GenericTypesWithNamedArgument WithArgument<T>(string expected) { }
            public aweXpect.Reflection.TypeFilters.GenericTypes WithArgumentCount(int expected) { }
        }
        public class GenericTypesWithArgument : aweXpect.Reflection.TypeFilters.GenericTypes, aweXpect.Core.ICopyOnOption<aweXpect.Options.CollectionIndexOptions, aweXpect.Reflection.TypeFilters.GenericTypesWithArgument>, aweXpect.Core.IOptionsProvider<aweXpect.Options.CollectionIndexOptions>
        {
        }
        public class GenericTypesWithNamedArgument : aweXpect.Reflection.TypeFilters.GenericTypesWithArgument, aweXpect.Core.ICopyOnOption<aweXpect.Options.CollectionIndexOptions, aweXpect.Reflection.TypeFilters.GenericTypesWithNamedArgument>, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.TypeFilters.GenericTypesWithNamedArgument>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
        {
        }
        public class InheritanceScopeResult : aweXpect.Reflection.Collections.Filtered.Types
        {
            public aweXpect.Reflection.TypeFilters.InheritanceScopeResult Directly() { }
        }
        public sealed class MemberScopeResult : aweXpect.Reflection.TypeFilters.InheritanceScopeResult
        {
            public aweXpect.Reflection.Collections.Filtered.Types IncludingObjectMembers() { }
        }
        public class TypesContainingMembers : aweXpect.Reflection.Collections.Filtered.Types, aweXpect.Core.ICopyOnOption<aweXpect.Options.Quantifier, aweXpect.Reflection.TypeFilters.TypesContainingMembers>, aweXpect.Core.IOptionsProvider<aweXpect.Options.Quantifier>
        {
        }
        public sealed class TypesContainingMembersScopeResult : aweXpect.Reflection.TypeFilters.TypesContainingMembers, aweXpect.Core.ICopyOnOption<aweXpect.Options.Quantifier, aweXpect.Reflection.TypeFilters.TypesContainingMembersScopeResult>
        {
            public aweXpect.Reflection.TypeFilters.TypesContainingMembers Directly() { }
            public aweXpect.Reflection.TypeFilters.TypesContainingMembers IncludingObjectMembers() { }
        }
        public class TypesWith : aweXpect.Reflection.Collections.Filtered.Types
        {
            public aweXpect.Reflection.TypeFilters.TypesWith Directly() { }
            public aweXpect.Reflection.TypeFilters.TypesWith OrWith(System.Type attributeType) { }
            public aweXpect.Reflection.TypeFilters.TypesWith OrWith<TAttribute>() where TAttribute : System.Attribute { }
            public aweXpect.Reflection.TypeFilters.TypesWith OrWith<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
        }
    }
    public static class Types
    {
        public static aweXpect.Reflection.Collections.Filtered.Types InAllLoadedAssemblies() { }
        public static aweXpect.Reflection.Collections.Filtered.Types InAssemblies(System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> assemblies) { }
        public static aweXpect.Reflection.Collections.Filtered.Types InAssemblies(params System.Reflection.Assembly?[] assemblies) { }
        public static aweXpect.Reflection.Collections.Filtered.Types InAssemblyContaining(System.Type type) { }
        public static aweXpect.Reflection.Collections.Filtered.Types InAssemblyContaining<TType>() { }
        public static aweXpect.Reflection.Collections.Filtered.Types.InNamespaceResult InNamespace(string @namespace) { }
    }
}
namespace aweXpect.Reflection.Collections
{
    public static class Filtered
    {
        public class Assemblies : aweXpect.Reflection.Collections.Filtered<System.Reflection.Assembly, aweXpect.Reflection.Collections.Filtered.Assemblies>, aweXpect.Core.IDescribableSubject, aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies, aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies<aweXpect.Reflection.Collections.ITypeAssemblies>, aweXpect.Reflection.Collections.ITypeAssemblies, aweXpect.Reflection.Collections.ITypeAssemblies.IPrivate, aweXpect.Reflection.Collections.ITypeAssemblies.IProtected
        {
            public aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies<aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies> Abstract { get; }
            public aweXpect.Reflection.Collections.ITypeAssemblies Generic { get; }
            public aweXpect.Reflection.Collections.ITypeAssemblies Internal { get; }
            public aweXpect.Reflection.Collections.ITypeAssemblies Nested { get; }
            public aweXpect.Reflection.Collections.ITypeAssemblies.IPrivate Private { get; }
            public aweXpect.Reflection.Collections.ITypeAssemblies.IProtected Protected { get; }
            public aweXpect.Reflection.Collections.ITypeAssemblies Public { get; }
            public aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies<aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies> Sealed { get; }
            public aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies<aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies> Static { get; }
            public aweXpect.Reflection.Collections.Filtered.Types Attributes() { }
            public aweXpect.Reflection.Collections.Filtered.Types Classes() { }
            public aweXpect.Reflection.Collections.Filtered.Constructors Constructors() { }
            public aweXpect.Reflection.Collections.Filtered.Types Delegates() { }
            public aweXpect.Reflection.Collections.Filtered.Types Enums() { }
            public aweXpect.Reflection.Collections.Filtered.Events Events() { }
            public aweXpect.Reflection.Collections.Filtered.Types Exceptions() { }
            public aweXpect.Reflection.Collections.Filtered.Fields Fields() { }
            public string GetDescription() { }
            public aweXpect.Reflection.Collections.Filtered.Types Interfaces() { }
            public aweXpect.Reflection.Collections.Filtered.Methods Methods() { }
            public aweXpect.Reflection.Collections.Filtered.Properties Properties() { }
            public aweXpect.Reflection.Collections.Filtered.Types RecordStructs() { }
            public aweXpect.Reflection.Collections.Filtered.Types Records() { }
            public aweXpect.Reflection.Collections.Filtered.Types Structs() { }
            public aweXpect.Reflection.Collections.Filtered.Types Types() { }
            public class StringEqualityResult : aweXpect.Reflection.Collections.Filtered.Assemblies, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.Collections.Filtered.Assemblies.StringEqualityResult>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
            {
            }
        }
        public class Constructors : aweXpect.Reflection.Collections.Filtered<System.Reflection.ConstructorInfo, aweXpect.Reflection.Collections.Filtered.Constructors>, aweXpect.Core.IDescribableSubject
        {
            public aweXpect.Reflection.Collections.Filtered.Types DeclaringTypes() { }
            public string GetDescription() { }
        }
        public class Events : aweXpect.Reflection.Collections.Filtered<System.Reflection.EventInfo, aweXpect.Reflection.Collections.Filtered.Events>, aweXpect.Core.IDescribableSubject
        {
            public aweXpect.Reflection.Collections.Filtered.Types DeclaringTypes() { }
            public string GetDescription() { }
            public sealed class MemberScopeResult : aweXpect.Reflection.Collections.Filtered.Events
            {
                public aweXpect.Reflection.Collections.Filtered.Events.MemberScopeResult IncludingInherited() { }
                public aweXpect.Reflection.Collections.Filtered.Events.MemberScopeResult IncludingObjectMembers() { }
            }
            public class StringEqualityResult : aweXpect.Reflection.Collections.Filtered.Events, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.Collections.Filtered.Events.StringEqualityResult>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
            {
            }
        }
        public class Fields : aweXpect.Reflection.Collections.Filtered<System.Reflection.FieldInfo, aweXpect.Reflection.Collections.Filtered.Fields>, aweXpect.Core.IDescribableSubject
        {
            public aweXpect.Reflection.Collections.Filtered.Types DeclaringTypes() { }
            public string GetDescription() { }
            public sealed class MemberScopeResult : aweXpect.Reflection.Collections.Filtered.Fields
            {
                public aweXpect.Reflection.Collections.Filtered.Fields.MemberScopeResult IncludingInherited() { }
                public aweXpect.Reflection.Collections.Filtered.Fields.MemberScopeResult IncludingObjectMembers() { }
            }
            public class StringEqualityResult : aweXpect.Reflection.Collections.Filtered.Fields, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.Collections.Filtered.Fields.StringEqualityResult>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
            {
            }
        }
        public class Methods : aweXpect.Reflection.Collections.Filtered<System.Reflection.MethodInfo, aweXpect.Reflection.Collections.Filtered.Methods>, aweXpect.Core.IDescribableSubject
        {
            public aweXpect.Reflection.Collections.Filtered.Types DeclaringTypes() { }
            public string GetDescription() { }
            public sealed class MemberScopeResult : aweXpect.Reflection.Collections.Filtered.Methods
            {
                public aweXpect.Reflection.Collections.Filtered.Methods.MemberScopeResult IncludingInherited() { }
                public aweXpect.Reflection.Collections.Filtered.Methods.MemberScopeResult IncludingObjectMembers() { }
            }
            public class StringEqualityResult : aweXpect.Reflection.Collections.Filtered.Methods, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.Collections.Filtered.Methods.StringEqualityResult>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
            {
            }
        }
        public class Properties : aweXpect.Reflection.Collections.Filtered<System.Reflection.PropertyInfo, aweXpect.Reflection.Collections.Filtered.Properties>, aweXpect.Core.IDescribableSubject
        {
            public aweXpect.Reflection.Collections.Filtered.Types DeclaringTypes() { }
            public string GetDescription() { }
            public sealed class MemberScopeResult : aweXpect.Reflection.Collections.Filtered.Properties
            {
                public aweXpect.Reflection.Collections.Filtered.Properties.MemberScopeResult IncludingInherited() { }
                public aweXpect.Reflection.Collections.Filtered.Properties.MemberScopeResult IncludingObjectMembers() { }
            }
            public class StringEqualityResult : aweXpect.Reflection.Collections.Filtered.Properties, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.Collections.Filtered.Properties.StringEqualityResult>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
            {
            }
        }
        public class Types : aweXpect.Reflection.Collections.Filtered<System.Type, aweXpect.Reflection.Collections.Filtered.Types>, aweXpect.Core.IDescribableSubject, aweXpect.Reflection.Collections.ILimitedAbstractSealedMembers, aweXpect.Reflection.Collections.IMemberSelectors, aweXpect.Reflection.Collections.IMembers, aweXpect.Reflection.Collections.IMembers.IPrivate, aweXpect.Reflection.Collections.IMembers.IProtected
        {
            public aweXpect.Reflection.Collections.ILimitedAbstractSealedMembers Abstract { get; }
            public aweXpect.Reflection.Collections.IMembers Internal { get; }
            public aweXpect.Reflection.Collections.IMembers.IPrivate Private { get; }
            public aweXpect.Reflection.Collections.IMembers.IProtected Protected { get; }
            public aweXpect.Reflection.Collections.IMembers Public { get; }
            public aweXpect.Reflection.Collections.ILimitedAbstractSealedMembers Sealed { get; }
            public aweXpect.Reflection.Collections.IMemberSelectors Static { get; }
            public aweXpect.Reflection.Collections.Filtered.Assemblies Assemblies() { }
            public aweXpect.Reflection.Collections.Filtered.Types BaseTypes() { }
            public aweXpect.Reflection.Collections.Filtered.Constructors Constructors() { }
            public aweXpect.Reflection.Collections.Filtered.Events.MemberScopeResult Events() { }
            public aweXpect.Reflection.Collections.Filtered.Fields.MemberScopeResult Fields() { }
            public string GetDescription() { }
            public aweXpect.Reflection.Collections.Filtered.Types.ImplementedInterfacesResult ImplementedInterfaces() { }
            public aweXpect.Reflection.Collections.Filtered.Methods.MemberScopeResult Methods() { }
            public aweXpect.Reflection.Collections.Filtered.Types NestedTypes() { }
            public aweXpect.Reflection.Collections.Filtered.Properties.MemberScopeResult Properties() { }
            public sealed class ImplementedInterfacesResult : aweXpect.Reflection.Collections.Filtered.Types
            {
                public aweXpect.Reflection.Collections.Filtered.Types Directly() { }
            }
            public sealed class InNamespaceResult : aweXpect.Reflection.Collections.Filtered.Types
            {
                public aweXpect.Reflection.Collections.Filtered.Types InAllLoadedAssemblies() { }
                public aweXpect.Reflection.Collections.Filtered.Types InAssemblies(System.Collections.Generic.IEnumerable<System.Reflection.Assembly?> assemblies) { }
                public aweXpect.Reflection.Collections.Filtered.Types InAssemblies(params System.Reflection.Assembly?[] assemblies) { }
                public aweXpect.Reflection.Collections.Filtered.Types InAssemblyContaining(System.Type type) { }
                public aweXpect.Reflection.Collections.Filtered.Types InAssemblyContaining<TType>() { }
            }
            public sealed class NamespaceDependencyFilterResult : aweXpect.Reflection.Collections.Filtered.Types
            {
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyFilterResult ExcludingSubNamespaces() { }
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyFilterResult OrOn(System.Collections.Generic.IEnumerable<string> namespaces) { }
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyFilterResult OrOn(params string[] namespaces) { }
            }
            public sealed class NamespaceDependencyOnlyOnFilterResult : aweXpect.Reflection.Collections.Filtered.Types
            {
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOnlyOnFilterResult ExcludingOwnSubNamespaces() { }
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOnlyOnFilterResult ExcludingSubNamespaces() { }
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOnlyOnFilterResult OrOn(System.Collections.Generic.IEnumerable<string> namespaces) { }
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOnlyOnFilterResult OrOn(params string[] namespaces) { }
            }
            public sealed class NamespaceDependencyOutsideFilterResult : aweXpect.Reflection.Collections.Filtered.Types
            {
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOutsideFilterResult ExcludingOwnSubNamespaces() { }
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOutsideFilterResult ExcludingSubNamespaces() { }
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOutsideFilterResult OrOn(System.Collections.Generic.IEnumerable<string> namespaces) { }
                public aweXpect.Reflection.Collections.Filtered.Types.NamespaceDependencyOutsideFilterResult OrOn(params string[] namespaces) { }
            }
            public class StringEqualityResult : aweXpect.Reflection.Collections.Filtered.Types, aweXpect.Core.ICopyOnOption<aweXpect.Options.StringEqualityOptions, aweXpect.Reflection.Collections.Filtered.Types.StringEqualityResult>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
            {
            }
            public sealed class TypeDependencyFilterResult : aweXpect.Reflection.Collections.Filtered.Types
            {
                public aweXpect.Reflection.Collections.Filtered.Types.TypeDependencyFilterResult OrOn(System.Type type) { }
                public aweXpect.Reflection.Collections.Filtered.Types.TypeDependencyFilterResult OrOn<T>() { }
            }
            public sealed class TypeSetDependencyFilterResult : aweXpect.Reflection.Collections.Filtered.Types
            {
                public aweXpect.Reflection.Collections.Filtered.Types.TypeSetDependencyFilterResult OrOn(params aweXpect.Reflection.Collections.Filtered.Types[] targets) { }
            }
            public sealed class TypeSetDependencyOnlyOnFilterResult : aweXpect.Reflection.Collections.Filtered.Types
            {
                public aweXpect.Reflection.Collections.Filtered.Types.TypeSetDependencyOnlyOnFilterResult ExcludingOwnSubNamespaces() { }
                public aweXpect.Reflection.Collections.Filtered.Types.TypeSetDependencyOnlyOnFilterResult OrOn(params aweXpect.Reflection.Collections.Filtered.Types[] targets) { }
            }
            public sealed class TypeSetDependencyOutsideFilterResult : aweXpect.Reflection.Collections.Filtered.Types
            {
                public aweXpect.Reflection.Collections.Filtered.Types.TypeSetDependencyOutsideFilterResult ExcludingOwnSubNamespaces() { }
                public aweXpect.Reflection.Collections.Filtered.Types.TypeSetDependencyOutsideFilterResult OrOn(params aweXpect.Reflection.Collections.Filtered.Types[] targets) { }
            }
        }
    }
    public abstract class Filtered<T, TFiltered> : System.Collections.Generic.IAsyncEnumerable<T> where TFiltered : aweXpect.Reflection.Collections.Filtered<T, TFiltered>
    {
        public System.Collections.Generic.IAsyncEnumerator<T> GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) { }
        public TFiltered Which(aweXpect.Reflection.Collections.IFilter<T> filter) { }
    }
    public interface IFilter<in TEntity>
    {
        System.Threading.Tasks.ValueTask<bool> Applies(TEntity value, System.Threading.CancellationToken cancellationToken);
        string Describes(string text);
    }
    public interface ILimitedAbstractSealedMembers
    {
        aweXpect.Reflection.Collections.Filtered.Events.MemberScopeResult Events();
        aweXpect.Reflection.Collections.Filtered.Methods.MemberScopeResult Methods();
        aweXpect.Reflection.Collections.Filtered.Properties.MemberScopeResult Properties();
    }
    public interface ILimitedAbstractSealedTypeAssemblies
    {
        aweXpect.Reflection.Collections.Filtered.Types Classes();
        aweXpect.Reflection.Collections.Filtered.Events Events();
        aweXpect.Reflection.Collections.Filtered.Methods Methods();
        aweXpect.Reflection.Collections.Filtered.Properties Properties();
        aweXpect.Reflection.Collections.Filtered.Types Records();
        aweXpect.Reflection.Collections.Filtered.Types Types();
    }
    public interface ILimitedAbstractSealedTypeAssemblies<out TLimitedTypeAssemblies> : aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies where TLimitedTypeAssemblies : aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies
    {
        TLimitedTypeAssemblies Generic { get; }
        TLimitedTypeAssemblies Nested { get; }
    }
    public interface ILimitedStaticTypeAssemblies
    {
        aweXpect.Reflection.Collections.Filtered.Types Classes();
        aweXpect.Reflection.Collections.Filtered.Constructors Constructors();
        aweXpect.Reflection.Collections.Filtered.Events Events();
        aweXpect.Reflection.Collections.Filtered.Fields Fields();
        aweXpect.Reflection.Collections.Filtered.Methods Methods();
        aweXpect.Reflection.Collections.Filtered.Properties Properties();
        aweXpect.Reflection.Collections.Filtered.Types Types();
    }
    public interface ILimitedStaticTypeAssemblies<out TLimitedTypeAssemblies> : aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies where TLimitedTypeAssemblies : aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies
    {
        TLimitedTypeAssemblies Generic { get; }
        TLimitedTypeAssemblies Nested { get; }
    }
    public interface IMemberSelectors
    {
        aweXpect.Reflection.Collections.Filtered.Constructors Constructors();
        aweXpect.Reflection.Collections.Filtered.Events.MemberScopeResult Events();
        aweXpect.Reflection.Collections.Filtered.Fields.MemberScopeResult Fields();
        aweXpect.Reflection.Collections.Filtered.Methods.MemberScopeResult Methods();
        aweXpect.Reflection.Collections.Filtered.Properties.MemberScopeResult Properties();
    }
    public interface IMembers : aweXpect.Reflection.Collections.IMemberSelectors
    {
        aweXpect.Reflection.Collections.ILimitedAbstractSealedMembers Abstract { get; }
        aweXpect.Reflection.Collections.ILimitedAbstractSealedMembers Sealed { get; }
        aweXpect.Reflection.Collections.IMemberSelectors Static { get; }
        public interface IPrivate : aweXpect.Reflection.Collections.IMemberSelectors, aweXpect.Reflection.Collections.IMembers
        {
            aweXpect.Reflection.Collections.IMembers Protected { get; }
        }
        public interface IProtected : aweXpect.Reflection.Collections.IMemberSelectors, aweXpect.Reflection.Collections.IMembers
        {
            aweXpect.Reflection.Collections.IMembers Internal { get; }
        }
    }
    public interface ITypeAssemblies : aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies, aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies<aweXpect.Reflection.Collections.ITypeAssemblies>
    {
        aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies<aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies> Abstract { get; }
        aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies<aweXpect.Reflection.Collections.ILimitedAbstractSealedTypeAssemblies> Sealed { get; }
        aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies<aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies> Static { get; }
        aweXpect.Reflection.Collections.Filtered.Types Attributes();
        aweXpect.Reflection.Collections.Filtered.Types Delegates();
        aweXpect.Reflection.Collections.Filtered.Types Enums();
        aweXpect.Reflection.Collections.Filtered.Types Exceptions();
        aweXpect.Reflection.Collections.Filtered.Types Interfaces();
        aweXpect.Reflection.Collections.Filtered.Types RecordStructs();
        aweXpect.Reflection.Collections.Filtered.Types Records();
        aweXpect.Reflection.Collections.Filtered.Types Structs();
        public interface IPrivate : aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies, aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies<aweXpect.Reflection.Collections.ITypeAssemblies>, aweXpect.Reflection.Collections.ITypeAssemblies
        {
            aweXpect.Reflection.Collections.ITypeAssemblies Protected { get; }
        }
        public interface IProtected : aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies, aweXpect.Reflection.Collections.ILimitedStaticTypeAssemblies<aweXpect.Reflection.Collections.ITypeAssemblies>, aweXpect.Reflection.Collections.ITypeAssemblies
        {
            aweXpect.Reflection.Collections.ITypeAssemblies Internal { get; }
        }
    }
}
namespace aweXpect.Reflection.Results
{
    public sealed class DependencyCyclesResult<TType> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TType?>, aweXpect.Reflection.Results.DependencyCyclesResult<TType>>
    {
        public aweXpect.Reflection.Results.DependencyCyclesResult<TType> ExcludingSubNamespaces() { }
    }
    public sealed class GenericArgumentCollectionResult<TType, TValue> : aweXpect.Reflection.Results.GenericArgumentCollectionResult<TType, TValue, aweXpect.Reflection.Results.GenericArgumentCollectionResult<TType, TValue>>
    {
    }
    public class GenericArgumentCollectionResult<TType, TValue, TSelf> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, TSelf> where TSelf : aweXpect.Reflection.Results.GenericArgumentCollectionResult<TType, TValue, TSelf>
    {
        public aweXpect.Reflection.Results.GenericArgumentCollectionWithArgumentResult<TType, TValue> WithArgument<T>() { }
        public aweXpect.Reflection.Results.GenericArgumentCollectionWithNamedArgumentResult<TType, TValue> WithArgument(string expected) { }
        public aweXpect.Reflection.Results.GenericArgumentCollectionWithNamedArgumentResult<TType, TValue> WithArgument<T>(string expected) { }
        public TSelf WithArgumentCount(int expected) { }
    }
    public sealed class GenericArgumentCollectionWithArgumentResult<TType, TValue> : aweXpect.Reflection.Results.GenericArgumentCollectionWithArgumentResult<TType, TValue, aweXpect.Reflection.Results.GenericArgumentCollectionWithArgumentResult<TType, TValue>>
    {
    }
    public class GenericArgumentCollectionWithArgumentResult<TType, TValue, TSelf> : aweXpect.Reflection.Results.GenericArgumentCollectionResult<TType, TValue, TSelf>, aweXpect.Core.IOptionsProvider<aweXpect.Options.CollectionIndexOptions> where TSelf : aweXpect.Reflection.Results.GenericArgumentCollectionWithArgumentResult<TType, TValue, TSelf>
    {
    }
    public sealed class GenericArgumentCollectionWithNamedArgumentResult<TType, TValue> : aweXpect.Reflection.Results.GenericArgumentCollectionWithArgumentResult<TType, TValue, aweXpect.Reflection.Results.GenericArgumentCollectionWithNamedArgumentResult<TType, TValue>>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
    {
    }
    public sealed class HasAttributeResult<TType, TMember> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TMember>, aweXpect.Reflection.Results.HasAttributeResult<TType, TMember>>
    {
        public aweXpect.Reflection.Results.HasAttributeResult<TType, TMember> Directly() { }
        public aweXpect.Reflection.Results.HasAttributeResult<TType, TMember> OrHas(System.Type attributeType) { }
        public aweXpect.Reflection.Results.HasAttributeResult<TType, TMember> OrHas<TAttribute>() where TAttribute : System.Attribute { }
        public aweXpect.Reflection.Results.HasAttributeResult<TType, TMember> OrHas<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
    }
    public sealed class HasAttributeWithoutInheritResult<TType, TMember> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TMember>, aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<TType, TMember>>
    {
        public aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<TType, TMember> OrHas(System.Type attributeType) { }
        public aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<TType, TMember> OrHas<TAttribute>() where TAttribute : System.Attribute { }
        public aweXpect.Reflection.Results.HasAttributeWithoutInheritResult<TType, TMember> OrHas<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
    }
    public sealed class HaveAttributeResult<TType, TMember> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TType?>, aweXpect.Reflection.Results.HaveAttributeResult<TType, TMember>>
    {
        public aweXpect.Reflection.Results.HaveAttributeResult<TType, TMember> Directly() { }
        public aweXpect.Reflection.Results.HaveAttributeResult<TType, TMember> OrHave(System.Type attributeType) { }
        public aweXpect.Reflection.Results.HaveAttributeResult<TType, TMember> OrHave<TAttribute>() where TAttribute : System.Attribute { }
        public aweXpect.Reflection.Results.HaveAttributeResult<TType, TMember> OrHave<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
    }
    public sealed class HaveAttributeWithoutInheritResult<TType, TMember> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TType?>, aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<TType, TMember>>
    {
        public aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<TType, TMember> OrHave(System.Type attributeType) { }
        public aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<TType, TMember> OrHave<TAttribute>() where TAttribute : System.Attribute { }
        public aweXpect.Reflection.Results.HaveAttributeWithoutInheritResult<TType, TMember> OrHave<TAttribute>(System.Func<TAttribute, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") where TAttribute : System.Attribute { }
    }
    public class InheritanceScopeResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.InheritanceScopeResult<TType, TValue>>
    {
        public aweXpect.Reflection.Results.InheritanceScopeResult<TType, TValue> Directly() { }
    }
    public sealed class MemberScopeResult<TType, TValue> : aweXpect.Reflection.Results.InheritanceScopeResult<TType, TValue>
    {
        public aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>> IncludingObjectMembers() { }
    }
    public sealed class NamedParameterCollectionResult<TType, TValue, TParameter> : aweXpect.Reflection.Results.ParameterCollectionResult<TType, TValue, TParameter, aweXpect.Reflection.Results.NamedParameterCollectionResult<TType, TValue, TParameter>>, aweXpect.Core.IOptionsProvider<aweXpect.Options.StringEqualityOptions>, aweXpect.Results.IStringMatchTypeOptions, aweXpect.Results.IStringPatternMatchTypeOptions
    {
    }
    public sealed class NamespaceDependencyOnlyOnResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<TType, TValue>>
    {
        public aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<TType, TValue> ExcludingOwnSubNamespaces() { }
        public aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<TType, TValue> ExcludingSubNamespaces() { }
        public aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<TType, TValue> OrOn(System.Collections.Generic.IEnumerable<string> namespaces) { }
        public aweXpect.Reflection.Results.NamespaceDependencyOnlyOnResult<TType, TValue> OrOn(params string[] namespaces) { }
    }
    public sealed class NamespaceDependencyOutsideResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<TType, TValue>>
    {
        public aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<TType, TValue> ExcludingOwnSubNamespaces() { }
        public aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<TType, TValue> ExcludingSubNamespaces() { }
        public aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<TType, TValue> OrOn(System.Collections.Generic.IEnumerable<string> namespaces) { }
        public aweXpect.Reflection.Results.NamespaceDependencyOutsideResult<TType, TValue> OrOn(params string[] namespaces) { }
    }
    public sealed class NamespaceDependencyResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.NamespaceDependencyResult<TType, TValue>>
    {
        public aweXpect.Reflection.Results.NamespaceDependencyResult<TType, TValue> ExcludingSubNamespaces() { }
        public aweXpect.Reflection.Results.NamespaceDependencyResult<TType, TValue> OrOn(System.Collections.Generic.IEnumerable<string> namespaces) { }
        public aweXpect.Reflection.Results.NamespaceDependencyResult<TType, TValue> OrOn(params string[] namespaces) { }
    }
    public sealed class OfTypeResult<TType> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TType?>>
    {
        public aweXpect.Reflection.Results.OfTypeResult<TType> OrOfExactType(System.Type type) { }
        public aweXpect.Reflection.Results.OfTypeResult<TType> OrOfExactType<T>() { }
        public aweXpect.Reflection.Results.OfTypeResult<TType> OrOfType(System.Type type) { }
        public aweXpect.Reflection.Results.OfTypeResult<TType> OrOfType<T>() { }
    }
    public sealed class OnlyUsedByItemsResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.OnlyUsedByItemsResult<TType, TValue>>
    {
        public aweXpect.Reflection.Results.OnlyUsedByItemsResult<TType, TValue> OrByEachOther() { }
    }
    public sealed class OnlyUsedByResult<TResult>
    {
        public TResult SearchedIn(aweXpect.Reflection.Collections.Filtered.Types types) { }
    }
    public sealed class ParameterCollectionResult<TType, TValue, TParameter> : aweXpect.Reflection.Results.ParameterCollectionResult<TType, TValue, TParameter, aweXpect.Reflection.Results.ParameterCollectionResult<TType, TValue, TParameter>>
    {
    }
    public class ParameterCollectionResult<TType, TValue, TParameter, TSelf> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, TSelf>, aweXpect.Core.IOptionsProvider<aweXpect.Options.CollectionIndexOptions> where TSelf : aweXpect.Reflection.Results.ParameterCollectionResult<TType, TValue, TParameter, TSelf>
    {
        public TSelf Matching(System.Func<System.Reflection.ParameterInfo, bool> predicate, [System.Runtime.CompilerServices.CallerArgumentExpression("predicate")] string doNotPopulateThisValue = "") { }
        public TSelf WithDefaultValue() { }
        public TSelf WithDefaultValue<TDefault>(TDefault expected) where TDefault : TParameter { }
        public TSelf WithoutDefaultValue() { }
    }
    public sealed class ReturnResult<TType> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TType?>>
    {
        public aweXpect.Reflection.Results.ReturnResult<TType> OrReturn(System.Type returnType) { }
        public aweXpect.Reflection.Results.ReturnResult<TType> OrReturn<TReturn>() { }
        public aweXpect.Reflection.Results.ReturnResult<TType> OrReturnExactly(System.Type returnType) { }
        public aweXpect.Reflection.Results.ReturnResult<TType> OrReturnExactly<TReturn>() { }
    }
    public sealed class ReturnsResult<TType> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TType?>>
    {
        public aweXpect.Reflection.Results.ReturnsResult<TType> OrReturns(System.Type returnType) { }
        public aweXpect.Reflection.Results.ReturnsResult<TType> OrReturns<TReturn>() { }
        public aweXpect.Reflection.Results.ReturnsResult<TType> OrReturnsExactly(System.Type returnType) { }
        public aweXpect.Reflection.Results.ReturnsResult<TType> OrReturnsExactly<TReturn>() { }
    }
    public class TypeContainingMembersResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.TypeContainingMembersResult<TType, TValue>>, aweXpect.Core.IOptionsProvider<aweXpect.Options.Quantifier>
    {
    }
    public sealed class TypeContainingMembersScopeResult<TType, TValue> : aweXpect.Reflection.Results.TypeContainingMembersResult<TType, TValue>
    {
        public aweXpect.Reflection.Results.TypeContainingMembersResult<TType, TValue> Directly() { }
        public aweXpect.Reflection.Results.TypeContainingMembersResult<TType, TValue> IncludingObjectMembers() { }
    }
    public sealed class TypeDependencyResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.TypeDependencyResult<TType, TValue>>
    {
        public aweXpect.Reflection.Results.TypeDependencyResult<TType, TValue> OrOn(System.Type type) { }
        public aweXpect.Reflection.Results.TypeDependencyResult<TType, TValue> OrOn<T>() { }
    }
    public sealed class TypeSetDependencyOnlyOnResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.TypeSetDependencyOnlyOnResult<TType, TValue>>
    {
        public aweXpect.Reflection.Results.TypeSetDependencyOnlyOnResult<TType, TValue> ExcludingOwnSubNamespaces() { }
        public aweXpect.Reflection.Results.TypeSetDependencyOnlyOnResult<TType, TValue> OrOn(params aweXpect.Reflection.Collections.Filtered.Types[] targets) { }
    }
    public sealed class TypeSetDependencyOutsideResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.TypeSetDependencyOutsideResult<TType, TValue>>
    {
        public aweXpect.Reflection.Results.TypeSetDependencyOutsideResult<TType, TValue> ExcludingOwnSubNamespaces() { }
        public aweXpect.Reflection.Results.TypeSetDependencyOutsideResult<TType, TValue> OrOn(params aweXpect.Reflection.Collections.Filtered.Types[] targets) { }
    }
    public sealed class TypeSetDependencyResult<TType, TValue> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TValue>, aweXpect.Reflection.Results.TypeSetDependencyResult<TType, TValue>>
    {
        public aweXpect.Reflection.Results.TypeSetDependencyResult<TType, TValue> OrOn(params aweXpect.Reflection.Collections.Filtered.Types[] targets) { }
    }
    public sealed class VersionComponentResult<TType> : aweXpect.Results.IIntPropertyResult<aweXpect.Reflection.Results.VersionResult<TType>>
    {
    }
    public sealed class VersionResult<TType> : aweXpect.Results.AndOrResult<TType, aweXpect.Core.IThat<TType?>>
    {
        public aweXpect.Reflection.Results.VersionComponentResult<TType> WithBuild { get; }
        public aweXpect.Reflection.Results.VersionComponentResult<TType> WithMajor { get; }
        public aweXpect.Reflection.Results.VersionComponentResult<TType> WithMinor { get; }
        public aweXpect.Reflection.Results.VersionComponentResult<TType> WithRevision { get; }
    }
}

