using Microsoft.VisualStudio.TestTools.UnitTesting;
using Serialize.Linq.Serializers;
using System;
using System.Linq.Expressions;

namespace Serialize.Linq.Tests.Issues
{
    public class Issue188and189shared
    {
        // public parameterless ctor for test engine
        public Issue188and189shared() { }

        private int _instanceField;
        private int PrivateMethod(int foo) => _instanceField = foo;
        protected int ProtectedMethod(int foo) => _instanceField = foo;
        internal int InternalMethod(int foo) => _instanceField = foo;
        protected internal int ProtectedInternalMethod(int foo) => _instanceField = foo;

        protected Expression<Func<int, int>> PrivateMethodExpression => (foo) => PrivateMethod(foo);
        protected Expression<Func<int, int>> ProtectedMethodExpression => (foo) => ProtectedMethod(foo);
        protected Expression<Func<int, int>> InternalMethodExpression => (foo) => InternalMethod(foo);
        protected Expression<Func<int, int>> ProtectedInternalMethodExpression => (foo) => ProtectedInternalMethod(foo);

        private static int _staticField;
        private static int PrivateStaticMethod(int foo) => _staticField = foo;
        protected static int ProtectedStaticMethod(int foo) => _staticField = foo;
        internal static int InternalStaticMethod(int foo) => _staticField = foo;
        protected internal static int ProtectedInternalStaticMethod(int foo) => _staticField = foo;

        protected Expression<Func<int, int>> PrivateStaticMethodExpression => (foo) => PrivateStaticMethod(foo);
        protected Expression<Func<int, int>> ProtectedStaticMethodExpression => (foo) => ProtectedStaticMethod(foo);
        protected Expression<Func<int, int>> InternalStaticMethodExpression => (foo) => InternalStaticMethod(foo);
        protected Expression<Func<int, int>> ProtectedInternalStaticMethodExpression => (foo) => ProtectedInternalStaticMethod(foo);

        private int _ctorTestField;
        // extra paremeters just to differentiate ctor signatures
        private Issue188and189shared(int foo, int foo2) { _ctorTestField = foo; }
        protected Issue188and189shared(int foo, int foo2, int foo3) { _ctorTestField = foo; }
        internal Issue188and189shared(int foo, int foo2, int foo3, int foo4) { _ctorTestField = foo; }
        protected internal Issue188and189shared(int foo, int foo2, int foo3, int foo4, int foo5) { _ctorTestField = foo; }

        protected Expression<Func<int, int>> PrivateCtorExpression => (foo) => new Issue188and189shared(foo, foo)._ctorTestField;
        protected Expression<Func<int, int>> ProtectedCtorExpression => (foo) => new Issue188and189shared(foo, foo, foo)._ctorTestField;
        protected Expression<Func<int, int>> InternalCtorExpression => (foo) => new Issue188and189shared(foo, foo, foo, foo)._ctorTestField;
        protected Expression<Func<int, int>> ProtectedInternalCtorExpression => (foo) => new Issue188and189shared(foo, foo, foo, foo, foo)._ctorTestField;

        private string Serialize(Expression<Func<int, int>> expression, bool privateAccess)
        {
            var serializer = new ExpressionSerializer(new JsonSerializer()
            {
                AutoAddKnownTypesAsListTypes = true,
                AutoDiscoverKnownTypes = true,
            });

            serializer.AddKnownType(typeof(Issue188));
            serializer.AddKnownType(typeof(Issue189));

            var settings = new Factories.FactorySettings()
            {
                AllowPrivateConstructorAccess = privateAccess,
                AllowPrivateMethodAccess = privateAccess,
                AllowPrivatePropertyAccess = privateAccess,
                AllowPrivateFieldAccess = privateAccess,
            };

            var txt = serializer.SerializeText(expression, settings);

            return txt;
        }

        private Expression<Func<int, int>> Deserialize(string txt, bool privateAccess)
        {
            var serializer = new ExpressionSerializer(new JsonSerializer()
            {
                AutoAddKnownTypesAsListTypes = true,
                AutoDiscoverKnownTypes = true,
            });

            serializer.AddKnownType(typeof(Issue188));
            serializer.AddKnownType(typeof(Issue189));

            var context = new ExpressionContext()
            {
                AllowPrivateConstructorAccess = privateAccess,
                AllowPrivateMethodAccess = privateAccess,
                AllowPrivatePropertyAccess = privateAccess,
                AllowPrivateFieldAccess = privateAccess,
            };

            var expr = (Expression<Func<int, int>>)serializer.DeserializeText(txt, context);

            return expr;
        }

        protected void NoSerializeAccess(Expression<Func<int, int>> expression)
        {
            // Issue 188 - match serialization check againt deserialization
            Assert.Throws<Exception>(() => Serialize(expression, privateAccess: false));

            var txt = Serialize(expression, privateAccess: true);

            // Issue 188 - match serialization check againt deserialization
            Assert.Throws<Exception>(() => Deserialize(txt, privateAccess: false));
        }

        protected void HasSerializeAccess(Expression<Func<int, int>> expression)
        {
            var txt = Serialize(expression, privateAccess: true);

            var actualExpresssion = Deserialize(txt, privateAccess: true);

            int expectedResult = 1234;
            var actualResult = actualExpresssion.Compile()(expectedResult);

            Assert.AreEqual(expectedResult, actualResult);
        }
    }
}
