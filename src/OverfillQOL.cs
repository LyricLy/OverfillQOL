using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.Reflection;

namespace OverfillQOL;

[BepInPlugin(GUID, Name, Version)]
public class OverfillQOL : BaseUnityPlugin
{
    public const string Name = "Overfill QOL";
    public const string Version = "1.0.1";
    public const string GUID = "com.lyricly.overfillqol";

    internal static new ManualLogSource Logger = null!;
    readonly Harmony _harmony = new(GUID);

    public void Awake()
    {
        Logger = base.Logger;
        _harmony.PatchAll(typeof(Patches));
        Logger.LogInfo($"Plugin {Name} is loaded!");
    }
}
