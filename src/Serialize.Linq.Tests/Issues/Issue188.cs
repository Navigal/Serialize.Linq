using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Serialize.Linq.Tests.Issues
{
    [TestClass]
    public class Issue188 : Issue188and189shared
    {
        // public parameterless ctor for test engine
        public Issue188() { }

        [TestMethod]
        public void NoAccess_PrivateMethod() => NoSerializeAccess(PrivateMethodExpression);

        [TestMethod]
        public void NoAccess_ProtectedMethod() => NoSerializeAccess(ProtectedMethodExpression);

        [TestMethod]
        public void NoAccess_InternalMethod() => NoSerializeAccess(InternalMethodExpression);

        [TestMethod]
        public void NoAccess_ProtectedInternalMethod() => NoSerializeAccess(ProtectedInternalMethodExpression);

        [TestMethod]
        public void NoAccess_PrivateStaticMethod() => NoSerializeAccess(PrivateStaticMethodExpression);

        [TestMethod]
        public void NoAccess_ProtectedStaticMethod() => NoSerializeAccess(ProtectedStaticMethodExpression);

        [TestMethod]
        public void NoAccess_InternalStaticMethod() => NoSerializeAccess(InternalStaticMethodExpression);

        [TestMethod]
        public void NoAccess_ProtectedInternalStaticMethod() => NoSerializeAccess(ProtectedInternalStaticMethodExpression);

        [TestMethod]
        public void NoAccess_PrivateCtor() => NoSerializeAccess(PrivateCtorExpression);

        [TestMethod]
        public void NoAccess_ProtectedCtor() => NoSerializeAccess(ProtectedCtorExpression);

        [TestMethod]
        public void NoAccess_InternalCtor() => NoSerializeAccess(InternalCtorExpression);

        [TestMethod]
        public void NoAccess_ProtectedInternalCtor() => NoSerializeAccess(ProtectedInternalCtorExpression);
    }
}
