namespace CardGame
{
    public partial class GameForm : Form
    {
        StartForm startForm;
        GameSettings settings;
        string nickname;

        bool click_enable = false;
        bool allowClose = false;

        int cardCount;
        int rowCount;
        int columnCount;
        int cardWidth;
        int cardHeight;

        int cnt = 0;
        int cnt_flip = 0;
        int cnt_matching = 0;
        int attempts = 0;

        PictureBox x;
        PictureBox y;
        CardInfo x_card;
        CardInfo y_card;

        Image backImage;

        public GameForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        public GameForm(GameSettings settings, string nickname, StartForm startForm) : this()
        {
            this.settings = settings;
            this.nickname = nickname;
            this.startForm = startForm;
        }

        /////// 카드 정보
        class CardInfo
        {
            public int PairId { get; set; }
            public string ImagePath { get; set; }
            public Image FrontImage { get; set; }
            public bool IsFlipped { get; set; }
            public bool IsMatched { get; set; }
        }

        List<CardInfo> cards = new List<CardInfo>();
        List<PictureBox> cardsImage = new List<PictureBox>();
        List<Image> frontImages = new List<Image>();

        /////// 난이도에 따른 게임 정보 설정
        private void SetGame()
        {
            cardCount = settings.CardCount;
            rowCount = settings.RowCount;
            columnCount = settings.ColumnCount;
            lb_Level.Text = settings.Difficulty;

            if (cardCount == 16)
            {
                cardWidth = 132;
                cardHeight = 164;
            }
            else if (cardCount == 24)
            {
                cardWidth = 108;
                cardHeight = 140;
            }
            else
            {
                cardWidth = 102;
                cardHeight = 128;
            }

            SetGameLayout();
        }

        /////// 난이도에 따른 카드판 크기 설정
        private void SetGameLayout()
        {
            int horizontalMargin = 4;
            int verticalMargin = 4;

            int cellWidth = cardWidth + horizontalMargin * 2;
            int cellHeight = cardHeight + verticalMargin * 2;

            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.ColumnCount = columnCount;
            tableLayoutPanel1.RowCount = rowCount;
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;

            for (int column = 0; column < columnCount; column++)
            {
                tableLayoutPanel1.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Absolute, cellWidth));
            }

