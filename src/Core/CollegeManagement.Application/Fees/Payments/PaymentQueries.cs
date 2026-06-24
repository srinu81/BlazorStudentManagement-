using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Fees;
using CollegeManagement.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Fees.Payments;

// --- Payments for an assignment ---

public record GetPaymentsForAssignmentQuery(Guid AssignmentId) : IRequest<IReadOnlyList<PaymentDto>>;

public class GetPaymentsForAssignmentHandler
    : IRequestHandler<GetPaymentsForAssignmentQuery, IReadOnlyList<PaymentDto>>
{
    private readonly IApplicationDbContext _context;
    public GetPaymentsForAssignmentHandler(IApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<PaymentDto>> Handle(GetPaymentsForAssignmentQuery request, CancellationToken ct)
    {
        return await _context.FeePayments
            .AsNoTracking()
            .Where(p => p.StudentFeeAssignmentId == request.AssignmentId)
            .OrderBy(p => p.PaymentDate)
            .Select(p => new PaymentDto(
                p.Id, p.StudentFeeAssignmentId, p.Amount, p.Mode, p.Reference, p.PaymentDate,
                p.Receipt!.Id, p.Receipt!.ReceiptNumber))
            .ToListAsync(ct);
    }
}

// --- Single receipt (for printing) ---

public record GetReceiptQuery(Guid ReceiptId) : IRequest<ReceiptDto>;

public class GetReceiptHandler : IRequestHandler<GetReceiptQuery, ReceiptDto>
{
    private readonly IApplicationDbContext _context;
    public GetReceiptHandler(IApplicationDbContext context) => _context = context;

    public async Task<ReceiptDto> Handle(GetReceiptQuery request, CancellationToken ct)
    {
        var receipt = await _context.FeeReceipts
            .AsNoTracking()
            .Where(r => r.Id == request.ReceiptId)
            .Select(r => new ReceiptDto(
                r.Id,
                r.ReceiptNumber,
                r.FeePayment.StudentFeeAssignment.Student.FirstName + " " +
                    r.FeePayment.StudentFeeAssignment.Student.LastName,
                r.FeePayment.StudentFeeAssignment.FeeCategory.Name,
                r.Amount,
                r.IssuedDate,
                r.FeePayment.Mode,
                r.FeePayment.StudentFeeAssignment.AcademicYear))
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException(nameof(FeeReceipt), request.ReceiptId);

        return receipt;
    }
}
