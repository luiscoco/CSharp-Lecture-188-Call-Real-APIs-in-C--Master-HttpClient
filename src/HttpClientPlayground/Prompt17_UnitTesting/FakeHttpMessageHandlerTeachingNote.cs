namespace HttpClientPlayground.Prompt17_UnitTesting;

public static class FakeHttpMessageHandlerTeachingNote
{
    public const string Note = """
Unit tests for API clients should not call real public APIs.

A fake HttpMessageHandler lets tests create an HttpClient that returns deterministic responses.
That keeps tests fast, reliable, and independent from network availability, rate limits, and API changes.

Integration tests can call a real API or a test server separately, but they should not be mixed into
normal unit test runs for beginner exercises.
""";
}
