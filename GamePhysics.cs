using System;
using System.Collections.Generic;

namespace TerminalSpaceInvaders
{
    partial class Program
    {
        private static void UpdateGamePhysics()
        {
            if (currentState != GameState.Playing) return;

            if (shootCooldown > 0) shootCooldown--;
            if (playerInvulnerableFrames > 0) playerInvulnerableFrames--;

            // Occasionally twinkle background stars
            Random rand = new Random();
            foreach (var star in stars)
            {
                if (rand.NextDouble() > 0.98)
                    star.Char = star.Char == '.' ? '*' : '.';
            }

            // 1. Player Lasers (move up)
            for (int i = playerLasers.Count - 1; i >= 0; i--)
            {
                playerLasers[i].Y += playerLasers[i].MoveDirection;
                if (playerLasers[i].Y < 2)
                {
                    playerLasers.RemoveAt(i);
                    continue;
                }
            }

            // 2. Alien Lasers (move down, every 2nd frame)
            bool moveAlienLasersThisFrame = (alienMoveTimer % 2 == 0);
            if (moveAlienLasersThisFrame)
            {
                for (int i = alienLasers.Count - 1; i >= 0; i--)
                {
                    alienLasers[i].Y += alienLasers[i].MoveDirection;
                    if (alienLasers[i].Y >= ScreenHeight - 1)
                    {
                        alienLasers.RemoveAt(i);
                        continue;
                    }
                }
            }

            // 3. Laser vs Laser neutralisation
            for (int p = playerLasers.Count - 1; p >= 0; p--)
            {
                for (int a = alienLasers.Count - 1; a >= 0; a--)
                {
                    if (playerLasers[p].X == alienLasers[a].X &&
                        Math.Abs(playerLasers[p].Y - alienLasers[a].Y) <= 1)
                    {
                        playerLasers.RemoveAt(p);
                        alienLasers.RemoveAt(a);
                        break;
                    }
                }
            }

            // 4. Player Lasers vs Aliens
            for (int pl = playerLasers.Count - 1; pl >= 0; pl--)
            {
                Laser laser = playerLasers[pl];
                bool laserDestroyed = false;

                for (int al = 0; al < aliens.Count; al++)
                {
                    Alien alien = aliens[al];
                    if (!alien.IsAlive) continue;

                    // Sprite occupies alien.X to alien.X+2
                    if (laser.Y == alien.Y && laser.X >= alien.X && laser.X <= alien.X + 2)
                    {
                        alien.IsAlive = false;
                        score += alien.ScoreValue;
                        if (score > highScore) highScore = score;
                        playerLasers.RemoveAt(pl);
                        laserDestroyed = true;
                        break;
                    }
                }

                if (laserDestroyed) continue;

                // Player Lasers vs Bunkers
                for (int b = bunkers.Count - 1; b >= 0; b--)
                {
                    var cell = bunkers[b];
                    if (cell.Health > 0 && laser.X == cell.X && laser.Y == cell.Y)
                    {
                        cell.Health--;
                        playerLasers.RemoveAt(pl);
                        break;
                    }
                }
            }

            // 5. Alien Lasers vs Bunkers
            for (int al = alienLasers.Count - 1; al >= 0; al--)
            {
                Laser laser = alienLasers[al];
                for (int b = bunkers.Count - 1; b >= 0; b--)
                {
                    var cell = bunkers[b];
                    if (cell.Health > 0 && laser.X == cell.X && laser.Y == cell.Y)
                    {
                        cell.Health--;
                        alienLasers.RemoveAt(al);
                        break;
                    }
                }
            }

            bunkers.RemoveAll(b => b.Health <= 0);

            // 6. Alien Lasers vs Player
            if (playerInvulnerableFrames <= 0)
            {
                for (int al = alienLasers.Count - 1; al >= 0; al--)
                {
                    Laser laser = alienLasers[al];
                    if ((laser.Y == 21 || laser.Y == 22) && laser.X >= playerX - 2 && laser.X <= playerX + 2)
                    {
                        lives--;
                        alienLasers.RemoveAt(al);

                        if (lives <= 0)
                        {
                            currentState = GameState.GameOver;
                        }
                        else
                        {
                            playerInvulnerableFrames = 45; // ~1.5s blink immunity
                            playerX = ScreenWidth / 2;
                        }
                        break;
                    }
                }
            }

            // 7. Alien Fleet Movement
            int aliveCount = 0;
            foreach (var a in aliens) if (a.IsAlive) aliveCount++;

            if (aliveCount == 0)
            {
                wave++;
                ResetGame(fullReset: false);
                return;
            }

            // Speed scales up as fleet thins: delay drops from 15 frames down to 1
            int moveSpeedDelay = Math.Max(1, (int)(15 * ((double)aliveCount / aliens.Count)));
            alienMoveTimer++;

            if (alienMoveTimer >= moveSpeedDelay)
            {
                alienMoveTimer = 0;
                bool edgeHit = false;

                foreach (var alien in aliens)
                {
                    if (!alien.IsAlive) continue;
                    if (alienDirection == 1 && alien.X + 2 >= ScreenWidth - 2) { edgeHit = true; break; }
                    if (alienDirection == -1 && alien.X <= 2) { edgeHit = true; break; }
                }

                if (edgeHit)
                {
                    alienDirection = -alienDirection;
                    foreach (var alien in aliens)
                    {
                        if (!alien.IsAlive) continue;
                        alien.Y++;

                        // Aliens that descend into bunkers destroy them
                        for (int b = bunkers.Count - 1; b >= 0; b--)
                        {
                            var cell = bunkers[b];
                            if (cell.X >= alien.X && cell.X <= alien.X + 2 && cell.Y == alien.Y)
                                bunkers.RemoveAt(b);
                        }

                        if (alien.Y >= 21)
                            currentState = GameState.GameOver;
                    }
                }
                else
                {
                    foreach (var alien in aliens)
                    {
                        if (!alien.IsAlive) continue;
                        alien.X += alienDirection;
                    }
                }
            }

            // 8. Alien Random Firing
            alienShootTimer++;
            int alienFireIntervalFrames = Math.Max(20, 45 - wave * 3);
            if (alienShootTimer >= alienFireIntervalFrames)
            {
                alienShootTimer = 0;

                // Only the lowest alive alien per column can fire
                Dictionary<int, Alien> bottomAliensByColumn = new Dictionary<int, Alien>();
                foreach (var alien in aliens)
                {
                    if (!alien.IsAlive) continue;
                    if (!bottomAliensByColumn.ContainsKey(alien.ColGrid) || alien.Y > bottomAliensByColumn[alien.ColGrid].Y)
                        bottomAliensByColumn[alien.ColGrid] = alien;
                }

                if (bottomAliensByColumn.Count > 0)
                {
                    List<Alien> activeShooters = new List<Alien>(bottomAliensByColumn.Values);
                    Alien randomShooter = activeShooters[rand.Next(activeShooters.Count)];
                    alienLasers.Add(new Laser { X = randomShooter.X + 1, Y = randomShooter.Y + 1, MoveDirection = 1 });
                }
            }
        }
    }
}
