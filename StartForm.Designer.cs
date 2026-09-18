namespace CardGame
{
    partial class StartForm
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
            menuStrip1 = new MenuStrip();
            menuSettings = new ToolStripMenuItem();
            menuTheme = new ToolStripMenuItem();
            menuThemePurple = new ToolStripMenuItem();
            menuThemeBlue = new ToolStripMenuItem();
            menuThemeDark = new ToolStripMenuItem();
            menuResetRecords = new ToolStripMenuItem();
            lblEyebrow = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlStart = new Panel();
            lblCardTitle = new Label();
            lblNickname = new Label();
            txtNickname = new TextBox();
            grpDifficulty = new GroupBox();
            rdoEasy = new RadioButton();
            rdoNormal = new RadioButton();
            rdoHard = new RadioButton();
            lblDifficultyGuide = new Label();
            btnStart = new Button();
            btn_Recod = new Button();
            lblFooter = new Label();
            menuStrip1.SuspendLayout();
            pnlStart.SuspendLayout();
            grpDifficulty.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuSettings });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(900, 24);
            menuStrip1.TabIndex = 0;
            // 
            // menuSettings
            // 
            menuSettings.DropDownItems.AddRange(new ToolStripItem[] { menuTheme, menuResetRecords });
            menuSettings.Name = "menuSettings";
            menuSettings.Size = new Size(43, 20);
            menuSettings.Text = "설정";
            // 
            // menuTheme
            // 
            menuTheme.DropDownItems.AddRange(new ToolStripItem[] { menuThemePurple, menuThemeBlue, menuThemeDark });
            menuTheme.Name = "menuTheme";
            menuTheme.Size = new Size(180, 22);
            menuTheme.Text = "배경 테마";
            // 
            // menuThemePurple
            // 
            menuThemePurple.Name = "menuThemePurple";
            menuThemePurple.Size = new Size(138, 22);
            menuThemePurple.Text = "보라색 기본";
            menuThemePurple.Click += menuThemePurple_Click;
            // 
            // menuThemeBlue
            // 
            menuThemeBlue.Name = "menuThemeBlue";
            menuThemeBlue.Size = new Size(138, 22);
            menuThemeBlue.Text = "파란색";
            menuThemeBlue.Click += menuThemeBlue_Click;
            // 
            // menuThemeDark
            // 
            menuThemeDark.Name = "menuThemeDark";
            menuThemeDark.Size = new Size(138, 22);
            menuThemeDark.Text = "어둡게";
            menuThemeDark.Click += menuThemeDark_Click;
            // 
            // menuResetRecords
            // 
            menuResetRecords.Name = "menuResetRecords";
            menuResetRecords.Size = new Size(180, 22);
            menuResetRecords.Text = "전체 기록 초기화";
            menuResetRecords.Click += menuResetRecords_Click;
            // 
            // lblEyebrow
            // 
            lblEyebrow.AutoSize = true;
            lblEyebrow.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblEyebrow.ForeColor = Color.FromArgb(92, 82, 190);
            lblEyebrow.Location = new Point(72, 91);
            lblEyebrow.Name = "lblEyebrow";
            lblEyebrow.Size = new Size(133, 19);
            lblEyebrow.Text = "MEMORY MATCH";
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("맑은 고딕", 29F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(43, 47, 66);
            lblTitle.Location = new Point(66, 124);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 125);
            lblTitle.Text = "기억을 뒤집고\r\n짝을 찾아보세요";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("맑은 고딕", 11F);
            lblSubtitle.ForeColor = Color.FromArgb(111, 116, 139);
            lblSubtitle.Location = new Point(72, 263);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(340, 55);
            lblSubtitle.Text = "처음 공개되는 카드의 위치를 기억한 뒤\r\n같은 포켓몬 한 쌍을 찾아주세요.";
            // 
            // pnlStart
            // 
            pnlStart.BackColor = Color.White;
            pnlStart.Controls.Add(lblCardTitle);
            pnlStart.Controls.Add(lblNickname);
            pnlStart.Controls.Add(txtNickname);
            pnlStart.Controls.Add(grpDifficulty);
            pnlStart.Controls.Add(lblDifficultyGuide);
            pnlStart.Controls.Add(btnStart);
            pnlStart.Controls.Add(btn_Recod);
            pnlStart.Location = new Point(470, 70);
            pnlStart.Name = "pnlStart";
            pnlStart.Size = new Size(370, 448);
            // 
            // lblCardTitle
            // 
            lblCardTitle.AutoSize = true;
            lblCardTitle.Font = new Font("맑은 고딕", 17F, FontStyle.Bold);
            lblCardTitle.Location = new Point(34, 30);
            lblCardTitle.Name = "lblCardTitle";
            lblCardTitle.Size = new Size(114, 31);
            lblCardTitle.Text = "게임 준비";
            // 
            // lblNickname
            // 
            lblNickname.AutoSize = true;
            lblNickname.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            lblNickname.Location = new Point(34, 84);
            lblNickname.Name = "lblNickname";
            lblNickname.Size = new Size(51, 15);
            lblNickname.Text = "닉네임";
            // 
            // txtNickname
            // 
            txtNickname.BorderStyle = BorderStyle.FixedSingle;
            txtNickname.Font = new Font("맑은 고딕", 11F);
            txtNickname.Location = new Point(34, 107);
            txtNickname.MaxLength = 12;
            txtNickname.Name = "txtNickname";
            txtNickname.PlaceholderText = "최대 12자";
            txtNickname.Size = new Size(302, 27);
            txtNickname.TabIndex = 0;
            // 
            // grpDifficulty
            // 
            grpDifficulty.Controls.Add(rdoEasy);
            grpDifficulty.Controls.Add(rdoNormal);
            grpDifficulty.Controls.Add(rdoHard);
            grpDifficulty.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            grpDifficulty.Location = new Point(34, 158);
            grpDifficulty.Name = "grpDifficulty";
            grpDifficulty.Size = new Size(302, 87);
            grpDifficulty.TabIndex = 1;
            grpDifficulty.TabStop = false;
            grpDifficulty.Text = "난이도";
            // 
            // rdoEasy
            // 
            rdoEasy.Checked = true;
            rdoEasy.Location = new Point(13, 28);
            rdoEasy.Name = "rdoEasy";
            rdoEasy.Size = new Size(84, 42);
            rdoEasy.TabIndex = 0;
            rdoEasy.TabStop = true;
            rdoEasy.Text = "쉬움";
            // 
            // rdoNormal
            // 
            rdoNormal.Location = new Point(109, 28);
            rdoNormal.Name = "rdoNormal";
            rdoNormal.Size = new Size(84, 42);
            rdoNormal.TabIndex = 1;
            rdoNormal.Text = "보통";
            // 
            // rdoHard
            // 
            rdoHard.Location = new Point(205, 28);
            rdoHard.Name = "rdoHard";
            rdoHard.Size = new Size(84, 42);
            rdoHard.TabIndex = 2;
            rdoHard.Text = "어려움";
            // 
            // lblDifficultyGuide
            // 
            lblDifficultyGuide.AutoSize = true;
            lblDifficultyGuide.Font = new Font("맑은 고딕", 9F);
            lblDifficultyGuide.ForeColor = Color.FromArgb(111, 116, 139);
            lblDifficultyGuide.Location = new Point(34, 257);
            lblDifficultyGuide.Name = "lblDifficultyGuide";
            lblDifficultyGuide.Size = new Size(232, 15);
            lblDifficultyGuide.Text = "쉬움 16장 · 보통 24장 · 어려움 30장";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(34, 298);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(302, 50);
            btnStart.TabIndex = 2;
            btnStart.Text = "게임 시작";
            btnStart.Click += btnStart_Click;
            // 
            // btn_Recod
            // 
            btn_Recod.Location = new Point(34, 362);
            btn_Recod.Name = "btn_Recod";
            btn_Recod.Size = new Size(302, 44);
            btn_Recod.TabIndex = 3;
            btn_Recod.Text = "전체 순위 보기";
            btn_Recod.Click += btn_Recod_Click;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("맑은 고딕", 9F);
            lblFooter.ForeColor = Color.FromArgb(145, 149, 168);
            lblFooter.Location = new Point(72, 488);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(254, 15);
            lblFooter.Text = "최고 기록은 데이터베이스에 자동 저장됩니다.";
            // 
            // StartForm
            // 
            AcceptButton = btnStart;
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 252);
            ClientSize = new Size(900, 565);
            Controls.Add(lblEyebrow);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblFooter);
            Controls.Add(pnlStart);
            Controls.Add(menuStrip1);
            Font = new Font("맑은 고딕", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "StartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "기억력 카드 맞추기";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlStart.ResumeLayout(false);
            pnlStart.PerformLayout();
            grpDifficulty.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuSettings;
        private ToolStripMenuItem menuTheme;
        private ToolStripMenuItem menuThemePurple;
        private ToolStripMenuItem menuThemeBlue;
        private ToolStripMenuItem menuThemeDark;
        private ToolStripMenuItem menuResetRecords;
        private Label lblEyebrow;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlStart;
        private Label lblCardTitle;
        private Label lblNickname;
        private TextBox txtNickname;
        private GroupBox grpDifficulty;
        private RadioButton rdoEasy;
        private RadioButton rdoNormal;
        private RadioButton rdoHard;
        private Label lblDifficultyGuide;
        private Button btnStart;
        private Button btn_Recod;
        private Label lblFooter;
    }
}
