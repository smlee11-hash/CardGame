namespace CardGame
{
    public partial class StartForm : Form
    {
        List<GameRecord> gameRecords = new List<GameRecord>();
        DialogResult result;

        public string Nickname { get; set; }
        public int PlayTime { get; set; }
        public string Difficulty { get; set; }

        public StartForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            Nickname = txtNickname.Text.Trim();

            if (Nickname == "")
            {
                MessageBox.Show(
                    "닉네임을 입력해 주세요.",
                    "입력 확인",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtNickname.Focus();
                return;
            }

            GameSettings settings = new GameSettings();

            if (rdoEasy.Checked)
            {
                settings.Difficulty = rdoEasy.Text;
                settings.CardCount = 16;
                settings.RowCount = 4;
                settings.ColumnCount = 4;
                settings.PreviewMiliSec = 4000;
                settings.PenaltyMiliSec = 1000;

                GameForm gameForm = new GameForm(settings, Nickname, this);
                result = gameForm.ShowDialog(this);
                gameForm.Dispose();
            }
            else if (rdoNormal.Checked)
            {
                settings.Difficulty = rdoNormal.Text;
                settings.CardCount = 24;
                settings.RowCount = 4;
                settings.ColumnCount = 6;
                settings.PreviewMiliSec = 7000;
                settings.PenaltyMiliSec = 2000;

                GameForm gameForm = new GameForm(settings, Nickname, this);
                result = gameForm.ShowDialog(this);
                gameForm.Dispose();
            }
            else
            {
                settings.Difficulty = rdoHard.Text;
                settings.CardCount = 30;
                settings.RowCount = 5;
                settings.ColumnCount = 6;
                settings.PreviewMiliSec = 10000;
                settings.PenaltyMiliSec = 2000;

                GameForm gameForm = new GameForm(settings, Nickname, this);
                result = gameForm.ShowDialog(this);
                gameForm.Dispose();
            }

            Difficulty = settings.Difficulty;

            if (result != DialogResult.OK)
                return;

            GameRecord record = new GameRecord();
            record.NickName = Nickname;
            record.PlayTime = PlayTime;
            record.Difficulty = Difficulty;

            GameRecordRepository repository = new GameRecordRepository();
            repository.SaveRecord(record);
            gameRecords = repository.GetAllRecords();

            txtNickname.Clear();

            RankingForm rankingForm = new RankingForm(gameRecords, Difficulty);
            rankingForm.ShowDialog(this);
            rankingForm.Dispose();
        }

        private void btn_Recod_Click(object sender, EventArgs e)
        {
            GameRecordRepository repository = new GameRecordRepository();
            gameRecords = repository.GetAllRecords();

            RankingForm rankingForm = new RankingForm(gameRecords, GetSelectedDifficulty());
            rankingForm.ShowDialog(this);
            rankingForm.Dispose();
        }

        private string GetSelectedDifficulty()
        {
            if (rdoNormal.Checked)
                return rdoNormal.Text;

            if (rdoHard.Checked)
                return rdoHard.Text;

            return rdoEasy.Text;
        }

        //////// 메뉴에서 배경 테마 변경
        private void menuThemePurple_Click(object sender, EventArgs e)
        {
            ChangeTheme(AppTheme.Purple);
        }

        private void menuThemeBlue_Click(object sender, EventArgs e)
        {
            ChangeTheme(AppTheme.Blue);
        }

        private void menuThemeDark_Click(object sender, EventArgs e)
        {
            ChangeTheme(AppTheme.Dark);
        }

        private void ChangeTheme(AppTheme theme)
        {
            UiTheme.SetTheme(theme);
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            BackColor = UiTheme.Background;
            pnlStart.BackColor = UiTheme.Surface;
            menuStrip1.BackColor = UiTheme.Surface;
            menuStrip1.ForeColor = UiTheme.Text;

            lblTitle.ForeColor = UiTheme.Text;
            lblSubtitle.ForeColor = UiTheme.MutedText;
            lblFooter.ForeColor = UiTheme.MutedText;
            lblCardTitle.ForeColor = UiTheme.Text;
            lblNickname.ForeColor = UiTheme.Text;
            lblDifficultyGuide.ForeColor = UiTheme.MutedText;
            grpDifficulty.ForeColor = UiTheme.Text;

            txtNickname.BackColor = UiTheme.Surface;
            txtNickname.ForeColor = UiTheme.Text;

            UiTheme.StylePrimaryButton(btnStart);
            UiTheme.StyleSecondaryButton(btn_Recod);

            RadioButton[] radioButtons =
            {
                rdoEasy,
                rdoNormal,
                rdoHard
            };

            foreach (RadioButton radioButton in radioButtons)
            {
                radioButton.Appearance = Appearance.Button;
                radioButton.AutoSize = false;
                radioButton.TextAlign = ContentAlignment.MiddleCenter;
                radioButton.FlatStyle = FlatStyle.Flat;
                radioButton.FlatAppearance.BorderColor = UiTheme.Border;
                radioButton.FlatAppearance.CheckedBackColor = UiTheme.Subtle;
                radioButton.FlatAppearance.MouseOverBackColor = UiTheme.Subtle;
                radioButton.BackColor = UiTheme.Surface;
                radioButton.ForeColor = UiTheme.Text;
            }

            menuThemePurple.Checked = UiTheme.Current == AppTheme.Purple;
            menuThemeBlue.Checked = UiTheme.Current == AppTheme.Blue;
            menuThemeDark.Checked = UiTheme.Current == AppTheme.Dark;
        }

        //////// 메뉴에서 전체 기록 초기화
        private void menuResetRecords_Click(object sender, EventArgs e)
        {
            DialogResult resetResult = MessageBox.Show(
                "저장된 모든 게임 기록을 삭제하시겠습니까?\n삭제한 기록은 복구할 수 없습니다.",
                "전체 기록 초기화",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resetResult != DialogResult.Yes)
                return;

            GameRecordRepository repository = new GameRecordRepository();
            bool deleteSuccess = repository.DeleteAllRecords();

            if (deleteSuccess == false)
                return;

            gameRecords.Clear();

            MessageBox.Show(
                "저장된 기록을 모두 삭제했습니다.",
                "초기화 완료",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
