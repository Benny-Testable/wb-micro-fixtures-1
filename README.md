# cs-switch-large

TDL-416. `src/MicroShop/Fold.cs` holds one `switch` with 1,320 case labels inside a loop. The Roslyn rule CA1508 did not finish on it, so the build ran into the time limit. No tests in this branch. .NET 8.
