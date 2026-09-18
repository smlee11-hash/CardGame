namespace CardGame
{
    public partial class RankingForm : Form
    {
        List<GameRecord> gameRecords = new List<GameRecord>();
        string selectedDifficulty = "쉬움";

        public RankingForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        public RankingForm(
            List<GameRecord> gameRecords,
            string selectedDifficulty = "쉬움") : this()
        {
            this.gameRecords = gameRecords;
            this.selectedDifficulty = selectedDifficulty;
        }

        private void RankingForm_Load(object sender, EventArgs e)
        {
            Add_Rank(listView1, "쉬움");
            Add_Rank(listView2, "보통");
            Add_Rank(listView3, "어려움");

            if (selectedDifficulty == "보통")
                tabControl1.SelectedIndex = 1;
            else if (selectedDifficulty == "어려움")
                tabControl1.SelectedIndex = 2;
            else
                tabControl1.SelectedIndex = 0;

            if (gameRecords.Count == 0)
            {
                lblSummary.Text =
                    "아직 저장된 기록이 없습니다. 첫 번째 기록에 도전해 보세요.";
            }
            else
            {
                lblSummary.Text =
                    "현재 데이터베이스에 최고 기록 " +
                    gameRecords.Count.ToString() +
                    "개가 저장되어 있습니다.";
            }
        }

        /////// 전달받은 기록을 난이도별로 정렬하여 ListView에 출력
        private void Add_Rank(ListView listView, string difficulty)
        {
            listView.BeginUpdate();
            listView.Items.Clear();

            List<GameRecord> filteredRecords = gameRecords
                .Where(record => record.Difficulty == difficulty)
                .OrderBy(record => record.PlayTime)
                .ThenBy(record => record.PlayedAt)
                .ToList();

            for (int i = 0; i < filteredRecords.Count; i++)
            {
                GameRecord record = filteredRecords[i];

                ListViewItem item =
                    new ListViewItem((i + 1).ToString());

                item.SubItems.Add(record.NickName);
                item.SubItems.Add(record.PlayTime.ToString() + "초");
                item.SubItems.Add(
                    record.PlayedAt.ToString("yyyy-MM-dd HH:mm"));

                ////// 각 난이도의 1위 기록 강조
                if (i == 0)
                {
                    item.BackColor = UiTheme.Subtle;
                    item.ForeColor = UiTheme.PrimaryDark;
                    item.Font =
                        new Font(listView.Font, FontStyle.Bold);
                }

                listView.Items.Add(item);
            }

            listView.EndUpdate();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ApplyTheme()
        {
            BackColor = UiTheme.Background;
            lblTitle.ForeColor = UiTheme.Text;
            lblSummary.ForeColor = UiTheme.MutedText;

            for (int i = 0; i < tabControl1.TabPages.Count; i++)
            {
                tabControl1.TabPages[i].BackColor = UiTheme.Surface;
            }

            ListView[] listViews =
            {
                listView1,
                listView2,
                listView3
            };

            foreach (ListView listView in listViews)
            {
                listView.BackColor = UiTheme.Surface;
                listView.ForeColor = UiTheme.Text;
            }

            UiTheme.StylePrimaryButton(btnClose);
        }
    }
}
