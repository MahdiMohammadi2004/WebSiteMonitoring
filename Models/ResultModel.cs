namespace WebSiteMonitoring.Models
{
    public class ResultModel
    {

        public ResultModel(bool execute, string message)
        {
            Execute = execute;
            Message = message;
        }
        public ResultModel() { }
        public bool Execute { get; set; }
        public string Message { get; set; } = string.Empty;

        public class ApiResponse
        {
            public string Message { get; set; } = string.Empty;
            public object? Data { get; set; } = null;
        }
    }
}
