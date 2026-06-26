using Microsoft.Extensions.Logging;
using PhotoAnalyzer.Services;

namespace PhotoAnalyzer
{
    public partial class PhotoAnalyzer : Form // Renamed from Form1 to match your class
    {
        private readonly IProcessService _processService;
        private readonly ILogger<PhotoAnalyzer> _logger;

        private string lastSelectedPath = string.Empty;

        public PhotoAnalyzer(IProcessService processService, ILogger<PhotoAnalyzer> logger)
        {
            InitializeComponent();

            _processService = processService;
            _logger = logger;
            _logger.LogInformation("PhotoAnalyzer form initialized.");
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            string selectedPath = string.Empty;

            if (rbFolder.Checked)
            {
                using (var dialog = new FolderBrowserDialog())
                {
                    dialog.Description = "Select a folder with photos to process";
                    if (!string.IsNullOrWhiteSpace(tbPath.Text) && Directory.Exists(tbPath.Text))
                    {
                        dialog.SelectedPath = tbPath.Text;
                    }
                    else
                    {
                        // dialog.SelectedPath = lastSelectedPath == "" ? Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) : lastSelectedPath;
                        dialog.SelectedPath = lastSelectedPath == "" ? @"d:\jun\data" : lastSelectedPath;
                    }

                    if (dialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                    {
                        selectedPath = dialog.SelectedPath;
                    }
                }
            }
            else // rbFile.Checked
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = "Select an image file";
                    dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All files (*.*)|*.*";
                    dialog.CheckFileExists = true;
                    dialog.CheckPathExists = true;

                    if (!string.IsNullOrWhiteSpace(tbPath.Text))
                    {
                        if (File.Exists(tbPath.Text))
                        {
                            dialog.InitialDirectory = Path.GetDirectoryName(tbPath.Text);
                            dialog.FileName = Path.GetFileName(tbPath.Text);
                        }
                        else if (Directory.Exists(tbPath.Text))
                        {
                            dialog.InitialDirectory = tbPath.Text;
                        }
                    }

                    if (dialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.FileName))
                    {
                        selectedPath = dialog.FileName;
                    }
                }
            }

            if (!string.IsNullOrEmpty(selectedPath))
            {
                tbPath.Text = selectedPath;
                _logger.LogInformation($"Path selected: {selectedPath}");
            }
        }

        private async void btnProcess_Click(object sender, EventArgs e)
        {
            var path = tbPath.Text;
            if (string.IsNullOrWhiteSpace(path))
            {
                MessageBox.Show("Please select a folder or a photo to process first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _logger.LogInformation($"Processing started for path: {path}");
            lbProcessed.Items.Clear();
            lbProcessed.Items.Add($"Processing {path}...");

            var result = await _processService.Process(path);

            lbProcessed.Items.Clear();
            lbProcessed.Items.Add(result.Message);
            if (result.Success && result.ProcessedFiles != null)
            {
                foreach (var file in result.ProcessedFiles)
                {
                    lbProcessed.Items.Add(file);
                }
            }
            _logger.LogInformation($"Processing finished for path: {path}. Success: {result.Success}");
        }

        private void TbPath_TextChanged(object sender, EventArgs e)
        {
            btnProcess.Enabled = !string.IsNullOrWhiteSpace(tbPath.Text);
        }
    }
}
