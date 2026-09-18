namespace CardGame
{
    public enum AppTheme
    {
        Purple,
        Blue,
        Dark
    }

    public static class UiTheme
    {
        public static AppTheme Current = AppTheme.Purple;

        public static Color Background = Color.FromArgb(244, 246, 252);
        public static Color Surface = Color.White;
        public static Color Primary = Color.FromArgb(92, 82, 190);
        public static Color PrimaryDark = Color.FromArgb(67, 59, 151);
        public static Color Text = Color.FromArgb(43, 47, 66);
        public static Color MutedText = Color.FromArgb(111, 116, 139);
        public static Color Border = Color.FromArgb(221, 224, 236);
        public static Color Subtle = Color.FromArgb(235, 237, 246);

        public static void SetTheme(AppTheme theme)
        {
            Current = theme;

            if (theme == AppTheme.Blue)
            {
                Background = Color.FromArgb(238, 246, 252);
                Surface = Color.White;
                Primary = Color.FromArgb(45, 122, 190);
                PrimaryDark = Color.FromArgb(30, 87, 142);
                Text = Color.FromArgb(43, 47, 66);
                MutedText = Color.FromArgb(111, 116, 139);
                Border = Color.FromArgb(221, 224, 236);
                Subtle = Color.FromArgb(232, 242, 250);
            }
            else if (theme == AppTheme.Dark)
            {
                Background = Color.FromArgb(35, 38, 49);
                Surface = Color.FromArgb(51, 55, 70);
                Primary = Color.FromArgb(139, 126, 235);
                PrimaryDark = Color.FromArgb(191, 183, 255);
                Text = Color.FromArgb(240, 241, 247);
                MutedText = Color.FromArgb(176, 181, 199);
                Border = Color.FromArgb(79, 84, 103);
                Subtle = Color.FromArgb(62, 66, 82);
            }
            else
            {
                Background = Color.FromArgb(244, 246, 252);
                Surface = Color.White;
                Primary = Color.FromArgb(92, 82, 190);
                PrimaryDark = Color.FromArgb(67, 59, 151);
                Text = Color.FromArgb(43, 47, 66);
                MutedText = Color.FromArgb(111, 116, 139);
                Border = Color.FromArgb(221, 224, 236);
                Subtle = Color.FromArgb(235, 237, 246);
            }
        }

        public static void StylePrimaryButton(Button button)
        {
            button.BackColor = Primary;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.BackColor = Surface;
            button.ForeColor = PrimaryDark;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Border;
            button.FlatAppearance.BorderSize = 1;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
        }
    }
}
