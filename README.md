# Expense Tracker API

REST API for tracking personal expenses. Built with ASP.NET Core 10 minimal API.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Running the project

```bash
cd ExpenseTracker.Api
dotnet run
```

The API starts on `http://localhost:5050` (or the port shown in the console).

Open the interactive docs (Scalar UI) in your browser:

```
http://localhost:5050/scalar/v1
```

## API Key authentication

Every request requires an `X-Api-Key` header.

The key is configured in `appsettings.json`:

```json
{
  "ApiKey": "expense-tracker-secret-key-2024"
}
```

### Using the key in requests

**curl:**
```bash
curl http://localhost:5050/expenses \
  -H "X-Api-Key: expense-tracker-secret-key-2024"
```

**Scalar UI (browser):**
1. Open `http://localhost:5050/scalar/v1`
2. Click **Authentication** in the top-right
3. Enter the key: `expense-tracker-secret-key-2024`
4. All requests will include the header automatically

(X-Api-Key: expense-tracker-secret-key-2024)

**To change the key** — edit the `ApiKey` value in `appsettings.json` and restart the server.

## Endpoints

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/expenses` | Get all expenses |
| `GET` | `/expenses/{id}` | Get expense by ID |
| `POST` | `/expenses` | Create expense |
| `PUT` | `/expenses/{id}` | Update expense |
| `DELETE` | `/expenses/{id}` | Delete expense |
| `GET` | `/expenses/category/{name}` | Filter by category |
| `GET` | `/expenses/range?from=&to=` | Filter by date range |
| `GET` | `/expenses/summary` | Totals grouped by category |

## Example: create an expense

```bash
curl -X POST http://localhost:5050/expenses \
  -H "X-Api-Key: expense-tracker-secret-key-2024" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Coffee",
    "amount": 5.50,
    "date": "2026-04-20",
    "category": "Food & Drinks"
  }'
```

## Storage

Data is stored **in-memory** — it resets on every restart.
