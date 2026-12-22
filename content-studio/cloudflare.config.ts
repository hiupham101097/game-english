import { bindings, defineConfig } from "cf/config";
export default defineConfig({
  worker: {
    name: "english-adventure-studio",
    entrypoint: "./worker.mjs",
    compatibilityDate: "2026-12-16",
    compatibilityFlags: ["nodejs_compat"],
    assets: {runWorkerFirst: true, htmlHandling: "none"},
    env: {
      ASSETS: bindings.assets(),
      AI: bindings.ai(),
      DB: bindings.d1({name:"english-adventure-content"}),
      STUDIO_PASSWORD: bindings.secret(),
      GEMINI_LEARNING_MODEL: bindings.text("gemini-3.1-flash-lite"),
      GAME_SYNC_TOKEN: bindings.secret(),
    },
  },
});
