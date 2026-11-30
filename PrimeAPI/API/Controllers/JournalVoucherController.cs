using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.Interface;
using PrimeAPI.API.DTOs;

namespace PrimeAPI.Controllers
{
    [ApiController]
    [Route("PrimeApi/journal-vouchers")]
    public class JournalVoucherController : ControllerBase
    {
        private readonly IJournalEntryService _service;

        public JournalVoucherController(IJournalEntryService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<JournalEntryResponseDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _service.GetAllAsync(pageNumber, pageSize);
                return Ok(new PagedResult<JournalEntryResponseDto>
                {
                    Items = result.Items.Select(ToResponseDto).ToList(),
                    TotalRecords = result.TotalRecords,
                    PageNumber = result.PageNumber,
                    PageSize = result.PageSize,
                    TotalPages = result.TotalPages
                });
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<JournalEntryResponseDto>> GetById(int id)
        {
            var entry = await _service.GetByIdAsync(id);
            return entry == null ? NotFound() : Ok(ToResponseDto(entry));
        }

        [HttpGet("{id:int}/audit")]
        public async Task<ActionResult<IEnumerable<JournalVoucherAuditDto>>> GetAuditTrail(int id)
        {
            var auditTrail = await _service.GetAuditTrailAsync(id);
            return auditTrail == null
                ? NotFound()
                : Ok(auditTrail.Select(ToAuditDto));
        }

        [HttpPost]
        public async Task<ActionResult<JournalEntryResponseDto>> Create([FromBody] JournalEntryRequestDto request)
        {
            try
            {
                var entry = ToEntity(request);
                var id = await _service.AddAsync(entry);
                entry.Id = id;
                return CreatedAtAction(nameof(GetById), new { id }, ToResponseDto(entry));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] JournalEntryRequestDto request)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, ToEntity(request));
                return updated ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                return deleted ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPost("{id:int}/submit")]
        public Task<ActionResult<JournalEntryResponseDto>> Submit(int id)
        {
            return HandleTransition(() => _service.SubmitAsync(id));
        }

        [HttpPost("{id:int}/approve")]
        public Task<ActionResult<JournalEntryResponseDto>> Approve(int id)
        {
            return HandleTransition(() => _service.ApproveAsync(id));
        }

        [HttpPost("{id:int}/reject")]
        public Task<ActionResult<JournalEntryResponseDto>> Reject(
            int id,
            [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JournalVoucherRejectRequestDto? request)
        {
            return HandleTransition(() => _service.RejectAsync(id, request?.Reason));
        }

        [HttpPost("{id:int}/return-to-draft")]
        public Task<ActionResult<JournalEntryResponseDto>> ReturnToDraft(int id)
        {
            return HandleTransition(() => _service.ReturnToDraftAsync(id));
        }

        [HttpPost("{id:int}/post")]
        public Task<ActionResult<JournalEntryResponseDto>> Post(int id)
        {
            return HandleTransition(() => _service.PostAsync(id));
        }

        [HttpPost("{id:int}/cancel")]
        public Task<ActionResult<JournalEntryResponseDto>> Cancel(int id)
        {
            return HandleTransition(() => _service.CancelAsync(id));
        }

        [HttpPost("{id:int}/reverse")]
        public async Task<ActionResult<JournalEntryResponseDto>> Reverse(
            int id,
            [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JournalVoucherReverseRequestDto? request)
        {
            try
            {
                var reversal = await _service.ReverseAsync(id, request?.ReversalDate);
                return reversal == null
                    ? NotFound()
                    : CreatedAtAction(nameof(GetById), new { id = reversal.Id }, ToResponseDto(reversal));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "The journal voucher was modified by another request." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        private async Task<ActionResult<JournalEntryResponseDto>> HandleTransition(
            Func<Task<JournalEntry?>> transition)
        {
            try
            {
                var entry = await transition();
                return entry == null ? NotFound() : Ok(ToResponseDto(entry));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "The journal voucher was modified by another request." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        private static JournalEntry ToEntity(JournalEntryRequestDto request)
        {
            return new JournalEntry
            {
                Date = request.Date,
                Description = request.Description,
                Lines = request.Lines.Select(line => new JournalEntryLine
                {
                    AccountId = line.AccountId,
                    ReferenceType = line.ReferenceType,
                    ReferenceId = line.ReferenceId,
                    Debit = line.Debit,
                    Credit = line.Credit
                }).ToList()
            };
        }

        private static JournalEntryResponseDto ToResponseDto(JournalEntry entry)
        {
            return new JournalEntryResponseDto
            {
                Id = entry.Id,
                EntryNumber = entry.EntryNumber,
                Date = entry.Date,
                Description = entry.Description,
                Status = entry.Status,
                CreatedAt = entry.CreatedAt,
                UpdatedAt = entry.UpdatedAt,
                PostedAt = entry.PostedAt,
                ReversalJournalVoucherId = entry.ReversalJournalVoucherId,
                ReversedJournalVoucherId = entry.ReversedJournalVoucherId,
                Lines = entry.Lines.Select(line => new JournalEntryLineResponseDto
                {
                    Id = line.Id,
                    AccountId = line.AccountId,
                    ReferenceType = line.ReferenceType,
                    ReferenceId = line.ReferenceId,
                    Debit = line.Debit,
                    Credit = line.Credit
                }).ToList()
            };
        }

        private static JournalVoucherAuditDto ToAuditDto(JournalVoucherAudit audit)
        {
            return new JournalVoucherAuditDto
            {
                Id = audit.Id,
                Action = audit.Action,
                OccurredAtUtc = audit.OccurredAtUtc,
                ActorId = audit.ActorId,
                Details = audit.Details
            };
        }
    }
}
