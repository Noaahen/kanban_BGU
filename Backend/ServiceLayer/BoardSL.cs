using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    internal class BoardSL
    {
        public string Name { get; set; }
        public List<TaskSL> Backlog { get; set; }
        public List<TaskSL> InProgress { get; set; }
        public List<TaskSL> Done { get; set; }
    }
}
