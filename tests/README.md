# Boarding deadline regression checks

Run `dotnet run --project tests/BoardingDeadline -c Release` from the repository root.
The test links the production deadline policy and covers future departure frames,
zero/unset deadlines, strict minute boundaries, and uint frame wraparound.

The passenger readiness path now uses integer deadline comparisons and a single
component lookup per passenger. It does not change the configured minute units
or require a save migration. No in-game FPS improvement has been measured.
