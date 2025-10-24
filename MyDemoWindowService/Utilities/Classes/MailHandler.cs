using MyDemoWindowService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Interfaces;
using NLog;

namespace Utilities.Classes
{
    public class MailHandler : IMailHandler
    {
        private readonly Logger _logger = LogManager.GetCurrentClassLogger();
     
        public void MailLogger()
        {
            _logger.Info("Mail Handler file is running");
            Console.WriteLine("Mail Logger");
        }
    }
}
