using System;
using System.Text;

namespace TerminalSpaceInvaders
{
    partial class Program
    {
        private static void DrawFrame()
        {
            // Clear back buffer
            for (int y = 0; y < ScreenHeight; y++)
                for (int x = 0; x < ScreenWidth; x++)
                {
                    backBuffer[x, y].Char = ' ';
                    backBuffer[x, y].Color = ConsoleColor.White;
                }

            // Background: twinkling stars
            foreach (var star in stars)
            {
                backBuffer[star.X, star.Y].Char = star.Char;
                backBuffer[star.X, star.Y].Color = ConsoleColor.DarkGray;
            }

            // Row 0: HUD header
            string scoreStr  = $"SCORE: {score:D4}";
            string hiStr     = $"HI-SCORE: {highScore:D4}";
            string waveStr   = $"WAVE: {wave:D2}";
            StringBuilder hearts = new StringBuilder();
            for (int i = 0; i < lives; i++) hearts.Append("♥ ");
            string livesStr  = $"LIVES: {hearts.ToString().Trim()}";
            string headerLine = $" {scoreStr}   {hiStr}      {waveStr}      {livesStr}";

            for (int x = 0; x < ScreenWidth; x++)
            {
                backBuffer[x, 0].Char  = x < headerLine.Length ? headerLine[x] : ' ';
                backBuffer[x, 0].Color = ConsoleColor.White;
            }

            // Row 1: divider
            for (int x = 0; x < ScreenWidth; x++)
            {
                backBuffer[x, 1].Char  = '═';
                backBuffer[x, 1].Color = ConsoleColor.Green;
            }

            // Overlay or gameplay content
            if (currentState == GameState.StartScreen)
                RenderStartOverlay();
            else if (currentState == GameState.GameOver)
                RenderGameOverOverlay();
            else if (currentState == GameState.Victory || currentState == GameState.CookingVictory)
                RenderVictoryOverlay();
            else if (currentState == GameState.Playing)
                DrawGameplay();

            // Row 23: footer divider
            for (int x = 0; x < ScreenWidth; x++)
            {
                backBuffer[x, ScreenHeight - 1].Char  = '═';
                backBuffer[x, ScreenHeight - 1].Color = ConsoleColor.Green;
            }

            // Flush entire frame in one write (double-buffer symmetric render)
            StringBuilder frame = new StringBuilder();
            currentSetColor = ConsoleColor.White;

            for (int y = 0; y < ScreenHeight; y++)
            {
                for (int x = 0; x < ScreenWidth; x++)
                {
                    FrameCell cell = backBuffer[x, y];
                    if (cell.Color != currentSetColor)
                    {
                        frame.Append(GetAnsiColorCode(cell.Color));
                        currentSetColor = cell.Color;
                    }
                    frame.Append(cell.Char);
                }
                if (y < ScreenHeight - 1)
                    frame.Append('\n');
            }

            frame.Append(ResetCode);
            Console.SetCursorPosition(0, 0);
            Console.Write(frame.ToString());
        }

        private static void DrawGameplay()
        {
            // Bunker cells
            foreach (var cell in bunkers)
            {
                if (cell.Health <= 0) continue;
                backBuffer[cell.X, cell.Y].Char  = cell.Health switch { 3 => '█', 2 => '▓', _ => '▒' };
                backBuffer[cell.X, cell.Y].Color = cell.Health switch { 3 => ConsoleColor.Green, 2 => ConsoleColor.Yellow, _ => ConsoleColor.Red };
            }

            // Alien fleet
            foreach (var alien in aliens)
            {
                if (!alien.IsAlive) continue;
                ConsoleColor alienColor = alien.RowGrid switch
                {
                    0 => ConsoleColor.Magenta,
                    1 => ConsoleColor.Yellow,
                    _ => ConsoleColor.Cyan
                };
                for (int dx = 0; dx < 3; dx++)
                {
                    int px = alien.X + dx;
                    if (px >= 0 && px < ScreenWidth)
                    {
                        backBuffer[px, alien.Y].Char  = alien.Sprite[dx];
                        backBuffer[px, alien.Y].Color = alienColor;
                    }
                }
            }

            // Player ship (blinks when invulnerable)
            bool drawPlayer = (playerInvulnerableFrames == 0) || (playerInvulnerableFrames / 3 % 2 == 0);
            if (drawPlayer)
            {
                string pTop    = "  ^  ";
                string pBottom = "_/=\\_";
                for (int dx = 0; dx < 5; dx++)
                {
                    int px = playerX - 2 + dx;
                    if (px >= 0 && px < ScreenWidth)
                    {
                        backBuffer[px, PlayerY - 1].Char  = pTop[dx];
                        backBuffer[px, PlayerY - 1].Color = ConsoleColor.Green;
                        backBuffer[px, PlayerY].Char      = pBottom[dx];
                        backBuffer[px, PlayerY].Color     = ConsoleColor.Green;
                    }
                }
            }

            // Player lasers
            foreach (var laser in playerLasers)
            {
                if (laser.Y >= 0 && laser.Y < ScreenHeight)
                {
                    backBuffer[laser.X, laser.Y].Char  = '║';
                    backBuffer[laser.X, laser.Y].Color = ConsoleColor.Red;
                }
            }

            // Alien lasers
            foreach (var laser in alienLasers)
            {
                if (laser.Y >= 0 && laser.Y < ScreenHeight)
                {
                    backBuffer[laser.X, laser.Y].Char  = '☼';
                    backBuffer[laser.X, laser.Y].Color = ConsoleColor.Magenta;
                }
            }
        }

