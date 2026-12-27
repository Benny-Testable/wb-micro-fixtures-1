import { describe, expect, it } from "vitest";
import { countCells, sumUntilLimit, sumWhen } from "../src/loops";

describe("loops", () => {
  it("skips a row at a negative value and stops at a value above 99", () => {
    expect(sumUntilLimit([[1, -1, 5], [2], [100], [7]])).toBe(3);
  });
  it("counts the cells", () => {
    expect(countCells(2, 3)).toBe(6);
  });
  it("sums only when enabled", () => {
    expect(sumWhen(true, [1, 2])).toBe(3);
    expect(sumWhen(false, [1, 2])).toBe(-1);
  });
});
