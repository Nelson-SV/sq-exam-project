# Black-box test design: food delivery checkout

Two techniques, one shared case list: **robust boundary value testing (BVT)**, using the ISTQB approach, and **decision table-based testing**. Expected prices and rejections come from the agreed rules, not from the implementation.

## Who uses what

The test cases are in [section 4](#4-shared-case-list). Pick the ones marked with your level.

- **Nil (Postman):** cases marked API. Send the basket to `POST /quotes` (200) or `POST /orders` (201). Rejections return 400 with the code shown. Please also confirm the code for TC20.
- **Jean (Selenium):** cases marked UI. There is no need to automate them all. TC01 (accepted), TC04 (rejected), TC02 (corrected to standard at 5 km) and TC17 (invalid quantity) make a good start. The README explains the selectors.
- **Nelson (xUnit):** cases marked Policy or Service.

Keep the case IDs in your test names. If a test disagrees with this file, tell the group before changing the expected result, because it may be a real defect.

| Item | ID | Price (DKK) |
|---|---:|---:|
| Tomato soup | 1 | 49 |
| Chicken wrap | 2 | 50 |
| Falafel bowl | 3 | 85 |
| Margherita pizza | 4 | 100 |
| Soft drink | 5 | 17 |

## 1. Agreed rules

- Distance is a whole number from 1 to 10 km. Quantity is 1–10 units per dish. Subtotal is at least 50 DKK, with no stated maximum.
- Base fee for 50–149 DKK is 20 at 1–5 km and 35 at 6–10 km. From 150 DKK it is waived.
- Express adds 15 DKK at 1–5 km. It is rejected at 6–10 km, even when the base fee is waived.
- Total = subtotal + base fee + surcharge.
- Repeated Add clicks increase the quantity on one line. Repeated item IDs in separate API lines are rejected.
- The UI lets users submit invalid quantities and shows the API's error. The Remove button removes a line.
- If several inputs are invalid, any one relevant error is enough.

## 2. Boundary value testing

For each ordered class we test its min and max, plus the nearest invalid values.

| Input | Class | Valid? | Required boundary values |
|---|---|---|---|
| Distance (km) | ≤ 0 | No | 0 |
| | 1–5 | Yes | 1, 5 |
| | 6–10 | Yes | 6, 10 |
| | ≥ 11 | No | 11 |
| Quantity per dish | ≤ −1 | No | −1 |
| | 0 | No | 0 |
| | 1–10 | Yes | 1, 10 |
| | ≥ 11 | No | 11 |
| Subtotal (DKK) | ≤ 49 | No | 49 |
| | 50–149 | Yes | 50, 149 |
| | ≥ 150 | Yes | 150 (no maximum specified) |

- **Price changes are not invalid values.** 5/6 km and 149/150 DKK are valid on both sides. Only the fees or express availability change.
- **Quantity zero has its own class** because quantity is multiplied by price. A negative quantity could reduce the subtotal. Distance is not multiplied, so 0 represents everything below 1.
- **Extra values:** 51 checks just above the minimum, 151 catches a waiver that works only at exactly 150, and 5.5 km covers "not an integer".
- **Left out:** distance 2, 4, 7, 9 and quantity 2, 9 are Jorgensen's min+ and max−. MaxInt and MinInt are optional special values.
- **Quantity and subtotal depend on each other.** Ten of the cheapest dish already cost 170 DKK, so quantity 10 always gets the waiver.

**Single-fault assumption:** each invalid boundary value is combined with valid values elsewhere, using boundary values where feasible. In TC14 and TC15, a second dish keeps the subtotal at 50 or more, so a minimum-order error cannot hide the quantity fault.

**Worked example.** Keep 5 km and standard delivery, and change only the subtotal. 149 costs 149 + 20 = 169. 150 costs 150 + 0 = 150. If the code says `> 150` instead of `>= 150`, the second order costs 170 and the test fails. A test at 200 would miss the mistake.

## 3. Decision table

A limited-entry table for input that has already passed validation. Three binary conditions give 2³ = 8 rules, all feasible.

| | R1 | R2 | R3 | R4 | R5 | R6 | R7 | R8 |
|---|---|---|---|---|---|---|---|---|
| **Conditions** | | | | | | | | |
| Subtotal ≥ 150 DKK | T | T | T | T | F | F | F | F |
| Distance ≤ 5 km | T | T | F | F | T | T | F | F |
| Express requested | T | F | T | F | T | F | T | F |
| **Actions** | | | | | | | | |
| Accept order | X | X | | X | X | X | | X |
| Base fee (DKK) | 0 | 0 | n/a | 0 | 20 | 20 | n/a | 35 |
| Surcharge (DKK) | 15 | 0 | n/a | 0 | 15 | 0 | n/a | 0 |
| Reject: express unavailable | | | X | | | | X | |

**0** is an accepted order with no charge. **n/a** is a rejected order, which has no price.

Collapsed table, where a hyphen means don't care:

| | R1 | R2+R4 | R3+R7 | R5 | R6 | R8 |
|---|---|---|---|---|---|---|
| **Conditions** | | | | | | |
| Subtotal ≥ 150 DKK | T | T | - | F | F | F |
| Distance ≤ 5 km | T | - | F | T | T | F |
| Express requested | T | F | T | T | F | F |
| **Actions** | | | | | | |
| Accept order | X | X | | X | X | X |
| Base fee (DKK) | 0 | 0 | n/a | 20 | 20 | 35 |
| Surcharge (DKK) | 15 | 0 | n/a | 15 | 0 | 0 |
| Reject: express unavailable | | | X | | | |

**Worked example.** R3 and R7 differ only in subtotal, and both reject express for the same reason, so they merge. R1 and R3 differ only in distance, but R1 is accepted and R3 is rejected, so they cannot merge.

One test per column would need six cases. We test all eight original rules, because the two extra cases check that the don't-care conditions really don't matter.

## 4. Shared case list

Policy tests use the subtotal. Service, API and UI tests use the basket. **Policy** and **Service** are both unit level. Fees are shown as base + surcharge. API rejections return HTTP 400.

| ID | Basket | Subtotal | Km | Delivery | Expected result | Covers | Levels |
|---|---|---:|---:|---|---|---|---|
| TC01 | pizza × 1, wrap × 1 | 150 | 5 | express | 0 + 15, total **165** | R1, S150, D5, Q1 | Policy, Service, API, UI |
| TC02 | pizza × 1, wrap × 1 | 150 | 5 | standard | 0 + 0, total **150** | R2, S150, D5, Q1 | Policy, Service, API, UI |
| TC03 | pizza × 1, wrap × 1 | 150 | 6 | standard | 0 + 0, total **150** | R4, S150, D6, Q1 | Policy, Service, API, UI |
| TC04 | pizza × 1, wrap × 1 | 150 | 6 | express | Reject `express_unavailable` | R3, S150, D6, Q1 | Policy, Service, API, UI |
| TC05 | pizza × 1, soup × 1 | 149 | 6 | express | Reject `express_unavailable` | R7, S149, D6, Q1 | Policy, Service, API, UI |
| TC06 | pizza × 1, soup × 1 | 149 | 5 | express | 20 + 15, total **184** | R5, S149, D5, Q1 | Policy, Service, API, UI |
| TC07 | pizza × 1, soup × 1 | 149 | 5 | standard | 20 + 0, total **169** | R6, S149, D5, Q1 | Policy, Service, API, UI |
| TC08 | pizza × 1, soup × 1 | 149 | 6 | standard | 35 + 0, total **184** | R8, S149, D6, Q1 | Policy, Service, API, UI |
| TC09 | wrap × 1 | 50 | 1 | standard | 20 + 0, total **70** | R6, S50, D1, Q1 | Policy, Service, API, UI |
| TC10 | wrap × 1 | 50 | 10 | standard | 35 + 0, total **85** | R8, S50, D10, Q1 | Policy, Service, API, UI |
| TC11 | soup × 1 | 49 | 5 | standard | Reject `minimum_order` | S49 | Policy, Service, API, UI |
| TC12 | wrap × 1 | 50 | 0 | standard | Reject `invalid_distance` | D0 | Policy, Service, API, UI |
| TC13 | pizza × 1, wrap × 1 | 150 | 11 | standard | Reject `invalid_distance` | D11 | Policy, Service, API, UI |
| TC14 | drink × −1, pizza × 1 | n/a | 5 | standard | Reject `invalid_quantity` | Q−1 | Service, API, UI |
| TC15 | drink × 0, wrap × 1 | n/a | 5 | standard | Reject `invalid_quantity` | Q0 | Service, API, UI |
| TC16 | drink × 10 | 170 | 5 | standard | 0 + 0, total **170** | R2, Q10, D5 | Service, API, UI |
| TC17 | drink × 11 | n/a | 5 | standard | Reject `invalid_quantity` | Q11 | Service, API, UI |
| TC18 | drink × 3 | 51 | 5 | standard | 20 + 0, total **71** | Extra S51, R6 | Policy, Service, API, UI |
| TC19 | pizza × 1, drink × 3 | 151 | 5 | standard | 0 + 0, total **151** | Extra S151, R2 | Policy, Service, API, UI |
| TC20 | wrap × 1 | 50 | 5.5 | standard | Reject, code to confirm | Extra D5.5 | API |
| TC21 | wrap × 1, wrap × 1 (two lines) | n/a | 5 | standard | Reject `duplicate_item` | Repeated item rule | Service, API |

D = distance, Q = quantity, S = subtotal, R = original decision rule.

TC21 comes from the agreed repeated-item rule, not from either technique.

**Check the breakdown, not just the total.** TC06 and TC08 both cost 184 with different fees, because 20 + 15 equals 35.

### Coverage

| Item | Cases |
|---|---|
| Distance 0, 1, 5, 6, 10, 11 | TC12, TC09, TC01, TC03, TC10, TC13 |
| Quantity −1, 0, 1, 10, 11 | TC14, TC15, TC01, TC16, TC17 |
| Subtotal 49, 50, 149, 150 | TC11, TC09, TC07, TC02 |
| Columns R1, R2+R4, R3+R7 | TC01, TC02 + TC03, TC04 + TC05 |
| Columns R5, R6, R8 | TC06, TC07, TC08 |

Every required boundary value and every column has at least one case.

**Case the UI cannot produce:** TC21, because the UI keeps one line per dish and Add increases its quantity.

For TC14, TC15 and TC17, type the quantity in the basket field. TC20 can also be typed in the UI, but one API case is enough for this extra value.

## 5. Open points

1. **Decimal distance (TC20).** The API's distance field is an integer, so 5.5 should be rejected, probably with `invalid_request`. This has not been run.
2. **Not in this list.** An empty basket, an unknown item and an unknown delivery type must also be rejected. They are not boundary values or decision table conditions, so they need separate tests.
