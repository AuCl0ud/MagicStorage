using MagicStorage.Common.Systems;
using MagicStorage.Components;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using SerousCommonLib.API;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace MagicStorage.Edits {
	internal class QuickStackILEdit : Edit {
		public override void LoadEdits() {
			IL_QuickStacking.QuickStackToNearbyChests_Player_SourceInventory_bool += StackBeforeRestore;
		}

		public override void UnloadEdits() {
			IL_QuickStacking.QuickStackToNearbyChests_Player_SourceInventory_bool -= StackBeforeRestore;
		}

		private static void StackBeforeRestore(ILContext il) {
			var cursor = new ILCursor(il);
			cursor.GotoNext(i => i.MatchCall<QuickStacking>("RestoreToPlayer"));
			cursor.Emit(OpCodes.Ldarg_0);
			cursor.Emit(OpCodes.Ldarg_1);
			cursor.EmitDelegate(TryStorageQuickStack);
		}

		private static void TryStorageQuickStack(Player player, QuickStacking.SourceInventory inventory) {
			var centers = player.GetNearbyCenters().ToArray();
			if (centers.Length == 0)
				return;

			using var _ = SecuritySystem.CreateAccessContext(player.whoAmI);
			for (int i = 0; i < inventory.numItems; i++) {
				Item item = inventory.items[i];
				if (!inventory.transferBlocked[i] && !item.IsAir && !item.favorited && !item.IsACoin)
					TryItemTransfer(player, item, centers);
			}
		}

		private static bool TryItemTransfer(Player player, Item item, IEnumerable<TEStorageCenter> centers) {
			// NOTE: in 1.4.4, sounds aren't played from quick stacking due to the new particle system being used instead
			bool playSound = false;
			int type = item.type;
			bool success = Netcode.TryQuickStackItemIntoNearbyStorageSystems(player.Center, centers, item, ref playSound);

			if (success) {
				if (Main.netMode == NetmodeID.SinglePlayer) {
					// Refresh the UI since the item was quick stacked
					if (MagicUI.uiInterface.CurrentState is not null)
						MagicUI.SetNextCollectionsToRefresh(type);
				} else if (Main.netMode == NetmodeID.Server) {
					// Inform the client of the quick stack result so that their UI can be refreshed
					ModPacket packet = MagicStorageMod.Instance.GetPacket();
					packet.Write((byte)MessageType.ServerQuickStackToStorageResult);
					packet.Write(playSound);
					packet.Write(type);
					packet.Send(toClient: player.whoAmI);
				}
			}

			return success;
		}
	}
}
