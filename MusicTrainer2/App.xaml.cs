using Microsoft.Maui;
using Microsoft.Maui.Controls;
using System.Diagnostics;

namespace MusicTrainer2
{
    public partial class App : Application
    {
        const bool _Local_Debug = false;

        public readonly HomePage _HomePage;

        public IAudio_Capture _Audio_Data_Management;

        public App()
        {
            InitializeComponent();
            //
            // We die an ugly death if the home page cannot be created
            //
            _HomePage = new HomePage(this);
            MainPage = new NavigationPage( _HomePage );
        }

		protected override void OnStart()
		{
			Debug.WriteLineIf(_Local_Debug, "OnStart");
		}

		protected override void OnSleep()
		{
			Debug.WriteLineIf(_Local_Debug, "OnSleep");

            if (HomePage._Selected_Song != null)
                HomePage._Selected_Song.Stop_Song();

            _HomePage._Process_Is_Backgrounded = true;

            _HomePage.Start_Background_Monitoring();

		}

		protected override void OnResume()
		{
			Debug.WriteLineIf(_Local_Debug, "OnResume");

            _HomePage._Process_Is_Backgrounded = false;

		}



	}
}
