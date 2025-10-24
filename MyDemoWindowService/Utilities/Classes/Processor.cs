using Utilities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NLog;

namespace Utilities.Classes
{
    public class Processor : IProcessor
    {
        private readonly Logger _logger = LogManager.GetCurrentClassLogger();
        
        public void ProcessorLog()
        {
            _logger.Info("Processor is running");
            Console.WriteLine("Processor running");
        }
    }
}
