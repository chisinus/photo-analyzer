using PhotoAnalyzerAPI.Models;

namespace PhotoAnalyzer.Services
{
    public interface IProcessService
    {
        /// <summary>
        /// Process a path - either a photo file or a folder
        /// </summary>
        /// <param name="path">The file or folder path to process</param>
        /// <returns>Processing result</returns>
        Task<ProcessResult> Process(string path);

        /// <summary>
        /// Process a single photo file
        /// </summary>
        /// <param name="photoPath">The path to the photo file</param>
        /// <returns>Processing result</returns>
        Task<ProcessResult> ProcessPhoto(string photoPath);

        /// <summary>
        /// Process a folder containing photos
        /// </summary>
        /// <param name="folderPath">The path to the folder</param>
        /// <returns>Processing result</returns>
        Task<ProcessResult> ProcessFolder(string folderPath);
    }
}
