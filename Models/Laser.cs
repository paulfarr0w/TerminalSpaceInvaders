namespace TerminalSpaceInvaders
{
    class Laser
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int MoveDirection { get; set; } // -1 = Up (Player), 1 = Down (Alien)
    }
}
