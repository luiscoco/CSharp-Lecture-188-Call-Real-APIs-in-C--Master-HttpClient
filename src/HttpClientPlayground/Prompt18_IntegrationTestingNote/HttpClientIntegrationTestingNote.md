# HttpClient Integration Testing Note

Unit tests use a fake `HttpMessageHandler`, deterministic responses, no network dependency, and should be fast and reliable.

Integration tests call a real API or a test server. They verify real networking behavior, but they can be slower and less stable, so they should be separated from normal unit tests.

Do not make Udemy students depend on unstable public APIs for unit tests. Real APIs can change, rate-limit, or be unavailable. Use fake APIs for demos, not core unit tests.

For ASP.NET Core applications, `TestServer` can be useful when you want realistic HTTP behavior without leaving the test process.
