namespace VideoGameCharacterAPI.Repositories
{
    public interface IVideoGameCharacter
    {
        Task<List<Model.Character>> GetCharacters();
        Task<Model.Character> GetCharacterById(int id);
        Task<Model.Character> AddCharacter(Model.Character character);
        Task<Model.Character> UpdateCharacter(int id, Model.Character character);
        Task<bool> DeleteCharacter(int id);
    }
}
