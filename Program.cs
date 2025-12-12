
// Elmo
// Date: 12/12/2025
// Final project 
// Description: Nokia game snake game style . Snake moves around in a box area like and eats apples to get bigger 
//if the snake hits a wall or itself game is over.

using System;
using System.Collections.Generic;
using System.Diagnostics;

Console.CursorVisible = false;
Console.SetWindowSize(32, 18);
Console.SetBufferSize(32, 18);

int width = 30;
int height = 15;
int score = 0;

// snake is represented as list of x y positions
List<(int x, int y)> snake = new List<(int x, int y)>();
snake.Add((width / 2, height / 2));
snake.Add((width / 2 - 1, height / 2));
snake.Add((width / 2 - 2, height / 2));

// direction variables 1=right, -1=left for x; 1=down, -1=up for y
int dirX = 1;
int dirY = 0;
bool gameOver = false;
Random rand = new Random();

// apple position
int appleX = rand.Next(1, width-1);
int appleY = rand.Next(1, height-1);

RunTests();

while(gameOver == false)
{
    // check for keyboard input
    if(Console.KeyAvailable)
    {
        ConsoleKey key = Console.ReadKey(true).Key;
        // prevent snake from reversing into itself
        if(key == ConsoleKey.UpArrow && dirY != 1) 
        { 
            dirX = 0; 
            dirY = -1; 
        }
        else if(key == ConsoleKey.DownArrow && dirY != -1) 
        { 
            dirX = 0; 
            dirY = 1; 
        }
        else if(key == ConsoleKey.LeftArrow && dirX != 1) 
        { 
            dirX = -1; 
            dirY = 0; 
        }
        else if(key == ConsoleKey.RightArrow && dirX != -1) 
        { 
            dirX = 1; 
            dirY = 0; 
        }
    }
    
    // calculate new head position based on current direction
    int headX = snake[0].x;
    int headY = snake[0].y;
    int newHeadX = headX + dirX;
    int newHeadY = headY + dirY;
    
    // check collision with walls
    if(CheckWallCollision(newHeadX, newHeadY, width, height))
    {
        gameOver = true;
    }
    
    // Check collision with snake body
    for(int i=0; i<snake.Count; i++)
    {
        if(snake[i].x == newHeadX && snake[i].y == newHeadY)
        {
            gameOver = true;
        }
    }
    

    if(gameOver == false)
    {
        snake.Insert(0, (newHeadX, newHeadY));
        
        // Check if snake ate the apple
        if(newHeadX == appleX && newHeadY == appleY)
        {
            score = score + 1;
            
            // Find new apple position that doesnt overlap with snake
            bool foundSpot = false;
            while(foundSpot == false)
            {
                appleX = rand.Next(1, width-1);
                appleY = rand.Next(1, height-1);
                foundSpot = true;
                for(int i=0; i<snake.Count; i++)
                {
                    if(snake[i].x == appleX && snake[i].y == appleY)
                    {
                        foundSpot = false;
                    }
                }
            }
        }
        else
        {
            // Remove tail if no apple was eaten
            snake.RemoveAt(snake.Count - 1);
        }
        
        Console.SetCursorPosition(0, 0);
        for(int y=0; y<height; y++)
        {
            for(int x=0; x<width; x++)
            {
                // Draw walls
                if(y == 0 || y == height-1 || x == 0 || x == width-1)
                {
                    Console.Write("#");
                }
                // Draw apple
                else if(x == appleX && y == appleY)
                {
                    Console.Write("@");
                }
                else
                {
                    // Draw snake body
                    bool partOfSnake = false;
                    for(int i=0; i<snake.Count; i++)
                    {
                        if(snake[i].x == x && snake[i].y == y)
                        {
                            Console.Write("o");
                            partOfSnake = true;
                        }
                    }
                    if(partOfSnake == false)
                    {
                        Console.Write(" ");
                    }
                }
            }
            Console.WriteLine();
        }
        Console.WriteLine("Score " + score);
        
        DateTime start = DateTime.Now;
        while((DateTime.Now - start).TotalMilliseconds < 100)
        {
        }
    }
}

Console.SetCursorPosition(10, height/2);
Console.WriteLine("Game over");
Console.SetCursorPosition(10, height/2 + 1);
Console.WriteLine("your Score: " + score);
Console.ReadKey();

bool CheckWallCollision(int x, int y, int boardWidth, int boardHeight)
{
    if(x <= 0 || x >= boardWidth-1 || y <= 0 || y >= boardHeight-1)
    {
        return true;
    }
    return false;
}

bool IsValidPosition(int x, int y, int boardWidth, int boardHeight)
{
    if(x > 0 && x < boardWidth-1 && y > 0 && y < boardHeight-1)
    {
        return true;
    }
    return false;
}

// Method: RunTests
void RunTests()
{
    Debug.Assert(CheckWallCollision(0, 5, 30, 15) == true);
    Debug.Assert(CheckWallCollision(29, 5, 30, 15) == true);
    Debug.Assert(CheckWallCollision(15, 0, 30, 15) == true);
    Debug.Assert(CheckWallCollision(15, 14, 30, 15) == true);

    Debug.Assert(CheckWallCollision(15, 7, 30, 15) == false);
    Debug.Assert(CheckWallCollision(1, 1, 30, 15) == false);

    Debug.Assert(IsValidPosition(15, 7, 30, 15) == true);
    Debug.Assert(IsValidPosition(1, 1, 30, 15) == true);

    Debug.Assert(IsValidPosition(0, 5, 30, 15) == false);
    Debug.Assert(IsValidPosition(29, 5, 30, 15) == false);
    Debug.Assert(IsValidPosition(15, 0, 30, 15) == false);

    Console.WriteLine("All tests passed");

    DateTime start = DateTime.Now;
    while ((DateTime.Now - start).TotalMilliseconds < 1000)
    {
    }

    Console.Clear();
}

