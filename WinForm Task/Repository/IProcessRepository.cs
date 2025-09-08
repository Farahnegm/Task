using WinForm_Task.Models;

namespace WinForm_Task.Repository
{
    public interface IProcessRepository
    {
        void Save(List<ProcessInfo> processes);
    }
}