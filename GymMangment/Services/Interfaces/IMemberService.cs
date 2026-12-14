using GymMangment.ViewModels.Members;

namespace GymMangment.Services.Interfaces
{
    public interface IMemberService
    {
        Task<MemberToUpdateViewModel?> GetMemberForEditAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default);
        Task<MemberToDeleteViewModel?> GetMemberForDeleteAsync(int id, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

    }
}
