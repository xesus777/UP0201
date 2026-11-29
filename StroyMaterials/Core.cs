using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StroyMaterials
{
    internal class Core
    {
        public static StroyMaterialsDBEntities Context { get; } = new StroyMaterialsDBEntities();
    }
}
