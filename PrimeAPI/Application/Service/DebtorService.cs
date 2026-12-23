using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Application.DTOs.Debtor;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Service
{
    public class DebtorService : IDebtorService
    {
        private readonly IDebtorRepository _repository;
        private readonly IGLAccountRepository _glAccountRepository;

        public DebtorService(IDebtorRepository repository, IGLAccountRepository glAccountRepository)
        {
            _repository = repository;
            _glAccountRepository = glAccountRepository;
        }

        public async Task<DebtorDTO?> GetByIdAsync(int id) =>
            ToDto(await _repository.GetByIdAsync(id));

        public async Task<DebtorDTO?> GetByDebtorCodeAsync(string debtorCode) =>
            ToDto(await _repository.GetByDebtorCodeAsync(debtorCode));

        public async Task<(IReadOnlyList<DebtorDTO> Items, int TotalRecords)> GetAllAsync(int pageNumber, int pageSize, string? search)
        {
            if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber));
            if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize));
            var records = await _repository.GetAllAsync(pageNumber, pageSize, search);
            var total = await _repository.GetTotalRecordsAsync(search);
            return (records.Select(ToDto).Where(x => x != null).Cast<DebtorDTO>().ToList(), total);
        }

        public async Task<int> AddAsync(DebtorCreateDTO dto)
        {
            Validate(dto.DebtorCode, dto.DebtorName, dto.CurrencyCode, dto.CreditLimit, dto.CreditTermDays);
            await ValidateAccountAsync(dto.ARControlAccountId);
            if (await _repository.GetByDebtorCodeAsync(dto.DebtorCode) != null)
                throw new InvalidOperationException($"Debtor code '{dto.DebtorCode}' already exists.");

            var debtor = Map(dto);
            debtor.CreatedAt = DateTime.UtcNow;
            return (await _repository.AddAsync(debtor)).Id;
        }

        public async Task UpdateAsync(DebtorUpdateDTO dto)
        {
            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException($"Debtor {dto.Id} was not found.");
            Validate(dto.DebtorCode, dto.DebtorName, dto.CurrencyCode, dto.CreditLimit, dto.CreditTermDays);
            await ValidateAccountAsync(dto.ARControlAccountId);
            var duplicate = await _repository.GetByDebtorCodeAsync(dto.DebtorCode);
            if (duplicate != null && duplicate.Id != dto.Id)
                throw new InvalidOperationException($"Debtor code '{dto.DebtorCode}' already exists.");

            MapUpdate(existing, dto);
            existing.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(existing);
        }

        public Task SoftDeleteAsync(int id) => _repository.SoftDeleteAsync(id);

        private async Task ValidateAccountAsync(int accountId)
        {
            var account = await _glAccountRepository.GetByIdAsync(accountId);
            if (account == null) throw new InvalidOperationException("The selected AR control account does not exist.");
            if (!account.IsActive || !account.AllowPosting)
                throw new InvalidOperationException("The selected AR control account is not active and posting-enabled.");
            if (account.AccountType != AccountType.ASSET)
                throw new InvalidOperationException("The selected AR control account must be an asset account.");
        }

        private static void Validate(string code, string name, string currencyCode, decimal creditLimit, int creditTermDays)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new InvalidOperationException("DebtorCode is required.");
            if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("DebtorName is required.");
            if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
                throw new InvalidOperationException("CurrencyCode must be a 3-character ISO 4217 code.");
            if (creditLimit < 0) throw new InvalidOperationException("CreditLimit cannot be negative.");
            if (creditTermDays < 0) throw new InvalidOperationException("CreditTermDays cannot be negative.");
        }

        private static Debtor Map(DebtorCreateDTO dto) => new()
        {
            DebtorCode = dto.DebtorCode.Trim(), DebtorName = dto.DebtorName.Trim(),
            DebtorType = dto.DebtorType, RelationshipType = dto.RelationshipType,
            ContactPerson = dto.ContactPerson, ContactNo = dto.ContactNo, Telephone = dto.Telephone,
            Email = dto.Email, Website = dto.Website, TinNo = dto.TinNo,
            RegistrationType = dto.RegistrationType, RegistrationNo = dto.RegistrationNo,
            SSTRegistrationNo = dto.SSTRegistrationNo, MSICCode = dto.MSICCode,
            BusinessActivity = dto.BusinessActivity, AddressLine1 = dto.AddressLine1,
            AddressLine2 = dto.AddressLine2, AddressLine3 = dto.AddressLine3,
            Postcode = dto.Postcode, City = dto.City, State = dto.State, Country = dto.Country,
            CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant(), CreditLimit = dto.CreditLimit,
            CreditTermDays = dto.CreditTermDays, ARControlAccountId = dto.ARControlAccountId,
            IsCreditAllowed = dto.IsCreditAllowed, IsActive = dto.IsActive
        };

        private static void MapUpdate(Debtor debtor, DebtorUpdateDTO dto)
        {
            var mapped = Map(dto);
            debtor.DebtorCode = mapped.DebtorCode; debtor.DebtorName = mapped.DebtorName;
            debtor.DebtorType = mapped.DebtorType; debtor.RelationshipType = mapped.RelationshipType;
            debtor.ContactPerson = mapped.ContactPerson; debtor.ContactNo = mapped.ContactNo;
            debtor.Telephone = mapped.Telephone; debtor.Email = mapped.Email; debtor.Website = mapped.Website;
            debtor.TinNo = mapped.TinNo; debtor.RegistrationType = mapped.RegistrationType;
            debtor.RegistrationNo = mapped.RegistrationNo; debtor.SSTRegistrationNo = mapped.SSTRegistrationNo;
            debtor.MSICCode = mapped.MSICCode; debtor.BusinessActivity = mapped.BusinessActivity;
            debtor.AddressLine1 = mapped.AddressLine1; debtor.AddressLine2 = mapped.AddressLine2;
            debtor.AddressLine3 = mapped.AddressLine3; debtor.Postcode = mapped.Postcode;
            debtor.City = mapped.City; debtor.State = mapped.State; debtor.Country = mapped.Country;
            debtor.CurrencyCode = mapped.CurrencyCode; debtor.CreditLimit = mapped.CreditLimit;
            debtor.CreditTermDays = mapped.CreditTermDays; debtor.ARControlAccountId = mapped.ARControlAccountId;
            debtor.IsCreditAllowed = mapped.IsCreditAllowed; debtor.IsActive = mapped.IsActive;
        }

        private static DebtorDTO? ToDto(Debtor? d) => d == null ? null : new DebtorDTO
        {
            Id = d.Id, DebtorCode = d.DebtorCode, DebtorName = d.DebtorName,
            DebtorType = d.DebtorType, RelationshipType = d.RelationshipType,
            ContactPerson = d.ContactPerson, ContactNo = d.ContactNo, Telephone = d.Telephone,
            Email = d.Email, Website = d.Website, TinNo = d.TinNo,
            RegistrationType = d.RegistrationType, RegistrationNo = d.RegistrationNo,
            SSTRegistrationNo = d.SSTRegistrationNo, MSICCode = d.MSICCode,
            BusinessActivity = d.BusinessActivity, AddressLine1 = d.AddressLine1,
            AddressLine2 = d.AddressLine2, AddressLine3 = d.AddressLine3,
            Postcode = d.Postcode, City = d.City, State = d.State, Country = d.Country,
            CurrencyCode = d.CurrencyCode, CreditLimit = d.CreditLimit,
            CreditTermDays = d.CreditTermDays, ARControlAccountId = d.ARControlAccountId,
            IsCreditAllowed = d.IsCreditAllowed, IsActive = d.IsActive,
            CreatedAt = d.CreatedAt, UpdatedAt = d.UpdatedAt, CreatedBy = d.CreatedBy, UpdatedBy = d.UpdatedBy
        };
    }
}
