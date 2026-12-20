using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Validation;

public static class RuleBuilderExtensions
{
    public static IRuleBuilderOptions<T, string> EntityId<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(EntityConstraints.IdLength);

    public static IRuleBuilderOptions<T, string> NickName<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(UserConstraints.NickNameMinLength, UserConstraints.NickNameMaxLength)
            .Matches("^[a-zA-Z0-9_.]+$")
            .WithMessage("{PropertyName} can only contain letters, numbers, dots, and underscores.");

    public static IRuleBuilderOptions<T, string> PostContent<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(PostConstraints.ContentMinLength, PostConstraints.ContentMaxLength);

    public static IRuleBuilderOptions<T, string> CommentContent<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(PostCommentConstraints.ContentMaxLength);
}
