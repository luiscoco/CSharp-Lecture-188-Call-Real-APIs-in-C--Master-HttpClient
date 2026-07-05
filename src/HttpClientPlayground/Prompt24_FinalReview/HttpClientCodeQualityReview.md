# Final Review: HttpClient Code Quality

The examples explain `HttpClient` as the .NET type for sending HTTP requests and receiving HTTP responses. GET and POST examples are separated, use `async`/`await`, and pass `CancellationToken` through the HTTP APIs.

DTOs are strongly typed and model the JSONPlaceholder task contract. `System.Net.Http.Json` is used for simple JSON examples, while manual `HttpRequestMessage` and `HttpResponseMessage` are reserved for headers, status inspection, and streaming.

Base URLs are centralized through constants, typed clients, named clients, or options. Secrets are represented only as placeholders, and logging examples avoid token/header values.

Retries are intentionally limited to transient failures such as 408, 429, and 5xx. The retry example warns that idempotency matters and that production systems should use proper resilience tooling.

Unit tests should use fake handlers instead of real APIs. Public APIs are fine for lecture demos, but not for deterministic unit tests.

Plain English summary: a C# app calls an API by building an HTTP request, sending it with `HttpClient`, checking the HTTP response status, reading the response body, and converting JSON into typed C# objects when useful.
