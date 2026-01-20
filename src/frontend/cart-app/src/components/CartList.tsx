'use client';

import { useCart } from '@/hooks/useCart';
import CartItem from './CartItem';
import { CartItem as CartItemType } from '@/types/product';

export default function CartList() {
  const { cartItems, updateQuantity, removeItem, clearCart, totalPrice, totalItems } = useCart();

  if (cartItems.length === 0) {
    return (
      <div className="text-center py-12">
        <svg
          className="mx-auto text-gray-400"
          style={{ width: '96px', height: '96px' }}
          fill="none"
          stroke="currentColor"
          viewBox="0 0 24 24"
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth={1}
            d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z"
          />
        </svg>
        <h3 className="mt-4 text-lg font-medium text-gray-900">Sepetiniz boş</h3>
        <p className="mt-2 text-sm text-gray-500">
          Alışverişe başlamak için ana sayfadan ürün ekleyin.
        </p>
      </div>
    );
  }

  return (
    <div>
      <div className="mb-6">
        {cartItems.map((item: CartItemType) => (
          <CartItem
            key={item.productId}
            item={item}
            onUpdateQuantity={updateQuantity}
            onRemove={removeItem}
          />
        ))}
      </div>

      <div className="bg-white rounded-lg shadow-md p-6 mt-6">
        <div className="flex justify-between items-center mb-4">
          <span className="text-lg font-medium text-gray-900">Toplam Ürün:</span>
          <span className="text-lg font-bold text-gray-900">{totalItems}</span>
        </div>
        <div className="flex flex-col gap-2 mb-6 border-t pt-4">
          <div className="flex justify-between items-center">
            <span className="text-gray-600">Toplam Tutar:</span>
            <span className="text-xl font-bold text-gray-900 break-all">₺{totalPrice.toFixed(2)}</span>
          </div>
        </div>
        <div className="flex space-x-4">
          <button
            onClick={clearCart}
            className="flex-1 py-2 px-4 bg-gray-100 hover:bg-gray-200 text-gray-900 border border-gray-300 rounded-md transition-colors font-medium"
          >
            Sepeti Temizle
          </button>
          <button
            className="flex-1 py-2 px-4 bg-blue-600 text-white rounded-md hover:bg-blue-700 transition-colors font-medium"
          >
            Ödeme Yap
          </button>
        </div>
      </div>
    </div>
  );
}
