'use client';

import { useState, useEffect, useCallback } from 'react';
import { CartItem } from '@/types/product';
import { subscribeToCartEvents, AddToCartEventDetail } from '@/utils/cartEvents';

export function useCart() {
  const [cartItems, setCartItems] = useState<CartItem[]>([]);

  useEffect(() => {
    // Load cart from localStorage on mount
    const savedCart = localStorage.getItem('cart');
    if (savedCart) {
      try {
        setCartItems(JSON.parse(savedCart));
      } catch (error) {
        console.error('Error loading cart from localStorage:', error);
      }
    }

    // Subscribe to add to cart events
    console.log('Cart App: Subscribing to cart events');
    const unsubscribe = subscribeToCartEvents((item: AddToCartEventDetail) => {
      console.log('Cart App: Received add to cart event', item);
      setCartItems((prevItems) => {
        const existingItem = prevItems.find((i) => i.productId === item.productId);
        let newItems: CartItem[];

        if (existingItem) {
          // Update quantity if item already exists
          newItems = prevItems.map((i) =>
            i.productId === item.productId
              ? { ...i, quantity: i.quantity + item.quantity }
              : i
          );
        } else {
          // Add new item
          newItems = [...prevItems, item];
        }

        // Save to localStorage
        localStorage.setItem('cart', JSON.stringify(newItems));
        return newItems;
      });
    });

    return () => {
      unsubscribe();
    };
  }, []);

  const updateQuantity = useCallback((productId: string, quantity: number) => {
    setCartItems((prevItems) => {
      const item = prevItems.find((i) => i.productId === productId);
      if (!item) return prevItems;

      let newItems: CartItem[];
      let quantityChange = 0;

      if (quantity <= 0) {
        // Removing item means quantity drops by item.quantity
        quantityChange = item.quantity;
        newItems = prevItems.filter((item) => item.productId !== productId);
      } else {
        // Change is oldQuantity - newQuantity (positive means stock restored)
        // Wait, if we increase quantity in cart, stock decreases.
        // If updating from 2 to 3: change is -1 for stock (stock decreases by 1)
        // If updating from 3 to 2: change is +1 for stock (stock increases by 1)

        // Wait, let's look at logic:
        // Stock = Original - CartQuantity
        // If CartQuantity increases, Stock decreases.
        // If CartQuantity decreases, Stock increases.

        // I want to dispatch "quantityChange" that represents "Amount to Add back to Stock".
        // If I change cart qty from 2 to 3 (increase): I consumed 1 more stock. Stock change: -1.
        // If I change cart qty from 3 to 2 (decrease): I released 1 stock. Stock change: +1.

        // So change = oldQuantity - newQuantity
        quantityChange = item.quantity - quantity;

        newItems = prevItems.map((item) =>
          item.productId === productId ? { ...item, quantity } : item
        );
      }

      localStorage.setItem('cart', JSON.stringify(newItems));

      // Dispatch event
      import('@/utils/cartEvents').then(({ dispatchCartUpdated }) => {
        dispatchCartUpdated({
          productId,
          quantityChange,
        });
      });

      return newItems;
    });
  }, []);

  const removeItem = useCallback((productId: string) => {
    setCartItems((prevItems) => {
      const item = prevItems.find((i) => i.productId === productId);
      const newItems = prevItems.filter((item) => item.productId !== productId);
      localStorage.setItem('cart', JSON.stringify(newItems));

      if (item) {
        // Restoring full quantity
        import('@/utils/cartEvents').then(({ dispatchCartUpdated }) => {
          dispatchCartUpdated({
            productId,
            quantityChange: item.quantity,
          });
        });
      }

      return newItems;
    });
  }, []);

  const clearCart = useCallback(() => {
    // Handling clear cart might be complex as we need to restore all items
    // For now simple clear
    setCartItems((prevItems) => {
      prevItems.forEach(item => {
        import('@/utils/cartEvents').then(({ dispatchCartUpdated }) => {
          dispatchCartUpdated({
            productId: item.productId,
            quantityChange: item.quantity,
          });
        });
      });
      return [];
    });
    localStorage.removeItem('cart');
  }, []);

  const totalPrice = cartItems.reduce(
    (sum, item) => sum + item.price * item.quantity,
    0
  );

  const totalItems = cartItems.reduce((sum, item) => sum + item.quantity, 0);

  return {
    cartItems,
    updateQuantity,
    removeItem,
    clearCart,
    totalPrice,
    totalItems,
  };
}
