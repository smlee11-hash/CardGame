namespace CardGame
{
    public class GameSettings
    {
        public int CardCount { get; set; }
        public int RowCount { get; set; }
        public int ColumnCount { get; set; }
        public int PreviewMiliSec { get; set; }
        public int PenaltyMiliSec { get; set; }
        public string Difficulty { get; set; } = "";
    }
}
