using RadioBrowserLibrary;
using RadioPlaybackLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace App_511_Radio
{
    public partial class StationControl : UserControl
    {
        private StationInfo station;
        private bool isPlaying = false;

        public StationControl(StationInfo station)
        {
            InitializeComponent();

            this.station = station;

            PlaybackCenter.Instance.NotifyPlaybackStateChanged += Instance_NotifyPlaybackStateChanged;
        }

        private void Instance_NotifyPlaybackStateChanged(PlayState state, string playbackUrl)
        {
            UpdateState(state, playbackUrl);
        }

        private void UpdateState(PlayState state, string playbackUrl)
        {
            if (state == PlayState.Play)
            {
                if (string.Equals(station.StrimUrl, playbackUrl))
                {
                    playPauseButton.Text = "Pause";
                    stationName.ForeColor = Color.Green;
                    isPlaying = true;
                }
                //else
                //{
                //    playPauseButton.Text = "Play";
                //}
            }
            else
            {
                playPauseButton.Text = "Play";
                stationName.ForeColor = Color.Black;
                isPlaying = false;
            }
        }

        private void StationControl_Load(object sender, EventArgs e)
        {
            Init();
        }

        private void playPauseButton_Click(object sender, EventArgs e)
        {
            if (isPlaying)
            {
                PlaybackCenter.Instance.GetRadioPlayback().Stop();
            }
            else
            {
                PlaybackCenter.Instance.GetRadioPlayback().Play(station.StrimUrl);
            }
        }

        private void Init()
        {
            if (station != null)
            {
                stationName.Text = station.Name;
                LoadCountryFlag();
                UpdateAudioInfo();
                LoadStationIcon();
            }
        }

        private void LoadCountryFlag()
        {
            if (countryIcon == null)
                return;

            if (string.IsNullOrWhiteSpace(station?.Countrycode))
            {
                countryIcon.Image = null;
                return;
            }

            string code = station.Countrycode.Trim().ToLowerInvariant();
            string flagUrl = $"https://flagcdn.com/w40/{code}.png";

            try
            {
                countryIcon.LoadAsync(flagUrl);
            }
            catch
            {
                countryIcon.Image = null;
            }
        }

        private void UpdateAudioInfo()
        {
            if (audioInfoLabel == null)
                return;

            string codec = string.IsNullOrWhiteSpace(station?.Codec)
                ? "Unknown"
                : station.Codec.Trim().ToUpperInvariant();

            string bitrate = station?.Bitrate > 0
                ? $"{station.Bitrate} kbps"
                : "N/A";

            audioInfoLabel.Text = $"{codec} • {bitrate}";
        }

        private void LoadStationIcon()
        {
            if (stationIcon == null)
                return;

            stationIcon.LoadCompleted -= StationIcon_LoadCompleted;
            stationIcon.LoadCompleted += StationIcon_LoadCompleted;

            SetDefaultStationIcon();

            if (string.IsNullOrWhiteSpace(station?.Favicon))
                return;

            try
            {
                stationIcon.LoadAsync(station.Favicon.Trim());
            }
            catch
            {
                SetDefaultStationIcon();
            }
        }

        private void StationIcon_LoadCompleted(object? sender, AsyncCompletedEventArgs e)
        {
            if (e.Error != null || e.Cancelled || stationIcon.Image == null)
            {
                SetDefaultStationIcon();
            }
        }

        private void SetDefaultStationIcon()
        {
            string defaultPath = Path.Combine(AppContext.BaseDirectory, "Assets", "default-radio.png");
            if (File.Exists(defaultPath))
            {
                stationIcon.Image = Image.FromFile(defaultPath);
            }
            else
            {
                stationIcon.Image = null;
            }
        }
    }
}