using Microsoft.Extensions.Logging;
using PhotoAnalyzerAPI.Models;

namespace PhotoAnalyzer.Services
{
    public class ProcessService : IProcessService
    {
        private readonly ILogger<ProcessService> _logger;
        private static readonly string[] PhotoExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".tiff", ".heic" };

        public ProcessService(ILogger<ProcessService> logger)
        {
            _logger = logger;
        }

        public async Task<ProcessResult> Process(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return new ProcessResult
                {
                    Success = false,
                    Message = "Path cannot be empty",
                };
            }

            try
            {
                // Check if path is a file or directory
                if (File.Exists(path))
                {
                    // It's a file - check if it's a photo
                    if (IsPhotoFile(path))
                    {
                        _logger.LogInformation($"Processing photo file: {path}");
                        return await ProcessPhoto(path);
                    }
                    else
                    {
                        return new ProcessResult
                        {
                            Success = false,
                            Message = $"File is not a supported photo format: {path}"
                        };
                    }
                }
                else if (Directory.Exists(path))
                {
                    // It's a directory - process as folder
                    _logger.LogInformation($"Processing folder: {path}");
                    return await ProcessFolder(path);
                }
                else
                {
                    return new ProcessResult
                    {
                        Success = false,
                        Message = $"Path does not exist: {path}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing path: {path}");
                return new ProcessResult
                {
                    Success = false,
                    Message = $"Error processing path: {ex.Message}"
                };
            }
        }

        public async Task<ProcessResult> ProcessPhoto(string photoPath)
        {
            try
            {
                if (!File.Exists(photoPath))
                {
                    return new ProcessResult
                    {
                        Success = false,
                        Message = $"Photo file not found: {photoPath}"
                    };
                }

                _logger.LogInformation($"Processing individual photo: {photoPath}");

                // TODO: Add actual photo processing logic here
                // This could include:
                // - Image analysis
                // - Metadata extraction
                // - Feature detection
                // - etc.

                return new ProcessResult
                {
                    Success = true,
                    Message = "Photo processed successfully",
                    ProcessedFiles = new[] { photoPath.Replace('\\', '/') },
                    ItemsProcessed = 1
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing photo: {photoPath}");
                return new ProcessResult
                {
                    Success = false,
                    Message = $"Error processing photo: {ex.Message}"
                };
            }
        }

        public async Task<ProcessResult> ProcessFolder(string folderPath)
        {
            try
            {
                if (!Directory.Exists(folderPath))
                {
                    return new ProcessResult
                    {
                        Success = false,
                        Message = $"Folder not found: {folderPath}",
                    };
                }

                _logger.LogInformation($"Processing folder: {folderPath}");

                var photoFiles = Directory.GetFiles(folderPath, "*", SearchOption.AllDirectories)
                    .Where(file => IsPhotoFile(file))
                    .ToList();

                int processedCount = 0;
                List<string> processedPhotos = new List<string>();

                // Process each photo in the folder
                foreach (var photoFile in photoFiles)
                {
                    _logger.LogInformation($"Processing photo in folder: {photoFile}");
                    processedPhotos.Add(photoFile.Replace('\\', '/'));
                    // TODO: Add actual photo processing logic here
                    processedCount++;
                }

                return new ProcessResult
                {
                    Success = true,
                    Message = $"Folder processed successfully. Found and processed {processedCount} photo(s)",
                    ProcessedFiles = processedPhotos.ToArray(),
                    ItemsProcessed = processedCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing folder: {folderPath}");
                return new ProcessResult
                {
                    Success = false,
                    Message = $"Error processing folder: {ex.Message}",
                };
            }
        }

        private bool IsPhotoFile(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();
            return PhotoExtensions.Contains(extension);
        }
    }
}
