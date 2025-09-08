using System.Diagnostics;
using WinForm_Task.Models;

namespace WinForm_Task.Services
{
   
    public class ProcessService : IProcessService
    {
        public async Task<List<ProcessInfo>> GetProcessesAsync()
        {
            return await Task.Run(() =>
            {
                var list = new List<ProcessInfo>();
                var processes = Process.GetProcesses();

                try
                {
                    foreach (var process in processes)
                    {
                        try
                        {
                            list.Add(new ProcessInfo
                            {
                                ProcessName = process.ProcessName,
                                PID = process.Id,
                                Memory = process.WorkingSet64 / 1024 / 1024,
                                StartTime = process.StartTime,
                                Responding = process.Responding
                            });
                        }
                        catch 
                        {
                            // Ignore individual process errors
                        }
                        finally
                        {
                            // Dispose each process object to prevent memory leaks
                            process?.Dispose();
                        }
                    }
                }
                finally
                {
                    // Ensure all processes are disposed
                    foreach (var process in processes)
                    {
                        process?.Dispose();
                    }
                }
                
                return list;
            });
        }
    }
}
