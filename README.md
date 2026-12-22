# Food delivery checkout

## Run with Docker

With Docker running and ports 5173 and 5163 free, run this from the repository root.

```sh
docker compose up --build -d
```

Open [the checkout page](http://localhost:5173) once the API is healthy. Compose runs PostgreSQL, the ASP.NET Core API and the React frontend. Vite forwards `/api` requests to `http://api:8080` on the Docker network. PostgreSQL stays private.

Edits under [frontend/src](frontend/src) hot reload. Rebuild after changing dependencies or Vite configuration. Stop the stack with `docker compose down` to keep saved orders.

## Try the checkout

1. Add a chicken wrap and change its basket quantity to 3.
2. Select express delivery at 5 km and click **Calculate price**. Expect 150 DKK subtotal, 0 DKK base fee, 15 DKK surcharge and 165 DKK total.
3. Change the distance to 6 km. The quote clears. Click **Place order** to see the API reject express delivery.
4. Choose standard delivery, calculate again and place the 150 DKK order.
5. Refresh the confirmation page. The app uses the `?order=` ID to fetch the saved receipt. **Start a new order** clears the checkout.

Both buttons accept invalid inputs so you can test API validation. For Selenium, item selectors use menu IDs, for example `data-testid="add-item-2"` and `data-testid="quantity-2"`. Check `checkout-error` for rejection and `order-confirmation` for success.

## Database and API

PostgreSQL runs [init.sql](backend/FoodDelivery.Database/init.sql) automatically on a new volume. It creates the tables and seeds four dishes and a soft drink. To refresh prices on an existing volume while keeping saved orders, run

```sh
docker compose exec -T db psql -U food_delivery -v ON_ERROR_STOP=1 -f /docker-entrypoint-initdb.d/init.sql
```

Open [the menu](http://localhost:5163/menu), try the [sample requests](backend/FoodDelivery.Api/FoodDelivery.Api.http) or import [OpenAPI](http://localhost:5163/openapi/v1.json) into Postman.

## Checkout API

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

See the [black-box test cases](black-box-testing.md) for the shared inputs and expected results.

Type-check and build the frontend in the running stack.

```sh
docker compose exec frontend npm run build
```

Run the xUnit tests in a separate container. Moq replaces storage, so the API and database can stay stopped.

```sh
docker compose run --build --rm tests
```
