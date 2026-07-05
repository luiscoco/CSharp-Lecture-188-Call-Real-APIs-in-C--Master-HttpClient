# HttpClient Practice

This solution contains lecture-ready HttpClient examples in separate folders under `src/HttpClientPlayground`.

## Run a demo

```powershell
dotnet run --project src\HttpClientPlayground.Runner -- 1
```

Replace `1` with another prompt number such as `4`, `7`, `10`, or `20`.

## Run the deterministic tests

```powershell
dotnet run --project tests\HttpClientPlayground.Tests
```

The tests use fake `HttpMessageHandler` instances and do not call real public APIs.

## Expected output

Live demos print status codes, task counts, task titles, or short JSON snippets from JSONPlaceholder. The exact task text can change if the public fake API changes.

The test runner prints each passing test and finishes with:

```text
All tests passed.
```
