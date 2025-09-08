using System.Threading.Tasks;

namespace WinForm_Task.Services
{
    public interface IProcessTerminator
    {
        Task TerminateByPidAsync(int processId, bool killTree = false);
    }
}


