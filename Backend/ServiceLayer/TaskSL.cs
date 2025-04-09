using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    internal class TaskSL
    {
        public string Title { get; set; }
        public string Due { get; set; }
        public string Description { get; set; }
        public string CreationTime { get; set; }
        public int Id { get; set; }
    }
}
