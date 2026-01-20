import ProductList from '@/components/ProductList';
import CartRemote from '@/components/CartRemote';
import { useState } from 'react';

// Force Server-Side Rendering to avoid build-time static generation errors
// when the remote Cart App is not available.
export async function getServerSideProps() {
  return {
    props: {},
  };
}

export default function Home() {
  const [sortOption, setSortOption] = useState('featured');

  return (
    <div className="min-h-screen bg-gray-50 font-sans">
      {/* Navigation Header */}
      <header className="bg-white shadow-sm sticky top-0 z-50">
        <div className="container mx-auto px-4 max-w-7xl">
          <div className="flex items-center justify-between h-16">
            {/* Logo Section */}
            <div className="flex items-center space-x-2">
              <div className="w-8 h-8 bg-blue-600 rounded-lg flex items-center justify-center">
                <span className="text-white font-bold text-lg">K</span>
              </div>
              <span className="text-xl font-bold bg-clip-text text-transparent bg-gradient-to-r from-blue-600 to-indigo-600">
                KayraStore
              </span>
            </div>

            {/* Search Bar (Mock) */}
            <div className="hidden md:flex flex-1 max-w-lg mx-8 relative">
              <input
                type="text"
                placeholder="Ürün Ara..."
                className="w-full bg-gray-100 border-none rounded-full py-2 px-4 focus:ring-2 focus:ring-blue-500 focus:bg-white transition-all text-sm text-gray-900 placeholder-gray-500"
              />
              <svg className="w-5 h-5 absolute right-3 top-2.5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
              </svg>
            </div>

            {/* Profile / Account Actions */}
            <div className="flex items-center space-x-4 text-gray-600">
              <button className="hover:text-blue-600 transition-colors">
                <span className="hidden sm:inline font-medium text-sm">Giriş Yap</span>
              </button>
              <button className="p-2 hover:bg-gray-100 rounded-full transition-colors relative">
                <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z" />
                </svg>
              </button>
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="container mx-auto px-4 py-8 max-w-7xl">
        <div className="flex flex-col lg:flex-row gap-8 items-start">
          <div className="lg:w-3/4">
            <div className="mb-6 flex justify-between items-end">
              <div>
                <h1 className="text-3xl font-extrabold text-gray-900 tracking-tight">Ürünler</h1>
                <p className="text-gray-500 mt-2">En iyi ürünlerimizi keşfedin.</p>
              </div>
              <div className="hidden sm:block">
                <select
                  value={sortOption}
                  onChange={(e) => setSortOption(e.target.value)}
                  className="border-gray-300 rounded-md text-sm text-gray-900 focus:ring-blue-500 focus:border-blue-500 bg-white shadow-sm p-2"
                >
                  <option value="featured">Sırala: Öne Çıkanlar</option>
                  <option value="price_asc">Fiyat: Düşükten Yükseğe</option>
                  <option value="price_desc">Fiyat: Yüksekten Düşüğe</option>
                </select>
              </div>
            </div>
            <ProductList sortOption={sortOption} />
          </div>
          <div className="lg:w-1/4 lg:sticky lg:top-24 ">
            <CartRemote />
          </div>
        </div>
      </main>

      {/* Footer */}
      <footer className="bg-white border-t mt-12 py-8">
        <div className="container mx-auto px-4 text-center text-gray-500 text-sm">
          <p>&copy; 2026 KayraStore. Tüm hakları saklıdır.</p>
        </div>
      </footer>
    </div>
  );
}
