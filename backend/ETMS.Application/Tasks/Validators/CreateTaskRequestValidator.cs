using FluentValidation;

namespace ETMS.Application.Tasks.Validators;

/// <summary>
/// Validates task creation requests.
/// </summary>
public sealed class CreateTaskRequestValidator
    : AbstractValidator<CreateTaskRequest>
{
    private const int MaxTitleLength = 200;
    private const int MinPriorityId = 1;
    private const int MaxPriorityId = 3;
    private const int MinStatusId = 1;
    private const int MaxStatusId = 4;

    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(MaxTitleLength)
                .WithMessage($"Title must not exceed {MaxTitleLength} characters.");

        RuleFor(x => x.PriorityId)
            .InclusiveBetween(MinPriorityId, MaxPriorityId)
            .WithMessage($"Priority must be between {MinPriorityId} and {MaxPriorityId}.");

        RuleFor(x => x.StatusId)
            .InclusiveBetween(MinStatusId, MaxStatusId)
            .WithMessage($"Status must be between {MinStatusId} and {MaxStatusId}.");
    }
}
