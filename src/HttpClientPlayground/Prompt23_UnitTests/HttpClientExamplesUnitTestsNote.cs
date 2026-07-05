namespace HttpClientPlayground.Prompt23_UnitTests;

public static class HttpClientExamplesUnitTestsNote
{
    public const string Note = """
The executable test project for these examples is in tests/HttpClientPlayground.Tests.

It covers GET deserialization, POST JSON serialization, expected HTTP method and URI,
not-found handling, server-error handling, invalid JSON, cancellation, safe logging,
and retry behavior.

The tests use fake HttpMessageHandler instances, deterministic JSON, async Task methods,
and no real public API calls.
""";
}
