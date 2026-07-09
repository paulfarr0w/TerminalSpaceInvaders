namespace TerminalSpaceInvaders
{
    class Alien
    {
        public int Id { get; set; }
        public int RowGrid { get; set; }
        public int ColGrid { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int ScoreValue { get; set; }
        public string Sprite { get; set; } = "";
        public bool IsAlive { get; set; } = true;
    }
}
