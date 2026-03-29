using Microsoft.Maui; using Microsoft.Maui.Controls; using Microsoft.Maui.Graphics;
using MusicTrainer2;

namespace MusicTrainer2.Constants
{
    public static class Structure_Definitions
    {
        public static readonly Color Button_Border_Color = Colors.Blue;
        public static readonly Color Default_Button_Background_Color = Colors.Transparent;

        public static readonly Color Settings_Button_Background_Color_iOS = Colors.Transparent;
        public static readonly Color Settings_Button_Background_Color_Android = Colors.Blue;
        public static readonly Color Settings_Button_Background_Color_UWP = Colors.Transparent;

        public static Color Button_Background_Color => Global_Functions.OnDevice(Settings_Button_Background_Color_iOS,
                                Settings_Button_Background_Color_Android,
                                Settings_Button_Background_Color_UWP);

        public enum Screen_Sizes { Large, Small, Desktop, Unknown };
        public enum Orientation { Portrait, Landscape, Unknown }

        public static Color Homepage_Button_Background_Color => Global_Functions.OnDevice(Homepage_Button_Background_Color_iOS, Homepage_Button_Background_Color_Android, Homepage_Button_Background_Color_UWP);
        static Color Homepage_Button_Background_Color_iOS = Colors.White;
        static Color Homepage_Button_Background_Color_Android = Colors.White;
        static Color Homepage_Button_Background_Color_UWP = Colors.White;

        public static Color Text_Color => Global_Functions.OnDevice(Text_Color_iOS, Text_Color_Android, Text_Color_UWP);
        static Color Text_Color_iOS = Colors.Black;
        static Color Text_Color_Android = Colors.Black;
        static Color Text_Color_UWP = Colors.Black;


    }


}
