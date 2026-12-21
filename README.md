# Food delivery checkout

## Run with Docker

From the repository root, run:

```sh
docker compose up --build -d --wait
```

Compose starts PostgreSQL and the API. Only the API is exposed on localhost.

PostgreSQL runs [init.sql](backend/FoodDelivery.Database/init.sql) automatically on a new volume. It creates the tables and seeds four dishes and a soft drink. To refresh prices on an existing volume while keeping saved orders, run

```sh
docker compose exec -T db psql -U food_delivery -v ON_ERROR_STOP=1 -f /docker-entrypoint-initdb.d/init.sql
```

Open [the menu](http://localhost:5163/menu), try the [sample requests](backend/FoodDelivery.Api/FoodDelivery.Api.http) or import [OpenAPI](http://localhost:5163/openapi/v1.json) into Postman.

## Checkout

Send the same JSON to `POST /quotes` for a preview or `POST /orders` to save. Follow the returned `Location` URL to read the receipt.

```json
{
  "distanceKm": 5,
  "deliveryType": "express",
  "items": [{ "itemId": 2, "quantity": 3 }]
}
```

- Use one line per menu item, 1–10 units each. Minimum subtotal is 50 DKK.
- Standard delivery costs 20 DKK for 1–5 km or 35 DKK for 6–10 km. Use whole kilometres.
- At 150 DKK the base fee is waived. Express adds 15 DKK and is available only within 5 km.
- The example costs 165 DKK. Changing the distance to 6 km returns HTTP 400 with code `express_unavailable`.

## Tests

Run the xUnit tests in a separate container. Moq replaces storage, so the API and database can stay stopped.

```sh
docker compose run --build --rm tests
```