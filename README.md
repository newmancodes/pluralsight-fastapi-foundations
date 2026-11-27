# FastAPI Foundations

Following the [FastAPI Foundations](https://app.pluralsight.com/ilx/video-courses/fastapi-fundamentals/course-overview) course from Pluralsight.

Sprinkling in some [Aspire](https://aspire.dev) to handle the dependencies needed.

## Run with Aspire

Install the Aspire CLI, .NET SDK, and [uv](https://docs.astral.sh/uv/). The API
requires Python 3.15 or later. Start the AppHost with:

```sh
aspire run --apphost apphost/apphost.cs
```

Open the `carsharing-api` endpoint from the Aspire dashboard; its interactive API
documentation is available at `/docs`.
