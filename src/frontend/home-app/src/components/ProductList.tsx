'use client';

import { useEffect, useState } from 'react';
import { Product } from '@/types/product';
import { getProducts } from '@/services/api';
import { dispatchAddToCart, subscribeToCartUpdated, CartUpdatedEventDetail } from '@/utils/cartEvents';
import ProductCard from './ProductCard';

interface ProductListProps {
  sortOption?: string;
}

export default function ProductList({ sortOption = 'featured' }: ProductListProps) {
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    loadProducts();

    const unsubscribe = subscribeToCartUpdated((event: CartUpdatedEventDetail) => {
      setProducts((prevProducts) =>
        prevProducts.map((p) =>
          p.id === event.productId
            ? { ...p, stock: p.stock + event.quantityChange }
            : p
        )
      );
    });

    return () => {
      unsubscribe();
    };
  }, []);

  const loadProducts = async () => {
    try {
      setLoading(true);
      const data = await getProducts();
      let productsData = data;

      if (typeof window !== 'undefined') {
        const savedCart = localStorage.getItem('cart');
        if (savedCart) {
          try {
            const cartItems = JSON.parse(savedCart);
            productsData = data.map((product) => {
              const cartItem = cartItems.find((item: any) => item.productId === product.id);
              if (cartItem) {
                return { ...product, stock: product.stock - cartItem.quantity };
              }
              return product;
            });
          } catch (e) {
            console.error('Error parsing cart from localStorage:', e);
          }
        }
      }

      setProducts(productsData);
      setError(null);
    } catch (err) {
      setError('Ürünler yüklenirken hata oluştu. Lütfen daha sonra tekrar deneyin.');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  // Handle sorting whenever sortOption or products change
  useEffect(() => {
    if (products.length === 0) return;

    let sortedProducts = [...products];
    switch (sortOption) {
      case 'price_asc':
        sortedProducts.sort((a, b) => a.price - b.price);
        break;
      case 'price_desc':
        sortedProducts.sort((a, b) => b.price - a.price);
        break;
      case 'featured':
      default:
        // Assuming default order (ID or as returned from API) is 'featured'
        sortedProducts.sort((a, b) => a.id.localeCompare(b.id)); // Simple deterministic sort for consistent view
        break;
    }

    // Only update state if order actually changes to avoid infinite loops
    const currentIds = products.map(p => p.id).join(',');
    const newIds = sortedProducts.map(p => p.id).join(',');

    if (currentIds !== newIds) {
      setProducts(sortedProducts);
    }
  }, [sortOption, products]);

  const handleAddToCart = (product: Product) => {
    if (product.stock <= 0) return;

    setProducts((prevProducts) =>
      prevProducts.map((p) =>
        p.id === product.id ? { ...p, stock: p.stock - 1 } : p
      )
    );

    dispatchAddToCart({
      productId: product.id,
      productName: product.name,
      price: product.price,
      quantity: 1,
    });
  };

  if (loading) {
    return (
      <div className="flex justify-center items-center py-12">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded relative" role="alert">
        <span className="block sm:inline">{error}</span>
      </div>
    );
  }

  if (products.length === 0) {
    return (
      <div className="text-center py-12">
        <p className="text-gray-500 text-lg">Ürün bulunamadı</p>
      </div>
    );
  }

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
      {products.map((product) => (
        <ProductCard
          key={product.id}
          product={product}
          onAddToCart={handleAddToCart}
        />
      ))}
    </div>
  );
}
