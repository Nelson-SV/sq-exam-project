import type { CheckoutRequest, MenuItem, Order, Quote } from './types'

async function request<T>(path: string, checkout?: CheckoutRequest): Promise<T> {
  const response = await fetch('/api' + path, checkout && {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(checkout),
  })

  if (!response.ok) {
    const error = await response.json().catch(() => null)
    if (error?.message) throw new Error(error.message)
    if (response.status === 404) throw new Error('Receipt not found.')
    throw new Error('Could not complete the request. Please try again.')
  }

  return response.json()
}

export const getMenu = () => request<MenuItem[]>('/menu')
export const getQuote = (checkout: CheckoutRequest) => request<Quote>('/quotes', checkout)
export const placeOrder = (checkout: CheckoutRequest) => request<Order>('/orders', checkout)
export const getOrder = (id: string) => request<Order>('/orders/' + encodeURIComponent(id))
