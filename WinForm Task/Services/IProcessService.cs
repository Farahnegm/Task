using WinForm_Task.Models;

namespace WinForm_Task.Services
{
    public interface IProcessService
    {
        Task<List<ProcessInfo>> GetProcessesAsync();
    }
}