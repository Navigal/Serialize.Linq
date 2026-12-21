using Microsoft.VisualStudio.TestTools.UnitTesting;
using Serialize.Linq.Serializers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Serialize.Linq.Tests.Issues
{
    [TestClass]
    public class Issue189
    {
        private int _instanceField;
        private int PrivateMethod(int foo) => _instanceField = foo;
        protected int ProtectedMethod(int foo) => _instanceField = foo;
        internal int InternalMethod(int foo) => _instanceField = foo;
        protected internal int ProtectedInternalMethod(int foo) => _instanceField = foo;

        private static int _staticField;
        private static int PrivateStaticMethod(int foo) => _staticField = foo;
        protected static int ProtectedStaticMethod(int foo) => _staticField = foo;
        internal static int InternalStaticMethod(int foo) => _staticField = foo;
        protected internal static int ProtectedInternalStaticMethod(int foo) => _staticField = foo;

        private int _ctorTestField;
        // extra paremeters just to differentiate ctor signatures
        private Issue189(int foo, int foo2) { _ctorTestField = foo; }
        protected Issue189(int foo, int foo2, int foo3) { _ctorTestField = foo; }
        internal Issue189(int foo, int foo2, int foo3, int foo4) { _ctorTestField = foo; }
        protected internal Issue189(int foo, int foo2, int foo3, int foo4, int foo5) { _ctorTestField = foo; }

        // public parameterless ctor for test engine
        public Issue189() { }

        protected void SetFieldValue(int foo)
        {
            _instanceField = foo;
            _staticField = foo;
        }

        protected Expression<Func<int, int>> PrivateCtorExpression => (foo) => new Issue189(foo, foo)._ctorTestField;
        protected Expression<Func<int, int>> ProtectedCtorExpression => (foo) => new Issue189(foo, foo, foo)._ctorTestField;
        protected Expression<Func<int, int>> InternalCtorExpression => (foo) => new Issue189(foo, foo, foo, foo)._ctorTestField;
        protected Expression<Func<int, int>> ProtectedInternalCtorExpression => (foo) => new Issue189(foo, foo, foo, foo, foo)._ctorTestField;

        [TestMethod]
        public void NoSerializeAccess()
        {
            var expression = PrivateCtorExpression;

            // Issue 188 - match serialization check againt deserialization
            Assert.Throws<Exception>(() => Serialize(expression, privateAccess: false));

            var txt = Serialize(expression, privateAccess: true);

            // Issue 188 - match serialization check againt deserialization
            Assert.Throws<Exception>(() => Deserialize(txt, privateAccess: false));

            var actualExpresssion = Deserialize(txt, privateAccess: true);

            int expectedResult = 1234;
            var actualResult = actualExpresssion.Compile()(expectedResult);

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestMethod]
        public void NoDeserializeAccess()
        {
            var expression = PrivateCtorExpression;


        }

        [TestMethod]
        public void CanAccess()
        {

        }

        string Serialize(Expression<Func<int, int>> expression, bool privateAccess)
        {
            var serializer = new ExpressionSerializer(new JsonSerializer()
            {
                AutoAddKnownTypesAsListTypes = true,
                AutoDiscoverKnownTypes = true,
            });

            var settings = new Factories.FactorySettings()
            {
                AllowPrivateConstructorAccess = privateAccess,
                AllowPrivateMethodAccess = privateAccess,
                AllowPrivatePropertyAccess = privateAccess,
            };

            var txt = serializer.SerializeText(expression, settings);

            return txt;
        }

        Expression<Func<int, int>> Deserialize(string txt, bool privateAccess)
        {
            var serializer = new ExpressionSerializer(new JsonSerializer()
            {
                AutoAddKnownTypesAsListTypes = true,
                AutoDiscoverKnownTypes = true,
            });

            var context = new ExpressionContext()
            {
                AllowPrivateConstructorAccess = privateAccess,
                AllowPrivateMethodAccess = privateAccess,
                AllowPrivatePropertyAccess = privateAccess,
            };

            var expr = (Expression<Func<int, int>>)serializer.DeserializeText(txt, context);

            return expr;
        }
    }
}
