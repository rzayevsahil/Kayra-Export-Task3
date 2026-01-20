import ErrorBoundary from './ErrorBoundary';

import dynamic from 'next/dynamic';

// @ts-ignore
const RemoteCart = dynamic(() => import('cart_app/Cart'), {
    ssr: false,
    loading: () => <div className="p-4 text-center text-gray-500 animate-pulse">Sepet Yükleniyor...</div>,
});

const CartRemote = () => {
    // ... (existing simple error logic can stay or be removed, but wrapping is key)

    return (
        <div className="mb-8 border rounded-lg overflow-hidden shadow-sm bg-white h-full relative" style={{ minHeight: '200px' }}>
            <div className="bg-gray-100 px-6 py-4 border-b">
                <h2 className="text-xl font-semibold text-gray-800">Alışveriş Sepeti</h2>
            </div>
            <div className="p-6">
                <ErrorBoundary>
                    <RemoteCart />
                </ErrorBoundary>
            </div>
        </div>
    );
};

export default CartRemote;
