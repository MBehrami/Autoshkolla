// Plugins
import Components from 'unplugin-vue-components/vite'
import Vue from '@vitejs/plugin-vue'
import Vuetify, { transformAssetUrls } from 'vite-plugin-vuetify'
import ViteFonts from 'unplugin-fonts/vite'

// Utilities
import { defineConfig } from 'vite'
import { fileURLToPath, URL } from 'node:url'

// Vuetify 4 utility classes are no longer !important. Putting our own CSS in Vuetify's
// 'vuetify-overrides' layer keeps them winning over it, as in Vuetify 3.
const srcDir = fileURLToPath(new URL('./src/', import.meta.url)).replace(/\\/g, '/').toLowerCase()
const layerAppCss = {
  postcssPlugin: 'layer-app-css',
  Once(root, { AtRule }) {
    const file = (root.source?.input.file || '').replace(/\\/g, '/').toLowerCase()
    if (!file.startsWith(srcDir) || file.includes('/styles/vuetify-v3-compat.css') || !root.nodes.length) return
    const layer = new AtRule({ name: 'layer', params: 'vuetify-overrides' })
    layer.append([...root.nodes])
    root.append(layer)
  },
}

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [
    Vue({
      template: { transformAssetUrls }
    }),
    Vuetify({ autoImport: true }),
    Components(),
    ViteFonts({
      google: {
        families: [{
          name: 'Inter',
          styles: 'wght@100;300;400;500;600;700;800;900',
        }],
      },
    }),
  ],
  define: { 'process.env': {} },
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url))
    },
    extensions: [
      '.js',
      '.json',
      '.jsx',
      '.mjs',
      '.ts',
      '.tsx',
      '.vue',
    ],
  },
  server: {
    port: 3000,
  },
  // Vuetify 4: keeps overlays inside dialogs stacking correctly in dev mode
  optimizeDeps: {
    include: [
      'vuetify/components/VOverlay',
      'vuetify/components/VDialog',
      'vuetify/components/VMenu',
      'vuetify/components/VSelect',
      'vuetify/components/VTooltip',
    ],
  },
  css: {
    postcss: { plugins: [layerAppCss] },
    preprocessorOptions: {
      sass: {
        api: 'modern-compiler',
      },
    },
  },
})
