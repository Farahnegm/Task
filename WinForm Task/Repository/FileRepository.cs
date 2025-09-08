using WinForm_Task.Models;

namespace WinForm_Task.Repository
{
    public class FileRepository : IProcessRepository
    {
        public void Save(List<ProcessInfo> processes)
        {
            try
            {
                var fileName = $"processes_{DateTime.Now:yyyyMMdd}.txt";
                using (var writer = new StreamWriter(fileName, true))
                {
                    writer.WriteLine($"=== Process List - {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===");
                    writer.WriteLine($"Total Processes: {processes.Count}");
                    writer.WriteLine();

                    foreach (var process in processes.OrderBy(p => p.ProcessName))
                    {
                        writer.WriteLine(
                            $"{process.ProcessName} | {process.PID} | {process.Memory} MB | {process.StartTime:yyyy-MM-dd HH:mm:ss} | {(process.Responding ? "Yes" : "No")}"
                        );
                    }
                    writer.WriteLine();
                    writer.WriteLine(new string('=', 80));
                    writer.WriteLine();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving to file: {ex.Message}");
            }
        }
    }
}
