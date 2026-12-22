import { useEffect, useState } from 'react'
import { createRoot } from 'react-dom/client'
import { getOrder } from './api'
import { Checkout } from './Checkout'
import { Receipt } from './Receipt'
import type { Order } from './types'
import './styles.css'

function App() {
  const [orderId, setOrderId] = useState(() => new URLSearchParams(location.search).get('order'))
  const [order, setOrder] = useState<Order | null>(null)
  const [error, setError] = useState('')

  useEffect(() => {
    if (orderId && !order) {
      getOrder(orderId).then(setOrder).catch(error => setError(error.message))
    }
  }, [orderId, order])

  function showOrder(order: Order | null) {
    history.replaceState(null, '', order ? `?order=${order.id}` : location.pathname)
    setOrderId(order?.id ?? null)
    setOrder(order)
    setError('')
    window.scrollTo(0, 0)
  }

  return (
    <>
      <header>
        <h1>
          <svg aria-hidden="true" viewBox="0 0 24 24">
            <path d="M4 3v5a3 3 0 0 0 6 0V3M7 3v18M19 21V3c-3 1-5 5-5 10h5" />
          </svg>
          Food delivery
        </h1>
      </header>
      <main>
        {orderId ? (
          <section className="panel confirmation">
            {error && <p role="alert" data-testid="receipt-error">{error}</p>}
            {order && <Receipt order={order} />}
            {order || error ? (
              <button data-testid="new-order" onClick={() => showOrder(null)}>Start a new order</button>
            ) : <p role="status">Loading receipt…</p>}
          </section>
        ) : <Checkout onOrder={showOrder} />}
      </main>
    </>
  )
}

createRoot(document.getElementById('root')!).render(<App />)
