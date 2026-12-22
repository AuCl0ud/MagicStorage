using MagicStorage.Items;
using MagicStorage.Stations;
using SerousCommonLib.API.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MagicStorage.Common.Systems {
	internal partial class MagicRecipes : ModSystem {
		public override void AddRecipes()
		{
			Recipe.Create(ItemID.CookedMarshmallow)
				.AddIngredient(ItemID.Marshmallow)
				.AddCondition(MagicStorageMod.HasCampfire)
				.Register();
		}

		public override void Unload()
		{
			toiletRecipeGroup = null;
			fishingBobberRecipeGroup = null;
		}

		internal static RecipeGroup toiletRecipeGroup;
		internal static RecipeGroup fishingBobberRecipeGroup;

		private static readonly int[] _vanillaItemIDs = Enumerable.Range(1, ItemID.Count - 1).ToArray();

		private static int[] GetItems(int iconicItem, Func<Item, bool> doesItemCount, params int[] ignore) {
			List<int> ids = _vanillaItemIDs
				.Select(static id => ContentSamples.ItemsByType[id])
				.Where(static item => !item.IsAir)
				.Where(doesItemCount)
				.Select(static item => item.type)
				.ToList();

			ids.Remove(iconicItem);
			ids.Insert(0, iconicItem);

			foreach (int id in ignore)
				ids.Remove(id);

			return [.. ids];
		}

		private static int[] GetItems(int startID, int endID) => Enumerable.Range(startID, endID - startID + 1).ToArray();

		public override void AddRecipeGroups()
		{
			ModLoadingProgressHelper.SetLoadingSubProgressText("MagicStorage.MagicRecipes::AddRecipeGroups");

			string any = Language.GetTextValue("LegacyMisc.37");

			int[] items = GetItems(ItemID.Chest, static item => item.createTile > -1 && TileID.Sets.BasicChest[item.createTile]);
			RecipeGroup group = RecipeGroup.Register("MagicStorage:AnyChest", () => $"{any} Chest", items);
			RegisterGroupClone(group, nameof(ItemID.Chest));

			items = new int[] { ItemID.SnowBlock, ItemID.IceBlock, ItemID.PurpleIceBlock, ItemID.PinkIceBlock, ItemID.RedIceBlock };
			group = RecipeGroup.Register("MagicStorage:AnySnowBiomeBlock", () => $"{any} {Language.GetTextValue("Mods.MagicStorage.SnowBiomeBlock")}", items);
			RegisterGroupClone(group, nameof(ItemID.SnowBlock));

			items = new[] { ItemID.Diamond, ModContent.ItemType<ShadowDiamond>() };
			group = RecipeGroup.Register("MagicStorage:AnyDiamond", () => $"{any} {Lang.GetItemNameValue(ItemID.Diamond)}", items);
			RegisterGroupClone(group, nameof(ItemID.Diamond));

			items = GetItems(ItemID.WorkBench, static item => item.createTile is TileID.WorkBenches);
			group = RecipeGroup.Register("MagicStorage:AnyWorkBench", () => $"{any} {Lang.GetItemNameValue(ItemID.WorkBench)}", items);
			RegisterGroupClone(group, nameof(ItemID.WorkBench));

			items = new int[] { ItemID.IronAnvil, ItemID.LeadAnvil };
			group = RecipeGroup.Register("MagicStorage:AnyPreHmAnvil", () => $"{any} {Lang.GetItemNameValue(ItemID.IronAnvil)}", items);
			RegisterGroupClone(group, nameof(ItemID.IronAnvil));

			items = new int[] { ItemID.Bottle, ItemID.PinkVase, ItemID.Mug, ItemID.DynastyCup, ItemID.WineGlass, ItemID.HoneyCup, ItemID.SteampunkCup };
			group = RecipeGroup.Register("MagicStorage:AnyBottle", () => $"{any} {Lang.GetItemNameValue(ItemID.Bottle)}", items);
			RegisterGroupClone(group, nameof(ItemID.Bottle));

			items = GetItems(ItemID.MetalSink, static item => item.createTile is TileID.Sinks);
			group = RecipeGroup.Register("MagicStorage:AnySink", () => $"{any} {Lang.GetItemNameValue(ItemID.MetalSink)}", items);
			RegisterGroupClone(group, nameof(ItemID.MetalSink));

			items = GetItems(ItemID.WoodenTable, static item => item.createTile is TileID.Tables or TileID.Tables2);
			group = RecipeGroup.Register("MagicStorage:AnyTable", () => $"{any} {Lang.GetItemNameValue(ItemID.WoodenTable)}", items);
			RegisterGroupClone(group, nameof(ItemID.WoodenTable));

			items = new int[] { ItemID.CookingPot, ItemID.Cauldron };
			group = RecipeGroup.Register("MagicStorage:AnyCookingPot", () => $"{any} {Lang.GetItemNameValue(ItemID.CookingPot)}", items);
			RegisterGroupClone(group, nameof(ItemID.CookingPot));

			items = new int[] { ItemID.MythrilAnvil, ItemID.OrichalcumAnvil };
			group = RecipeGroup.Register("MagicStorage:AnyHmAnvil", () => $"{any} {Lang.GetItemNameValue(ItemID.MythrilAnvil)}", items);
			RegisterGroupClone(group, nameof(ItemID.MythrilAnvil));

			items = new int[] { ItemID.AdamantiteForge, ItemID.TitaniumForge };
			group = RecipeGroup.Register("MagicStorage:AnyHmFurnace", () => $"{any} {Lang.GetItemNameValue(ItemID.AdamantiteForge)}", items);
			RegisterGroupClone(group, nameof(ItemID.AdamantiteForge));

			items = GetItems(ItemID.Bookcase, static item => item.createTile is TileID.Bookcases);
			group = RecipeGroup.Register("MagicStorage:AnyBookcase", () => $"{any} {Lang.GetItemNameValue(ItemID.Bookcase)}", items);
			RegisterGroupClone(group, nameof(ItemID.Bookcase));

			items = GetItems(ItemID.Tombstone, static item => item.createTile is TileID.Tombstones);
			group = RecipeGroup.Register("MagicStorage:AnyTombstone", () => $"{any} {Lang.GetItemNameValue(ItemID.Tombstone)}", items);
			RegisterGroupClone(group, nameof(ItemID.Tombstone));

			items = GetItems(ItemID.Campfire, static item => item.createTile is TileID.Campfire);
			group = RecipeGroup.Register("MagicStorage:AnyCampfire", () => $"{any} {Lang.GetItemNameValue(ItemID.Campfire)}", items);
			RegisterGroupClone(group, nameof(ItemID.Campfire));

			items = GetItems(ItemID.Toilet, static item => item.createTile is TileID.Toilets);
			toiletRecipeGroup = group = RecipeGroup.Register("MagicStorage:AnyToilet", () => $"{any} {Lang.GetItemNameValue(ItemID.Toilet)}", items);
			RegisterGroupClone(group, nameof(ItemID.Toilet));

			items = GetItems(startID: ItemID.FishingBobber, endID: ItemID.FishingBobberGlowingRainbow);
			fishingBobberRecipeGroup = group = RecipeGroup.Register("MagicStorage:AnyFishingBobber", () => $"{any} {Lang.GetItemNameValue(ItemID.FishingBobber)}", items);
			RegisterGroupClone(group, nameof(ItemID.FishingBobber));

			items = new[] { ModContent.ItemType<DemonAltar>(), ModContent.ItemType<CrimsonAltar>() };

			//Support the Demon/Crimson Altar items from Fargo's Mutants Mod
			if (ModLoader.TryGetMod("Fargowiltas", out Mod Fargowiltas)) {
				Array.Resize(ref items, items.Length + 2);
				items[^2] = Fargowiltas.Find<ModItem>("DemonAltar").Type;
				items[^1] = Fargowiltas.Find<ModItem>("CrimsonAltar").Type;
			}

			//Support the Corrupt/Crimson Altar items from LuiAFK Reborn
			if (ModLoader.TryGetMod("miningcracks_take_on_luiafk", out Mod LuiAFK)) {
				Array.Resize(ref items, items.Length + 2);
				items[^2] = LuiAFK.Find<ModItem>("CorruptionAltar").Type;
				items[^1] = LuiAFK.Find<ModItem>("CrimsonAltar").Type;
			}

			group = RecipeGroup.Register("MagicStorage:AnyDemonAltar", () => $"{any} {Language.GetTextValue("MapObject.DemonAltar")}", items);

			items = new int[] { ItemID.SilverBar, ItemID.TungstenBar };
			group = RecipeGroup.Register("MagicStorage:AnySilverBar", () => $"{any} {Lang.GetItemNameValue(ItemID.SilverBar)}", items);
			RegisterGroupClone(group, nameof(ItemID.SilverBar));

			items = new int[] { ItemID.MythrilBar, ItemID.OrichalcumBar };
			group = RecipeGroup.Register("MagicStorage:AnyMythrilBar", () => $"{any} {Lang.GetItemNameValue(ItemID.MythrilBar)}", items);
			RegisterGroupClone(group, nameof(ItemID.MythrilBar));

			items = new int[] { ItemID.DemoniteBar, ItemID.CrimtaneBar };
			group = RecipeGroup.Register("MagicStorage:AnyDemoniteBar", () => $"{any} {Lang.GetItemNameValue(ItemID.DemoniteBar)}", items);
			RegisterGroupClone(group, nameof(ItemID.DemoniteBar));

			ModLoadingProgressHelper.SetLoadingSubProgressText("");
		}

		private static void RegisterGroupClone(RecipeGroup original, string groupName) {
			RecipeGroup group = RecipeGroup.Register(groupName, original.GetText, original.Items.ToArray());
			foreach (int item in group.Items)
				if (!original.Contains(item))
					original.Add(item);
		}
	}
}
