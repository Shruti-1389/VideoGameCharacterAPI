using VideoGameCharacterAPI.Model;

namespace VideoGameCharacterAPI.Repositories
{
    public class VideoGameCharacter : IVideoGameCharacter
    {
        public List<Model.Character> GetCharacters()
        {
            return new List<Model.Character>
            {
                new Model.Character { Id = 1, Name = "Mario", Game = "Super Mario Bros.", Role = "Protagonist" },
                new Model.Character { Id = 2, Name = "Link", Game = "The Legend of Zelda", Role = "Protagonist" },
                new Model.Character { Id = 3, Name = "Master Chief", Game = "Halo", Role = "Protagonist" },
                new Model.Character { Id = 4, Name = "Lara Croft", Game = "Tomb Raider", Role = "Protagonist" },
                new Model.Character { Id = 5, Name = "Kratos", Game = "God of War", Role = "Protagonist" }
            };
        }

        Task<Character> IVideoGameCharacter.AddCharacter(Character character)
        {
            return Task.FromResult(character);  
        }

        Task<bool> IVideoGameCharacter.DeleteCharacter(int id)
        {
            throw new NotImplementedException();
        }

        Task<Character> IVideoGameCharacter.GetCharacterById(int id)
        {
            return Task.FromResult(GetCharacters().FirstOrDefault(c => c.Id == id));
        }

        Task<List<Character>> IVideoGameCharacter.GetCharacters()
        {
            return Task.FromResult(GetCharacters());
        }

        Task<Character> IVideoGameCharacter.UpdateCharacter(int id, Character character)
        {
            throw new NotImplementedException();
        }
    }
}
