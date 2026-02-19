using DunganLikeWebGame.Objects.Enums;

namespace DunganLikeWebGame.Entities
{
    public class PuckDefinition
    {
        //Entity Properties
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public PuckType PuckType { get; set; }
        public int PowerLevel { get; set; }
        public string ImageUrl { get; set; } = "";

        //Foreign keys

        //Navigation properties

    }
}