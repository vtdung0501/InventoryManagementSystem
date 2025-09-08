using Microsoft.EntityFrameworkCore;

public class TransactionRecord
{
    public int Id { get; set; }

    public string Code { get; set; }
    public DateTime? Date { get; set; }
    public string NYC { get; set; }

    public int? Quantity { get; set; }
    public string Note { get; set; }

    public int ProductId { get; set; }
}
