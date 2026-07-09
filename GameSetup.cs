using System;

namespace TerminalSpaceInvaders
{
    partial class Program
    {
        private static void InitializeStars()
        {
            Random rand = new Random();
            stars.Clear();
            for (int i = 0; i < 20; i++)
            {
                stars.Add(new BackgroundStar
                {
                    X = rand.Next(0, ScreenWidth),
                    Y = rand.Next(2, ScreenHeight - 1),
                    Char = rand.NextDouble() > 0.5 ? '.' : '*'
                });
            }
        }

        private static void ResetGame(bool fullReset)
        {
            if (fullReset)
            {
                score = 0;
                lives = 3;
                wave = 1;
            }

            playerX = ScreenWidth / 2;
            playerInvulnerableFrames = 0;
            shootCooldown = 0;

            playerLasers.Clear();
            alienLasers.Clear();

            // Spawn Invader Fleet Grid — 3 rows of 8 aliens
            aliens.Clear();
            int id = 0;
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    int startX = 12 + c * 7;
                    int startY = 4 + r * 2;
                    int pointVal = (2 - r) * 10 + 10; // Top = 30, Mid = 20, Bottom = 10
                    string sprite = r switch
                    {
                        0 => "[O]",
                        1 => "<H>",
                        _ => "/V\\"
                    };

                    aliens.Add(new Alien
                    {
                        Id = id++,
                        RowGrid = r,
                        ColGrid = c,
                        X = startX,
                        Y = startY,
                        ScoreValue = pointVal,
                        Sprite = sprite
                    });
                }
            }

            if (fullReset || wave == 1)
                InitializeBunkers();

            alienDirection = 1;
            alienMoveTimer = 0;
            alienShootTimer = 0;
        }

        private static void InitializeBunkers()
        {
            bunkers.Clear();
            // 4 bunkers centred at X: 15, 33, 51, 69
            int[] bunkerCenters = { 15, 33, 51, 69 };

            foreach (int center in bunkerCenters)
            {
                // Row 18: _XXXX_
                for (int dx = 1; dx <= 4; dx++)
                    bunkers.Add(new BunkerCell { X = center + dx, Y = 18, Health = 3 });

                // Row 19: XXXXXX
                for (int dx = 0; dx <= 5; dx++)
                    bunkers.Add(new BunkerCell { X = center + dx, Y = 19, Health = 3 });

                // Row 20: XX__XX (archway cutout)
                for (int dx = 0; dx <= 1; dx++)
                    bunkers.Add(new BunkerCell { X = center + dx, Y = 20, Health = 3 });
                for (int dx = 4; dx <= 5; dx++)
                    bunkers.Add(new BunkerCell { X = center + dx, Y = 20, Health = 3 });
            }
        }
    }
}
