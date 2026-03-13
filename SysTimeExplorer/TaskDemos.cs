using System;
using System.Threading.Tasks;
using System.Diagnostics;

namespace SysTimeExplorer
{
    public class TaskDemos
    {
        public void RunTaskWays()
        {
            Task task1 = new Task(() => Debug.WriteLine($"Method Start: {DateTime.Now}"));
            task1.Start();

            Task.Factory.StartNew(() => Debug.WriteLine($"Factory StartNew: {DateTime.Now}"));

            Task.Run(() => Debug.WriteLine($"Task Run: {DateTime.Now}"));
        }

        public async Task DisplayCurrentDateTimeAsync()
        {
            await Task.Delay(100);
            Debug.WriteLine($"Async Display: {DateTime.Now}");
        }

        public async Task<string> GetCurrentDateTimeAsync()
        {
            await Task.Delay(100);
            return DateTime.Now.ToString();
        }
    }
}