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

/**
 * Dispatch add to cart event
 * Home App uses this to notify Cart App
 */
export function dispatchAddToCart(item: AddToCartEventDetail) {
  if (typeof window !== 'undefined') {
    const event = new CustomEvent<AddToCartEventDetail>(CART_EVENT_NAME, {
      detail: item,
    });
    console.log('Home App: Dispatching add to cart event', item);
    window.dispatchEvent(event);
  }
}

export const CART_UPDATED_EVENT_NAME = 'cartUpdated';

export interface CartUpdatedEventDetail {
  productId: string;
  quantityChange: number; // positive for add/restore (remove from cart), negative for subtract
}

/**
 * Subscribe to cart update events
 * Home App uses this to listen for changes in Cart App (remove/update quantity)
 */
export function subscribeToCartUpdated(callback: (item: CartUpdatedEventDetail) => void) {
  if (typeof window !== 'undefined') {
    const handler = (event: Event) => {
      const customEvent = event as CustomEvent<CartUpdatedEventDetail>;
      callback(customEvent.detail);
    };
    window.addEventListener(CART_UPDATED_EVENT_NAME, handler);
    return () => window.removeEventListener(CART_UPDATED_EVENT_NAME, handler);
  }
  return () => { };
}
