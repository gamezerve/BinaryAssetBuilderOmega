// Reborn: attach close confirmation to EA Studio and contain each owned build in a Windows job, never enumerate or kill unrelated processes.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace Reborn
{
    public static class StudioLifecycle
    {
        private static BuildSession current;
        private static Form studio;
        private static bool installed;
        // Reborn: checked map choices belong to the current mod; All is exclusive and no choice must never imply All.
        private static CheckedListBox mapPicker;
        private static bool updatingMaps;
        // Reborn: injectable confirmation is internal to the assembly's offline harness; production always uses a real Yes/No dialog.
        internal static Func<DialogResult> Confirmation = null;
        // Reborn: EA Studio colors only its own step/build summary lines green; redirected backend lines with the same meaning are recolored here.
        private static readonly Regex GreenLine = new Regex(@"^(?:\[\d\d:\d\d:\d\d(?:\.\d+)?\] )?(?:Step time taken: |(?:Validation|Compilation) (?:started|completed): |Validation Completed \(no publication\)\.$)", RegexOptions.CultureInvariant);
        // Reborn: skipped phases are visually red without changing their text or classifying them as build errors.
        private static readonly Regex SkippedLine = new Regex(@"^(?:\[\d\d:\d\d:\d\d(?:\.\d+)?\] )?Skipped:", RegexOptions.CultureInvariant);
        // Reborn: user choice and absent/empty sources use EA's warning text color; unimplemented stages retain red.
        private static readonly Regex OptionalSkippedLine = new Regex(@"^(?:\[\d\d:\d\d:\d\d(?:\.\d+)?\] )?Skipped: \[(?:Optional|No input)\]", RegexOptions.CultureInvariant);
        private static RichTextBox output;
        // Reborn: keep the native selection hook alive for the lifetime of EA's log control.
        private static LogSelectionWindow outputSelection;
        private static int colored;
        private static bool recoloring;
        // Reborn: keep the build action and status visible at the bottom even when the map checklist grows.
        private static Panel buildFooter;
        private static Button buildButton;
        // Reborn: keep the optional encoder setting separate from per-mod build options.
        private static Button audioEncoderButton;
        private const string AudioEncoderSettingFile = "uprising-audio-encoder.path";
        private static Control buildButtonOwner;
        private static BuildStatusIndicator buildStatus;
        private static bool buildInProgress;
        private static bool buildHadError;
        private static string buildCaption = "Ready";

        //-------------------------------------------------------------------------------------------------
        /** Reborn: defer main-form attachment until EA has completed its constructor and entered the message loop. */
        //-------------------------------------------------------------------------------------------------
        public static void Install()
        {
            if (installed) return;
            installed = true;
            Application.Idle += OnIdle;
            OnIdle(null, EventArgs.Empty);
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: select the first top-level application form once; closing a documentation/error dialog must not cancel a build. */
        //-------------------------------------------------------------------------------------------------
        private static void OnIdle(object sender, EventArgs args)
        {
            if (Application.OpenForms.Count == 0) return;
            Form form = Application.OpenForms[0];
            Attach(form);
            // Reborn: initialize() can run inside Form.Load before EA generates its build options.
            if (AttachMapPicker(form, AppDomain.CurrentDomain.BaseDirectory)) Application.Idle -= OnIdle;
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: the same event attachment is exercised by hidden synthetic forms in the offline regression harness. */
        //-------------------------------------------------------------------------------------------------
        internal static void Attach(Form form)
        {
            if (studio != null) return;
            studio = form;
            // Reborn: give the Uprising SDK its own main-window title.
            studio.Text = "Uprising Mod BuildStudio";
            studio.FormClosing += OnClosing;
            AttachOutput(form);
            AttachBuildStatus(form);
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: share a fixed bottom row between EA's original Build Mod button and the live status indicator. */
        //-------------------------------------------------------------------------------------------------
        private static void AttachBuildStatus(Form form)
        {
            if (buildFooter != null) return;
            FieldInfo field = form.GetType().GetField("buttonBuildMod", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            Button button = field == null ? null : field.GetValue(form) as Button;
            buildFooter = new Panel { Name = "rebornBuildFooter", Dock = DockStyle.Bottom, Height = Math.Max(40, button == null ? 40 : button.Height + 10), Padding = new Padding(8, 5, 8, 5) };
            buildStatus = new BuildStatusIndicator { Name = "rebornBuildStatus", Dock = DockStyle.Fill, TabStop = false, AccessibleName = "Build status", AccessibleRole = AccessibleRole.StatusBar };
            buildFooter.Controls.Add(buildStatus);
            // Reborn: keep the compiler version at the right edge while the build status uses the remaining space.
            var compilerVersion = new Label
            {
                Name = "rebornCompilerVersion", Text = "v1.00", Dock = DockStyle.Right,
                AutoSize = false, TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(12, 0, 0, 0), AccessibleName = "Compiler version v1.00"
            };
            buildFooter.Controls.Add(compilerVersion);
            // Reborn: size only the width so the label can center vertically across the footer.
            compilerVersion.Width = compilerVersion.PreferredWidth;
            // Reborn: keep the browsable per-SDK encoder setting available even with no mod selected.
            audioEncoderButton = new Button { Name = "rebornAudioEncoder", Text = "Audio Encoder...", Dock = DockStyle.Right, AutoSize = true, AccessibleName = "Audio Encoder Settings" };
            audioEncoderButton.Click += delegate { ShowAudioEncoderSettings(form, AppDomain.CurrentDomain.BaseDirectory); };
            buildFooter.Controls.Add(audioEncoderButton);
            if (button != null)
            {
                // Reborn: reparent the existing button so its event handler, enabled state and build action remain EA's own.
                buildButton = button;
                buildButtonOwner = button.Parent;
                if (buildButtonOwner != null) buildButtonOwner.EnabledChanged += delegate { UpdateBuildButton(); };
                button.Dock = DockStyle.Left;
                buildFooter.Controls.Add(button);
            }
            form.Controls.Add(buildFooter);
            // Reborn: dock the footer before the original Fill content, reserving real space rather than covering the log or options.
            buildFooter.SendToBack();
            ShowBuildState();
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: expose immediate start/success/failure callbacks to the exact-reference Studio adapter. */
        //-------------------------------------------------------------------------------------------------
        public static void BuildStarting() { SetBuildState(true, false, "Starting build"); }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: a successful worker returns Ready only if no compiler error was reported during that build. */
        //-------------------------------------------------------------------------------------------------
        public static void BuildSucceeded() { SetBuildState(false, buildHadError, buildHadError ? "Stopped" : "Ready"); }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: validation exceptions, worker failures and explicit error termination all retain a red Stopped indicator. */
        //-------------------------------------------------------------------------------------------------
        public static void BuildFailed() { SetBuildState(false, true, "Stopped"); }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: marshal process callbacks onto the UI thread without queuing work after the window has been disposed. */
        //-------------------------------------------------------------------------------------------------
        private static void SetBuildState(bool running, bool failed, string caption)
        {
            if (studio != null && studio.IsDisposed) return;
            if (studio != null && studio.InvokeRequired)
            {
                studio.BeginInvoke(new MethodInvoker(delegate { SetBuildState(running, failed, caption); }));
                return;
            }
            buildInProgress = running;
            buildHadError = failed;
            buildCaption = caption;
            UpdateBuildButton();
            ShowBuildState();
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: the fixed-footer button follows its original options owner's enabled state and cannot dispatch a second active build. */
        //-------------------------------------------------------------------------------------------------
        private static void UpdateBuildButton()
        {
            if (buildButton != null && !buildButton.IsDisposed)
                buildButton.Enabled = !buildInProgress && (buildButtonOwner == null || buildButtonOwner.Enabled);
            // Reborn: the worker uses a fixed encoder setting for its lifetime.
            if (audioEncoderButton != null && !audioEncoderButton.IsDisposed)
                audioEncoderButton.Enabled = !buildInProgress;
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: let the user select or clear a local sndconvert executable without copying it or changing their mod. */
        //-------------------------------------------------------------------------------------------------
        private static void ShowAudioEncoderSettings(IWin32Window owner, string sdk)
        {
            string setting = Path.Combine(sdk, AudioEncoderSettingFile);
            try
            {
                using (var dialog = new Form { Text = "Audio Encoder", StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(570, 125), MinimumSize = new Size(570, 155), MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false })
                {
                    // Reborn: distinguish the packaged recommendation from an explicit user override.
                    string bundled = Path.Combine(sdk, @"tools\audio\sndconvert.exe");
                    string selected = ReadAudioEncoderPath(setting);
                    string fallback = File.Exists(bundled) ? bundled : String.Empty;
                    string description = fallback.Length > 0 ? "Recommended: bundled sndconvert. Browse only to override it." : "Bundle not installed. Browse to select a local sndconvert.";
                    var hint = new Label { Text = description + "\nReady-made .easnd files do not require an encoder.", AutoSize = true, Location = new Point(12, 12) };
                    var path = new TextBox { ReadOnly = true, Text = selected.Length == 0 ? fallback : selected, Left = 12, Top = 55, Width = 463, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AccessibleName = "External audio encoder path" };
                    var browse = new Button { Text = "Browse...", Left = 485, Top = 53, Width = 73, Anchor = AnchorStyles.Top | AnchorStyles.Right };
                    var clear = new Button { Text = "Use Default", Left = 386, Top = 88, Width = 89, Anchor = AnchorStyles.Top | AnchorStyles.Right };
                    var close = new Button { Text = "Close", Left = 485, Top = 88, Width = 73, Anchor = AnchorStyles.Top | AnchorStyles.Right, DialogResult = DialogResult.Cancel };
                    clear.Enabled = selected.Length != 0;
                    browse.Click += delegate
                    {
                        using (var picker = new OpenFileDialog { Title = "Select sndconvert.exe", Filter = "Sound converter (*.exe)|*.exe", CheckFileExists = true, RestoreDirectory = true })
                        {
                            if (File.Exists(path.Text)) { picker.InitialDirectory = Path.GetDirectoryName(path.Text); picker.FileName = Path.GetFileName(path.Text); }
                            if (picker.ShowDialog(dialog) != DialogResult.OK) return;
                            try { SaveAudioEncoderPath(setting, picker.FileName); path.Text = ReadAudioEncoderPath(setting); clear.Enabled = true; }
                            catch (Exception error) { MessageBox.Show(dialog, error.Message, dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
                        }
                    };
                    clear.Click += delegate
                    {
                        try { SaveAudioEncoderPath(setting, null); path.Text = fallback; clear.Enabled = false; }
                        catch (Exception error) { MessageBox.Show(dialog, error.Message, dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    };
                    dialog.Controls.AddRange(new Control[] { hint, path, browse, clear, close });
                    dialog.CancelButton = close;
                    dialog.ShowDialog(owner);
                }
            }
            catch (IOException error) { MessageBox.Show(owner, error.Message, "Audio Encoder", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (UnauthorizedAccessException error) { MessageBox.Show(owner, error.Message, "Audio Encoder", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: bound the path read and let a stale choice be changed or cleared rather than blocking Studio startup. */
        //-------------------------------------------------------------------------------------------------
        private static string ReadAudioEncoderPath(string setting)
        {
            if (!File.Exists(setting)) return String.Empty;
            if (new FileInfo(setting).Length > 32768) return "[Invalid encoder path setting]";
            return File.ReadAllText(setting).TrimEnd('\r', '\n');
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: persist only the explicit selected executable via a same-directory replacement. */
        //-------------------------------------------------------------------------------------------------
        private static void SaveAudioEncoderPath(string setting, string fullPath)
        {
            if (String.IsNullOrEmpty(fullPath)) { File.Delete(setting); return; }
            if (!Path.IsPathRooted(fullPath) || !String.Equals(Path.GetExtension(fullPath), ".exe", StringComparison.OrdinalIgnoreCase) || !File.Exists(fullPath))
                throw new InvalidDataException("Choose an existing sndconvert executable.");
            string temporary = setting + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, Path.GetFullPath(fullPath), new UTF8Encoding(false));
                if (File.Exists(setting)) File.Replace(temporary, setting, null);
                else File.Move(temporary, setting);
            }
            finally { File.Delete(temporary); }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: keep text and color together, including an accessible caption for users who cannot distinguish the lamp colors. */
        //-------------------------------------------------------------------------------------------------
        private static void ShowBuildState()
        {
            if (buildStatus == null || buildStatus.IsDisposed) return;
            buildStatus.Text = buildCaption;
            buildStatus.AccessibleDescription = buildCaption;
            buildStatus.LampColor = buildInProgress ? Color.Gold : buildHadError ? Color.Firebrick : Color.ForestGreen;
            buildStatus.Invalidate();
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: follow actual backend phase lines and map source paths; warnings and log clearing never masquerade as build failure. */
        //-------------------------------------------------------------------------------------------------
        private static void ReadBuildStatusLine(string text)
        {
            string line = Regex.Replace(text.Trim(), @"^\[\d\d:\d\d:\d\d(?:\.\d+)?\]\s*", "");
            if (line.StartsWith("Building Mod ", StringComparison.OrdinalIgnoreCase)) { BuildStarting(); return; }
            if (Regex.IsMatch(line, @"^(?:Error|Critical):", RegexOptions.IgnoreCase))
            {
                buildHadError = true;
                if (!buildInProgress || Regex.IsMatch(line, @"\bBuild Failed\b", RegexOptions.IgnoreCase)) BuildFailed();
                return;
            }
            // Reborn: treat Studio's neutral failure footer as terminal even without an error-code prefix.
            if (line.StartsWith("Build failed.", StringComparison.OrdinalIgnoreCase)) { BuildFailed(); return; }
            if (line.Equals("Build Completed", StringComparison.OrdinalIgnoreCase) || line.Equals("Build Completed!", StringComparison.OrdinalIgnoreCase))
            { if (buildInProgress) BuildSucceeded(); return; }
            if (!buildInProgress) return;
            Match phase = Regex.Match(line, @"^Step \d+:\s*(.+)$");
            if (phase.Success)
            {
                string caption = phase.Groups[1].Value;
                switch (caption.ToLowerInvariant())
                {
                    case "clearing built mod": caption = "Preparing build workspace"; break;
                    case "building aptui": caption = "Compiling AptUI"; break;
                    case "building global data": caption = "Compiling global data"; break;
                    case "building static data": caption = "Compiling static data"; break;
                    case "building maps": caption = "Compiling maps"; break;
                    case "creating big files": caption = "Creating BIG files"; break;
                    case "creating skudef file": caption = "Creating SKUDef"; break;
                }
                SetBuildState(true, buildHadError, caption);
            }
            else if (line.StartsWith("Map source: ", StringComparison.Ordinal))
            {
                string source = line.Substring("Map source: ".Length).Trim();
                string map = Path.GetFileName(Path.GetDirectoryName(source));
                if (!String.IsNullOrEmpty(map)) SetBuildState(true, buildHadError, "Compiling map: " + map);
            }
        }

        // Reborn: a painted lamp needs no external image resource and scales with the footer's current font and height.
        private sealed class BuildStatusIndicator : Control
        {
            internal Color LampColor = Color.ForestGreen;
            //-------------------------------------------------------------------------------------------------
            /** Reborn: double buffering keeps rapid compiler progress updates from flickering. */
            //-------------------------------------------------------------------------------------------------
            internal BuildStatusIndicator() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true); }
            //-------------------------------------------------------------------------------------------------
            /** Reborn: draw the status lamp and an ellipsized caption while retaining the full caption for accessibility. */
            //-------------------------------------------------------------------------------------------------
            protected override void OnPaint(PaintEventArgs args)
            {
                base.OnPaint(args);
                int diameter = Math.Max(8, Math.Min(14, Font.Height));
                Rectangle lamp = new Rectangle(14, (Height - diameter) / 2, diameter, diameter);
                args.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(LampColor)) args.Graphics.FillEllipse(brush, lamp);
                using (var pen = new Pen(ControlPaint.Dark(LampColor))) args.Graphics.DrawEllipse(pen, lamp);
                TextRenderer.DrawText(args.Graphics, Text, Font, new Rectangle(lamp.Right + 8, 0, Math.Max(0, Width - lamp.Right - 12), Height), ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: replace the reserved option row once EA has generated its controls. */
        //-------------------------------------------------------------------------------------------------
        private static bool AttachMapPicker(Form form, string sdkRoot)
        {
            if (mapPicker != null) return true;
            const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
            Type type = form.GetType();
            FieldInfo modsField = type.GetField("cmbMods", fields);
            FieldInfo optionsField = type.GetField("generatedModGUIData", fields);
            if (modsField == null || optionsField == null) return true;

            var mods = (ComboBox)modsField.GetValue(form);
            var options = (Dictionary<string, Control>)optionsField.GetValue(form);
            Control mapOption;
            if (!options.TryGetValue("buildmaps", out mapOption)) return false;
            var buildMaps = (CheckBox)mapOption;
            var panel = (TableLayoutPanel)buildMaps.Parent;
            int rowIndex = panel.Controls.GetChildIndex(buildMaps) + 1;
            if (rowIndex >= panel.Controls.Count) return true;
            var marker = panel.Controls[rowIndex] as Label;
            if (marker == null || marker.Text != "Official maps to build") return true;

            mapPicker = new CheckedListBox
            {
                Name = "clbOfficialMaps",
                AccessibleName = marker.Text,
                CheckOnClick = true,
                IntegralHeight = false,
                HorizontalScrollbar = true,
                FormattingEnabled = true,
                Anchor = AnchorStyles.Left,
                Margin = marker.Margin,
                TabIndex = marker.TabIndex,
                Enabled = buildMaps.Checked
            };
            mapPicker.Height = mapPicker.ItemHeight * 6 + SystemInformation.HorizontalScrollBarHeight + 4;
            mapPicker.Format += delegate(object sender, ListControlConvertEventArgs args)
            {
                var directory = args.ListItem as DirectoryInfo;
                if (directory != null)
                    args.Value = (String.Equals(directory.Name, "All", StringComparison.OrdinalIgnoreCase) ? directory.Name + " (map folder)" : directory.Name)
                        + (File.Exists(Path.Combine(directory.FullName, "map.xml")) ? "" : " (source missing)");
            };
            mapPicker.ItemCheck += OnMapItemCheck;
            panel.SuspendLayout();
            int column = panel.GetColumn(marker);
            int row = panel.GetRow(marker);
            panel.Controls.Remove(marker);
            panel.Controls.Add(mapPicker, column, row);
            panel.Controls.SetChildIndex(mapPicker, rowIndex);
            // Reborn: EA sizes the options containers from the original label height during Form.Load.
            int extraHeight = Math.Max(0, mapPicker.Height - marker.Height);
            for (Control container = panel; container != null && container != form && !container.AutoSize; container = container.Parent)
                container.Height += extraHeight;
            marker.Dispose();
            panel.ResumeLayout(true);

            // Reborn: keep the taller checklist and Build Mod visible and resize long map names with the options pane.
            form.MinimumSize = new Size(Math.Max(form.MinimumSize.Width, 960), Math.Max(form.MinimumSize.Height, 560));
            Control widthOwner = panel.Parent ?? panel;
            widthOwner.SizeChanged += delegate { ResizeMapPicker(); };

            mods.SelectedIndexChanged += delegate { RefreshMapPicker(sdkRoot, mods.SelectedItem as string, null); };
            buildMaps.CheckedChanged += delegate {
                mapPicker.Enabled = buildMaps.Checked;
                if (buildMaps.Checked) RefreshMapPicker(sdkRoot, mods.SelectedItem as string, SelectedMapDirectories());
            };
            mapPicker.Enter += delegate { RefreshMapPicker(sdkRoot, mods.SelectedItem as string, SelectedMapDirectories()); };
            RefreshMapPicker(sdkRoot, mods.SelectedItem as string, null);
            return true;
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: list direct Official maps with All first, preserving explicit empty choices and missing selected sources. */
        //-------------------------------------------------------------------------------------------------
        private static void RefreshMapPicker(string sdkRoot, string mod, string[] previousDirectories)
        {
            var root = new DirectoryInfo(Path.Combine(sdkRoot, "mods", mod ?? "", "Data", "Maps", "Official"));
            DirectoryInfo[] folders = !String.IsNullOrEmpty(mod) && root.Exists ? root.GetDirectories() : new DirectoryInfo[0];
            Array.Sort(folders, (left, right) => StringComparer.OrdinalIgnoreCase.Compare(left.Name, right.Name));

            mapPicker.BeginUpdate();
            updatingMaps = true;
            try
            {
                int top = mapPicker.TopIndex;
                var previous = new HashSet<string>(previousDirectories ?? new string[0], StringComparer.OrdinalIgnoreCase);
                mapPicker.Items.Clear();
                mapPicker.Items.Add("All", previousDirectories == null);
                foreach (DirectoryInfo folder in folders)
                {
                    if (!File.Exists(Path.Combine(folder.FullName, "map.xml"))) continue;
                    mapPicker.Items.Add(folder, previous.Remove(folder.FullName));
                }
                // Reborn: a removed checked source remains explicit until the user clears it; a refresh cannot broaden a partial build.
                foreach (string missing in previous) mapPicker.Items.Add(new DirectoryInfo(missing), true);
                if (mapPicker.Items.Count > 0) mapPicker.TopIndex = Math.Min(top, mapPicker.Items.Count - 1);
                // Reborn: keep the list inside the options pane and allow long map names to scroll horizontally.
                int labelWidth = 0;
                foreach (object item in mapPicker.Items)
                    labelWidth = Math.Max(labelWidth, TextRenderer.MeasureText(mapPicker.GetItemText(item), mapPicker.Font).Width);
                ResizeMapPicker();
                mapPicker.HorizontalExtent = labelWidth + 32;
            }
            finally { updatingMaps = false; mapPicker.EndUpdate(); }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: use the available options width whenever the window or splitter changes size. */
        //-------------------------------------------------------------------------------------------------
        private static void ResizeMapPicker()
        {
            var panel = (TableLayoutPanel)mapPicker.Parent;
            int available = panel.Parent == null ? panel.ClientSize.Width : panel.Parent.ClientSize.Width - panel.Left - 5;
            int fieldWidth = Math.Max(1, available - mapPicker.Margin.Horizontal);
            panel.Width = Math.Max(panel.Width, fieldWidth + mapPicker.Margin.Horizontal);
            mapPicker.Width = fieldWidth;
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: checking All clears individual maps; checking a map clears All without changing other checked maps. */
        //-------------------------------------------------------------------------------------------------
        private static void OnMapItemCheck(object sender, ItemCheckEventArgs args)
        {
            if (updatingMaps || args.NewValue == CheckState.Unchecked) return;
            updatingMaps = true;
            try
            {
                if (args.Index == 0)
                    for (int index = 1; index < mapPicker.Items.Count; index++) mapPicker.SetItemChecked(index, false);
                else mapPicker.SetItemChecked(0, false);
            }
            finally { updatingMaps = false; }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: null represents All while an empty array preserves the user's explicitly empty selection. */
        //-------------------------------------------------------------------------------------------------
        private static string[] SelectedMapDirectories()
        {
            if (mapPicker == null || mapPicker.GetItemChecked(0)) return null;
            var folders = new List<string>();
            foreach (object item in mapPicker.CheckedItems)
            {
                var folder = item as DirectoryInfo;
                if (folder != null) folders.Add(folder.FullName);
            }
            return folders.ToArray();
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: fail before starting a build when no individual map or All is checked. */
        //-------------------------------------------------------------------------------------------------
        public static string[] GetSelectedMapDirectories()
        {
            string[] folders = SelectedMapDirectories();
            if (folders != null && folders.Length == 0) throw new InvalidDataException("Select at least one Official map or All.");
            return folders;
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: retain the previous single-map adapter seam for All or exactly one selected map. */
        //-------------------------------------------------------------------------------------------------
        public static string GetSelectedMapDirectory()
        {
            string[] folders = GetSelectedMapDirectories();
            if (folders == null) return null;
            if (folders.Length != 1) throw new InvalidDataException("Multiple maps require the updated Studio adapter.");
            return folders[0];
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: pass arbitrary-sized selections through an owned UTF-8 file instead of a command-line array. */
        //-------------------------------------------------------------------------------------------------
        public static string SaveMapSelection(string sdkRoot, string[] directories)
        {
            if (directories == null) return null;
            if (directories.Length == 0) throw new InvalidDataException("Select at least one Official map or All.");
            if (current == null) throw new InvalidOperationException("Map selection requires an owned build session.");
            return current.SaveMapSelection(sdkRoot, directories);
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: find EA's build log box by its designer field; a missing or changed control leaves the log uncolored, never broken. */
        //-------------------------------------------------------------------------------------------------
        private static void AttachOutput(Form form)
        {
            try
            {
                FieldInfo field = form.GetType().GetField("rtbGUIOutput", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                output = field == null ? null : field.GetValue(form) as RichTextBox;
                if (output == null) return;
                colored = 0;
                output.TextChanged += OnOutputChanged;
                // Reborn: character-precise dragging must not expand into the padding around asset labels.
                output.AutoWordSelection = false;
                output.HandleCreated += OnOutputHandleCreated;
                outputSelection = new LogSelectionWindow(output);
            }
            catch (Exception) { output = null; }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: preserve precise dragging after WinForms recreates the log control's native handle. */
        //-------------------------------------------------------------------------------------------------
        private static void OnOutputHandleCreated(object sender, EventArgs args)
        { ((RichTextBox)sender).AutoWordSelection = false; if (outputSelection != null) outputSelection.AttachHandle(); }

        // Reborn: run after RichEdit's default handling, which otherwise re-expands a managed double-click selection on button-up.
        private sealed class LogSelectionWindow : NativeWindow
        {
            private readonly RichTextBox box;
            private bool finishWord;
            private int start, length;
            // Reborn: subclass only the owned log control; no application-wide mouse hook is installed.
            internal LogSelectionWindow(RichTextBox control) { box = control; AttachHandle(); }
            // Reborn: reconnect after control-handle recreation without retaining a stale native handle.
            internal void AttachHandle() { if (Handle != IntPtr.Zero) ReleaseHandle(); AssignHandle(box.Handle); }
            //-------------------------------------------------------------------------------------------------
            /** Reborn: finalize colon/whitespace word bounds after native double-click and button-up processing. */
            //-------------------------------------------------------------------------------------------------
            protected override void WndProc(ref Message message)
            {
                int kind = message.Msg;
                if (kind == 0x0201) finishWord = false;
                base.WndProc(ref message);
                if (kind == 0x0203)
                {
                    long point = message.LParam.ToInt64();
                    OnOutputDoubleClick(box,new MouseEventArgs(MouseButtons.Left,2,(short)(point & 0xffff),(short)((point >> 16) & 0xffff),0));
                    start = box.SelectionStart; length = box.SelectionLength; finishWord = true;
                }
                else if (kind == 0x0202 && finishWord)
                { box.Select(start,length); finishWord = false; }
            }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: double-click selects a complete asset-name component, stopping at colons, path separators or whitespace without selecting padding. */
        //-------------------------------------------------------------------------------------------------
        private static void OnOutputDoubleClick(object sender, MouseEventArgs args)
        {
            if (args.Button != MouseButtons.Left) return;
            var box = (RichTextBox)sender; string text = box.Text;
            int index = box.GetCharIndexFromPosition(args.Location);
            if (index < 0 || index >= text.Length) return;
            int start = index, end = index;
            if (!OutputWordBoundary(text[index]))
            {
                while (start > 0 && !OutputWordBoundary(text[start - 1])) start--;
                while (end < text.Length && !OutputWordBoundary(text[end])) end++;
            }
            box.Select(start, end - start);
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: punctuation within an asset ID stays selectable; colons, both path separators and whitespace delimit components. */
        //-------------------------------------------------------------------------------------------------
        private static bool OutputWordBoundary(char character)
        { return character == ':' || character == '/' || character == '\\' || char.IsWhiteSpace(character); }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: use the actual configured EA warning palette, with its original warning color as fallback. */
        //-------------------------------------------------------------------------------------------------
        private static Color WarningTextColor()
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type helper = assembly.GetType("EALABuild.BuildHelper", false);
                FieldInfo field = helper == null ? null : helper.GetField("warningColor", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (field != null && field.FieldType == typeof(Color)) return (Color)field.GetValue(null);
            }
            return Color.DarkGoldenrod;
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: recolor completed lines and preserve the caret/insertion color for EA's next AppendText. */
        //-------------------------------------------------------------------------------------------------
        private static void OnOutputChanged(object sender, EventArgs args)
        {
            if (recoloring || output == null || output.IsDisposed) return;
            string text = output.Text;
            // Reborn: "Clear Build Log" shortens the text; restart from the beginning.
            if (text.Length < colored) colored = 0;
            int end = text.LastIndexOf('\n');
            if (end < colored) return;
            recoloring = true;
            int start = output.SelectionStart, length = output.SelectionLength; Color insertion = output.SelectionColor;
            try
            {
                for (int at = colored; at <= end; )
                {
                    int next = text.IndexOf('\n', at);
                    string line = text.Substring(at, next - at).TrimEnd('\r');
                    ReadBuildStatusLine(line);
                    if (GreenLine.IsMatch(line)) { output.Select(at, line.Length); output.SelectionColor = Color.Green; }
                    else if (OptionalSkippedLine.IsMatch(line)) { output.Select(at, line.Length); output.SelectionColor = WarningTextColor(); }
                    else if (SkippedLine.IsMatch(line)) { output.Select(at, line.Length); output.SelectionColor = Color.Red; }
                    at = next + 1;
                }
                colored = end + 1;
            }
            catch (Exception) { }
            finally
            {
                // Reborn: never repaint a user's selected range; an empty caret carries the insertion color for EA's next line.
                output.Select(start, length); if (length == 0) output.SelectionColor = insertion;
                recoloring = false;
            }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: allocate a unique job and control objects before EA dispatches its child so even immediate close cannot orphan a late-starting worker. */
        //-------------------------------------------------------------------------------------------------
        public static string Begin()
        {
            if (current != null && current.Running) throw new InvalidOperationException("This Studio already owns an active build.");
            if (current != null) current.Dispose();
            current = new BuildSession();
            BuildStarting();
            return current.Token;
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: release a finished session only after the complete owned process tree has exited, independent of UI callback timing. */
        //-------------------------------------------------------------------------------------------------
        public static void Complete()
        {
            if (current == null) return;
            // Reborn: an exit callback arriving after window disposal must not queue work to a destroyed UI handle.
            if (studio != null && studio.IsDisposed) { current.Dispose(); current = null; return; }
            // Reborn: serialize session disposal with the main form's close handler, including callbacks raised on a process-exit thread.
            if (studio != null && studio.InvokeRequired) { studio.BeginInvoke(new MethodInvoker(Complete)); return; }
            if (current.ActiveProcesses != 0) return;
            current.Dispose(); current = null;
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: No cancels window closure, Yes cancels only this job; any failure keeps the window open with its ownership handles intact. */
        //-------------------------------------------------------------------------------------------------
        private static void OnClosing(object sender, FormClosingEventArgs args)
        {
            // Reborn: respect any earlier EA close veto instead of overriding unrelated save/validation decisions.
            bool earlierVeto = args.Cancel;
            BuildSession session = current;
            if (session == null || !session.Running) { Complete(); return; }
            args.Cancel = true;
            DialogResult answer = Confirmation == null
                ? MessageBox.Show(studio, "A build is still running. Cancel the build and close the SDK?", "Uprising Mod SDK", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                : Confirmation();
            if (answer != DialogResult.Yes) return;
            // Reborn: a build can finish while the confirmation dialog is open; do not cancel an already disposed session.
            if (!Object.ReferenceEquals(current, session) || !session.Running) { args.Cancel = earlierVeto; Complete(); return; }
            try
            {
                session.Cancel();
                if (Object.ReferenceEquals(current, session)) { current = null; session.Dispose(); }
                args.Cancel = earlierVeto;
            }
            catch (Exception error)
            {
                if (Confirmation != null) throw;
                MessageBox.Show(studio, "The build could not be stopped safely; the SDK was left open.\n" + error.Message, "Uprising Mod SDK", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: execute only the EA-dispatched build host; the actual worker is suspended until job assignment succeeds. */
        //-------------------------------------------------------------------------------------------------
        [STAThread]
        private static int Main(string[] args)
        {
            try
            {
                if (args.Length < 3 || args[0] != "--run") throw new InvalidDataException("Expected an owned Studio build request.");
                Guid token; if (!Guid.TryParseExact(args[1], "N", out token)) throw new InvalidDataException("Invalid build session.");
                return RunHost(args);
            }
            catch (Exception error) { Console.WriteLine("Critical: STUDIOHOST Studio build host failed: " + error.Message); return 1; }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: standard handles retain EA's redirected logging, while only the contained PowerShell/descendants receive cancellation. */
        //-------------------------------------------------------------------------------------------------
        internal static int RunHost(string[] args)
        {
            string token = args[1];
            using (EventWaitHandle cancel = EventWaitHandle.OpenExisting(BuildSession.Name(token, "Cancel")))
            using (EventWaitHandle done = EventWaitHandle.OpenExisting(BuildSession.Name(token, "Done")))
            using (EventWaitHandle started = EventWaitHandle.OpenExisting(BuildSession.Name(token, "Started")))
            {
                started.Set();
                Native.ProcessInfo process = new Native.ProcessInfo(); IntPtr job = IntPtr.Zero;
                try
                {
                    if (cancel.WaitOne(0)) return 1223;
                    job = Native.OpenJobObject(1, false, BuildSession.Name(token, "Job")); Native.Check(job != IntPtr.Zero);
                    string command = Quote(args[2]); for (int i = 3; i < args.Length; i++) command += " " + Quote(args[i]);
                    Native.StartupInfo startup = new Native.StartupInfo(); startup.Size = Marshal.SizeOf(typeof(Native.StartupInfo));
                    startup.Flags = 0x100; startup.Input = Native.GetStdHandle(-10); startup.Output = Native.GetStdHandle(-11); startup.Error = Native.GetStdHandle(-12);
                    // Reborn: make only the host's existing standard streams inheritable; job/control handles are never inherited.
                    foreach (IntPtr handle in new IntPtr[] { startup.Input, startup.Output, startup.Error })
                        if (handle != IntPtr.Zero && handle != new IntPtr(-1)) Native.Check(Native.SetHandleInformation(handle, 1, 1));
                    Native.Check(Native.CreateProcess(args[2], new StringBuilder(command), IntPtr.Zero, IntPtr.Zero, true, 0x08000004, IntPtr.Zero, null, ref startup, out process));
                    Native.Check(Native.AssignProcessToJobObject(job, process.Process));
                    // Reborn: leave the GUI as the sole job owner; abnormal GUI termination then also kills its contained workers.
                    Native.CloseHandle(job); job = IntPtr.Zero;
                    if (cancel.WaitOne(0)) Native.Check(Native.TerminateProcess(process.Process, 1223));
                    else Native.Check(Native.ResumeThread(process.Thread) != UInt32.MaxValue);
                    Native.Check(Native.WaitForSingleObject(process.Process, UInt32.MaxValue) == 0);
                    uint code; Native.Check(Native.GetExitCodeProcess(process.Process, out code));
                    if (cancel.WaitOne(0))
                    {
                        CleanupCancelledRun(token);
                        Console.WriteLine("Critical: BUILDCANCELLED Build cancelled by Studio close. Owned workers stopped and SDK lock released.");
                        return 1223;
                    }
                    return unchecked((int)code);
                }
                catch
                {
                    if (process.Process != IntPtr.Zero) { Native.TerminateProcess(process.Process, 1223); Native.WaitForSingleObject(process.Process, 5000); }
                    throw;
                }
                finally
                {
                    if (job != IntPtr.Zero) Native.CloseHandle(job);
                    if (process.Thread != IntPtr.Zero) Native.CloseHandle(process.Thread);
                    if (process.Process != IntPtr.Zero) Native.CloseHandle(process.Process);
                    done.Set();
                }
            }
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: remove only this GUID-owned marked private work tree after cancellation; sources and final outputs are never cleanup targets. */
        //-------------------------------------------------------------------------------------------------
        private static void CleanupCancelledRun(string token)
        {
            string sdk = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "..", ".."));
            string root = Path.Combine(sdk, ".work", token);
            if (!Directory.Exists(root)) return;
            string marker = Path.Combine(root, "studio-owner.txt");
            if (!File.Exists(marker) || File.ReadAllText(marker) != token) { Console.WriteLine("Warning: CANCELWORKRETAINED Missing or mismatched ownership marker. Cancelled work retained at " + root); return; }
            for (DirectoryInfo at = new DirectoryInfo(root); at != null; at = at.Parent)
                if ((at.Attributes & FileAttributes.ReparsePoint) != 0) throw new IOException("Redirected cancelled work retained.");
            foreach (string path in Directory.GetFileSystemEntries(root, "*", SearchOption.AllDirectories))
                if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new IOException("Redirected cancelled work retained.");
            Directory.Delete(root, true);
        }

        //-------------------------------------------------------------------------------------------------
        /** Reborn: quote every argument according to Windows process parsing, including embedded quotes and trailing backslashes. */
        //-------------------------------------------------------------------------------------------------
        internal static string Quote(string value)
        {
            StringBuilder result = new StringBuilder("\""); int slashes = 0;
            foreach (char c in value)
            {
                if (c == '\\') { slashes++; continue; }
                if (c == '"') { result.Append('\\', slashes * 2 + 1); result.Append(c); slashes = 0; continue; }
                result.Append('\\', slashes); slashes = 0; result.Append(c);
            }
            result.Append('\\', slashes * 2); return result.Append('"').ToString();
        }

        internal sealed class BuildSession : IDisposable
        {
            internal readonly string Token = Guid.NewGuid().ToString("N");
            internal readonly EventWaitHandle CancelEvent;
            internal readonly EventWaitHandle Done;
            internal readonly EventWaitHandle Started;
            internal readonly Mutex Publish;
            private IntPtr job;
            // Reborn: the session removes only the selection file it successfully created.
            private string mapSelectionPath;

            //-------------------------------------------------------------------------------------------------
            /** Reborn: no breakaway limits are permitted; ownership begins before any worker can execute user code. */
            //-------------------------------------------------------------------------------------------------
            internal BuildSession()
            {
                job = Native.CreateJobObject(IntPtr.Zero, Name(Token, "Job")); Native.Check(job != IntPtr.Zero);
                try
                {
                    Native.ExtendedLimits limits = new Native.ExtendedLimits(); limits.Basic.Flags = 0x2000;
                    Native.Check(Native.SetInformationJobObject(job, 9, ref limits, (uint)Marshal.SizeOf(typeof(Native.ExtendedLimits))));
                    CancelEvent = new EventWaitHandle(false, EventResetMode.ManualReset, Name(Token, "Cancel"));
                    Done = new EventWaitHandle(false, EventResetMode.ManualReset, Name(Token, "Done"));
                    Started = new EventWaitHandle(false, EventResetMode.ManualReset, Name(Token, "Started"));
                    Publish = new Mutex(false, Name(Token, "Publish"));
                }
                catch { Dispose(); throw; }
            }

            //-------------------------------------------------------------------------------------------------
            /** Reborn: names are session-scoped, never a shared global PID or process-name selector. */
            //-------------------------------------------------------------------------------------------------
            internal static string Name(string token, string suffix) { return "Local\\RebornStudio-" + token + "-" + suffix; }

            //-------------------------------------------------------------------------------------------------
            /** Reborn: create one session-owned map list so large selections do not depend on Windows argument length. */
            //-------------------------------------------------------------------------------------------------
            internal string SaveMapSelection(string sdkRoot, string[] directories)
            {
                if (mapSelectionPath != null) throw new InvalidOperationException("This build session already has a map selection.");
                foreach (string directory in directories)
                    if (String.IsNullOrEmpty(directory) || !Path.IsPathRooted(directory) || directory.IndexOfAny(new char[] { '\r', '\n' }) >= 0)
                        throw new InvalidDataException("Map selections must contain absolute folder paths.");
                string work = Path.Combine(Path.GetFullPath(sdkRoot), ".work");
                Directory.CreateDirectory(work);
                string path = Path.Combine(work, "map-selection-" + Token + ".txt");
                using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read))
                {
                    mapSelectionPath = path;
                    using (var writer = new StreamWriter(file, new UTF8Encoding(false)))
                        foreach (string directory in directories) writer.WriteLine(directory);
                }
                return path;
            }

            // Reborn: include a queued host not yet started; completion and actual job accounting must agree.
            internal bool Running { get { return !Done.WaitOne(0) || ActiveProcesses != 0; } }
            internal uint ActiveProcesses
            {
                get { Native.Accounting info; Native.Check(Native.QueryInformationJobObject(job, 1, out info, (uint)Marshal.SizeOf(typeof(Native.Accounting)), IntPtr.Zero)); return info.Active; }
            }

            //-------------------------------------------------------------------------------------------------
            /** Reborn: serialize cancellation against final output publication, kill the owned tree and wait until handles/lock can no longer be held. */
            //-------------------------------------------------------------------------------------------------
            internal void Cancel()
            {
                CancelEvent.Set(); bool held = false;
                try
                {
                    try { held = Publish.WaitOne(5000); } catch (AbandonedMutexException) { held = true; }
                    if (!held) throw new IOException("Output publication is still busy; retry closing after it finishes.");
                    Native.Check(Native.TerminateJobObject(job, 1223));
                    Stopwatch timer = Stopwatch.StartNew();
                    while (ActiveProcesses != 0 && timer.ElapsedMilliseconds < 5000) Thread.Sleep(25);
                    if (ActiveProcesses != 0) throw new IOException("Owned build workers have not exited.");
                }
                finally { if (held) Publish.ReleaseMutex(); }
                // Reborn: a queued host may not yet exist; closing all names makes any later dispatch fail before launching a worker.
                if (Started.WaitOne(0) && !Done.WaitOne(5000)) throw new IOException("Build host shutdown did not complete.");
            }

            //-------------------------------------------------------------------------------------------------
            /** Reborn: the GUI-held job handle is the final process-tree safety net on normal close and application crashes. */
            //-------------------------------------------------------------------------------------------------
            public void Dispose()
            {
                if (job != IntPtr.Zero) { Native.CloseHandle(job); job = IntPtr.Zero; }
                if (CancelEvent != null) CancelEvent.Dispose(); if (Done != null) Done.Dispose(); if (Started != null) Started.Dispose(); if (Publish != null) Publish.Dispose();
                // Reborn: cleanup cannot convert a successful build into a failed UI callback if an external scanner still holds the file.
                if (mapSelectionPath != null)
                {
                    try { File.Delete(mapSelectionPath); mapSelectionPath = null; }
                    catch (IOException error) { Debug.WriteLine("Reborn: map selection cleanup deferred: " + error.Message); }
                    catch (UnauthorizedAccessException error) { Debug.WriteLine("Reborn: map selection cleanup deferred: " + error.Message); }
                }
            }
        }

        // Reborn: native declarations are restricted to owned process/job handles; no privilege escalation, process enumeration or system-wide termination.
        private static class Native
        {
            [StructLayout(LayoutKind.Sequential)] internal struct BasicLimits { internal long ProcessTime, JobTime; internal uint Flags; internal UIntPtr Min, Max; internal uint Count; internal UIntPtr Affinity; internal uint Priority, Scheduling; }
            [StructLayout(LayoutKind.Sequential)] internal struct IoCounters { internal ulong ReadOps, WriteOps, OtherOps, ReadBytes, WriteBytes, OtherBytes; }
            [StructLayout(LayoutKind.Sequential)] internal struct ExtendedLimits { internal BasicLimits Basic; internal IoCounters Io; internal UIntPtr ProcessMemory, JobMemory, PeakProcess, PeakJob; }
            [StructLayout(LayoutKind.Sequential)] internal struct Accounting { internal long User, Kernel, PeriodUser, PeriodKernel; internal uint PageFaults, Total, Active, Terminated; }
            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] internal struct StartupInfo { internal int Size; internal string Reserved, Desktop, Title; internal uint X, Y, Width, Height, XChars, YChars, Fill, Flags; internal short Show, ReservedSize; internal IntPtr ReservedBytes, Input, Output, Error; }
            [StructLayout(LayoutKind.Sequential)] internal struct ProcessInfo { internal IntPtr Process, Thread; internal uint ProcessId, ThreadId; }
            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] internal static extern IntPtr CreateJobObject(IntPtr security, string name);
            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] internal static extern IntPtr OpenJobObject(uint access, bool inherit, string name);
            [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool SetInformationJobObject(IntPtr job, int kind, ref ExtendedLimits info, uint size);
            [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool QueryInformationJobObject(IntPtr job, int kind, out Accounting info, uint size, IntPtr length);
            [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);
            [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool TerminateJobObject(IntPtr job, uint code);
            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] internal static extern bool CreateProcess(string app, StringBuilder command, IntPtr processSecurity, IntPtr threadSecurity, bool inherit, uint flags, IntPtr environment, string directory, ref StartupInfo startup, out ProcessInfo process);
            [DllImport("kernel32.dll", SetLastError = true)] internal static extern uint ResumeThread(IntPtr thread);
            [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool TerminateProcess(IntPtr process, uint code);
            [DllImport("kernel32.dll", SetLastError = true)] internal static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);
            [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool GetExitCodeProcess(IntPtr process, out uint code);
            [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool SetHandleInformation(IntPtr handle, uint mask, uint flags);
            [DllImport("kernel32.dll")] internal static extern IntPtr GetStdHandle(int which);
            [DllImport("kernel32.dll")] internal static extern bool CloseHandle(IntPtr handle);

            //-------------------------------------------------------------------------------------------------
            /** Reborn: native failures abort a build instead of allowing an uncontained worker to proceed. */
            //-------------------------------------------------------------------------------------------------
            internal static void Check(bool success) { if (!success) throw new Win32Exception(Marshal.GetLastWin32Error()); }
        }
    }
}
