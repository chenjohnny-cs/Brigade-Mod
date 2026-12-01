using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Brigade.Content.Items.Armor {

    //[AutoloadEquip(EquipType.Body)]
    internal class OathswornBreastplate : ModItem {

        public override string Texture => $"Terraria/Images/Item_{ItemID.CopperChainmail}";
        public override void SetDefaults() {
            Item.width = 18;
            Item.height = 18;

            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 5);

            Item.defense = 7;
            Item.bodySlot = ArmorIDs.Body.CopperChainmail;
        }
    }
}
