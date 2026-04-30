using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SmartFileOrganizer
{
    public partial class MainForm : Form
    {
        private string selectedFolder = "";
        private List<string> scannedFilePaths = new List<string>();

        // Stores the last organize session so Undo works even after a restart
        // Format per entry:  "MOVED|<originalPath>|<destinationPath>"
        private List<string> lastSessionLog = new List<string>();

        private readonly Dictionary<string, string> rules = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Images
            { ".jpg",    "Images" }, { ".jpeg",  "Images" }, { ".png",   "Images" },
            { ".gif",    "Images" }, { ".bmp",   "Images" }, { ".webp",  "Images" },
            { ".tiff",   "Images" }, { ".tif",   "Images" }, { ".svg",   "Images" },
            { ".ico",    "Images" }, { ".heic",  "Images" }, { ".heif",  "Images" },
            { ".raw",    "Images" }, { ".cr2",   "Images" }, { ".nef",   "Images" },

            // Documents
            { ".pdf",    "Documents" }, { ".doc",   "Documents" }, { ".docx",  "Documents" },
            { ".txt",    "Documents" }, { ".rtf",   "Documents" }, { ".odt",   "Documents" },
            { ".md",     "Documents" }, { ".tex",   "Documents" }, { ".wps",   "Documents" },

            // Spreadsheets
            { ".xls",    "Spreadsheets" }, { ".xlsx",  "Spreadsheets" }, { ".csv",   "Spreadsheets" },
            { ".ods",    "Spreadsheets" }, { ".tsv",   "Spreadsheets" }, { ".xlsm",  "Spreadsheets" },

            // Presentations
            { ".ppt",    "Presentations" }, { ".pptx",  "Presentations" },
            { ".odp",    "Presentations" }, { ".key",   "Presentations" },

            // Music
            { ".mp3",    "Music" }, { ".wav",   "Music" }, { ".flac",  "Music" },
            { ".aac",    "Music" }, { ".ogg",   "Music" }, { ".wma",   "Music" },
            { ".m4a",    "Music" }, { ".opus",  "Music" }, { ".aiff",  "Music" },

            // Videos
            { ".mp4",    "Videos" }, { ".avi",   "Videos" }, { ".mkv",   "Videos" },
            { ".mov",    "Videos" }, { ".wmv",   "Videos" }, { ".flv",   "Videos" },
            { ".webm",   "Videos" }, { ".m4v",   "Videos" }, { ".3gp",   "Videos" },
            { ".ts",     "Videos" }, { ".vob",   "Videos" },

            // Archives
            { ".zip",    "Archives" }, { ".rar",   "Archives" }, { ".7z",    "Archives" },
            { ".tar",    "Archives" }, { ".gz",    "Archives" }, { ".bz2",   "Archives" },
            { ".xz",     "Archives" }, { ".iso",   "Archives" }, { ".cab",   "Archives" },

            // Code & Dev
            { ".cs",     "Code" }, { ".py",    "Code" }, { ".js",    "Code" },
            { ".java",   "Code" }, { ".cpp",   "Code" }, { ".c",     "Code" },
            { ".h",      "Code" }, { ".html",  "Code" }, { ".css",   "Code" },
            { ".php",    "Code" }, { ".rb",    "Code" }, { ".go",    "Code" },
            { ".rs",     "Code" }, { ".kt",    "Code" }, { ".sh",    "Code" },
            { ".bat",    "Code" }, { ".ps1",   "Code" }, { ".sql",   "Code" },
            { ".json",   "Code" }, { ".xml",   "Code" }, { ".yaml",  "Code" },
            { ".yml",    "Code" }, { ".toml",  "Code" }, { ".ini",   "Code" },
            { ".cfg",    "Code" },

            // Programs
            { ".exe",    "Programs" }, { ".msi",   "Programs" }, { ".apk",   "Programs" },
            { ".deb",    "Programs" }, { ".rpm",   "Programs" }, { ".dmg",   "Programs" },

            // Fonts
            { ".ttf",    "Fonts" }, { ".otf",   "Fonts" }, { ".woff",  "Fonts" },
            { ".woff2",  "Fonts" }, { ".eot",   "Fonts" },

            // Design
            { ".psd",    "Design" }, { ".ai",    "Design" }, { ".xd",    "Design" },
            { ".fig",    "Design" }, { ".blend", "Design" }, { ".fbx",   "Design" },
            { ".obj",    "Design" }, { ".stl",   "Design" },

            // Ebooks
            { ".epub",   "Ebooks" }, { ".mobi",  "Ebooks" }, { ".azw",   "Ebooks" },
            { ".azw3",   "Ebooks" },

            // Databases
            { ".db",     "Databases" }, { ".sqlite", "Databases" }, { ".mdb",   "Databases" },
            { ".accdb",  "Databases" }, { ".bak",    "Databases" },

            // Shortcuts & System
            { ".lnk",    "Shortcuts" }, { ".url",    "Shortcuts" },
            { ".sys",    "System"    }, { ".dll",    "System"    }, { ".log",   "System" },
        };

        private readonly Dictionary<string, string> categoryIcons = new Dictionary<string, string>()
        {
            { "Images",        "🖼"  }, { "Documents",     "📄" }, { "Spreadsheets",  "📊" },
            { "Presentations", "📽"  }, { "Music",         "🎵" }, { "Videos",        "🎬" },
            { "Archives",      "📦"  }, { "Code",          "💻" }, { "Programs",      "⚙"  },
            { "Fonts",         "🔤"  }, { "Design",        "🎨" }, { "Ebooks",        "📚" },
            { "Databases",     "🗄"  }, { "Shortcuts",     "🔗" }, { "System",        "🖥"  },
            { "Others",        "❓"  },
        };

        public MainForm()
        {
            InitializeComponent();
        }

        // ── Select Folder ─────────────────────────────────────────────────────
        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Choose the folder you want to organize";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    selectedFolder = dialog.SelectedPath;
                    scannedFilePaths.Clear();
                    lastSessionLog.Clear();
                    listBoxPreview.Items.Clear();

                    int count = Directory.GetFiles(selectedFolder).Length;
                    lblFolder.Text = "Selected: " + selectedFolder;
                    lblStatus.Text = count + " file(s) found. Click Scan Files to preview.";
                    lblStatus.ForeColor = Color.FromArgb(70, 130, 180);

                    // Check if a previous history log exists for this folder
                    // and load it so Undo is available even after a restart
                    string logPath = Path.Combine(selectedFolder, "organizer_history.txt");
                    if (File.Exists(logPath))
                    {
                        lastSessionLog.AddRange(File.ReadAllLines(logPath));
                        bool hasMoves = false;
                        foreach (string line in lastSessionLog)
                        {
                            if (line.StartsWith("MOVED|"))
                            {
                                hasMoves = true;
                                break;
                            }
                        }
                        if (hasMoves)
                        {
                            lblStatus.Text = count + " file(s) found. A previous organization was detected — you can Undo & Reset.";
                            lblStatus.ForeColor = Color.FromArgb(140, 100, 180);
                        }
                    }
                }
            }
        }

        // ── Scan ──────────────────────────────────────────────────────────────
        private void btnScan_Click(object sender, EventArgs e)
        {
            if (!ValidateFolder()) return;

            scannedFilePaths.Clear();
            listBoxPreview.Items.Clear();

            string[] files = Directory.GetFiles(selectedFolder);

            if (files.Length == 0)
            {
                listBoxPreview.Items.Add("No files found in this folder.");
                return;
            }

            // Group by category
            var groups = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (string filePath in files)
            {
                // Skip the log file itself
                if (Path.GetFileName(filePath).Equals("organizer_history.txt", StringComparison.OrdinalIgnoreCase))
                    continue;

                string ext = Path.GetExtension(filePath).ToLower();
                string category = rules.ContainsKey(ext) ? rules[ext] : "Others";

                if (!groups.ContainsKey(category))
                    groups[category] = new List<string>();

                groups[category].Add(filePath);
                scannedFilePaths.Add(filePath);
            }

            listBoxPreview.Items.Add("Found " + scannedFilePaths.Count + " file(s) across " + groups.Count + " category/ies:");
            listBoxPreview.Items.Add(new string('─', 62));

            foreach (string category in groups.Keys.OrderBy(k => k))
            {
                string icon = categoryIcons.ContainsKey(category) ? categoryIcons[category] : "❓";
                listBoxPreview.Items.Add(icon + "  " + category.ToUpper() + "  (" + groups[category].Count + " file(s))");

                foreach (string fp in groups[category])
                    listBoxPreview.Items.Add("      • " + Path.GetFileName(fp));

                listBoxPreview.Items.Add("");
            }

            lblStatus.Text = "Scan complete — " + scannedFilePaths.Count + " file(s) ready to organize.";
            lblStatus.ForeColor = Color.FromArgb(100, 160, 100);
        }

        // ── Organize ─────────────────────────────────────────────────────────
        private void btnOrganize_Click(object sender, EventArgs e)
        {
            if (!ValidateFolder()) return;

            if (scannedFilePaths.Count == 0)
            {
                btnScan_Click(sender, e);
                if (scannedFilePaths.Count == 0) return;
            }

            DialogResult confirm = MessageBox.Show(
                "This will move " + scannedFilePaths.Count + " file(s) into subfolders.\n\nYou can undo this later with the  ↩ Undo & Reset  button.\n\nContinue?",
                "Confirm Organize",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            int moved = 0;
            int errors = 0;

            // We rebuild the log each organize run
            lastSessionLog.Clear();
            lastSessionLog.Add("SmartFileOrganizer — Run at " + DateTime.Now.ToString());
            lastSessionLog.Add(new string('=', 60));

            listBoxPreview.Items.Clear();

            foreach (string filePath in scannedFilePaths)
            {
                string fileName = Path.GetFileName(filePath);
                string ext = Path.GetExtension(filePath).ToLower();
                string category = rules.ContainsKey(ext) ? rules[ext] : "Others";
                string targetDir = Path.Combine(selectedFolder, category);
                string targetPath = Path.Combine(targetDir, fileName);

                try
                {
                    if (!Directory.Exists(targetDir))
                        Directory.CreateDirectory(targetDir);

                    if (File.Exists(targetPath))
                    {
                        string nameOnly = Path.GetFileNameWithoutExtension(fileName);
                        string extension = Path.GetExtension(fileName);
                        targetPath = Path.Combine(targetDir, nameOnly + "_copy_" + DateTime.Now.ToString("HHmmss") + extension);
                    }

                    File.Move(filePath, targetPath);

                    // Record the exact source → destination so Undo can reverse it
                    lastSessionLog.Add("MOVED|" + filePath + "|" + targetPath);

                    listBoxPreview.Items.Add("  ✔  " + fileName + "  →  " + category);
                    moved++;
                }
                catch (Exception ex)
                {
                    lastSessionLog.Add("ERROR|" + fileName + "|" + ex.Message);
                    listBoxPreview.Items.Add("  ✘  " + fileName + "  —  " + ex.Message);
                    errors++;
                }
            }

            // Persist the log so Undo survives app restarts
            string logPath = Path.Combine(selectedFolder, "organizer_history.txt");
            File.WriteAllLines(logPath, lastSessionLog);

            lblStatus.Text = errors == 0
                ? "✔  Done! " + moved + " file(s) organized. Use  ↩ Undo & Reset  to reverse."
                : "⚠  Done — " + moved + " moved, " + errors + " error(s). Check log.";
            lblStatus.ForeColor = errors == 0
                ? Color.FromArgb(100, 160, 100)
                : Color.FromArgb(200, 140, 40);

            MessageBox.Show(
                "Done!\n\nMoved:  " + moved + " file(s)\nErrors: " + errors +
                "\n\nTip: Use  ↩ Undo & Reset  to move everything back.",
                "Organize Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            scannedFilePaths.Clear();
        }

        // ── Undo & Reset ──────────────────────────────────────────────────────
        private void btnUndo_Click(object sender, EventArgs e)
        {
            // Allow Undo even if the user just selected the folder (log loaded from disk)
            // but if nothing is loaded at all, ask them to pick the folder first.
            if (lastSessionLog.Count == 0 && string.IsNullOrEmpty(selectedFolder))
            {
                MessageBox.Show(
                    "Please select the folder that was previously organized first.\n\n" +
                    "The app will look for the  organizer_history.txt  file inside it.",
                    "Select a Folder First",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // If a folder is selected but log is empty, try loading from disk
            if (lastSessionLog.Count == 0 && !string.IsNullOrEmpty(selectedFolder))
            {
                string logPath = Path.Combine(selectedFolder, "organizer_history.txt");
                if (!File.Exists(logPath))
                {
                    MessageBox.Show(
                        "No organizer_history.txt found in the selected folder.\n\n" +
                        "Nothing to undo.",
                        "No History Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
                lastSessionLog.AddRange(File.ReadAllLines(logPath));
            }

            // Count how many moves are in the log
            var moveEntries = new List<string[]>();
            foreach (string line in lastSessionLog)
            {
                if (line.StartsWith("MOVED|"))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 3)
                        moveEntries.Add(parts); // parts[1] = original, parts[2] = destination
                }
            }

            if (moveEntries.Count == 0)
            {
                MessageBox.Show(
                    "The history log exists but contains no recorded moves to undo.",
                    "Nothing to Undo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "This will move " + moveEntries.Count + " file(s) back to their original locations\nand delete the empty category subfolders.\n\nContinue?",
                "Confirm Undo & Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            int restored = 0;
            int errors = 0;
            listBoxPreview.Items.Clear();
            listBoxPreview.Items.Add("Undoing organization...");
            listBoxPreview.Items.Add(new string('─', 62));

            foreach (string[] parts in moveEntries)
            {
                string originalPath = parts[1]; // where the file started
                string currentPath = parts[2]; // where we moved it to
                string originalFileName = Path.GetFileName(originalPath);

                try
                {
                    if (!File.Exists(currentPath))
                    {
                        listBoxPreview.Items.Add("  ⚠  Not found (skipped): " + originalFileName);
                        continue;
                    }

                    // If something else now occupies the original path, rename
                    string restoreTo = originalPath;
                    if (File.Exists(restoreTo))
                    {
                        string nameOnly = Path.GetFileNameWithoutExtension(originalFileName);
                        string extension = Path.GetExtension(originalFileName);
                        restoreTo = Path.Combine(
                            Path.GetDirectoryName(originalPath),
                            nameOnly + "_restored_" + DateTime.Now.ToString("HHmmss") + extension
                        );
                    }

                    File.Move(currentPath, restoreTo);
                    listBoxPreview.Items.Add("  ↩  " + originalFileName + "  ←  " + Path.GetFileName(Path.GetDirectoryName(currentPath)));
                    restored++;
                }
                catch (Exception ex)
                {
                    listBoxPreview.Items.Add("  ✘  " + originalFileName + "  —  " + ex.Message);
                    errors++;
                }
            }

            // Remove now-empty category subfolders
            listBoxPreview.Items.Add("");
            listBoxPreview.Items.Add("Cleaning up empty folders...");
            if (!string.IsNullOrEmpty(selectedFolder) && Directory.Exists(selectedFolder))
            {
                foreach (string subDir in Directory.GetDirectories(selectedFolder))
                {
                    try
                    {
                        if (Directory.GetFiles(subDir).Length == 0 && Directory.GetDirectories(subDir).Length == 0)
                        {
                            Directory.Delete(subDir);
                            listBoxPreview.Items.Add("  🗑  Removed empty folder: " + Path.GetFileName(subDir));
                        }
                    }
                    catch { /* leave it if we can't delete */ }
                }
            }

            // Delete the log file so we don't Undo twice
            if (!string.IsNullOrEmpty(selectedFolder))
            {
                string logPath = Path.Combine(selectedFolder, "organizer_history.txt");
                if (File.Exists(logPath))
                {
                    try { File.Delete(logPath); } catch { }
                }
            }

            // Clear in-memory log
            lastSessionLog.Clear();
            scannedFilePaths.Clear();

            lblStatus.Text = errors == 0
                ? "↩  Reset complete! " + restored + " file(s) restored to their original location."
                : "⚠  Reset done — " + restored + " restored, " + errors + " error(s).";
            lblStatus.ForeColor = errors == 0
                ? Color.FromArgb(140, 100, 180)
                : Color.FromArgb(200, 140, 40);

            MessageBox.Show(
                "Undo complete!\n\nRestored: " + restored + " file(s)\nErrors:   " + errors,
                "Undo & Reset Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Keep folder selected so user can re-organize if they want
            int remaining = Directory.GetFiles(selectedFolder).Length;
            lblFolder.Text = "Selected: " + selectedFolder;
            lblStatus.Text = "↩  " + restored + " file(s) restored. " + remaining + " file(s) now in folder.";
            lblStatus.ForeColor = Color.FromArgb(140, 100, 180);
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private bool ValidateFolder()
        {
            if (string.IsNullOrEmpty(selectedFolder))
            {
                MessageBox.Show("Please select a folder first.", "No Folder Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void lblFolder_Click(object sender, EventArgs e) { }
    }
}