'use client';

import { CartItem as CartItemType } from '@/types/product';

interface CartItemProps {
  item: CartItemType;
  onUpdateQuantity: (productId: string, quantity: number) => void;
  onRemove: (productId: string) => void;
}

export default function CartItem({ item, onUpdateQuantity, onRemove }: CartItemProps) {
  return (
    <div className="bg-white rounded-lg shadow-md p-4 mb-4">
      {/* Top Row: Details & Remove */}
      <div className="flex justify-between items-start mb-3">
        <div className="flex-1 pr-2">
          <h3 className="text-sm font-bold text-gray-900 leading-tight mb-1">{item.productName}</h3>
          <p className="text-gray-500 text-xs">₺{item.price.toFixed(2)} / adet</p>
        </div>
        <button
          onClick={() => onRemove(item.productId)}
          className="text-gray-400 hover:text-red-600 transition-colors p-1"
          aria-label="Remove item"
        >
          <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
          </svg>
        </button>
      </div>

      {/* Bottom Row: Controls & Total Price */}
      <div className="flex justify-between items-center">
        {/* Quantity Controls */}
        <div className="flex items-center bg-gray-50 rounded-lg p-1">
          <button
            onClick={() => onUpdateQuantity(item.productId, item.quantity - 1)}
            className="w-7 h-7 rounded bg-white shadow-sm hover:bg-gray-100 flex items-center justify-center text-gray-900 transition-colors"
          >
            -
          </button>
          <span className="w-8 text-center font-semibold text-gray-900 text-sm">
            {item.quantity}
          </span>
          <button
            onClick={() => onUpdateQuantity(item.productId, item.quantity + 1)}
            className="w-7 h-7 rounded bg-white shadow-sm hover:bg-gray-100 flex items-center justify-center text-gray-900 transition-colors"
          >
            +
          </button>
        </div>

        {/* Total Price */}
        <div className="text-right">
          <span className="block text-xs text-gray-500">Toplam</span>
          <span className="text-sm font-extrabold text-gray-900">
            ₺{(item.price * item.quantity).toFixed(2)}
          </span>
        </div>
      </div>
    </div>
  );
}
