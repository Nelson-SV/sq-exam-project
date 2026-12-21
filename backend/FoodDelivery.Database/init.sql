BEGIN;

CREATE TABLE IF NOT EXISTS "Menu" (
    "Id" integer PRIMARY KEY,
    "Name" text NOT NULL,
    "Price" integer NOT NULL
);

CREATE TABLE IF NOT EXISTS "Orders" (
    "Id" uuid PRIMARY KEY,
    "DistanceKm" integer NOT NULL,
    "DeliveryType" text NOT NULL,
    "Subtotal" integer NOT NULL,
    "BaseFee" integer NOT NULL,
    "ExpressSurcharge" integer NOT NULL
);

CREATE TABLE IF NOT EXISTS "OrderLines" (
    "OrderId" uuid REFERENCES "Orders" ("Id") ON DELETE CASCADE,
    "ItemId" integer NOT NULL,
    "Name" text NOT NULL,
    "UnitPrice" integer NOT NULL,
    "Quantity" integer NOT NULL,
    PRIMARY KEY ("OrderId", "ItemId")
);

INSERT INTO "Menu" ("Id", "Name", "Price") VALUES
    (1, 'Tomato soup', 49),
    (2, 'Chicken wrap', 50),
    (3, 'Falafel bowl', 85),
    (4, 'Margherita pizza', 100),
    (5, 'Soft drink', 17)
ON CONFLICT ("Id") DO UPDATE SET "Price" = EXCLUDED."Price";

COMMIT;
