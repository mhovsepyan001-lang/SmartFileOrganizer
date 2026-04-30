# Smart File Organizer

A desktop application built in C# that automatically organizes files into categorized folders based on their file type. The system scans a selected directory, classifies files using a rule-based algorithm, and moves them into structured folders — with a preview before any changes are made.

---

## Features

- Scan any user-selected folder
- Automatically categorize files by extension
- Preview all planned file movements before executing
- Undo the last organization action
- Remove empty folders after cleanup
- Simple and intuitive graphical interface

---

## Algorithms and Data Structures Used

| Algorithm | Description |
|---|---|
| **HashMap Lookup** | Maps file extensions to target folders for instant categorization |
| **Grouping Algorithm** | Groups files by category before moving them into directories |
| **Splitting Algorithm** | Extracts file extensions from filenames for classification |
| **Reverse Mapping (Undo)** | Stores a log of file movements to restore files to original locations |
| **Cleanup Algorithm** | Recursively removes empty folders after file organization |

---

## File Categories

| Category | Extensions |
|---|---|
| Images | .jpg, .png, .gif, .bmp |
| Documents | .pdf, .docx, .txt, .xlsx |
| Audio | .mp3, .wav, .flac |
| Video | .mp4, .avi, .mov |
| Others | everything else |

---

## Technologies

- **Language:** C#
- **Framework:** .NET (Windows Forms)
- **IDE:** Visual Studio
- **Key Namespace:** System.IO

---

## How to Run

1. Clone the repository
```bash
git clone https://github.com/YOUR_USERNAME/SmartFileOrganizer.git
```
2. Open `SmartFileOrganizer.slnx` in Visual Studio
3. Press `F5` to build and run
4. Select a folder in the application
5. Click Scan to preview file movements
6. Confirm to organize or cancel to go back

---

## Project Structure

```
SmartFileOrganizer/
├── Program.cs                  ← application entry point
├── MainForm.cs                 ← main UI and logic
├── MainForm.Designer.cs        ← auto-generated UI layout
├── SmartFileOrganizer.csproj   ← project configuration
└── SmartFileOrganizer.slnx     ← Visual Studio solution file
```

---

## How It Works

1. User selects a folder through the interface
2. The scanner reads all files and extracts their extensions
3. Each file is matched to a category using the extension map
4. A preview is shown listing where each file will be moved
5. User confirms and files are automatically moved into subfolders
6. Empty folders are cleaned up
7. User can undo the last action if needed

---

## Authors

- **Meri Hovsepyan** — Application development, implementation, and testing
- **Astghik Karapetyan** — Documentation and presentation

---

## University

French University in Armenia  
Faculty of Computer Science and Applied Mathematics  
Project S2 — May 2026
