using MediaCenter.Abstractions;
using MediaCenter.CaptureDevice.MediaFoundation;
using MediaCenter.StreamingDevice.Roku;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace MediaCenter.UI
{
    public sealed partial class MainWindow : Window
    {
        // ── Fields ────────────────────────────────────────────────────────────

        private readonly WindowsMediaFoundationCaptureDeviceEnumerator _captureEnumerator = new();
        private readonly RokuDeviceEnumerator _streamingEnumerator = new();

        private ICaptureDevice<Windows.Media.Playback.MediaPlayer>? _captureDevice;
        private IStreamingDevice? _streamingDevice;

        // ── Construction ──────────────────────────────────────────────────────

        public MainWindow()
        {
            InitializeComponent();
            Closed += OnWindowClosed;
            _ = LoadCaptureDevicesAsync();
        }

        // ── Capture device management ─────────────────────────────────────────

        private async Task LoadCaptureDevicesAsync()
        {
            SetStatus("Enumerating capture devices...");
            try
            {
                var devices = await _captureEnumerator.EnumerateDevicesAsync();
                CaptureDeviceComboBox.ItemsSource = devices;

                if (devices.Count > 0)
                {
                    CaptureDeviceComboBox.SelectedIndex = 0;
                    StartCaptureButton.IsEnabled = true;
                    SetStatus($"Found {devices.Count} capture device(s).");
                }
                else
                {
                    StartCaptureButton.IsEnabled = false;
                    SetStatus("No capture devices found.");
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error enumerating capture devices: {ex.Message}");
            }
        }

        private async void OnRefreshCaptureClick(object _, RoutedEventArgs _e)
        {
            if (_captureDevice?.IsCapturing == true)
                await StopCaptureAsync();
            await LoadCaptureDevicesAsync();
        }

        private async void OnStartCaptureClick(object sender, RoutedEventArgs e)
        {
            if (CaptureDeviceComboBox.SelectedItem is not WindowsMediaFoundationCaptureDeviceInfo deviceInfo)
            {
                SetStatus("Select a capture device first.");
                return;
            }

            StartCaptureButton.IsEnabled = false;
            SetStatus($"Initializing \"{deviceInfo.Name}\"...");

            try
            {
                if (_captureDevice is not null)
                    await _captureDevice.DisposeAsync();

                _captureDevice = new WindowsMediaFoundationCaptureDevice();
                await _captureDevice.InitializeAsync(deviceInfo);
                PreviewElement.SetMediaPlayer(_captureDevice.PreviewSource);
                await _captureDevice.StartCaptureAsync();

                StopCaptureButton.IsEnabled = true;
                CaptureDeviceComboBox.IsEnabled = false;
                RefreshCaptureButton.IsEnabled = false;
                SetStatus($"Capturing from: {deviceInfo.Name}");
            }
            catch (Exception ex)
            {
                StartCaptureButton.IsEnabled = true;
                SetStatus($"Error starting capture: {ex.Message}");
            }
        }

        private async void OnStopCaptureClick(object sender, RoutedEventArgs e) =>
            await StopCaptureAsync();

        private async Task StopCaptureAsync()
        {
            StopCaptureButton.IsEnabled = false;
            SetStatus("Stopping capture...");
            try
            {
                PreviewElement.SetMediaPlayer(null);

                if (_captureDevice is not null)
                {
                    await _captureDevice.DisposeAsync();
                    _captureDevice = null;
                }

                StartCaptureButton.IsEnabled = true;
                CaptureDeviceComboBox.IsEnabled = true;
                RefreshCaptureButton.IsEnabled = true;
                SetStatus("Capture stopped.");
            }
            catch (Exception ex)
            {
                SetStatus($"Error stopping capture: {ex.Message}");
            }
        }

        // ── Streaming device management ───────────────────────────────────────

        private async void OnScanStreamingClick(object sender, RoutedEventArgs e)
        {
            ScanStreamingButton.IsEnabled = false;
            ConnectStreamingButton.IsEnabled = false;
            SetStatus("Scanning for streaming devices (3 s)...");
            try
            {
                var devices = await _streamingEnumerator.EnumerateDevicesAsync();
                StreamingDeviceComboBox.ItemsSource = devices;

                if (devices.Count > 0)
                {
                    StreamingDeviceComboBox.SelectedIndex = 0;
                    ConnectStreamingButton.IsEnabled = true;
                    SetStatus($"Found {devices.Count} streaming device(s).");
                }
                else
                {
                    SetStatus("No streaming devices found.");
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error scanning for streaming devices: {ex.Message}");
            }
            finally
            {
                ScanStreamingButton.IsEnabled = true;
            }
        }

        private void OnStreamingDeviceSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Enable Connect only when a device is selected and we are not already connected.
            if (_streamingDevice is null)
                ConnectStreamingButton.IsEnabled = StreamingDeviceComboBox.SelectedItem is not null;
        }

        private async void OnConnectStreamingClick(object sender, RoutedEventArgs e)
        {
            if (_streamingDevice is not null)
                await DisconnectStreamingDeviceAsync();
            else if (StreamingDeviceComboBox.SelectedItem is RokuDeviceInfo deviceInfo)
                await ConnectStreamingDeviceAsync(deviceInfo);
        }

        private async Task ConnectStreamingDeviceAsync(RokuDeviceInfo deviceInfo)
        {
            ConnectStreamingButton.IsEnabled = false;
            SetStatus($"Connecting to {deviceInfo.Name}...");
            try
            {
                var device = new RokuStreamingDevice(deviceInfo);
                _streamingDevice = device;

                var apps = await _streamingDevice.GetInstalledAppsAsync();
                AppsListView.ItemsSource = apps;

                var activeApp = await _streamingDevice.GetActiveAppAsync();
                UpdateActiveAppDisplay(activeApp);

                RemoteControlPanel.IsTapEnabled = true;
                ConnectStreamingButton.Content = "Disconnect";
                ConnectStreamingButton.IsEnabled = true;
                StreamingDeviceComboBox.IsEnabled = false;
                ScanStreamingButton.IsEnabled = false;
                SetStatus($"Connected to: {deviceInfo.Name}");
            }
            catch (Exception ex)
            {
                if (_streamingDevice is not null)
                {
                    try { await _streamingDevice.DisposeAsync(); } catch { }
                    _streamingDevice = null;
                }
                ConnectStreamingButton.IsEnabled = true;
                SetStatus($"Error connecting to {deviceInfo.Name}: {ex.Message}");
            }
        }

        private async Task DisconnectStreamingDeviceAsync()
        {
            ConnectStreamingButton.IsEnabled = false;
            try
            {
                if (_streamingDevice is not null)
                {
                    await _streamingDevice.DisposeAsync();
                    _streamingDevice = null;
                }

                RemoteControlPanel.IsTapEnabled = false;
                AppsListView.ItemsSource = null;
                ActiveAppText.Text = string.Empty;
                ConnectStreamingButton.Content = "Connect";
                ConnectStreamingButton.IsEnabled = StreamingDeviceComboBox.SelectedItem is not null;
                StreamingDeviceComboBox.IsEnabled = true;
                ScanStreamingButton.IsEnabled = true;
                SetStatus("Disconnected from streaming device.");
            }
            catch (Exception ex)
            {
                SetStatus($"Error disconnecting: {ex.Message}");
            }
        }

        private async void OnRemoteKeyPress(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Tag: string key } || _streamingDevice is null)
                return;

            try
            {
                await _streamingDevice.SendKeyPressAsync(key);
            }
            catch (Exception ex)
            {
                SetStatus($"Remote command failed: {ex.Message}");
            }
        }

        private async void OnAppItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is not IStreamingApp app || _streamingDevice is null)
                return;

            try
            {
                await _streamingDevice.LaunchAppAsync(app.Id);
                UpdateActiveAppDisplay(app);
                SetStatus($"Launched: {app.Name}");
            }
            catch (Exception ex)
            {
                SetStatus($"Failed to launch {app.Name}: {ex.Message}");
            }
        }

        // ── Window lifecycle ──────────────────────────────────────────────────

        private async void OnWindowClosed(object sender, WindowEventArgs e)
        {
            if (_captureDevice is not null)
                try { await _captureDevice.DisposeAsync(); } catch { }

            if (_streamingDevice is not null)
                try { await _streamingDevice.DisposeAsync(); } catch { }
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private void UpdateActiveAppDisplay(IStreamingApp? app) =>
            ActiveAppText.Text = app is not null ? $"Now: {app.Name}" : string.Empty;

        private void SetStatus(string message) => StatusText.Text = message;
    }
}
