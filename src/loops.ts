/** Planted for TDL-400: a labelled loop with "continue outer" and "break outer". */
export function sumUntilLimit(rows: number[][]): number {
  let total = 0;
  outer: for (const row of rows) {
    for (const value of row) {
      if (value < 0) continue outer;
      if (value > 99) break outer;
      total += value;
    }
  }
  return total;
}

/** Planted for TDL-400: nested loops without braces. */
export function countCells(rows: number, columns: number): number {
  let count = 0;
  for (let r = 0; r < rows; r++) for (let c = 0; c < columns; c++) count += 1;
  return count;
}

/** Planted for TDL-400: a loop directly under an "if" without braces. */
export function sumWhen(enabled: boolean, values: number[]): number {
  let total = 0;
  if (enabled) for (const value of values) total += value;
  else total = -1;
  return total;
}
