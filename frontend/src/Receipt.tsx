import { PriceBreakdown } from './PriceBreakdown'
import type { Order } from './types'

export function Receipt({ order }: { order: Order }) {
  return (
    <article data-testid="receipt">
      <h2 role="status" data-testid="order-confirmation">Order confirmed</h2>
      <p>Order ID <span data-testid="order-id">{order.id}</span></p>
      <p data-testid="receipt-delivery">
        {order.deliveryType === 'standard' ? 'Standard' : 'Express'} delivery · {order.distanceKm} km
      </p>
      <h3>Receipt</h3>
      <ul data-testid={"reciept-list"}>
        {order.items.map(item => (
          <li key={item.itemId} data-testid={`receipt-item-${item.itemId}`}>
            <span>{item.quantity} × {item.name}</span>
            <span>{item.unitPrice} DKK each</span>
          </li>
        ))}
      </ul>
      <PriceBreakdown quote={order.quote} />
    </article>
  )
}
