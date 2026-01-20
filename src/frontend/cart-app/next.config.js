process.env.NEXT_PRIVATE_LOCAL_WEBPACK = 'true';
/** @type {import('next').NextConfig} */
const NextFederationPlugin = require('@module-federation/nextjs-mf');

const nextConfig = {
  output: 'standalone',
  env: {
    NEXT_PUBLIC_API_GATEWAY_URL: process.env.NEXT_PUBLIC_API_GATEWAY_URL || 'http://localhost:5000',
  },
  webpack(config, options) {
    config.output.publicPath = 'auto'; // Fix for "Automatic publicPath is not supported"

    config.plugins.push(
      new NextFederationPlugin({
        name: 'cart_app',
        filename: 'static/chunks/remoteEntry.js',
        exposes: {
          './Cart': './src/components/CartList.tsx',
        },
        shared: {},
      })
    );

    return config;
  },
  async headers() {
    return [
      {
        source: '/:path*',
        headers: [
          {
            key: 'Access-Control-Allow-Origin',
            value: '*',
          },
          {
            key: 'Access-Control-Allow-Methods',
            value: 'GET, OPTIONS, PATCH, DELETE, POST, PUT',
          },
          {
            key: 'Access-Control-Allow-Headers',
            value: 'X-CSRF-Token, X-Requested-With, Accept, Accept-Version, Content-Length, Content-MD5, Content-Type, Date, X-Api-Version',
          },
        ],
      },
    ];
  },
};

module.exports = nextConfig;
