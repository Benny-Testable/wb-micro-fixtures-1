import { describe, expect, it } from "vitest";

/** Planted for TDL-397: the test process dies, as it does when Node runs out of memory. */
describe("lost worker", () => {
  it("passes first", () => {
    expect(1 + 1).toBe(2);
  });
  it("ends the process", () => {
    process.kill(process.pid, "SIGKILL");
  });
});
