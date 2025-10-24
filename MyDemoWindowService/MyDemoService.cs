using Autofac;
using Utilities.Classes;
using Utilities.Interfaces;
using MyDemoWindowService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using NLog;

using IContainer = Autofac.IContainer;

namespace MyDemoWindowService.Helpers.Classes
{
    public class MyDemoService : ServiceBase
    {
        private IContainer? Container { get; set; }
        private readonly Logger _logger = LogManager.GetCurrentClassLogger();
        public MyDemoService()
        {
        }
        public void Log()
        {

            BuildContainer(); //AutoFac container 

            Thread mailHandlerIncoming = new(new ThreadStart(Container!.Resolve<IMailHandler>().MailLogger));
            Thread mailProcessorPost = new(new ThreadStart(Container!.Resolve<IProcessor>().ProcessorLog));

            mailHandlerIncoming.Name = "Pre-Processing";
            mailProcessorPost.Name = "PostProcessing";
            mailHandlerIncoming.Start();
            mailProcessorPost.Start();

            _logger.Info("MyLogic is running");
        }

        public void BuildContainer()
        {
            ContainerBuilder containerBuilder = new ContainerBuilder();

            containerBuilder.RegisterType<Processor>().As<IProcessor>();

            containerBuilder.RegisterType<MailHandler>().As<IMailHandler>();

            Container = containerBuilder.Build();
        }
    }
}
