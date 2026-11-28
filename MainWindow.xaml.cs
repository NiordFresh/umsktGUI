using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.Windows.Threading;
using System.Threading;

namespace umsktgui
{
    public partial class MainWindow : Window
    {
        private MediaPlayer _backgroundMusic = new MediaPlayer();
        private Uri _videoUri;
        private DispatcherTimer _loopTimer;
        private TimeSpan _videoDuration;
        private TimeSpan _lastPosition;
        private Uri _sfxUri;

        public MainWindow()
        {
            InitializeComponent();


            TransparentEffect.Attach(this);

            foreach (var product in Products.List.Keys)
                ChannelComboBox.Items.Add(product);

            ChannelComboBox.SelectedIndex = 0;

            _loopTimer = new DispatcherTimer();
            _loopTimer.Interval = TimeSpan.FromMilliseconds(50);
            _loopTimer.Tick += LoopTimer_Tick;

            _sfxUri = new Uri(ExtractResource("umsktgui.sfx.m4a", "sfx.m4a"));

            this.Loaded += delegate
            {
                _videoUri = new Uri(ExtractResource("umsktgui.x.mp4", "x.mp4"));

                LogoMedia.MediaOpened += delegate
                {
                    if (LogoMedia.NaturalDuration.HasTimeSpan)
                        _videoDuration = LogoMedia.NaturalDuration.TimeSpan;

                    _loopTimer.Start();
                };

                LogoMedia.Source = _videoUri;
                LogoMedia.Play();

                SetupBackgroundMusic();
            };
        }

        private void LoopTimer_Tick(object sender, EventArgs e)
        {
            if (_videoDuration > TimeSpan.Zero)
            {
                if (LogoMedia.Position >= _videoDuration - TimeSpan.FromMilliseconds(80))
                {
                    LogoMedia.Position = TimeSpan.Zero;
                    LogoMedia.Play();
                }
            }
            else
            {
                var pos = LogoMedia.Position;
                if (pos == _lastPosition && pos > TimeSpan.Zero)
                {
                    LogoMedia.Position = TimeSpan.Zero;
                    LogoMedia.Play();
                }
                _lastPosition = pos;
            }
        }

        private string ExtractResource(string resourceName, string outputFileName)
        {
            string tempPath = Path.Combine(Path.GetTempPath(), outputFileName);

            if (File.Exists(tempPath))
                return tempPath;

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    throw new Exception("not found: " + resourceName);

                using (FileStream fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
                {
                    byte[] buffer = new byte[4096];
                    int bytesRead;
                    while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                        fileStream.Write(buffer, 0, bytesRead);
                }
            }

            return tempPath;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            TransparentEffect.OnDragStart();
            this.DragMove();
            TransparentEffect.OnDragEnd();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            _loopTimer.Stop();
            _backgroundMusic.Close();
            LogoMedia.Stop();
            this.Close();
        }

        private void SetupBackgroundMusic()
        {
            string musicPath = ExtractResource("umsktgui.y.m4a", "y.m4a");
            _backgroundMusic.Open(new Uri(musicPath));
            _backgroundMusic.Volume = 0.5;
            _backgroundMusic.MediaEnded += delegate
            {
                _backgroundMusic.Position = TimeSpan.Zero;
                _backgroundMusic.Play();
            };
            _backgroundMusic.Play();
        }

        private void music_Checked(object sender, RoutedEventArgs e)
        {
            if (_backgroundMusic != null)
                _backgroundMusic.Volume = 0.5;
        }

        private void music_Unchecked(object sender, RoutedEventArgs e)
        {
            if (_backgroundMusic != null)
                _backgroundMusic.Volume = 0;
        }

        private void PlaySfx()
        {
            MediaPlayer player = new MediaPlayer();
            player.Open(_sfxUri);
            player.Volume = 1.0;
            player.MediaEnded += delegate { player.Close(); };
            player.Play();
        }

        private void AdvancedCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (AdvancedPanel == null) return;
            AdvancedPanel.Visibility = Visibility.Visible;
            ResultTextBox.Height = 140;
            ResultTextBox.Text = "";
            this.Height = 510;
            UpdateAdvancedFields();
        }

