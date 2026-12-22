using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serialize.Linq.Tests.Issues
{
    [TestClass]
    public class Issue189 : Issue188and189shared
    {
        // public parameterless ctor for test engine
        public Issue189() { }

        [TestMethod]
        public void HasAccessAccess_PrivateMethod() => HasSerializeAccess(PrivateMethodExpression);

        [TestMethod]
        public void HasAccessAccess_ProtectedMethod() => HasSerializeAccess(ProtectedMethodExpression);

        [TestMethod]
        public void HasAccessAccess_InternalMethod() => HasSerializeAccess(InternalMethodExpression);

        [TestMethod]
        public void HasAccessAccess_ProtectedInternalMethod() => HasSerializeAccess(ProtectedInternalMethodExpression);

        [TestMethod]
        public void HasAccessAccess_PrivateStaticMethod() => HasSerializeAccess(PrivateStaticMethodExpression);

        [TestMethod]
        public void HasAccessAccess_ProtectedStaticMethod() => HasSerializeAccess(ProtectedStaticMethodExpression);

        [TestMethod]
        public void HasAccessAccess_InternalStaticMethod() => HasSerializeAccess(InternalStaticMethodExpression);

        [TestMethod]
        public void HasAccessAccess_ProtectedInternalStaticMethod() => HasSerializeAccess(ProtectedInternalStaticMethodExpression);

        [TestMethod]
        public void HasAccessAccess_PrivateCtor() => HasSerializeAccess(PrivateCtorExpression);

        [TestMethod]
        public void HasAccessAccess_ProtectedCtor() => HasSerializeAccess(ProtectedCtorExpression);

        [TestMethod]
        public void HasAccessAccess_InternalCtor() => HasSerializeAccess(InternalCtorExpression);

        [TestMethod]
        public void HasAccessAccess_ProtectedInternalCtor() => HasSerializeAccess(ProtectedInternalCtorExpression);
    }
}
