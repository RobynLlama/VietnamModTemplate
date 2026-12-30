# BepInExModTemplate

Describe your project here!

## Template Instructions

You can remove this section after you've set up your project.

Next steps:

- Create a copy of the `Config.Build.user.props.template` file and name it `Config.Build.user.props`
- Open the copied file and change the `BepinDir` field to point to your BepInEx folder, either in the game directory or, if using a mod manager, one of your mod profiles. It doesn't matter which just as long as the game has been launched at least once since you installed BepInEx so it was allowed to generate the IL2CPP interop assemblies. Modding is impossible without these!
- Run `dotnet build` to build a debug version of your mod. If you get any errors here then you likely did not properly name the config file, incorrectly copied your BepinDir, or those are all correct but BepInEx was never allowed to generate the interop assemblies from a game launch. You can troubleshoot those in this order:
  - Ensure that the Config file is exactly named `Config.Build.user.props`. Windows may hide file extensions and make it look named correctly when it is not. Google says you can try this: open File Explorer and select View > Show > File name extensions
  - Make sure the path inside `BepinDir` in your config file points to the BepInEx folder, not plugins or any other folder inside it. You're looking at the correct folder if you see "unity-libs" and "interop" and "core" when the folder is open. Note that "unity-libs" and "interop" only exist if you've launched the game at least once since installing BepInEx to its current location
  - If the rest of your setup appears correct, try launching the game once and checking that the special folders "interop" and "unity-libs" exist within your BepInEx folder then try building again
- Replace `LICENSE` with a proper license for your mod. If you're not sure, then there is a link to a guide included inside the file itself.
  - Remember that while choosing no license at all is a valid choice, it does mean the default assumption of "all rights reserved" will be in effect and if you stop being able to update your mod, nobody else can take over working on it for you. Try to pick a permissive license such as BSD-3 Clause, L/GPLv3 or MIT to let other modders utilize your work and help the community
