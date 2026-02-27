using DunganLikeWebGame.Objects.Enums;

namespace DunganLikeWebGame.Entities
{
    public class PuckOwned
    {
        //Entity properties
        public int Id { get; set; }

        //Foreign keys
        public int OwnerId { get; set; }
        public int PuckDefinitionId { get; set; }

        //Navigation properties
        public User? Owner { get; set; }
        public PuckDefinition? PuckDefinition { get; set; }
    }
}