        private void AdvancedCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (AdvancedPanel == null) return;
            AdvancedPanel.Visibility = Visibility.Collapsed;
            ResultTextBox.Height = 30;
            ResultTextBox.Text = "";
            this.Height = 330;
        }

        private void ChannelComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AdvancedCheckBox.IsChecked == true)
                UpdateAdvancedFields();
        }

        private void UpdateAdvancedFields()
        {
            string name = ChannelComboBox.SelectedItem as string;
            ProductData data;
            if (name != null && Products.List.TryGetValue(name, out data))
            {
                BinkIdBox.Text = data.Binks[0];
                ChannelIdBox.Text = data.Channel;
                BinkHintText.Text = "Available: " + string.Join(", ", data.Binks);
            }
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            PlaySfx();

            string binkId;
            string channelId;

            if (AdvancedCheckBox.IsChecked == true)
            {
                binkId = BinkIdBox.Text.Trim();
                channelId = ChannelIdBox.Text.Trim();
                if (string.IsNullOrEmpty(binkId) || string.IsNullOrEmpty(channelId)) return;
            }
            else
            {
                string name = ChannelComboBox.SelectedItem as string;
                ProductData data2;
                if (name == null || !Products.List.TryGetValue(name, out data2)) return;
                binkId = data2.Binks[0];
                channelId = data2.Channel;
            }

            string executablePath = ExtractResource("umsktgui.umskt.exe", "umskt.exe");

            string arguments = "g -b " + binkId + " -c " + channelId;

            if (AdvancedCheckBox.IsChecked == true && UpgradeCheckBox.IsChecked == true)
                arguments += " -u";

            if (AdvancedCheckBox.IsChecked == true)
            {
                string seq = SequenceBox.Text.Trim();
                if (!string.IsNullOrEmpty(seq) && seq.ToLower() != "random")
                {
                    int binkNum;
                    if (int.TryParse(binkId, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out binkNum) && binkNum < 0x40)
                        arguments += " -s " + seq;
                }
            }
            else
            {
                string name2 = ChannelComboBox.SelectedItem as string;
                ProductData data3;
                if (name2 != null && Products.List.TryGetValue(name2, out data3) && data3.Sequence != "0")
                {
                    int binkNum;
                    if (int.TryParse(binkId, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out binkNum) && binkNum < 0x40)
                        arguments += " -s " + data3.Sequence;
                }
            }

            GenerateButton.IsEnabled = false;
            string args_capture = arguments;
            string exe_capture = executablePath;
            bool advanced_capture = AdvancedCheckBox.IsChecked == true;

            Thread worker = new Thread(delegate()
            {
                try
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo
                    {
                        FileName = exe_capture,
                        Arguments = args_capture,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    string outputText = "";
                    string errorText = "";
                    int exitCode = -1;

                    using (Process process = new Process { StartInfo = startInfo })
                    {
                        process.OutputDataReceived += delegate(object o, DataReceivedEventArgs ev) { if (ev.Data != null) outputText += ev.Data + "\n"; };
                        process.ErrorDataReceived += delegate(object o, DataReceivedEventArgs ev) { if (ev.Data != null) errorText += ev.Data + "\n"; };
                        process.Start();
                        process.BeginOutputReadLine();
                        process.BeginErrorReadLine();
                        process.WaitForExit();
                        exitCode = process.ExitCode;
                    }

                    string finalOutput = outputText.Trim();
                    string finalError = errorText.Trim();
                    int finalExit = exitCode;
                    bool isAdvanced = advanced_capture;
                    string finalExe = exe_capture;

                    Dispatcher.BeginInvoke(new ThreadStart(delegate
                    {
                        try
                        {
                            if (finalExit == 0 && !string.IsNullOrEmpty(finalOutput))
                            {
                                if (isAdvanced)
                                    ResultTextBox.Text = FormatAdvancedOutput(finalOutput);
                                else
                                    ResultTextBox.Text = ExtractKey(finalOutput);
                            }
                            else
                            {
                                ResultTextBox.Text = "exit=" + finalExit + "\nexe=" + finalExe + "\nargs=" + args_capture + "\nout=[" + finalOutput + "]\nerr=[" + finalError + "]";
                            }
                        }
                        finally
                        {
                            GenerateButton.IsEnabled = true;
                        }
                    }));
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new ThreadStart(delegate
                    {
                        try { MessageBox.Show("err: " + ex.Message); }
                        finally { GenerateButton.IsEnabled = true; }
                    }));
                }
            });
            worker.IsBackground = true;
            worker.Start();
        }

        private string ExtractKey(string rawOutput)
        {
            string[] lines = rawOutput.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                string trimmed = line.Trim();
                if (trimmed.Contains("-") && trimmed.Split('-').Length >= 5)
                    return trimmed;
            }
            return rawOutput;
        }

        private string FormatAdvancedOutput(string rawOutput)
        {
            string name = ChannelComboBox.SelectedItem as string ?? "";
            string bink = BinkIdBox.Text.Trim();
            string channel = ChannelIdBox.Text.Trim();
            bool upgrade = UpgradeCheckBox.IsChecked == true;

            if (rawOutput.StartsWith("err:"))
                return rawOutput;

            string[] lines = rawOutput.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            string key = "";

            foreach (string line in lines)
            {
                string trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                if (trimmed.Contains("-") && trimmed.Split('-').Length >= 5)
                    key = trimmed;
                else if (key == "")
                    key = trimmed;
            }

            string result = "";
            result += "Product:    " + name + "\n";
            result += "BINK ID:    " + bink + "\n";
            result += "Channel:    " + channel + "\n";
            result += "Upgrade:    " + (upgrade ? "yes" : "no") + "\n";
            result += "Key:        " + key + "\n";

            if (!string.IsNullOrEmpty(key))
            {
                long productId;
                int hash;
                DecodeKey(key, out productId, out hash);
                result += "ID:         " + (productId / 2).ToString() + "\n";
                result += "Hash:       " + hash.ToString("X");
            }

            return result;
        }

        private static readonly char[] Base24Alphabet = "BCDFGHJKMPQRTVWXY2346789".ToCharArray();

        private void DecodeKey(string key, out long productId, out int hash)
        {
            productId = 0;
            hash = 0;

            string raw = key.Replace("-", "").ToUpper();
            if (raw.Length != 25) return;

            uint[] val = new uint[4];

            foreach (char c in raw)
            {
                int idx = Array.IndexOf(Base24Alphabet, c);
                if (idx < 0) return;

                ulong carry = (ulong)idx;
                for (int i = 0; i < 4; i++)
                {
                    ulong product = (ulong)val[i] * 24 + carry;
                    val[i] = (uint)(product & 0xFFFFFFFF);
                    carry = product >> 32;
                }
            }

            productId = (long)(val[0] & 0x3FFFFFFF);
            ulong shifted = ((ulong)val[1] << 34) | ((ulong)val[0] >> 30);
            hash = (int)(shifted & 0x3FFFFFF);
        }
    }
}
