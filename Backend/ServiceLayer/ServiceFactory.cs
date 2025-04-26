using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    public class ServiceFactory
    {
        public UserService Us { get; private set; }
        public BoardService Bs { get; private set; }
        public TaskService Ts { get; private set; }

        /// <summary>
        /// Initializes all services and their dependencies.
        /// </summary>
        /// <exception cref="InvalidOperationException">If service dependencies cannot be initialized.</exception>
        public ServiceFactory()
        {
            try
            {
                Us = new UserService();
                Bs = new BoardService();
                Ts = new TaskService();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to initialize services.", ex);
            }
        }
    }
}
