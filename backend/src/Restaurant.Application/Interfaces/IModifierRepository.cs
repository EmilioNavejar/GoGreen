using Restaurant.Domain.Entities;

namespace Restaurant.Application.Interfaces
{
    public interface IModifierRepository
    {
        Task<List<ModifierGroup>> GetAllGroupsAsync();
        Task<ModifierGroup> CreateGroupAsync(ModifierGroup group);
        Task<ModifierGroup> UpdateGroupAsync(ModifierGroup group);
        Task DeleteGroupAsync(int id);
    }
}