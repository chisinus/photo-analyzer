namespace PhotoAnalyzerAPI.Models
{
    public class ProcessResult
    {
        public bool Success { get; set; }
        public required string Message { get; set; }
        public string[]? ProcessedFiles { get; set; }
        public int? ItemsProcessed { get; set; }
    }
}
