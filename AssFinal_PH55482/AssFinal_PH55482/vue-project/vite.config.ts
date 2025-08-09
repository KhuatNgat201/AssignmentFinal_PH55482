// vite.config.ts
import { fileURLToPath, URL } from 'node:url'
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import vueDevTools from 'vite-plugin-vue-devtools'

export default defineConfig({
    plugins: [vue(), vueDevTools()],
    resolve: {
        alias: {
            '@': fileURLToPath(new URL('./src', import.meta.url)),
        },
        // ⬇️ THÊM PHẦN NÀY để tự nhận .ts, .js, .vue, .json
        extensions: ['.mjs', '.js', '.ts', '.jsx', '.tsx', '.json', '.vue']
    },
    build: {
        outDir: '../wwwroot',
        emptyOutDir: true
    },
    server: {
        port: 5173, // frontend dev port
        proxy: {
            '/api': 'http://localhost:5050',
            '/users': 'http://localhost:5050'
        }
    }
});
