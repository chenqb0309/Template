using FluentValidation;
using Template.Core.DTOs;

namespace Template.Validators;

/// <summary>
/// 建立產品驗證器
/// </summary>
public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("產品名稱不能為空")
            .MaximumLength(200).WithMessage("產品名稱不能超過200個字元");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("產品描述不能超過1000個字元");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("產品價格必須大於0");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("庫存數量不能為負數");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("產品類別不能為空")
            .MaximumLength(100).WithMessage("產品類別不能超過100個字元");
    }
}

/// <summary>
/// 更新產品驗證器
/// </summary>
public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("產品ID不能為空");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("產品名稱不能為空")
            .MaximumLength(200).WithMessage("產品名稱不能超過200個字元");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("產品描述不能超過1000個字元");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("產品價格必須大於0");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("庫存數量不能為負數");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("產品類別不能為空")
            .MaximumLength(100).WithMessage("產品類別不能超過100個字元");
    }
}
