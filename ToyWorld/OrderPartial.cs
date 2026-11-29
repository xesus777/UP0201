using System.Linq;

namespace ToyWorld
{
    public partial class Orders
    {
        public string ArticlesSummary => string.Join(", ", OrderItems.Select(oi => $"{oi.Products.Article}, {oi.Quantity}"));
    }
}
