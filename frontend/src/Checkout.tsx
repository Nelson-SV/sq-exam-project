import { useEffect, useState } from 'react'
import { getMenu, getQuote, placeOrder } from './api'
import { PriceBreakdown } from './PriceBreakdown'
import type { CheckoutRequest, MenuItem, Order, Quote } from './types'

function readNumber(input: HTMLInputElement) {
  return input.value === '' ? null : input.valueAsNumber
}

export function Checkout({ onOrder }: { onOrder: (order: Order) => void }) {
  const [menu, setMenu] = useState<MenuItem[]>([])
  const [menuError, setMenuError] = useState('')
  const [checkout, setCheckout] = useState<CheckoutRequest>({
    items: [],
    distanceKm: 1,
    deliveryType: 'standard',
  })
  const [quote, setQuote] = useState<Quote | null>(null)
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    getMenu().then(setMenu).catch(error => setMenuError(error.message))
  }, [])

  function update(changes: Partial<CheckoutRequest>) {
    setCheckout({ ...checkout, ...changes })
    setQuote(null)
    setError('')
  }

  function setQuantity(itemId: number, quantity: number | null) {
    const items = checkout.items.map(item => item.itemId === itemId ? { itemId, quantity } : item)
    update({ items })
  }

  function remove(itemId: number) {
    update({ items: checkout.items.filter(item => item.itemId !== itemId) })
  }

  function add(itemId: number) {
    const existing = checkout.items.find(item => item.itemId === itemId)
    if (existing) {
      setQuantity(itemId, (existing.quantity ?? 0) + 1)
    } else {
      update({ items: [...checkout.items, { itemId, quantity: 1 }] })
    }
  }

  async function submit(action: 'quote' | 'order') {
    setBusy(true)
    setError('')
    try {
      if (action === 'quote') {
        setQuote(await getQuote(checkout))
      } else {
        onOrder(await placeOrder(checkout))
      }
    } catch (error) {
      setQuote(null)
      setError(error instanceof Error ? error.message : 'Request failed.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="checkout">
      <section>
        <h2>Menu</h2>
        {menuError && <p role="alert" data-testid="menu-error">{menuError}</p>}
        <ul className="menu" data-testid="menu">
          {menu.map(dish => (
            <li className="panel" key={dish.id} data-testid={`menu-item-${dish.id}`}>
              <div>
                <h3>{dish.name}</h3>
                <span>{dish.price} DKK</span>
              </div>
              <button
                className="add"
                disabled={busy}
                onClick={() => add(dish.id)}
                aria-label={`Add ${dish.name}`}
                data-testid={`add-item-${dish.id}`}
              >
                <span aria-hidden="true">+</span> Add
              </button>
            </li>
          ))}
        </ul>
      </section>

      <form className="panel" noValidate onSubmit={event => {
        event.preventDefault()
        submit('quote')
        }}>
        <h2>Your basket</h2>
        {checkout.items.length === 0 && (
          <div className="empty" data-testid="empty-basket">
            <svg aria-hidden="true" viewBox="0 0 24 24">
              <path d="M2 9h20M3 9l2 11h14l2-11M6 9l4-6m8 6-4-6M9 13v3m6-3v3" />
            </svg>
            Your basket is empty
          </div>
        )}
        <ul data-testid="basket">
          {checkout.items.map(({ itemId, quantity }) => {
            const dish = menu.find(dish => dish.id === itemId)!
            return (
              <li key={itemId} data-testid={`basket-item-${itemId}`}>
                <div>
                  {dish.name} <span className="unit-price">{dish.price} DKK each</span>
                </div>
                <label className="quantity">
                  Qty
                  <input
                    type="number"
                    data-testid={`quantity-${itemId}`}
                    aria-label={`Quantity of ${dish.name}`}
                    value={quantity ?? ''}
                    disabled={busy}
                    onChange={event => setQuantity(itemId, readNumber(event.target))}
                  />
                </label>
                <button
                  type="button"
                  className="remove"
                  disabled={busy}
                  aria-label={`Remove ${dish.name}`}
                  data-testid={`remove-item-${itemId}`}
                  onClick={() => remove(itemId)}
                >
                  Remove
                </button>
              </li>
            )
          })}
        </ul>

        <fieldset disabled={busy}>
          <legend>Delivery</legend>
          <label htmlFor="distance">Distance (whole km)</label>
          <input
            type="number"
            id="distance"
            data-testid="distance-km"
            value={checkout.distanceKm ?? ''}
            onChange={event => update({ distanceKm: readNumber(event.target) })}
          />
          <div className="options">
            {(['standard', 'express'] as const).map(type => (
              <label key={type}>
                <input
                  type="radio"
                  name="delivery"
                  value={type}
                  data-testid={`delivery-${type}`}
                  checked={checkout.deliveryType === type}
                  onChange={() => update({ deliveryType: type })}
                />
                {type === 'standard' ? 'Standard' : 'Express'}
              </label>
            ))}
          </div>
        </fieldset>

        {error && <p role="alert" data-testid="checkout-error">{error}</p>}
        <div aria-live="polite">
          {quote && <PriceBreakdown quote={quote} />}
        </div>
        <div className="actions">
          <button type="submit" className="secondary" disabled={busy} data-testid="calculate-price">
            Calculate price
          </button>
          <button type="button" disabled={busy} onClick={() => submit('order')} data-testid="place-order">
            Place order
          </button>
        </div>
      </form>
    </div>
  )
}
