process.env.NEXT_PRIVATE_LOCAL_WEBPACK = 'true';
/** @type {import('next').NextConfig} */
const NextFederationPlugin = require('@module-federation/nextjs-mf');

const nextConfig = {
  output: 'standalone',
  env: {
    NEXT_PUBLIC_API_GATEWAY_URL: process.env.NEXT_PUBLIC_API_GATEWAY_URL || 'http://localhost:5000',
  },
  webpack(config, options) {
    config.plugins.push(
      new NextFederationPlugin({
        name: 'home_app',
        filename: 'static/chunks/remoteEntry.js',
        remotes: {
          cart_app: `promise new Promise(resolve => {
            // This logic runs at runtime (client and server)
            // 1. Server-side or Build-time: resolving a dummy module to prevent "fetch failed"
            if (typeof window === 'undefined') {
              resolve({
                get: () => Promise.resolve(() => () => null),
                init: () => {},
              });
              return;
            }
            // 2. Client-side: Load the remote script dynamically
            const remoteUrl = 'http://localhost:3001/_next/static/chunks/remoteEntry.js';
            const script = document.createElement('script');
            script.src = remoteUrl;
            script.onload = () => {
              // The remote entry script exposes "cart_app" on the window
              const proxy = {
                get: (request) => window.cart_app.get(request),
                init: (arg) => {
                  try {
                    return window.cart_app.init(arg);
                  } catch (e) {
                    console.log('Remote container already initialized');
                  }
                },
              };
              resolve(proxy);
            };
            script.onerror = () => {
               console.error('Failed to load remote: ' + remoteUrl);
               resolve({
                   get:()=>()=>console.error("Failed to load remote module"),
                   init:()=>{}
               });
            }
            document.head.appendChild(script);
          })`,
        },
        shared: {},
      })
    );

    return config;
  },
};

module.exports = nextConfig;
