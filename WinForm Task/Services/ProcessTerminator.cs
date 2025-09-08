
using System.ComponentModel;
using System.Diagnostics;


namespace WinForm_Task.Services
{
    public class ProcessTerminator : IProcessTerminator
    {
        public async Task TerminateByPidAsync(int processId, bool killTree = false)
        {
            await Task.Run(() =>
            {
                Process? process = null;
                try
                {
                    process = Process.GetProcessById(processId);
                    if (process == null)
                        return;

                    if (killTree)
                    {
                        TryKillProcessTree(process);
                    }
                    else
                    {
                        if (!process.HasExited)
                        {
                            process.Kill(entireProcessTree: false);
                            process.WaitForExit(5000);
                        }
                    }
                }
                catch (ArgumentException)
                {
                    // if pID not found
                }
                catch (Win32Exception)
                { 
                    throw;
                }
                finally
                {
                    process?.Dispose();
                }
            });
        }

        private static void TryKillProcessTree(Process root)
        {
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    
                    if (!root.HasExited)
                    {
                        root.Kill(entireProcessTree: true);
                        root.WaitForExit(5000);
                    }
                }
                else
                {
                    if (!root.HasExited)
                    {
                        root.Kill();
                        root.WaitForExit(5000);
                    }
                }
            }
            catch
            {
                
                throw;
            }
        }
    }
}


