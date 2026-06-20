namespace GailAMS.Domain.Entities;

public class IssueConsumableItem
{
    public int Id { get; set; }
    public int IssueConsumableId { get; set; }
    public int ConsumableId { get; set; }
    public int AllotQty { get; set; }
    public string? ConsumableSn { get; set; }
    public string? Remarks { get; set; }

    public IssueConsumable IssueConsumable { get; set; } = null!;
    public Consumable Consumable { get; set; } = null!;
}
