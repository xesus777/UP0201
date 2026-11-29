using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StroyMaterials
{
    public partial class Orders
    {
        public string ArticlesSummary => string.Join(", ", OrderItems.Select(oi => $"{oi.Products.Article}, {oi.Quantity}"));
    }
}
