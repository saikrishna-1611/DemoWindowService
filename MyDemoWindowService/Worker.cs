using MyDemoWindowService.Helpers.Classes;

namespace MyDemoWindowService
{
    public class Worker : BackgroundService
    {

        private readonly MyDemoService _myDemoService;

        public Worker(MyDemoService myDemoService)
        {
            _myDemoService = myDemoService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                
                _myDemoService.Log();
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
