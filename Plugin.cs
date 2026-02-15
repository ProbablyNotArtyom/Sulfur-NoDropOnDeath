using System.Reflection;

using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

using UnityEngine;

using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Items;
using PerfectRandom.Sulfur.Core.Units;

//------------------------------------------------------------------------------
// Plugin class

namespace NoDropOnDeath;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInProcess("Sulfur.exe")]
public class Plugin : BaseUnityPlugin
{
	internal static new ManualLogSource Logger;

	private void Awake()
	{
		Logger = base.Logger;

		Harmony val = new Harmony(MyPluginInfo.PLUGIN_GUID);
		Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
	}
}

//------------------------------------------------------------------------------
// Harmony patches

// Prefix patches PerfectRandom.Sulfur.Core.GameManager.ClearPlayerInventoryAndResources() to make it do nothing
// This method is only called when the player dies and when the player exits to the main menu from within a level, both of which are cases we want to change
// All other times the game wants to clear the inventory, it completely deletes the EquipmentManager and makes a new one, which this won't effect
[HarmonyPatch(typeof(GameManager), "ClearPlayerInventoryAndResources")]
public class Patch_NoDropOnDeath_ClearPlayerInventoryAndResources
{
	[HarmonyPrefix]
	public static bool Prefix()
	{
		Plugin.Logger.LogInfo("Intercepting attempt to clear player inventory, skipping");
		return false;	// Signal Harmony to completely skip the original method by returning false
	}
}

// Patches PerfectRandom.Sulfur.Core.Items.LootManager.AddToChurchCollection() to make it do nothing
// Since we never loose anything on death, there should never be a reason for the collection box to be filled
[HarmonyPatch(typeof(LootManager), "AddToChurchCollection")]
public class Patch_NoDropOnDeath_AddToChurchCollection
{
	[HarmonyPrefix]
	public static bool Prefix()
	{
		Plugin.Logger.LogInfo("Intercepting attempt to populate collection box, skipping");
		return false;	// Signal Harmony to completely skip the original method by returning false
	}
}

//------------------------------------------------------------------------------
