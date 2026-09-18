namespace CardGame
{
    partial class GameForm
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
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblGameTitle = new Label();
            lblStatus = new Label();
            pnlInformation = new Panel();
            lblInformationTitle = new Label();
            lb_NickName = new Label();
            tb_NickName = new TextBox();
            lblLevelCaption = new Label();
            lb_Level = new Label();
            lb_Time = new Label();
            tb_Time = new TextBox();
            lblPairCaption = new Label();
            lblPairValue = new Label();
            progressPairs = new ProgressBar();
            lblAttemptCaption = new Label();
            lblAttemptValue = new Label();
            btnCheat = new Button();
            lblRule = new Label();
            btnExit = new Button();
            pnlBoard = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            pnlHeader.SuspendLayout();
            pnlInformation.SuspendLayout();
            pnlBoard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblGameTitle);
            pnlHeader.Controls.Add(lblStatus);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(980, 64);
            // 
            // lblGameTitle
            // 
            lblGameTitle.AutoSize = true;
            lblGameTitle.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
            lblGameTitle.Location = new Point(24, 17);
            lblGameTitle.Name = "lblGameTitle";
            lblGameTitle.Size = new Size(191, 28);
            lblGameTitle.Text = "기억력 카드 맞추기";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblStatus.Location = new Point(500, 21);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(450, 23);
            lblStatus.Text = "게임을 준비하고 있습니다.";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlInformation
            // 
            pnlInformation.BackColor = Color.White;
            pnlInformation.Controls.Add(lblInformationTitle);
            pnlInformation.Controls.Add(lb_NickName);
            pnlInformation.Controls.Add(tb_NickName);
            pnlInformation.Controls.Add(lblLevelCaption);
            pnlInformation.Controls.Add(lb_Level);
            pnlInformation.Controls.Add(lb_Time);
            pnlInformation.Controls.Add(tb_Time);
            pnlInformation.Controls.Add(lblPairCaption);
            pnlInformation.Controls.Add(lblPairValue);
            pnlInformation.Controls.Add(progressPairs);
            pnlInformation.Controls.Add(lblAttemptCaption);
            pnlInformation.Controls.Add(lblAttemptValue);
            pnlInformation.Controls.Add(btnCheat);
            pnlInformation.Controls.Add(lblRule);
            pnlInformation.Controls.Add(btnExit);
            pnlInformation.Dock = DockStyle.Right;
            pnlInformation.Location = new Point(730, 64);
            pnlInformation.Name = "pnlInformation";
            pnlInformation.Size = new Size(250, 656);
            // 
            // lblInformationTitle
            // 
            lblInformationTitle.AutoSize = true;
            lblInformationTitle.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
            lblInformationTitle.Location = new Point(26, 28);
            lblInformationTitle.Name = "lblInformationTitle";
            lblInformationTitle.Size = new Size(102, 28);
            lblInformationTitle.Text = "게임 정보";
            // 
            // lb_NickName
            // 
            lb_NickName.AutoSize = true;
            lb_NickName.Location = new Point(26, 84);
            lb_NickName.Name = "lb_NickName";
            lb_NickName.Size = new Size(43, 15);
            lb_NickName.Text = "닉네임";
            // 
            // tb_NickName
            // 
            tb_NickName.BackColor = Color.White;
            tb_NickName.BorderStyle = BorderStyle.None;
            tb_NickName.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            tb_NickName.Location = new Point(26, 106);
            tb_NickName.Name = "tb_NickName";
            tb_NickName.ReadOnly = true;
            tb_NickName.Size = new Size(198, 20);
            // 
            // lblLevelCaption
            // 
            lblLevelCaption.AutoSize = true;
            lblLevelCaption.Location = new Point(26, 148);
            lblLevelCaption.Name = "lblLevelCaption";
            lblLevelCaption.Size = new Size(43, 15);
            lblLevelCaption.Text = "난이도";
            // 
            // lb_Level
            // 
            lb_Level.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lb_Level.Location = new Point(26, 169);
            lb_Level.Name = "lb_Level";
            lb_Level.Size = new Size(198, 26);
            lb_Level.Text = "쉬움";
            // 
            // lb_Time
            // 
            lb_Time.AutoSize = true;
            lb_Time.Location = new Point(26, 213);
            lb_Time.Name = "lb_Time";
            lb_Time.Size = new Size(31, 15);
            lb_Time.Text = "시간";
            // 
            // tb_Time
            // 
            tb_Time.BackColor = Color.White;
            tb_Time.BorderStyle = BorderStyle.None;
            tb_Time.Font = new Font("맑은 고딕", 22F, FontStyle.Bold);
            tb_Time.Location = new Point(26, 234);
            tb_Time.Name = "tb_Time";
            tb_Time.ReadOnly = true;
            tb_Time.Size = new Size(198, 40);
            tb_Time.Text = "0초";
            // 
            // lblPairCaption
            // 
            lblPairCaption.AutoSize = true;
            lblPairCaption.Location = new Point(26, 298);
            lblPairCaption.Name = "lblPairCaption";
            lblPairCaption.Size = new Size(55, 15);
            lblPairCaption.Text = "찾은 짝";
            // 
            // lblPairValue
            // 
            lblPairValue.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblPairValue.Location = new Point(145, 294);
            lblPairValue.Name = "lblPairValue";
            lblPairValue.Size = new Size(79, 22);
            lblPairValue.Text = "0 / 8";
            lblPairValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // progressPairs
            // 
            progressPairs.Location = new Point(26, 326);
            progressPairs.Name = "progressPairs";
            progressPairs.Size = new Size(198, 12);
            // 
            // lblAttemptCaption
            // 
            lblAttemptCaption.AutoSize = true;
            lblAttemptCaption.Location = new Point(26, 362);
            lblAttemptCaption.Name = "lblAttemptCaption";
            lblAttemptCaption.Size = new Size(59, 15);
            lblAttemptCaption.Text = "시도 횟수";
            // 
            // lblAttemptValue
            // 
            lblAttemptValue.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblAttemptValue.Location = new Point(145, 358);
            lblAttemptValue.Name = "lblAttemptValue";
            lblAttemptValue.Size = new Size(79, 22);
            lblAttemptValue.Text = "0";
            lblAttemptValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCheat
            // 
            btnCheat.BackColor = Color.Transparent;
            btnCheat.Cursor = Cursors.Default;
            btnCheat.FlatAppearance.BorderSize = 0;
            btnCheat.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnCheat.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnCheat.FlatStyle = FlatStyle.Flat;
            btnCheat.Location = new Point(94, 354);
            btnCheat.Name = "btnCheat";
            btnCheat.Size = new Size(42, 30);
            btnCheat.TabStop = false;
            btnCheat.UseVisualStyleBackColor = false;
            btnCheat.Click += btnCheat_Click;
            // 
            // lblRule
            // 
            lblRule.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblRule.Location = new Point(26, 485);
            lblRule.Name = "lblRule";
            lblRule.Padding = new Padding(12);
            lblRule.Size = new Size(198, 76);
            lblRule.Text = "카드는 두 장씩 선택합니다.\r\n틀리면 난이도별 시간이 추가됩니다.";
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnExit.Location = new Point(26, 580);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(198, 44);
            btnExit.Text = "게임 나가기";
            btnExit.Click += btnExit_Click;
            // 
            // pnlBoard
            // 
            pnlBoard.AutoScroll = true;
            pnlBoard.Controls.Add(tableLayoutPanel1);
            pnlBoard.Dock = DockStyle.Fill;
            pnlBoard.Location = new Point(0, 64);
            pnlBoard.Name = "pnlBoard";
            pnlBoard.Size = new Size(730, 656);
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Location = new Point(24, 24);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(560, 656);
            // 
            // timers
            // 
            timer1.Tick += timer1_Tick;
            timer2.Tick += timer2_Tick;
            // 
            // GameForm
            // 
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 252);
            ClientSize = new Size(980, 720);
            Controls.Add(pnlBoard);
            Controls.Add(pnlInformation);
            Controls.Add(pnlHeader);
            Font = new Font("맑은 고딕", 9F);
            MinimumSize = new Size(850, 700);
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "기억력 카드 맞추기 · 게임";
            FormClosing += GameForm_FormClosing;
            FormClosed += GameForm_FormClosed;
            Load += GameForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlInformation.ResumeLayout(false);
            pnlInformation.PerformLayout();
            pnlBoard.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblGameTitle;
        private Label lblStatus;
        private Panel pnlInformation;
        private Label lblInformationTitle;
        private Label lb_NickName;
        private TextBox tb_NickName;
        private Label lblLevelCaption;
        private Label lb_Level;
        private Label lb_Time;
        private TextBox tb_Time;
        private Label lblPairCaption;
        private Label lblPairValue;
        private ProgressBar progressPairs;
        private Label lblAttemptCaption;
        private Label lblAttemptValue;
        private Button btnCheat;
        private Label lblRule;
        private Button btnExit;
        private Panel pnlBoard;
        private TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
    }
}