        private static string GetAnsiColorCode(ConsoleColor color)
        {
            return color switch
            {
                ConsoleColor.Black    => "\u001b[30m",
                ConsoleColor.Red      => "\u001b[31m",
                ConsoleColor.Green    => "\u001b[32m",
                ConsoleColor.Yellow   => "\u001b[33m",
                ConsoleColor.Blue     => "\u001b[34m",
                ConsoleColor.Magenta  => "\u001b[35m",
                ConsoleColor.Cyan     => "\u001b[36m",
                ConsoleColor.White    => "\u001b[37m",
                ConsoleColor.DarkGray => "\u001b[90m",
                _                    => "\u001b[37m"
            };
        }

        private static void WriteOverlayCentered(string text, int y, ConsoleColor color)
        {
            int startX = Math.Max(0, (ScreenWidth - text.Length) / 2);
            for (int i = 0; i < text.Length && (startX + i) < ScreenWidth; i++)
            {
                backBuffer[startX + i, y].Char  = text[i];
                backBuffer[startX + i, y].Color = color;
            }
        }

        private static void RenderStartOverlay()
        {
            WriteOverlayCentered("■■■■■■■  ▄███▄   ▄████  ▄████▄   ▄████", 4, ConsoleColor.Magenta);
            WriteOverlayCentered("  ▄█▀   ▐█▀  ▀█  ██▄▄   ▐█▀  ▀█  ██▄▄ ", 5, ConsoleColor.Magenta);
            WriteOverlayCentered("  ██▄▄  ▐█▄▄███  ██▀▀   ▐█▄▄███  ██▀▀ ", 6, ConsoleColor.Magenta);
            WriteOverlayCentered("■■■■■■■  ▀▀▀ ▀▀  ▀▀▀▀▀   ▀▀▀ ▀▀  ▀▀▀▀▀", 7, ConsoleColor.Magenta);

            WriteOverlayCentered(" ▐█▄  ▐█▌  ▐█▌  ▐█▌  ▄████▄  ▄████▄   ▄████▄   ▄████▄   ▄████▄", 9,  ConsoleColor.Cyan);
            WriteOverlayCentered(" ▐███ ▐█▌  ▐█▌  ▐█▌  ▐█▀  ▀██ ▐█▄▄▀▀  ▐█▄▄▀▀   ██▄▄     ▐█▄▄▀▀", 10, ConsoleColor.Cyan);
            WriteOverlayCentered(" ▐█▐██▐█▌   ▐█▌▐█▌   ▐███████   ▀██▄▄   ▀██▄▄  ██▀▀       ▀██▄▄", 11, ConsoleColor.Cyan);
            WriteOverlayCentered(" ▐█ ▐███▌    ▀███▀   ▐█▌  ▐█▌  ▀████▀  ▀████▀  ▀▀▀▀▀    ▀████▀", 12, ConsoleColor.Cyan);

            WriteOverlayCentered("───────────────────────────────────────────────────", 14, ConsoleColor.Green);
            WriteOverlayCentered("RANKING TABLE SCORE INFO", 15, ConsoleColor.White);
            WriteOverlayCentered("[O]  TOP INVADER    =  30 PTS", 16, ConsoleColor.Magenta);
            WriteOverlayCentered("<H>  MIDDLE INVADER =  20 PTS", 17, ConsoleColor.Yellow);
            WriteOverlayCentered("/V\\  BOTTOM INVADER =  10 PTS", 18, ConsoleColor.Cyan);
            WriteOverlayCentered("───────────────────────────────────────────────────", 19, ConsoleColor.Green);
            WriteOverlayCentered("PRESS [ SPACE ] OR [ ENTER ] TO MISSION COMMENCE",  21, ConsoleColor.Yellow);
            WriteOverlayCentered("PRESS [ ESC ] TO RETREAT",                           22, ConsoleColor.DarkGray);
        }

