using RadioBrowserLibrary;
using RadioPlaybackLibrary;

namespace App_511_Radio
{
    public partial class Form1 : Form
    {
        private IRadioPlayback radioPlayback;
        private RadioBrowser radioBrowser;
        private List<StationInfo> stations = new();


        public Form1()
        {
            InitializeComponent();

            // Data
            radioBrowser = new RadioBrowser();
            // Playback
            radioPlayback = PlaybackCenter.Instance.GetRadioPlayback();
            radioPlayback.SetVolumeLevel(0.2);

            PlaybackCenter.Instance.NotifyPlaybackStateChanged += Instance_NotifyPlaybackStateChanged;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (GetSelectedStation() is StationInfo station)
            {
                radioPlayback.Play(station.StrimUrl);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            radioPlayback.Stop();
        }

        private async void refreshButton_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is not CountryInfo countryInfo)
                return;

            refreshButton.Enabled = false;
            string oldText = refreshButton.Text;
            refreshButton.Text = "Updating...";

            try
            {
                await radioBrowser.UpdateServerUrl();
                await LoadStationsData(countryInfo.CountryCode.ToLower());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                refreshButton.Text = oldText;
                refreshButton.Enabled = true;
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async Task LoadData()
        {
            ServerInfo serverInfo = await radioBrowser.GetServerInfo();
            await radioBrowser.UpdateServerUrl();
            List<CountryInfo> countries = await radioBrowser.GetCountries();
            FillCountries(countries);
        }

        private void FillCountries(List<CountryInfo> countries)
        {
            foreach (var item in countries)
            {
                comboBox1.Items.Add(item);
            }

            int startIndex = countries.FindIndex(c => string.Equals(c.CountryCode, "ua", StringComparison.OrdinalIgnoreCase));
            startIndex = startIndex >= 0 ? startIndex : 0;
            comboBox1.SelectedIndex = startIndex;
        }

        private async void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is CountryInfo countryInfo)
            {
                string countryCode = countryInfo.CountryCode.ToLower();
                await LoadStationsData(countryCode);
            }
        }

        private async Task LoadStationsData(string countryCode)
        {
            List<StationInfo> loadedStations = await radioBrowser.GetStations(countryCode, 50, 7);
            this.stations = loadedStations;
            FillStations(this.stations);
            FillItemsPanel(this.stations);
        }

        private void FillStations(List<StationInfo> stations)
        {
            listBox1.Items.Clear();
            foreach (var item in stations)
            {
                listBox1.Items.Add(item);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelStationName.Text = GetSelectedStation()?.Name ?? "Unset";
        }

        private StationInfo GetSelectedStation() => listBox1.SelectedItem as StationInfo;

        private void FillItemsPanel(List<StationInfo> stations)
        {
            itemsPanel.Controls.Clear();
            foreach (var item in stations)
            {
                itemsPanel.Controls.Add(new StationControl(item));
            }
        }

    private void Instance_NotifyPlaybackStateChanged(PlayState state, string playbackUrl)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => Instance_NotifyPlaybackStateChanged(state, playbackUrl));
                return;
            }

            if (state == PlayState.Play && !string.IsNullOrWhiteSpace(playbackUrl))
            {
                var playingStation = stations.FirstOrDefault(s =>
                    string.Equals(s.StrimUrl, playbackUrl, StringComparison.OrdinalIgnoreCase));

                labelStationName.Text = playingStation?.Name ?? "Playing";
            }
            else
            {
                labelStationName.Text = GetSelectedStation()?.Name ?? "Unset";
            }
        }

    } 
}
