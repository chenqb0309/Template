namespace Template.Core.Entities;

/// <summary>
/// 實體基礎類別
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// 主鍵
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// 建立時間
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 建立者
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 更新時間
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 更新者
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 是否已刪除（軟刪除）
    /// </summary>
    public bool IsDeleted { get; set; } = false;
}
