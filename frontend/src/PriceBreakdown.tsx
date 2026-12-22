import type { Quote } from './types'

export function PriceBreakdown({ quote }: { quote: Quote }) {
  return (
    <dl data-testid="price-breakdown">
      <dt>Subtotal</dt>
      <dd data-testid="subtotal">{quote.subtotal} DKK</dd>
      <dt>Base delivery fee</dt>
      <dd data-testid="base-fee">{quote.baseFee} DKK</dd>
      <dt>Express surcharge</dt>
      <dd data-testid="express-surcharge">{quote.expressSurcharge} DKK</dd>
      <dt>Total</dt>
      <dd data-testid="total">{quote.total} DKK</dd>
    </dl>
  )
}
