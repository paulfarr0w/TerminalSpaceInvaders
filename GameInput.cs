using System;

namespace TerminalSpaceInvaders
{
    partial class Program
    {
        private static void ProcessInput()
        {
            while (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (currentState == GameState.StartScreen)
                {
                    if (key.Key == ConsoleKey.Spacebar || key.Key == ConsoleKey.Enter)
                    {
                        ResetGame(fullReset: true);
                        currentState = GameState.Playing;
                    }
                    else if (key.Key == ConsoleKey.Escape)
                    {
                        Console.CursorVisible = true;
                        Console.Clear();
                        Environment.Exit(0);
                    }
                }
                else if (currentState == GameState.GameOver || currentState == GameState.Victory)
                {
                    if (key.Key == ConsoleKey.Enter || key.Key == ConsoleKey.Spacebar)
                    {
                        ResetGame(fullReset: true);
                        currentState = GameState.Playing;
                    }
                    else if (key.Key == ConsoleKey.Escape)
                    {
                        Console.CursorVisible = true;
                        Console.Clear();
                        Environment.Exit(0);
                    }
                }
                else if (currentState == GameState.Playing)
                {
                    switch (key.Key)
                    {
                        case ConsoleKey.LeftArrow:
                        case ConsoleKey.A:
                            if (playerX > 3) playerX--;
                            break;

                        case ConsoleKey.RightArrow:
                        case ConsoleKey.D:
                            if (playerX < ScreenWidth - 4) playerX++;
                            break;

                        case ConsoleKey.Spacebar:
                            // Classic Space Invaders: max 1 player laser on-screen at a time
                            if (playerLasers.Count == 0 && shootCooldown <= 0)
                            {
                                playerLasers.Add(new Laser { X = playerX, Y = PlayerY - 2, MoveDirection = -1 });
                                shootCooldown = 8;
                            }
                            break;

                        case ConsoleKey.Escape:
                            currentState = GameState.StartScreen;
                            break;
                    }
                }
            }
        }
    }
}
