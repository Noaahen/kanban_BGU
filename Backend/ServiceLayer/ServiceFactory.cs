using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    internal class ServiceFactory
    {
        public UserService US { get; private set; }
        public BoardService BS { get; private set; }
        public TaskService TS { get; private set; }

        /// <summary>
        /// Initializes all services and their dependencies.
        /// </summary>
        /// <exception cref="InvalidOperationException">If service dependencies cannot be initialized.</exception>
        public ServiceFactory()
        {
            throw new NotImplementedException();
        }
    }
}
