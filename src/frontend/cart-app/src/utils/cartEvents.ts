/**
 * Event Bus for Cart Communication
 * Simple CustomEvent-based communication for Module Federation architecture
 * Both Home App and Cart App run in the same window context
 */

export const CART_EVENT_NAME = 'addToCart';

export interface AddToCartEventDetail {
  productId: string;
  productName: string;
  price: number;
  quantity: number;
}

export const CART_UPDATED_EVENT_NAME = 'cartUpdated';

export interface CartUpdatedEventDetail {
  productId: string;
  quantityChange: number;
}

/**
 * Dispatch cart updated event
 * Cart App uses this to notify Home App about quantity changes or removals
 */
export function dispatchCartUpdated(detail: CartUpdatedEventDetail) {
  if (typeof window !== 'undefined') {
    const event = new CustomEvent<CartUpdatedEventDetail>(CART_UPDATED_EVENT_NAME, {
      detail,
    });
    console.log('Cart App: Dispatching cart updated event', detail);
    window.dispatchEvent(event);
  }
}

/**
 * Subscribe to add to cart events
 * Cart App uses this to listen for cart additions from Home App
 */
export function subscribeToCartEvents(callback: (item: AddToCartEventDetail) => void) {
  if (typeof window !== 'undefined') {
    const handler = (event: Event) => {
      const customEvent = event as CustomEvent<AddToCartEventDetail>;
      callback(customEvent.detail);
    };
    window.addEventListener(CART_EVENT_NAME, handler);
    return () => window.removeEventListener(CART_EVENT_NAME, handler);
  }
  return () => { };
}
