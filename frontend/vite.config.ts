import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv, type Plugin } from 'vite'

// Build only: the inline script Vite adds in development would be blocked.
function contentSecurityPolicy(apiUrl: string): Plugin {
  const policy = [
    "default-src 'self'",
    `connect-src ${new URL(apiUrl).origin}`,
    "object-src 'none'",
    "base-uri 'none'",
    "form-action 'self'",
  ].join('; ')

  return {
    name: 'content-security-policy',
    apply: 'build',
    transformIndexHtml: () => [
      {
        tag: 'meta',
        attrs: { 'http-equiv': 'Content-Security-Policy', content: policy },
        injectTo: 'head-prepend',
      },
    ],
  }
}

// The API's CORS policy allows only this port.
const server = { port: 5173, strictPort: true }

export default defineConfig(({ mode, isPreview }) => {
  const apiUrl = loadEnv(mode, import.meta.dirname).VITE_API_URL

  if (isPreview) {
    return { preview: server }
  }

  if (!apiUrl) {
    throw new Error('VITE_API_URL is not set. Copy .env.example to .env.local (see README, Getting started).')
  }

  return { plugins: [react(), contentSecurityPolicy(apiUrl)], server }
})
