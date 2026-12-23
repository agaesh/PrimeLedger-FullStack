using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Application.DTOs.Creditor;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Service
{
    public class CreditorService : ICreditorService
    {
        private readonly ICreditorRepository _repository;
        private readonly IGLAccountRepository _glAccountRepository;

        public CreditorService(ICreditorRepository repository, IGLAccountRepository glAccountRepository)
        {
            _repository = repository;
            _glAccountRepository = glAccountRepository;
        }

        public async Task<CreditorDTO?> GetByIdAsync(int id) => ToDto(await _repository.GetByIdAsync(id));
        public async Task<CreditorDTO?> GetByCreditorCodeAsync(string creditorCode) => ToDto(await _repository.GetByCreditorCodeAsync(creditorCode));

        public async Task<(IReadOnlyList<CreditorDTO> Items, int TotalRecords)> GetAllAsync(int pageNumber, int pageSize, string? search)
        {
            if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber));
            if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize));
            var records = await _repository.GetAllAsync(pageNumber, pageSize, search);
            var total = await _repository.GetTotalRecordsAsync(search);
            return (records.Select(ToDto).Where(x => x != null).Cast<CreditorDTO>().ToList(), total);
        }

        public async Task<int> AddAsync(CreditorCreateDTO dto)
        {
            Validate(dto.CreditorCode, dto.CreditorName, dto.CurrencyCode, dto.PaymentTermDays);
            await ValidateAccountAsync(dto.APControlAccountId);
            if (await _repository.GetByCreditorCodeAsync(dto.CreditorCode) != null)
                throw new InvalidOperationException($"Creditor code '{dto.CreditorCode}' already exists.");
            var creditor = Map(dto);
            creditor.CreatedAt = DateTime.UtcNow;
            return (await _repository.AddAsync(creditor)).Id;
        }

        public async Task UpdateAsync(CreditorUpdateDTO dto)
        {
            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException($"Creditor {dto.Id} was not found.");
            Validate(dto.CreditorCode, dto.CreditorName, dto.CurrencyCode, dto.PaymentTermDays);
            await ValidateAccountAsync(dto.APControlAccountId);
            var duplicate = await _repository.GetByCreditorCodeAsync(dto.CreditorCode);
            if (duplicate != null && duplicate.Id != dto.Id)
                throw new InvalidOperationException($"Creditor code '{dto.CreditorCode}' already exists.");
            MapUpdate(existing, dto);
            existing.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(existing);
        }

        public Task SoftDeleteAsync(int id) => _repository.SoftDeleteAsync(id);

        private async Task ValidateAccountAsync(int accountId)
        {
            var account = await _glAccountRepository.GetByIdAsync(accountId);
            if (account == null) throw new InvalidOperationException("The selected AP control account does not exist.");
            if (!account.IsActive || !account.AllowPosting)
                throw new InvalidOperationException("The selected AP control account is not active and posting-enabled.");
            if (account.AccountType != AccountType.LIABILITY)
                throw new InvalidOperationException("The selected AP control account must be a liability account.");
        }

        private static void Validate(string code, string name, string currencyCode, int paymentTermDays)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new InvalidOperationException("CreditorCode is required.");
            if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("CreditorName is required.");
            if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
                throw new InvalidOperationException("CurrencyCode must be a 3-character ISO 4217 code.");
            if (paymentTermDays < 0) throw new InvalidOperationException("PaymentTermDays cannot be negative.");
        }

        private static Creditor Map(CreditorCreateDTO dto) => new()
        {
            CreditorCode = dto.CreditorCode.Trim(), CreditorName = dto.CreditorName.Trim(),
            CreditorType = dto.CreditorType, RelationshipType = dto.RelationshipType,
            ContactPerson = dto.ContactPerson, ContactNo = dto.ContactNo, Telephone = dto.Telephone,
            Email = dto.Email, Website = dto.Website, TinNo = dto.TinNo,
            RegistrationType = dto.RegistrationType, RegistrationNo = dto.RegistrationNo,
            SSTRegistrationNo = dto.SSTRegistrationNo, MSICCode = dto.MSICCode,
            BusinessActivity = dto.BusinessActivity, AddressLine1 = dto.AddressLine1,
            AddressLine2 = dto.AddressLine2, AddressLine3 = dto.AddressLine3,
            Postcode = dto.Postcode, City = dto.City, State = dto.State, Country = dto.Country,
            CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant(), PaymentTermDays = dto.PaymentTermDays,
            APControlAccountId = dto.APControlAccountId, BankName = dto.BankName,
            BankAccountName = dto.BankAccountName, BankAccountNo = dto.BankAccountNo,
            BankCode = dto.BankCode, SwiftCode = dto.SwiftCode, IsActive = dto.IsActive
        };

        private static void MapUpdate(Creditor creditor, CreditorUpdateDTO dto)
        {
            var mapped = Map(dto);
            creditor.CreditorCode = mapped.CreditorCode; creditor.CreditorName = mapped.CreditorName;
            creditor.CreditorType = mapped.CreditorType; creditor.RelationshipType = mapped.RelationshipType;
            creditor.ContactPerson = mapped.ContactPerson; creditor.ContactNo = mapped.ContactNo;
            creditor.Telephone = mapped.Telephone; creditor.Email = mapped.Email; creditor.Website = mapped.Website;
            creditor.TinNo = mapped.TinNo; creditor.RegistrationType = mapped.RegistrationType;
            creditor.RegistrationNo = mapped.RegistrationNo; creditor.SSTRegistrationNo = mapped.SSTRegistrationNo;
            creditor.MSICCode = mapped.MSICCode; creditor.BusinessActivity = mapped.BusinessActivity;
            creditor.AddressLine1 = mapped.AddressLine1; creditor.AddressLine2 = mapped.AddressLine2;
            creditor.AddressLine3 = mapped.AddressLine3; creditor.Postcode = mapped.Postcode;
            creditor.City = mapped.City; creditor.State = mapped.State; creditor.Country = mapped.Country;
            creditor.CurrencyCode = mapped.CurrencyCode; creditor.PaymentTermDays = mapped.PaymentTermDays;
            creditor.APControlAccountId = mapped.APControlAccountId; creditor.BankName = mapped.BankName;
            creditor.BankAccountName = mapped.BankAccountName; creditor.BankAccountNo = mapped.BankAccountNo;
            creditor.BankCode = mapped.BankCode; creditor.SwiftCode = mapped.SwiftCode;
            creditor.IsActive = mapped.IsActive;
        }

        private static CreditorDTO? ToDto(Creditor? c) => c == null ? null : new CreditorDTO
        {
            Id = c.Id, CreditorCode = c.CreditorCode, CreditorName = c.CreditorName,
            CreditorType = c.CreditorType, RelationshipType = c.RelationshipType,
            ContactPerson = c.ContactPerson, ContactNo = c.ContactNo, Telephone = c.Telephone,
            Email = c.Email, Website = c.Website, TinNo = c.TinNo,
            RegistrationType = c.RegistrationType, RegistrationNo = c.RegistrationNo,
            SSTRegistrationNo = c.SSTRegistrationNo, MSICCode = c.MSICCode,
            BusinessActivity = c.BusinessActivity, AddressLine1 = c.AddressLine1,
            AddressLine2 = c.AddressLine2, AddressLine3 = c.AddressLine3,
            Postcode = c.Postcode, City = c.City, State = c.State, Country = c.Country,
            CurrencyCode = c.CurrencyCode, PaymentTermDays = c.PaymentTermDays,
            APControlAccountId = c.APControlAccountId, BankName = c.BankName,
            BankAccountName = c.BankAccountName, BankAccountNo = c.BankAccountNo,
            BankCode = c.BankCode, SwiftCode = c.SwiftCode, IsActive = c.IsActive,
            CreatedAt = c.CreatedAt, UpdatedAt = c.UpdatedAt, CreatedBy = c.CreatedBy, UpdatedBy = c.UpdatedBy
        };
    }
}
