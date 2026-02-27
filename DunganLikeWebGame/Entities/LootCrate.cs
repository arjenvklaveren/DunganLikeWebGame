namespace DunganLikeWebGame.Entities
{
    public class LootCrate
    {
        //Entity properties
        public int Id { get; set; }
        public int Price { get; set; }
        public int RewardAmount { get; set; }
        public string ImageUrl { get; set; } = "";

        //Foreign keys

        //Navigation properties
        public List<PuckLootCrate> LootCratePucks { get; set; } = [];
    }
}