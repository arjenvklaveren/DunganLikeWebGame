namespace DunganLikeWebGame.Entities
{
    public class PuckLootCrate
    {
        //Entity properties
        public int Id { get; set; }
        public int OddsTickets { get; set; }

        //Foreign keys
        public int LootCrateId { get; set; }
        public int PuckDefinitionId { get; set; }

        //Navigation properties
        public LootCrate? LootCrate { get; set; }
        public PuckDefinition? PuckDefinition { get; set; }
    }
}