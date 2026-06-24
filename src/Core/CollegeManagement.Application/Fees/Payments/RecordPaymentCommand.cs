using CollegeManagement.Application.Common.Exceptions;
using CollegeManagement.Application.Common.Interfaces;
using CollegeManagement.Contracts.Fees;
using CollegeManagement.Domain.Entities;
using CollegeManagement.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagement.Application.Fees.Payments;

public record RecordPaymentCommand(
    Guid AssignmentId, decimal Amount, PaymentMode Mode, string? Reference, DateOnly PaymentDate)
    : IRequest<PaymentDto>;

public class RecordPaymentValidator : AbstractValidator<RecordPaymentCommand>
{
    public RecordPaymentValidator()
    {
        RuleFor(x => x.AssignmentId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Mode).IsInEnum();
        RuleFor(x => x.Reference).MaximumLength(100);
    }
}

public class RecordPaymentHandler : IRequestHandler<RecordPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _context;
    public RecordPaymentHandler(IApplicationDbContext context) => _context = context;

    public async Task<PaymentDto> Handle(RecordPaymentCommand request, CancellationToken ct)
    {
        var assignment = await _context.StudentFeeAssignments
            .FirstOrDefaultAsync(a => a.Id == request.AssignmentId, ct)
            ?? throw new NotFoundException(nameof(StudentFeeAssignment), request.AssignmentId);

        if (assignment.IsWaived)
        {
            throw new ConflictException("This fee has been waived; no payment is required.");
        }

        var paid = await _context.FeePayments
            .Where(p => p.StudentFeeAssignmentId == assignment.Id)
            .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m;

        var outstanding = assignment.Amount - paid;
        if (request.Amount > outstanding)
        {
            throw new ConflictException(
                $"Payment of {request.Amount:0.00} exceeds the outstanding due of {outstanding:0.00}.");
        }

        var payment = new FeePayment
        {
            StudentFeeAssignmentId = assignment.Id,
            Amount = request.Amount,
            Mode = request.Mode,
            Reference = request.Reference?.Trim(),
            PaymentDate = request.PaymentDate
        };

        var receipt = new FeeReceipt
        {
            ReceiptNumber = GenerateReceiptNumber(),
            Amount = request.Amount,
            IssuedDate = request.PaymentDate,
            FeePayment = payment
        };
        payment.Receipt = receipt;

        _context.FeePayments.Add(payment);
        _context.FeeReceipts.Add(receipt);
        await _context.SaveChangesAsync(ct);

        return new PaymentDto(
            payment.Id, assignment.Id, payment.Amount, payment.Mode,
            payment.Reference, payment.PaymentDate, receipt.Id, receipt.ReceiptNumber);
    }

    private static string GenerateReceiptNumber()
        => $"RCP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
}
