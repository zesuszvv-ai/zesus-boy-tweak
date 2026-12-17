using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace zesusLDMtweaks
{
    public partial class powerThrottleOff_Click : Form
    {
        private const string GraphicsDriversPath = @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers";
        private const string ValueName = "HwSchMode";

        public powerThrottleOff_Click()
        {
            InitializeComponent();
        }




        private void Form1_Load(object sender, EventArgs e)
        {
            // Runs when Zesus V2 opens
        }


        private void gpuSched_Click(object sender, EventArgs e)
        {
            SetGpuScheduling(enable: true);
        }

        private void SetGpuScheduling(bool enable)
        {
            try
            {
                using (RegistryKey? key = Registry.LocalMachine.OpenSubKey(GraphicsDriversPath, writable: true))
                {
                    if (key == null)
                    {
                        MessageBox.Show("GraphicsDrivers registry key was not found.", "Zesus V2", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int modeValue = enable ? 2 : 1;
                    key.SetValue(ValueName, modeValue, RegistryValueKind.DWord);
                }

                string stateText = enable ? "Enabled (HwSchMode = 2)" : "Disabled (HwSchMode = 1)";
                MessageBox.Show(
                    $"GPU Scheduling {stateText}.\nRestart your PC for the change to take effect.",
                    "Zesus V2",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Access denied. Run Visual Studio or Zesus V2 as Administrator to edit HKEY_LOCAL_MACHINE.",
                    "Permission Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating GPU scheduling: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void disableAnimations_Click(object sender, EventArgs e)
        {
            DisableWindowsAnimations();
        }

        private void DisableWindowsAnimations()
        {
            try
            {
                // 1. Set Visual Effects to "Custom" (3) so Windows respects our animation tweaks
                using (RegistryKey? visualFx = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", writable: true))
                {
                    visualFx?.SetValue("VisualFXSetting", 3, RegistryValueKind.DWord);
                }

                // 2. Disable Taskbar animations
                using (RegistryKey? advanced = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", writable: true))
                {
                    advanced?.SetValue("TaskbarAnimations", 0, RegistryValueKind.DWord);
                    advanced?.SetValue("ListviewAlphaSelect", 0, RegistryValueKind.DWord);
                    advanced?.SetValue("ListviewShadow", 0, RegistryValueKind.DWord);
                }

                // 3. Disable Window Minimize/Maximize animations
                using (RegistryKey? windowMetrics = Registry.CurrentUser.CreateSubKey(@"Control Panel\Desktop\WindowMetrics", writable: true))
                {
                    windowMetrics?.SetValue("MinAnimate", "0", RegistryValueKind.String);
                }

                // 4. Disable Fade/Slide menu animations & Drag Full Windows
                using (RegistryKey? desktop = Registry.CurrentUser.CreateSubKey(@"Control Panel\Desktop", writable: true))
                {
                    // Turns off most UI fade/slide animations (keeps ClearType fonts crisp)
                    desktop?.SetValue("UserPreferencesMask", new byte[] { 0x90, 0x12, 0x03, 0x80, 0x10, 0x00, 0x00, 0x00 }, RegistryValueKind.Binary);
                    desktop?.SetValue("MenuShowDelay", "0", RegistryValueKind.String);
                    desktop?.SetValue("DragFullWindows", "0", RegistryValueKind.String);
                }

                MessageBox.Show(
                    "Windows animations disabled!\nSign out and back in (or restart Explorer) for every animation change to apply.",
                    "Zesus V2",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error disabling animations: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void mmcssZero_Click(object sender, EventArgs e)
        {
            SetMmcssSystemResponsiveness(0);
        }

        private void SetMmcssSystemResponsiveness(int value)
        {
            try
            {
                const string mmcssPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile";

                using (RegistryKey? key = Registry.LocalMachine.OpenSubKey(mmcssPath, writable: true))
                {
                    if (key == null)
                    {
                        MessageBox.Show("MMCSS SystemProfile registry key was not found.", "Zesus V2", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    key.SetValue("SystemResponsiveness", value, RegistryValueKind.DWord);
                }

                MessageBox.Show(
                    $"SystemResponsiveness set to {value}.\nRestart your PC for the scheduler change to take effect.",
                    "Zesus V2",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Access denied. Run Zesus V2 as Administrator to edit HKEY_LOCAL_MACHINE.",
                    "Permission Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating SystemResponsiveness: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)


        {
            SetPowerThrottling(disableThrottling: true);
        }

        private void SetPowerThrottling(bool disableThrottling)
        {
            try
            {
                const string powerThrottlingPath = @"SYSTEM\CurrentControlSet\Control\Power\PowerThrottling";
                int value = disableThrottling ? 1 : 0;

                using (RegistryKey? key = Registry.LocalMachine.CreateSubKey(powerThrottlingPath, writable: true))
                {
                    if (key == null)
                    {
                        MessageBox.Show("PowerThrottling registry key could not be opened or created.", "Zesus V2", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    key.SetValue("PowerThrottlingOff", value, RegistryValueKind.DWord);
                }

                string statusText = disableThrottling ? "Disabled (PowerThrottlingOff = 1)" : "Enabled (PowerThrottlingOff = 0)";
                MessageBox.Show(
                    $"Power Throttling {statusText}.\nRestart your PC for the power policy change to take effect.",
                    "Zesus V2",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Access denied. Run Zesus V2 as Administrator to edit HKEY_LOCAL_MACHINE.",
                    "Permission Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating Power Throttling: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void debloatApps_Click(object sender, EventArgs e)
        {
            ShowDebloatChecklist();
        }

        private void ShowDebloatChecklist()
        {
            // Display Name -> Appx Package Name pattern
            var bloatwareMap = new Dictionary<string, string>
            {
                { "Clipchamp (Video Editor)", "*Clipchamp.Clipchamp*" },
                { "Microsoft Solitaire Collection", "*MicrosoftSolitaireCollection*" },
                { "Microsoft Bing News", "*BingNews*" },
                { "Microsoft Bing Weather", "*BingWeather*" },
                { "Microsoft Bing Search / Sports", "*Bing*" },
                { "Microsoft People", "*Microsoft.People*" },
                { "Microsoft Maps", "*WindowsMaps*" },
                { "Microsoft Get Help", "*GetHelp*" },
                { "Microsoft Tips", "*Getstarted*" },
                { "Microsoft Feedback Hub", "*WindowsFeedbackHub*" },
                { "Xbox Game Bar / Identity / Speech", "*Xbox*" },
                { "OneDrive (Appx)", "*OneDriveSync*" }
            };

            using (Form pickerForm = new Form())
            {
                pickerForm.Text = "Zesus V2 - Select Bloatware to Remove";
                pickerForm.Size = new Size(440, 470);
                pickerForm.StartPosition = FormStartPosition.CenterParent;
                pickerForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                pickerForm.MaximizeBox = false;
                pickerForm.MinimizeBox = false;
                pickerForm.BackColor = Color.FromArgb(18, 18, 18);
                pickerForm.ForeColor = Color.White;

                CheckedListBox checklist = new CheckedListBox
                {
                    Location = new Point(16, 16),
                    Size = new Size(392, 330),
                    CheckOnClick = true,
                    BackColor = Color.FromArgb(28, 28, 28),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                foreach (string label in bloatwareMap.Keys)
                {
                    checklist.Items.Add(label, isChecked: false);
                }

                Button btnSelectAll = new Button
                {
                    Text = "Select All",
                    Location = new Point(16, 358),
                    Size = new Size(95, 32),
                    BackColor = Color.FromArgb(40, 40, 40),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnSelectAll.Click += (_, _) =>
                {
                    for (int i = 0; i < checklist.Items.Count; i++)
                        checklist.SetItemChecked(i, true);
                };

                Button btnClearAll = new Button
                {
                    Text = "Clear",
                    Location = new Point(118, 358),
                    Size = new Size(75, 32),
                    BackColor = Color.FromArgb(40, 40, 40),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnClearAll.Click += (_, _) =>
                {
                    for (int i = 0; i < checklist.Items.Count; i++)
                        checklist.SetItemChecked(i, false);
                };

                Button btnRemove = new Button
                {
                    Text = "Remove Selected",
                    Location = new Point(268, 358),
                    Size = new Size(140, 32),
                    BackColor = Color.FromArgb(180, 40, 40),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnRemove.Click += (_, _) =>
                {
                    if (checklist.CheckedItems.Count == 0)
                    {
                        MessageBox.Show("Check at least one app first.", "Zesus V2", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    DialogResult confirm = MessageBox.Show(
                        $"Remove {checklist.CheckedItems.Count} selected app(s) for the current user?",
                        "Confirm Debloat",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (confirm != DialogResult.Yes)
                        return;

                    var selectedPatterns = new List<string>();
                    foreach (object item in checklist.CheckedItems)
                    {
                        string key = item.ToString() ?? "";
                        if (bloatwareMap.TryGetValue(key, out string? pattern) && !string.IsNullOrWhiteSpace(pattern))
                        {
                            selectedPatterns.Add(pattern);
                        }
                    }

                    RemoveSelectedAppxPackages(selectedPatterns);
                    pickerForm.Close();
                };

                pickerForm.Controls.Add(checklist);
                pickerForm.Controls.Add(btnSelectAll);
                pickerForm.Controls.Add(btnClearAll);
                pickerForm.Controls.Add(btnRemove);

                pickerForm.ShowDialog(this);
            }
        }

        private void RemoveSelectedAppxPackages(List<string> packagePatterns)
        {
            if (packagePatterns.Count == 0)
                return;

            try
            {
                string joinedPatterns = string.Join("', '", packagePatterns);
                string psCommand =
                    $"$patterns = @('{joinedPatterns}'); " +
                    "foreach ($p in $patterns) { " +
                    "  Get-AppxPackage -Name $p -ErrorAction SilentlyContinue | Remove-AppxPackage -ErrorAction SilentlyContinue; " +
                    "}";

                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{psCommand}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var proc = System.Diagnostics.Process.Start(psi))
                {
                    proc?.WaitForExit();
                }

                MessageBox.Show(
                    "Selected bloatware removal completed.",
                    "Zesus V2",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing selected apps: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
         
         private void finalBoost_Click(object sender, EventArgs e)
        {
            ApplyFinalBoost();
        }

        private void ApplyFinalBoost()
        {
            try
            {
                using (var dwm = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\Dwm", true))
                    dwm?.SetValue("OverlayTestMode", 5, RegistryValueKind.DWord);

                using (var prio = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Control\PriorityControl", true))
                    prio?.SetValue("Win32PrioritySeparation", 38, RegistryValueKind.DWord);

                using (var net = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", true))
                    net?.SetValue("NetworkThrottlingIndex", unchecked((int)0xFFFFFFFF), RegistryValueKind.DWord);

                using (var fse = Registry.CurrentUser.CreateSubKey(@"System\GameConfigStore", true))
                {
                    fse?.SetValue("GameDVR_FSEBehaviorMode", 2, RegistryValueKind.DWord);
                    fse?.SetValue("GameDVR_HonorUserFSEBehaviorMode", 1, RegistryValueKind.DWord);
                    fse?.SetValue("GameDVR_Enabled", 0, RegistryValueKind.DWord);
                }

                using (var dvr = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\GameDVR", true))
                    dvr?.SetValue("AppCaptureEnabled", 0, RegistryValueKind.DWord);

                using (var gameBar = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar", true))
                {
                    gameBar?.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
                    gameBar?.SetValue("AutoGameModeEnabled", 1, RegistryValueKind.DWord);
                }

                MessageBox.Show("Final boost applied! Restart PC to finish.", "Zesus V2", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying final boost: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }




