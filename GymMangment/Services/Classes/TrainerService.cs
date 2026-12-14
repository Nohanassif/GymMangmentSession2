using GymMangment.Entities;
using GymMangment.Repositories.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Trainers;
using Microsoft.EntityFrameworkCore;
using static GymMangment.Entities.BaseEntity;

namespace GymMangment.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepository;

        public TrainerService(IGenericRepository<Trainer> trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Gender = t.Gender.ToString(),
                DateOfBirth = t.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = FormatAddress(t.Address),
                Specialties = t.Specialties,
                HireDate = t.CreatedAt
            });
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null)
                return null;

            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = FormatAddress(trainer.Address),
                Specialties = trainer.Specialties,
                HireDate = trainer.CreatedAt
            };
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = new Trainer
            {
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                Phone = model.Phone.Trim(),
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialties = model.Specialties,
                CreatedAt = DateTime.UtcNow,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street.Trim(),
                    City = model.City.Trim()
                }
            };
            var result = await _trainerRepository.UpdateAsync(ct);
            return result > 0;

        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerForUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null)
                return null;

            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialties = trainer.Specialties,
                BuildingNumber = trainer.Address?.BuildingNumber ?? 0,
                Street = trainer.Address?.Street ?? string.Empty,
                City = trainer.Address?.City ?? string.Empty
            };
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null)
                return false;

            trainer.Email = model.Email.Trim();
            trainer.Phone = model.Phone.Trim();
            trainer.Specialties = model.Specialties;

            trainer.Address ??= new Address();
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street.Trim();
            trainer.Address.City = model.City.Trim();

            var result = await _trainerRepository.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null)
                return false;

            if (trainer.Sessions is { Count: > 0 })
                return false;
            var result = await _trainerRepository.UpdateAsync(ct);
            return result > 0;

        }

        private static string FormatAddress(Address? address)
        {
            if (address is null)
                return "N/A";

            var parts = new List<string>();
            if (address.BuildingNumber > 0)
                parts.Add(address.BuildingNumber.ToString());
            if (!string.IsNullOrWhiteSpace(address.Street))
                parts.Add(address.Street);
            if (!string.IsNullOrWhiteSpace(address.City))
                parts.Add(address.City);

            return parts.Count > 0 ? string.Join(", ", parts) : "N/A";
        }
    }
}
