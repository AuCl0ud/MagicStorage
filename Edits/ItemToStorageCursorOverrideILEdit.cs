using SerousCommonLib.API;
using Terraria;
using Terraria.UI;

namespace MagicStorage.Edits {
	internal class ItemToStorageCursorOverrideILEdit : Edit {
		public override void LoadEdits() {
			On_ItemSlot.GetAlternateClickAction += GetStorageAction;
		}

		public override void UnloadEdits() {
			On_ItemSlot.GetAlternateClickAction -= GetStorageAction;
		}

		private static ItemSlot.AlternateClickAction? GetStorageAction(On_ItemSlot.orig_GetAlternateClickAction orig, Item[] inv, int context, int slot) {
			if (context is ItemSlot.Context.InventoryItem or ItemSlot.Context.InventoryCoin or ItemSlot.Context.InventoryAmmo
				&& ItemSlot.ShiftInUse && !ItemSlot.ControlInUse && !inv[slot].IsAir && !inv[slot].favorited
				&& StoragePlayer.LocalPlayer.ViewingStorage().X >= 0)
				return ItemSlot.AlternateClickAction.TransferToChest;

			return orig(inv, context, slot);
		}
	}
}
