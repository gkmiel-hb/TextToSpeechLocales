
namespace TextToSpeechSample
{
    public partial class MainPage : ContentPage
    {
        List<Locale> _locales = new List<Locale>();

        SpeechOptions _speechOptions = new SpeechOptions()
        {
            Pitch = 1.5f,   // 0.0 - 2.0
            Volume = 0.75f
        };

        public MainPage()
        {
            InitializeComponent();

            _ = InitializeLocales();

        }

        async Task InitializeLocales()
        {
            localePicker.Title = "Select a language";

            var locales = await TextToSpeech.GetLocalesAsync();
            if (locales == null || !locales.Any())
            {
                await DisplayAlert("Error", "No locales found on this device.", "OK");
                return;
            }

            _locales = locales.ToList();

            localePicker.ItemsSource = _locales;
        }

        private void localePicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            var picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                selectedLanguage.Text = _locales[selectedIndex].Language;
                _speechOptions.Locale = _locales[selectedIndex];
            }
            else
            {
                selectedLanguage.Text = "No language selected";
                _speechOptions.Locale = null;
            }
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textToSpeakEntry.Text))
            {
                await DisplayAlert("Error", "Please enter text to speak.", "OK");
                return;
            }

            try
            {
                await TextToSpeech.SpeakAsync(textToSpeakEntry.Text, _speechOptions);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred while trying to speak: {ex.Message}", "OK");
            }
        }

    }
}
