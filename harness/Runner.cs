// Test runner that is compiled together with ONE generated solution (Solution.cs)
// and that problem's tests (Tests.cs). It runs every test in isolation, catches
// exceptions, enforces a per-test timeout, and prints a JSON summary that the
// Python side parses. Do not edit per problem - it is copied verbatim.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;

public static class __Runner
{
    static readonly List<Dictionary<string, object>> Results = new();
    const int TimeoutMs = 3000;

    public static void T(string name, Action test)
    {
        string error = null;
        bool ok = false;
        var thread = new Thread(() =>
        {
            try { test(); ok = true; }
            catch (Exception e)
            {
                var inner = e is System.Reflection.TargetInvocationException && e.InnerException != null ? e.InnerException : e;
                error = inner.GetType().Name + ": " + inner.Message;
            }
        }, 16 * 1024 * 1024);
        thread.IsBackground = true;
        thread.Start();
        if (!thread.Join(TimeoutMs)) { ok = false; error = "Timeout: test exceeded " + TimeoutMs + " ms"; }
        Results.Add(new Dictionary<string, object> { ["name"] = name, ["passed"] = ok, ["error"] = error });
    }

    public static int Main()
    {
        try { __Tests.Run(); }
        catch (Exception e) { Results.Add(new Dictionary<string, object> { ["name"] = "<setup>", ["passed"] = false, ["error"] = e.Message }); }
        Console.WriteLine("__RESULTS__" + JsonSerializer.Serialize(Results));
        Console.Out.Flush();
        Environment.Exit(0); // kill any still-running (timed-out) test threads
        return 0;
    }
}

/// <summary>Tiny assertion library used by the problem test cases.</summary>
public static class Check
{
    public static void Eq<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"expected <{Show(expected)}> but got <{Show(actual)}>");
    }

    public static void True(bool condition, string message = "condition was false")
    {
        if (!condition) throw new Exception(message);
    }

    public static void Near(double expected, double actual, double eps = 1e-4)
    {
        if (double.IsNaN(actual) || Math.Abs(expected - actual) > eps)
            throw new Exception($"expected ~{expected} but got {actual}");
    }

    public static void Seq<T>(IEnumerable<T> expected, IEnumerable<T> actual)
    {
        if (actual == null) throw new Exception("expected a sequence but got null");
        var e = expected.ToList(); var a = actual.ToList();
        if (!e.SequenceEqual(a))
            throw new Exception($"expected [{string.Join(", ", e.Select(x => Show(x)))}] but got [{string.Join(", ", a.Select(x => Show(x)))}]");
    }

    public static void Throws<TEx>(Action action) where TEx : Exception
    {
        try { action(); }
        catch (TEx) { return; }
        catch (Exception e) { throw new Exception($"expected {typeof(TEx).Name} but got {e.GetType().Name}"); }
        throw new Exception($"expected {typeof(TEx).Name} but nothing was thrown");
    }

    static string Show(object o) => o == null ? "null" : o is string s ? "\"" + s + "\"" : o.ToString();
}
