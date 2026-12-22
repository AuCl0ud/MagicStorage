using MagicStorage.Common.Systems;
using Microsoft.Xna.Framework;
using SerousCommonLib.API;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using OnItemSlot = Terraria.UI.On_ItemSlot;

namespace MagicStorage.Edits {
	internal class ItemSlotDetours : Edit {
		public override void LoadEdits()
		{
			OnItemSlot.MouseHover_ItemArray_int_int += ItemSlot_MouseHover_ItemArray_int_int;
			OnItemSlot.LeftClick += ItemSlot_LeftClick;
			OnItemSlot.RightClick += ItemSlot_RightClick;
			OnItemSlot.OverrideHover += ItemSlot_OverrideHover;
			OnItemSlot.OverrideLeftClick += ItemSlot_OverrideLeftClick;
		}

		private void ItemSlot_MouseHover_ItemArray_int_int(OnItemSlot.orig_MouseHover_ItemArray_int_int orig, Item[] inv, int context, int slot) {
			if (!PreventActions())
				orig(inv, context, slot);
		}

		private void ItemSlot_LeftClick(OnItemSlot.orig_LeftClick orig, Item[] inv, int context, int slot) {
			if (!PreventActions())
				orig(inv, context, slot);
		}

		private void ItemSlot_RightClick(OnItemSlot.orig_RightClick orig, Item[] inv, int context, int slot) {
			if (!PreventActions())
				orig(inv, context, slot);
		}

		private void ItemSlot_OverrideHover(OnItemSlot.orig_OverrideHover orig, Item[] inv, int context, int slot) {
			if (!PreventActions())
				orig(inv, context, slot);
		}

		private bool ItemSlot_OverrideLeftClick(OnItemSlot.orig_OverrideLeftClick orig, Item[] inv, int context, int slot) {
			return !PreventActions() && orig(inv, context, slot);
		}

		public static bool PreventActions() {
			if (!Main.playerInventory || Main.ingameOptionsWindow || MagicUI.uiInterface?.CurrentState is null || !Main.instance.IsActive || MagicUI.blockItemSlotActionsDetour)
				return false;

			UIElement element = MagicUI.uiInterface.CurrentState.GetElementAt(new Vector2(Main.mouseX, Main.mouseY));

			if (element is null || object.ReferenceEquals(element, MagicUI.uiInterface.CurrentState))
				return false;  //Not hovering over an element in the state

			bool panelDetected = false;

			while (element.Parent is not null) {
				if (element is UIPanel)
					panelDetected = true;

				element = element.Parent;
			}

			return panelDetected && object.ReferenceEquals(element, MagicUI.uiInterface.CurrentState);
		}

		public override void UnloadEdits()
		{
			OnItemSlot.MouseHover_ItemArray_int_int -= ItemSlot_MouseHover_ItemArray_int_int;
			OnItemSlot.LeftClick -= ItemSlot_LeftClick;
			OnItemSlot.RightClick -= ItemSlot_RightClick;
			OnItemSlot.OverrideHover -= ItemSlot_OverrideHover;
			OnItemSlot.OverrideLeftClick -= ItemSlot_OverrideLeftClick;
		}
	}
}
