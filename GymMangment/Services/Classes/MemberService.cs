using GymMangment.Entities;
using GymMangment.Repositories.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels;
using Microsoft.EntityFrameworkCore;
using static GymMangment.Entities.BaseEntity;

namespace GymMangment.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberRepository;

        public MemberService(IGenericRepository<Member> memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<MemberToUpdateViewModel?> GetMemberForEditAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null)
                return null;

            return new MemberToUpdateViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address?.BuildingNumber ?? 0,
                Street = member.Address?.Street ?? string.Empty,
                City = member.Address?.City ?? string.Empty
            };
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null)
                return false;

            member.Name = model.Name;
            member.Email = model.Email;
            member.Phone = model.Phone;

            member.Address ??= new Address();
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.Street = model.Street;
            member.Address.City = model.City;

            _memberRepository.Update(member);

            try
            {
                await _memberRepository.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<MemberToDeleteViewModel?> GetMemberForDeleteAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null)
                return null;

            var activeOrLatestMembership = member.Memberships?
                .OrderByDescending(m => m.Id)
                .FirstOrDefault();

            return new MemberToDeleteViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                PlanName = activeOrLatestMembership?.Plan?.Name,
                MembershipStatus = activeOrLatestMembership?.Status.ToString()
            };
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null)
                return false;

            _memberRepository.Delete(member);

            try
            {
                await _memberRepository.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            var result = new List<MemberViewModel>();
            foreach (var member in members)
            {
                result.Add(new MemberViewModel
                {
                    Id = member.Id,
                    Name = member.Name,
                    Email = member.Email,
                    Phone = member.Phone,
                    Gender = member.Gender.ToString()
                });
            }

            return result;
        }


        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var member = new Member
            {
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                Phone = model.Phone.Trim(),
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street.Trim(),
                    City = model.City.Trim()
                }
            };

            await _memberRepository.AddAsync(member, ct);

            try
            {
                await _memberRepository.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null)
                return null;

            var addressParts = new List<string>();
            if (member.Address?.BuildingNumber > 0)
                addressParts.Add(member.Address.BuildingNumber.ToString());
            if (!string.IsNullOrWhiteSpace(member.Address?.Street))
                addressParts.Add(member.Address.Street);
            if (!string.IsNullOrWhiteSpace(member.Address?.City))
                addressParts.Add(member.Address.City);

            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = addressParts.Count > 0 ? string.Join(", ", addressParts) : "N/A",
                PlanName = null,
                MembershipStatus = null,
                MembershipStartDate = null,
                MembershipEndDate = null
            };
        }

    }
}
