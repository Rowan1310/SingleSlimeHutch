
# SingleSlimeHutch

Target game reference:
Stardew Valley 1.6.15.3 (build 26177).

## Features

- Maximum one slime per Slime Hutch.
- Produces 10 Slime Balls when water is available.
- Each Slime Ball yields 50-70 Slime.
- Retains vanilla collection effects and Petrified Slime drop logic.

## Build

Place the seven reference DLLs inside game-libs/.

Run:

dotnet build SingleSlimeHutch.csproj --configuration Release

## Testing

This is an initial implementation.

It still needs:
- Successful GitHub Actions build.
- Android SMAPI loading test.
- Slime population test.
- Slime Ball production test.
- Slime quantity test.

Existing saves with more than one slime are not automatically culled.
