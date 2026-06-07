# Brute Force Password Cracker (Multi‑threaded)

A Windows Forms application that generates a random password, hashes it with SHA256 + static salt, then cracks it using a brute‑force attack. The attack runs in parallel using (CPU cores – 1) threads, with a graphical interface showing progress, elapsed time, and the found password. A benchmark compares single‑thread vs multi‑thread performance.

## Requirements Fulfilled

- Password hashed with SHA256 using a constant static salt.
- Random password length between 4 and 5 characters.
- Brute force generates all combinations from length 1 up to 6 (does not know the password length).
- Multi‑threaded attack using maximum (CPU cores – 1) threads.
- GUI with start/stop button, progress bar, elapsed time display, result output.
- Immediate stop when password is found.
- Separate classes for each major functionality.
- Performance benchmark (single‑thread vs multi‑thread).

## How to Build and Run

### Prerequisites
- [.NET 6 SDK](https://dotnet.microsoft.com/en-us/download) or later.

### Steps
1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/BruteForceCracker.git
   cd BruteForceCracker