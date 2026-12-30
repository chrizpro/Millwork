# Requests and mocks

See your app's HTTP requests as they happen, and answer some of them yourself to find out how a screen behaves when the
server is slow, empty or down.

<Figure src="/snapshots/inspector-network-light.png" dark="/snapshots/inspector-network-dark.png"
        alt="The Network window listing four mocked requests with their status and duration" />

## Connect your client

The Inspector sees clients that use its handler. Create one store, and give it to both:

```csharp
var mocks = new InspectorHttpMocks();
builder.UseInspector(new InspectorOptions { HttpMocks = mocks });

var client = new HttpClient(mocks.CreateHandler());
```

If you already have a handler, wrap it: `mocks.CreateHandler(existingHandler)`. Requests without a mock go through to it.

The **Network** button appears in the toolbar once `HttpMocks` is set. **Requests** lists each request with its method,
address, status, outcome and duration, and updates pending ones when they finish.

## Answer a request yourself

Open **Network**, then **Mocks**, paste a list of rules and press **Apply rules**:

```json
[
  { "method": "GET", "url": "https://api.example.com/orders", "status": 200, "body": [] },
  { "method": "POST", "url": "https://api.example.com/orders", "status": 503,
    "body": { "message": "Try again later" } }
]
```

| Field | Meaning |
|---|---|
| `method` | The HTTP method. `GET` when left out |
| `url` | The full address with its query. End it with `*` to match everything that starts that way |
| `status` | The status code to answer with, from 200 to 599. `200` when left out |
| `body` | A JSON value, or plain text together with `contentType` |
| `contentType` | The type of a body that is not JSON |
| `headers` | Response headers, for example `{ "Retry-After": "5" }` |
| `delayMs` | How long to wait before answering, up to 60,000 |
| `timeout` | `true` makes the request fail as if it had timed out, after `delayMs` |
| `sequence` | A list of answers to give one after another. The last one repeats. The other settings go inside its steps |

An exact address wins over one with `*`, and a longer prefix wins over a shorter one. Rules with a mistake in them are
refused, and the ones you had stay in force. **Remove mocks** clears them.

## Useful situations

An empty list, to see the empty state:

```json
[{ "url": "https://api.example.com/orders", "status": 200, "body": [] }]
```

Two seconds of waiting, to see the loading state:

```json
[{ "url": "https://api.example.com/orders", "delayMs": 2000, "status": 200, "body": [] }]
```

A failure that recovers, to try the retry button:

```json
[{ "url": "https://api.example.com/orders",
   "sequence": [{ "status": 503 }, { "timeout": true, "delayMs": 250 }, { "status": 200, "body": [] }] }]
```

## Start with mocks

Rules can be set from code as well, before the first request:

```csharp
mocks.SetRules("""[{ "url": "https://api.example.com/orders", "status": 200, "body": [] }]""");
```

The [content states recipe](/recipes/content-states) shows how to build the screens these situations lead to.
