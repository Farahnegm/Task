
namespace WinForm_Task.Models
{
 
        public class ProcessInfo
        {
            public string ProcessName { get; set; } = "";
            public int PID { get; set; }
            public long Memory { get; set; }
            public DateTime StartTime { get; set; }
            public bool Responding { get; set; }
        }
    

}
