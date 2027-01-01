# oni-dehydrator-plumbing

An Oxygen Not Included mod that gives the Dehydrator a liquid output pipe, so that emptying it no
longer spills 6 kg of water on the kitchen floor.

**What changes:**

- The Dehydrator has a liquid output port on its bottom middle cell, shared with the automation
  port. The water from each batch goes into it as soon as the batch finishes, at 95 °C. A liquid
  bridge centred on the port stays within the building's width.
- Like other plumbed buildings, it needs a pipe on that port. Without one, or while the pipe at the
  port is full, it does not cook. **Dehydrators already in a colony stop until they are plumbed.**
- Emptying it yields only the food.
- Deconstructing it, or using _Empty Storage_, still drops any water that has not yet left.

**Requirements:**

- .NET 10 SDK.
- Oxygen Not Included installed. If it is not at the default path in the `.csproj`, pass
  `-p:OniManaged="<game folder>\OxygenNotIncluded_Data\Managed"` to `dotnet build`.
- No NuGet packages. The mod references the game's own Harmony.

**Build and deploy:**

    dotnet build -c Release

The build copies `DehydratorPlumbing.dll`, `mod.yaml` and `mod_info.yaml` to
`Documents\Klei\OxygenNotIncluded\mods\Dev\oni-dehydrator-plumbing`.

**Check it worked:**

1. Enable _Dehydrator Plumbing_ in the _Mods_ screen and load a colony.
2. Search `Player.log` for `[oni-dehydrator-plumbing] OnLoad`.
3. An unplumbed Dehydrator should report that it has no liquid output pipe.
4. Connect a pipe and run a batch. The water should leave through the pipe, and the duplicant who
   empties the Dehydrator should bring out only the food.
