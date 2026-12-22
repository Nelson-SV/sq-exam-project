export interface MenuItem {
  id: number
  name: string
  price: number
}

export type DeliveryType = 'standard' | 'express'

export interface CheckoutRequest {
  distanceKm: number | null
  deliveryType: DeliveryType
  items: { itemId: number; quantity: number | null }[]
}

export interface Quote {
  subtotal: number
  baseFee: number
  expressSurcharge: number
  total: number
}

export interface Order {
  id: string
  distanceKm: number
  deliveryType: DeliveryType
  items: { itemId: number; name: string; unitPrice: number; quantity: number }[]
  quote: Quote
}
