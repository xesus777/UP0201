using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToyWorld
{
    internal class Core
    {
        public static ToyWorldDBEntities Context { get; } = new ToyWorldDBEntities();
    }
}