        private static void RenderGameOverOverlay()
        {
            WriteOverlayCentered(" ██████   ▄████▄   ▐██▄  ▐██▌  ▄████",  7,  ConsoleColor.Red);
            WriteOverlayCentered("▐█▄▄▄▄▄  ▐█▀  ▀██  ▐███▄████▌  ██▄▄ ",  8,  ConsoleColor.Red);
            WriteOverlayCentered("▐█▀▀▀    ▐███████  ▐█▐███▐██▌  ██▀▀ ",  9,  ConsoleColor.Red);
            WriteOverlayCentered(" ▀████▀  ▐█▌  ▐█▌  ▐█ ▐█▌ ▐█▌  ▀▀▀▀▀", 10, ConsoleColor.Red);
            WriteOverlayCentered("▄████▄   ▐█▌  ▐█▌  ▄████  ▄████▀",      12, ConsoleColor.Red);
            WriteOverlayCentered("▐█▀  ▀█▌  ▐█▌▐█▌   ██▄▄   ██▄▄▀ ",     13, ConsoleColor.Red);
            WriteOverlayCentered("▐█▄▄▄█▌    ▀███▀   ██▀▀   ██▀▀▄ ",      14, ConsoleColor.Red);
            WriteOverlayCentered("▀████▀      ▀█▀    ▀▀▀▀▀  ▀▀ ▀▀▀",      15, ConsoleColor.Red);
            WriteOverlayCentered($"FINAL SCORE RECORD: {score:D4} PTS",    18, ConsoleColor.White);
            WriteOverlayCentered("PRESS [ SPACE ] OR [ ENTER ] TO RE-ATTEMPT", 20, ConsoleColor.Yellow);
            WriteOverlayCentered("PRESS [ ESC ] TO CLOSE GAME",            21, ConsoleColor.DarkGray);
        }

        private static void RenderVictoryOverlay()
        {
            WriteOverlayCentered("█▌  ▐█▌  ▐█▀▀▀█▌  ▄████▄   ▐████▀  ▄████▀  ▐██▌  ▐█▌",  7,  ConsoleColor.Green);
            WriteOverlayCentered("▐█▌▐█▌   ▐█▄▄▄█▌  ▐█▀  ▀█▌  ▐█▌    ▐█▄▄█▌  ▐█▐█▌▐█▌ ", 8,  ConsoleColor.Green);
            WriteOverlayCentered(" ▀███▀   ▐█▀▀▀█▌  ▐█▄▄▄█▌   ▐█▌    ▐█▀▀██   ▐█▐████▌", 9,  ConsoleColor.Green);
            WriteOverlayCentered("  ▐█▌    ▐█▌  ▐█▌ ▀████▀    ▐█▌    ▐█▌  ▐█▌ ▐█▌ ▐██▌", 10, ConsoleColor.Green);
            WriteOverlayCentered("█▌  ▐█▌  ▐████▀  ▐████▀  ▐████▀   ▐████▄   ▄██████",   12, ConsoleColor.Green);
            WriteOverlayCentered("▐█▌▐█▌   ▐█▄▄▄    ▐█▌     ▐█▌     ▐█▌▐██   ▐█▄▄▄▄▄",  13, ConsoleColor.Green);
            WriteOverlayCentered(" ▀███▀   ▐█▀▀▀    ▐█▌     ▐█▌     ▐█▌▐██    ━━━━━━━━▀█", 14, ConsoleColor.Green);
            WriteOverlayCentered("  ▐█▌    ▐████▄   ▐█▌     ▐█▌     ▐████▀   █████████▀", 15, ConsoleColor.Green);
            WriteOverlayCentered($"SHIELD SCORE RECORD: {score:D4} PTS",    18, ConsoleColor.White);
            WriteOverlayCentered("PRESS [ SPACE ] OR [ ENTER ] TO NEXT WAVE",  20, ConsoleColor.Yellow);
            WriteOverlayCentered("PRESS [ ESC ] TO CLOSE",                      21, ConsoleColor.DarkGray);
        }
    }
}
