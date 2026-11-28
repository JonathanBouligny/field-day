// Ok so normally when we import we get the types imported as well. However this file is loaded everytime the dev
// server loads and if we imported we would load unnecessary dependencies
// so instead we use this very rare hint to tell the compiler where the types are
/// <reference types="vitest/config" />
import react from "@vitejs/plugin-react";
import { defineConfig } from "vite";

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: { proxy: { "/api": "http://localhost:5049" } },
  test: {
    environment: "jsdom",
    globals: true,
    setupFiles: "./src/setupTests.ts",
  },
});
