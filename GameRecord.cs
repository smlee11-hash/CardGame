
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardGame
{
    public class GameRecord
    {
        public int Id { get; set; }
        public string NickName { get; set; } = "";
        public int PlayTime { get; set; }
        public string Difficulty { get; set; } = "";
        public DateTime PlayedAt { get; set; }
    }
}
