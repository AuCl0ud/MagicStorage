#nullable enable
using SerousCommonLib.API;
using Terraria;
using Terraria.DataStructures;
using OnPlayer = Terraria.On_Player;

namespace MagicStorage.Edits;

public class CatchExtraCraftsDetour : Edit
{
	public override void LoadEdits()
	{
		OnPlayer.QuickSpawnItem_IEntitySource_int_int += OnPlayerQuickSpawnItem_IEntitySource_int_int;
	}

	public override void UnloadEdits()
	{
		OnPlayer.QuickSpawnItem_IEntitySource_int_int -= OnPlayerQuickSpawnItem_IEntitySource_int_int;
	}

	private void OnPlayerQuickSpawnItem_IEntitySource_int_int(OnPlayer.orig_QuickSpawnItem_IEntitySource_int_int orig,
		Player self, IEntitySource source, int type, int stack)
	{
		if (!CraftingGUI.CatchDroppedItems) {
			orig(self, source, type, stack);
			return;
		}

		Item item = new(type, stack);
		CraftingGUI.DroppedItems ??= new();
		CraftingGUI.DroppedItems.Add(item);
	}
}