            for (int row = 0; row < rowCount; row++)
            {
                tableLayoutPanel1.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, cellHeight));
            }

            tableLayoutPanel1.Size = new Size(
                cellWidth * columnCount,
                cellHeight * rowCount);

            tableLayoutPanel1.Location = new Point(24, 24);
            tableLayoutPanel1.ResumeLayout(false);

            int desiredWidth =
                tableLayoutPanel1.Width + pnlInformation.Width + 48;

            int desiredHeight = Math.Max(
                tableLayoutPanel1.Height + pnlHeader.Height + 48,
                720);

            Rectangle workingArea = Screen.FromControl(this).WorkingArea;

            ClientSize = new Size(
                Math.Min(desiredWidth, workingArea.Width - 40),
                Math.Min(desiredHeight, workingArea.Height - 60));
        }

        /////// GameForm이 처음 로드될 때 카드 생성 및 배치
        private void GameForm_Load(object sender, EventArgs e)
        {
            try
            {
                SetGame();
                tb_NickName.Text = nickname;

                List<string> selectedImages = LoadAndShuffleImages();

                for (int i = 0; i < selectedImages.Count; i++)
                {
                    CardInfo firstCard = new CardInfo();
                    CardInfo secondCard = new CardInfo();

                    Image frontImage = LoadImageWithoutLock(selectedImages[i]);
                    frontImages.Add(frontImage);

                    firstCard.PairId = i;
                    secondCard.PairId = i;

                    firstCard.ImagePath = selectedImages[i];
                    secondCard.ImagePath = selectedImages[i];

                    firstCard.FrontImage = frontImage;
                    secondCard.FrontImage = frontImage;

                    firstCard.IsFlipped = true;
                    secondCard.IsFlipped = true;

                    cards.Add(firstCard);
                    cards.Add(secondCard);
                }

                ////// 카드 정보 리스트 섞기
                for (int i = cards.Count - 1; i > 0; i--)
                {
                    int randomIndex = Random.Shared.Next(i + 1);

                    CardInfo temp = cards[i];
                    cards[i] = cards[randomIndex];
                    cards[randomIndex] = temp;
                }

                string resourceFolder =
                    Path.Combine(AppContext.BaseDirectory, "Resources");

                string backImagePath =
                    Path.Combine(resourceFolder, "카드 뒷면.jfif");

                backImage = LoadImageWithoutLock(backImagePath);

                ////// PictureBox 생성 후 CardInfo를 Tag에 연결
                for (int i = 0; i < cards.Count; i++)
                {
                    PictureBox pictureBox = new PictureBox();

                    pictureBox.BackColor = Color.White;
                    pictureBox.BorderStyle = BorderStyle.FixedSingle;
                    pictureBox.Cursor = Cursors.Hand;
                    pictureBox.Dock = DockStyle.Fill;
                    pictureBox.Image = cards[i].FrontImage;
                    pictureBox.Margin = new Padding(4);
                    pictureBox.Tag = cards[i];
                    pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                    pictureBox.Click += PictureBox_Click;

                    cardsImage.Add(pictureBox);

                    int column = i % columnCount;
                    int row = i / columnCount;

                    tableLayoutPanel1.Controls.Add(
                        pictureBox,
                        column,
                        row);
                }

                UpdateGameInformation();
                delay_Display();
            }
            catch (IOException exception)
            {
                GameLoadFail(exception.Message);
            }
            catch (UnauthorizedAccessException exception)
            {
                GameLoadFail(exception.Message);
            }
            catch (ArgumentException exception)
            {
                GameLoadFail(exception.Message);
            }
        }

        private void GameLoadFail(string message)
        {
            MessageBox.Show(
                message,
                "게임 준비 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            allowClose = true;
            DialogResult = DialogResult.Cancel;
            BeginInvoke(Close);
        }

        //////// 모든 PictureBox가 함께 사용하는 카드 클릭 이벤트
        private async void PictureBox_Click(object sender, EventArgs e)
        {
            if (click_enable == false)
                return;

            PictureBox pictureBox = (PictureBox)sender;
            CardInfo tmp = (CardInfo)pictureBox.Tag;

            if (tmp.IsFlipped || tmp.IsMatched)
                return;

            tmp.IsFlipped = true;
            pictureBox.Image = tmp.FrontImage;

            if (cnt_flip == 0)
            {
                x = pictureBox;
                lblStatus.Text = "짝이 될 두 번째 카드를 선택하세요.";
            }
            else
            {
                y = pictureBox;
            }

            cnt_flip++;

            if (cnt_flip == 2)
            {
                click_enable = false;
                attempts++;

                x_card = (CardInfo)x.Tag;
                y_card = (CardInfo)y.Tag;

                if (x_card.PairId == y_card.PairId)
                {
                    x_card.IsMatched = true;
                    y_card.IsMatched = true;
                    cnt_matching++;

                    lblStatus.Text = "짝을 찾았습니다!";
                }
                else
                {
                    cnt += settings.PenaltyMiliSec / 1000;

                    x_card.IsFlipped = false;
                    y_card.IsFlipped = false;

                    lblStatus.Text =
                        "다른 카드입니다. " +
                        (settings.PenaltyMiliSec / 1000).ToString() +
                        "초가 추가됩니다.";

                    UpdateGameInformation();

                    await Task.Delay(650);

                    if (IsDisposed || backImage == null)
                        return;

                    x.Image = backImage;
                    y.Image = backImage;
                }

                cnt_flip = 0;
                x = null;
                y = null;

                UpdateGameInformation();

                if (cnt_matching == cardCount / 2)
                {
                    FinishGame();
                    return;
                }

                click_enable = true;
            }
        }

        /////// 처음 카드를 공개하는 타이머 시작
        public void delay_Display()
        {
            lblStatus.Text =
                (settings.PreviewMiliSec / 1000).ToString() +
                "초 동안 카드 위치를 기억하세요.";

            timer1.Interval = settings.PreviewMiliSec;
            timer1.Start();
        }

        /////// 카드 공개 시간이 끝나면 모두 뒷면으로 변경
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            for (int i = 0; i < cards.Count; i++)
            {
                cards[i].IsFlipped = false;
            }

            for (int i = 0; i < cardsImage.Count; i++)
            {
                cardsImage[i].Image = backImage;
            }

            timer2.Interval = 1000;
            timer2.Start();
            click_enable = true;

            lblStatus.Text = "같은 포켓몬 카드 한 쌍을 찾아보세요.";
        }

        /////// 게임 진행 시간 측정
        private void timer2_Tick(object sender, EventArgs e)
        {
            cnt++;
            UpdateGameInformation();
        }

        /////// 오른쪽 게임 정보 화면 갱신
        private void UpdateGameInformation()
        {
            tb_Time.Text = cnt.ToString() + "초";
            tb_NickName.Text = nickname;
            lb_Level.Text = settings.Difficulty;
            lblPairValue.Text =
                cnt_matching.ToString() + " / " + (cardCount / 2).ToString();
            lblAttemptValue.Text = attempts.ToString();

            progressPairs.Maximum = Math.Max(1, cardCount / 2);
            progressPairs.Value =
                Math.Min(cnt_matching, progressPairs.Maximum);
        }

        /////// 일반 완료와 치트키가 함께 사용하는 게임 완료 처리
        private void FinishGame()
        {
            timer1.Stop();
            timer2.Stop();
            click_enable = false;
            allowClose = true;

            startForm.PlayTime = cnt;

            MessageBox.Show(
                "모든 카드를 맞췄습니다!\n\n" +
                "완료 시간: " + cnt.ToString() + "초\n" +
                "시도 횟수: " + attempts.ToString() + "회",
                "게임 완료",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        /////// 게임 나가기 버튼
        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        /////// 시도 횟수 사이에 있는 숨겨진 완료 버튼
        private void btnCheat_Click(object sender, EventArgs e)
        {
            if (allowClose || cnt_matching == cardCount / 2)
                return;

            cnt_matching = cardCount / 2;
            lblStatus.Text = "숨겨진 완료 기능이 실행되었습니다.";

            UpdateGameInformation();
            FinishGame();
        }

        /////// 게임 도중 창을 닫을 때 확인
        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (allowClose || cnt_matching == cardCount / 2)
                return;

            DialogResult closeResult = MessageBox.Show(
                "진행 중인 게임을 종료하고 시작 화면으로 돌아갈까요?",
                "게임 나가기",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (closeResult == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            allowClose = true;
            click_enable = false;
            timer1.Stop();
            timer2.Stop();
            DialogResult = DialogResult.Cancel;
        }

        /////// 게임폼이 닫히면 불러온 이미지 해제
        private void GameForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            for (int i = 0; i < frontImages.Count; i++)
            {
                frontImages[i].Dispose();
            }

            if (backImage != null)
                backImage.Dispose();
        }

        /////// Resources 폴더에서 필요한 이미지 수만큼 랜덤 선택
        private List<string> LoadAndShuffleImages()
        {
            string folderPath =
                Path.Combine(AppContext.BaseDirectory, "Resources");

            if (Directory.Exists(folderPath) == false)
                throw new IOException("Resources 폴더를 찾을 수 없습니다.");

            string[] files = Directory.GetFiles(folderPath, "*.png");
            List<string> imagePaths = new List<string>(files);

            for (int i = imagePaths.Count - 1; i > 0; i--)
            {
                int randomIndex = Random.Shared.Next(i + 1);

                string temp = imagePaths[i];
                imagePaths[i] = imagePaths[randomIndex];
                imagePaths[randomIndex] = temp;
            }

            int requiredImageCount = cardCount / 2;

            if (imagePaths.Count < requiredImageCount)
            {
                throw new IOException(
                    "포켓몬 이미지가 " +
                    requiredImageCount.ToString() +
                    "개 이상 필요합니다.");
            }

            return imagePaths.GetRange(0, requiredImageCount);
        }

        /////// 이미지 파일을 불러온 뒤 원본 파일 잠금 해제
        private Image LoadImageWithoutLock(string path)
        {
            using (FileStream stream =
                new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                using (Image source = Image.FromStream(stream))
                {
                    return new Bitmap(source);
                }
            }
        }

        /////// 현재 선택된 배경 테마 적용
        private void ApplyTheme()
        {
            BackColor = UiTheme.Background;
            pnlHeader.BackColor = UiTheme.Surface;
            pnlInformation.BackColor = UiTheme.Surface;
            pnlBoard.BackColor = UiTheme.Background;
            tableLayoutPanel1.BackColor = UiTheme.Subtle;

            lblGameTitle.ForeColor = UiTheme.Text;
            lblStatus.ForeColor = UiTheme.Primary;
            lblInformationTitle.ForeColor = UiTheme.Text;
            lb_Time.ForeColor = UiTheme.MutedText;
            lb_NickName.ForeColor = UiTheme.MutedText;
            lblLevelCaption.ForeColor = UiTheme.MutedText;
            lblPairCaption.ForeColor = UiTheme.MutedText;
            lblAttemptCaption.ForeColor = UiTheme.MutedText;

            tb_Time.BackColor = UiTheme.Surface;
            tb_Time.ForeColor = UiTheme.Primary;
            tb_NickName.BackColor = UiTheme.Surface;
            tb_NickName.ForeColor = UiTheme.Text;

            lb_Level.ForeColor = UiTheme.Text;
            lblPairValue.ForeColor = UiTheme.Text;
            lblAttemptValue.ForeColor = UiTheme.Text;
            lblRule.BackColor = UiTheme.Subtle;
            lblRule.ForeColor = UiTheme.MutedText;

            UiTheme.StyleSecondaryButton(btnExit);
        }
    }
}
