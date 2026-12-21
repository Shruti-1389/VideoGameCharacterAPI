namespace VideoGameCharacterAPI.Model
{
    public class Character
    {
        public int Id { get; set; }=Guid.NewGuid().GetHashCode();   
        public string Name { get; set; }= string.Empty;
        public string Game { get; set; }
        public string Role { get; set; }

    }
}
