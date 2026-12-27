import { defineConfig } from "vitest/config";

export default defineConfig({
  test: {
    // Planted for TDL-397: one process for each test file, so a lost process takes only its own file with it.
    pool: "forks",
    include: ["test/**/*.test.ts"],
    coverage: {
      provider: "v8",
      include: ["src/**/*.ts"],
    },
  },
});
