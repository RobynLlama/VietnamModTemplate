# BepInExModTemplate

Describe your project here!

## Installing from this repository

If you are reading this on the github repository, you may download and install this template for use by cloning it with git `git clone https://github.com/RobynLlama/VietnamModTemplate.git`. Afterwards open a commandline inside the template where you can see this file, `README.MD` and run `dotnet new install .` this will install the template for use anywhere on your system.

If you are updating the template from a previous install then use `dotnet new install . --force` to overwrite the previous template or uninstall it first then install the new one.

### Using this template once installed

Once you've completed the install steps above you can make a new project by

- Create a folder with the name of your mod. For best results your folder should be in CamelCase with no spaces. Example: `MyCoolVietnamMod`
- inside that folder run `dotnet new vietnammod --guid [INSERT YOUR GUID HERE]`
  - If you are confused what to put in the guid field it should be any unique text with no spaces. This will be the identifier BepInEx uses for your mod under the hood. Some modders recommend using a reverse domain name notation based on where it will be hosted such as com.github.Username.ModName so if I were to make this mod I'd use `com.github.RobynLlama.MyCoolVietnamMod` but its acceptable to put anything here. Other modders suggest using self.Username.ModName. If you aren't planning to use github and you want to keep it simple then just go with Username.ModName so mine would be `RobynLlama.MyCoolVietnamMod`.

## Template Instructions

Make sure to remove this and the above section once your mod is setup and replace it with a description of your mod and instructions on how to use it!

Next steps:

Replace `LICENSE` with a proper license for your mod. If you're not sure which one to choose, then there is a link to a guide included inside the file itself.

Remember that while choosing no license at all is a valid choice, it does mean the default assumption of "all rights reserved" will be in effect and if you stop being able to update your mod, nobody else can take over working on it for you. Try to pick a permissive license such as BSD-3 Clause, L/GPLv3 or MIT to let other modders utilize your work and help the community
