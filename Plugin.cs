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

// Prefix patches PerfectRandom.Sulfur.Core.Items.LootManager.ClearAllResources() to make it do nothing
// This method is called on MEDIUM and HARD difficulties to clear the player's ammo and sulfcoin
[HarmonyPatch(typeof(LootManager), "ClearAllResources")]
public class Patch_NoDropOnDeath_ClearAllResources
{
	[HarmonyPrefix]
	public static bool Prefix()
	{
		Plugin.Logger.LogInfo("Intercepting attempt to clear player resources, skipping");
		return false;	// Signal Harmony to completely skip the original method by returning false
	}
}

// Prefix patches PerfectRandom.Sulfur.Core.Items.LootManager.ClearCoinsOnly() to make it do nothing
// This method is called on EASY difficulty to clear the player's sulfcoin while keeping ammo
[HarmonyPatch(typeof(LootManager), "ClearCoinsOnly")]
public class Patch_NoDropOnDeath_ClearCoinsOnly
{
	[HarmonyPrefix]
	public static bool Prefix()
	{
		Plugin.Logger.LogInfo("Intercepting attempt to clear player coins, skipping");
		return false;	// Signal Harmony to completely skip the original method by returning false
	}
}

// - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

// Prefix patches PerfectRandom.Sulfur.Core.Items.LootManager.ClearBackpackAndPaperdoll() to make it do nothing
// This method is called on HARD difficulty to handle death consequences
[HarmonyPatch(typeof(LootManager), "ClearBackpackAndPaperdoll")]
public class Patch_NoDropOnDeath_ClearBackpackAndPaperdoll
{
	[HarmonyPrefix]
	public static bool Prefix()
	{
		Plugin.Logger.LogInfo("Intercepting attempt to clear player inventory, skipping");
		return false;	// Signal Harmony to completely skip the original method by returning false
	}
}

// Prefix patches PerfectRandom.Sulfur.Core.Items.LootManager.Patch_NoDropOnDeath_ClearBackpackOnly() to make it do nothing
// This method is called on MEDIUM difficulty to handle death consequences
[HarmonyPatch(typeof(LootManager), "ClearBackpackOnly")]
public class Patch_NoDropOnDeath_ClearBackpackOnly
{
	[HarmonyPrefix]
	public static bool Prefix()
	{
		Plugin.Logger.LogInfo("Intercepting attempt to clear player backpack, skipping");
		return false;	// Signal Harmony to completely skip the original method by returning false
	}
}

// - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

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
