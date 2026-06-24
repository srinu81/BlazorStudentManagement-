using CollegeManagement.Contracts.Notifications;
using CollegeManagement.Domain.Notifications;
using FluentValidation;
using MediatR;

namespace CollegeManagement.Application.Notifications;

public record SendNotificationCommand(
    Domain.Enums.NotificationChannelType Channel, string To, string? Subject, string Body)
    : IRequest<NotificationResultDto>;

public class SendNotificationValidator : AbstractValidator<SendNotificationCommand>
{
    public SendNotificationValidator()
    {
        RuleFor(x => x.Channel).IsInEnum();
        RuleFor(x => x.To).NotEmpty().MaximumLength(256);
        RuleFor(x => x.Subject).MaximumLength(200);
        RuleFor(x => x.Body).NotEmpty().MaximumLength(4000);
    }
}

public class SendNotificationHandler : IRequestHandler<SendNotificationCommand, NotificationResultDto>
{
    private readonly INotificationService _notificationService;

    public SendNotificationHandler(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task<NotificationResultDto> Handle(SendNotificationCommand request, CancellationToken ct)
    {
        var message = new NotificationMessage(request.To, request.Subject, request.Body, request.Channel);
        var result = await _notificationService.SendAsync(message, ct);
        return new NotificationResultDto(result.Success, result.ProviderMessageId, result.Error);
    }
}
