// Offline test runner: discovers [Test]/[TestCase] methods via reflection and runs them.
// Usage: dotnet run --project Tools/LogicTests [-- filterSubstring]
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace NostaljiKapisi.Tools.LogicTests
{
    public static class Runner
    {
        public static int Main(string[] args)
        {
            string filter = args.Length > 0 ? args[0] : null;
            int passed = 0, failed = 0;

            var fixtures = typeof(Runner).Assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.Namespace != null && t.Namespace.StartsWith("NostaljiKapisi.Tests"))
                .OrderBy(t => t.FullName);

            foreach (var type in fixtures)
            {
                var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance);
                var setUp = methods.FirstOrDefault(m => m.GetCustomAttribute<SetUpAttribute>() != null);

                foreach (var method in methods.OrderBy(m => m.Name))
                {
                    var cases = method.GetCustomAttributes<TestCaseAttribute>().Select(c => c.Arguments).ToList();
                    if (method.GetCustomAttribute<TestAttribute>() != null) cases.Add(Array.Empty<object>());
                    if (cases.Count == 0) continue;

                    foreach (var arguments in cases)
                    {
                        string name = type.Name + "." + method.Name +
                                      (arguments.Length > 0 ? "(" + string.Join(", ", arguments) + ")" : "");
                        if (filter != null && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;

                        try
                        {
                            object instance = Activator.CreateInstance(type);
                            setUp?.Invoke(instance, null);
                            method.Invoke(instance, ConvertArgs(method, arguments));
                            passed++;
                        }
                        catch (TargetInvocationException tie)
                        {
                            failed++;
                            var inner = tie.InnerException ?? tie;
                            Console.WriteLine("FAIL  " + name);
                            Console.WriteLine("      " + inner.GetType().Name + ": " + inner.Message);
                            var frame = inner.StackTrace?.Split('\n').FirstOrDefault(l => l.Contains(" in "));
                            if (frame != null) Console.WriteLine("      " + frame.Trim());
                        }
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Passed: {passed}  Failed: {failed}");
            return failed == 0 && passed > 0 ? 0 : 1;
        }

        static object[] ConvertArgs(MethodInfo method, object[] args)
        {
            var ps = method.GetParameters();
            var result = new object[args.Length];
            for (int i = 0; i < args.Length; i++)
                result[i] = args[i] == null ? null : Convert.ChangeType(args[i], ps[i].ParameterType);
            return result;
        }
    }
}
