// Minimal offline stand-in for NUnit.Framework so the exact same EditMode test files
// (Assets/Tests/EditMode) can run with plain `dotnet run` before Unity is installed.
// Inside Unity the real NUnit (Unity Test Framework) is used instead; this file lives
// outside Assets/ and is never compiled by Unity.
using System;
using System.Collections;

namespace NUnit.Framework
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class TestFixtureAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class TestAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class SetUpAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class TestCaseAttribute : Attribute
    {
        public object[] Arguments { get; }
        public TestCaseAttribute(params object[] arguments) { Arguments = arguments; }
    }

    public sealed class AssertionException : Exception
    {
        public AssertionException(string message) : base(message) { }
    }

    public static class Assert
    {
        static void FailWith(string what, string message)
        {
            throw new AssertionException(string.IsNullOrEmpty(message) ? what : what + " | " + message);
        }

        public static void Fail(string message = null) { FailWith("Assert.Fail", message); }

        public static void IsTrue(bool condition, string message = null)
        {
            if (!condition) FailWith("Expected: True", message);
        }

        public static void IsFalse(bool condition, string message = null)
        {
            if (condition) FailWith("Expected: False", message);
        }

        public static void IsNull(object value, string message = null)
        {
            if (value != null) FailWith("Expected: null but was " + value, message);
        }

        public static void IsNotNull(object value, string message = null)
        {
            if (value == null) FailWith("Expected: not null", message);
        }

        public static void AreEqual(object expected, object actual, string message = null)
        {
            if (!Equals(expected, actual))
                FailWith("Expected: " + Format(expected) + " but was: " + Format(actual), message);
        }

        public static void AreEqual(double expected, double actual, double delta, string message = null)
        {
            if (Math.Abs(expected - actual) > delta)
                FailWith("Expected: " + expected + " +/- " + delta + " but was: " + actual, message);
        }

        public static void AreNotEqual(object notExpected, object actual, string message = null)
        {
            if (Equals(notExpected, actual))
                FailWith("Expected not: " + Format(notExpected), message);
        }

        public static void Greater(double a, double b, string message = null)
        {
            if (!(a > b)) FailWith("Expected " + a + " > " + b, message);
        }

        public static void GreaterOrEqual(double a, double b, string message = null)
        {
            if (!(a >= b)) FailWith("Expected " + a + " >= " + b, message);
        }

        public static void Less(double a, double b, string message = null)
        {
            if (!(a < b)) FailWith("Expected " + a + " < " + b, message);
        }

        public static void LessOrEqual(double a, double b, string message = null)
        {
            if (!(a <= b)) FailWith("Expected " + a + " <= " + b, message);
        }

        public static T Throws<T>(TestDelegate code, string message = null) where T : Exception
        {
            try { code(); }
            catch (T ex) { return ex; }
            catch (Exception ex) { FailWith("Expected " + typeof(T).Name + " but got " + ex.GetType().Name, message); }
            FailWith("Expected " + typeof(T).Name + " but nothing was thrown", message);
            return null;
        }

        static string Format(object o)
        {
            if (o == null) return "null";
            if (o is string s) return "\"" + s + "\"";
            if (o is IEnumerable e)
            {
                var parts = new System.Collections.Generic.List<string>();
                foreach (var item in e) parts.Add(Format(item));
                return "[" + string.Join(", ", parts) + "]";
            }
            return o.ToString();
        }
    }

    public delegate void TestDelegate();
}
