using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace TerminalSpaceInvaders
{
    partial class Program
    {
        // Screen Dimensions
        private const int ScreenWidth = 80;
        private const int ScreenHeight = 24;

        // ANSI reset escape sequence
        private static readonly string ResetCode = "\u001b[0m";

        // Game State
        private enum GameState { StartScreen, Playing, GameOver, Victory, CookingVictory }
        private static GameState currentState = GameState.StartScreen;

        private static int score = 0;
        private static int highScore = 1000;
        private static int lives = 3;
        private static int wave = 1;

        // Player
        private static int playerX = ScreenWidth / 2;
        private const int PlayerY = 22;            // ship bottom row
        private static int playerInvulnerableFrames = 0;
        private static int shootCooldown = 0;

        // Entities
        private static List<Laser>         playerLasers = new List<Laser>();
        private static List<Laser>         alienLasers  = new List<Laser>();
        private static List<Alien>         aliens       = new List<Alien>();
        private static List<BunkerCell>    bunkers      = new List<BunkerCell>();
        private static List<BackgroundStar> stars       = new List<BackgroundStar>();

        // Alien movement
        private static int alienDirection  = 1;   // +1 right, -1 left
        private static int alienMoveTimer  = 0;
        private static int alienShootTimer = 0;

        // Frame timer
        private static readonly Stopwatch frameStopwatch = new Stopwatch();
        private const int TargetFps  = 30;
        private const int MsPerFrame = 1000 / TargetFps;

        // Double-buffer render cell
        private struct FrameCell
        {
            public char         Char;
            public ConsoleColor Color;
        }
        private static readonly FrameCell[,] backBuffer     = new FrameCell[ScreenWidth, ScreenHeight];
        private static          ConsoleColor  currentSetColor = ConsoleColor.White;

        static void Main(string[] args)
        {
            try
            {
                Console.Title           = "Terminal Space Invaders";
                Console.CursorVisible   = false;
                Console.OutputEncoding  = Encoding.UTF8;
                if (OperatingSystem.IsWindows())
                {
                    Console.SetWindowSize(ScreenWidth, ScreenHeight);
                    Console.SetBufferSize(ScreenWidth, ScreenHeight);
                }
            }
            catch { /* fallback for terminals that don't support resizing */ }

            Console.CancelKeyPress += (_, _) =>
            {
                Console.CursorVisible = true;
                Console.ResetColor();
                Console.Clear();
            };

            InitializeStars();
            ResetGame(fullReset: true);

            while (true)
            {
                frameStopwatch.Restart();

                ProcessInput();
                UpdateGamePhysics();
                DrawFrame();

                int elapsed = (int)frameStopwatch.ElapsedMilliseconds;
                if (elapsed < MsPerFrame)
                    Thread.Sleep(MsPerFrame - elapsed);
            }
        }
    }
}
