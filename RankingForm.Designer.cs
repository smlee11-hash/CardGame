namespace CardGame
{
    partial class RankingForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSummary = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            listView1 = CreateRankList();
            tabPage2 = new TabPage();
            listView2 = CreateRankList();
            tabPage3 = new TabPage();
            listView3 = CreateRankList();
            btnClose = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("맑은 고딕", 22F, FontStyle.Bold);
            lblTitle.Location = new Point(32, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(145, 41);
            lblTitle.Text = "게임 순위";
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("맑은 고딕", 10F);
            lblSummary.Location = new Point(35, 75);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(228, 19);
            lblSummary.Text = "저장된 최고 기록을 불러오고 있습니다.";
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            tabControl1.Location = new Point(32, 113);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(696, 410);
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.White;
            tabPage1.Controls.Add(listView1);
            tabPage1.Location = new Point(4, 26);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(12);
            tabPage1.Size = new Size(688, 380);
            tabPage1.Text = "쉬움 · 16장";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.White;
            tabPage2.Controls.Add(listView2);
            tabPage2.Location = new Point(4, 26);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(12);
            tabPage2.Size = new Size(688, 380);
            tabPage2.Text = "보통 · 24장";
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.White;
            tabPage3.Controls.Add(listView3);
            tabPage3.Location = new Point(4, 26);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(12);
            tabPage3.Size = new Size(688, 380);
            tabPage3.Text = "어려움 · 30장";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(578, 543);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 44);
            btnClose.TabIndex = 1;
            btnClose.Text = "닫기";
            btnClose.Click += btnClose_Click;
            // 
            // RankingForm
            // 
            AcceptButton = btnClose;
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 252);
            ClientSize = new Size(760, 610);
            Controls.Add(lblTitle);
            Controls.Add(lblSummary);
            Controls.Add(tabControl1);
            Controls.Add(btnClose);
            Font = new Font("맑은 고딕", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RankingForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "기억력 카드 맞추기 · 순위";
            Load += RankingForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private static ListView CreateRankList()
        {
            ListView listView = new ListView();
            listView.BackColor = Color.White;
            listView.BorderStyle = BorderStyle.None;
            listView.Dock = DockStyle.Fill;
            listView.Font = new Font("맑은 고딕", 10F);
            listView.FullRowSelect = true;
            listView.GridLines = true;
            listView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listView.MultiSelect = false;
            listView.View = View.Details;

            listView.Columns.Add("순위", 70, HorizontalAlignment.Center);
            listView.Columns.Add("닉네임", 190, HorizontalAlignment.Left);
            listView.Columns.Add("완료 시간", 120, HorizontalAlignment.Center);
            listView.Columns.Add("플레이 날짜", 245, HorizontalAlignment.Center);

            return listView;
        }

        private Label lblTitle;
        private Label lblSummary;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private ListView listView1;
        private ListView listView2;
        private ListView listView3;
        private Button btnClose;
    }
}
