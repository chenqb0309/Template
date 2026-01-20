namespace Template.Core.Entities;

/// <summary>
/// 範例實體 - 產品
/// </summary>
public class Product : BaseEntity
{
    /// <summary>
    /// 產品名稱
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 產品描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 產品價格
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 庫存數量
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// 產品類別
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// 是否啟用
    /// </summary>
    public bool IsActive { get; set; } = true;
}
