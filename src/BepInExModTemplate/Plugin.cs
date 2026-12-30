using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace BepInExModTemplate;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public partial class Plugin : BasePlugin
{
  public override void Load()
  {
    Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
  }
}
