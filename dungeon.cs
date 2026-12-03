using System;
using System.Collections.Generic;

char[,] dungeon = new char[30, 50];
Random random = new Random();
List<Room> rooms = new List<Room>();


for (int row = 0; row < dungeon.GetLength(0); row++)
{
    for (int col = 0; col < dungeon.GetLength(1); col++)
    {
        dungeon[row, col] = '#';
    }
}


for (int i = 0; i < 5; i++)
{
    GenerateRooms(dungeon, random, rooms);
}


foreach (Room room in rooms)
{
    for (int i = room.Y; i < room.Y + room.Height; i++)
    {
        for (int j = room.X; j < room.X + room.Width; j++)
        {
            dungeon[i, j] = '.';
        }
    }
}

for (int i = 0; i < rooms.Count - 1; i++)
{
    GenerateWay(dungeon, rooms[i], rooms[i + 1]);
}

GenerateObjects(dungeon, rooms, random);

if (rooms.Count >= 2)
{
    bool[,] visited;

    bool result = IsPathValid(dungeon, rooms[0], rooms[rooms.Count - 1], out visited);

    if (!result)
    {
        List<(int x, int y)> blockingObjects = FindBlockingObject(dungeon, visited, rooms);

        MoveObject(dungeon, random, blockingObjects, rooms);

        result = IsPathValid(dungeon, rooms[0], rooms[rooms.Count - 1], out visited);
    }

    if (!result)
    {
        Console.WriteLine("Warning: Path is still blocked.");
    }
}

for (int row = 0; row < dungeon.GetLength(0); row++)
{
    for (int col = 0; col < dungeon.GetLength(1); col++)
    {
        Console.Write(dungeon[row, col]);
    }

    Console.WriteLine();
}

Room GenerateRooms(char[,] dungeon, Random random, List<Room> rooms)
{
    bool overlaps = false;
    Room room = null;

    for (int i = 0; i < 10; i++)
    {
        overlaps = false;

        int roomwidth = random.Next(7, 15);
        int roomheight = random.Next(5, 10);

        int x = random.Next(1, dungeon.GetLength(1) - roomwidth);
        int y = random.Next(1, dungeon.GetLength(0) - roomheight);

        Room candidateroom = new Room(x, y, roomwidth, roomheight);

        foreach (Room existingrooms in rooms)
        {
            if ((candidateroom.X + candidateroom.Width >= existingrooms.X && existingrooms.X + existingrooms.Width >= candidateroom.X) && (candidateroom.Y + candidateroom.Height >= existingrooms.Y && existingrooms.Y + existingrooms.Height >= candidateroom.Y))
            {
                overlaps = true;
                break;
            }
        }

        if (!overlaps)
        {
            room = candidateroom;
            rooms.Add(room);
            break;
        }
    }

    return room;
}

void GenerateWay(char[,] dungeon, Room room1, Room room2)
{
    int centerX1 = room1.X + room1.Width / 2;
    int centerX2 = room2.X + room2.Width / 2;

    int centerY1 = room1.Y + room1.Height / 2;
    int centerY2 = room2.Y + room2.Height / 2;

    int directionX = centerX1 < centerX2 ? 1 : -1;
    int directionY = centerY1 < centerY2 ? 1 : -1;

  
    for (int i = centerX1; i != centerX2; i += directionX)
    {
        if (dungeon[centerY1, i] == '#')
        {
            dungeon[centerY1, i] = '-';
        }
    }
    for (int i = centerY1; i != centerY2; i += directionY)
    {
        if (dungeon[i, centerX2] == '#')
        {
            dungeon[i, centerX2] = '-';
        }
    }
}

bool IsPathValid(char[,] dungeon, Room start, Room end, out bool[,] visited)
{
    visited = new bool[dungeon.GetLength(0), dungeon.GetLength(1)];

    Queue<(int x, int y)> queue = new Queue<(int x, int y)>();

    int centerX1 = start.X + start.Width / 2;
    int centerY1 = start.Y + start.Height / 2;

    int endX = end.X + end.Width / 2;
    int endY = end.Y + end.Height / 2;

    var current = (x: centerX1, y: centerY1);

    int[] dx = { 1, -1, 0, 0 };
    int[] dy = { 0, 0, 1, -1 };

    queue.Enqueue(current);
    visited[centerY1, centerX1] = true;

    if (centerX1 == endX && centerY1 == endY)
    {
        return true;
    }

    while (queue.Count != 0)
    {
        current = queue.Dequeue();

        for (int i = 0; i < 4; i++)
        {
            int nextX = current.x + dx[i];
            int nextY = current.y + dy[i];

            if (nextX <= dungeon.GetLength(1) - 1 && nextY <= dungeon.GetLength(0) - 1 && nextX >= 0 && nextY >= 0)
            {
                if (dungeon[nextY, nextX] != '#' && dungeon[nextY, nextX] != 'C' && dungeon[nextY, nextX] != 'B')
                {
                    if (!visited[nextY, nextX])
                    {
                        var next = (nextX, nextY);

                        visited[nextY, nextX] = true;
                        queue.Enqueue(next);

                        if (nextX == endX && nextY == endY)
                        {
                            return true;
                        }
                    }
                }
            }
        }
    }

    return false;
}

void GenerateObjects(char[,] dungeon, List<Room> rooms, Random random)
{
    List<char> objects = new List<char> { 'C', 'B', 'T', 'X' };

    foreach (Room room in rooms)
    {
        foreach (char obj in objects)
        {
            int count = random.Next(0, 3);

            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    int randomx = random.Next(room.X, room.X + room.Width);

                    int randomy = random.Next(room.Y,room.Y + room.Height);

                    if (dungeon[randomy, randomx] == '.')
                    {
                        dungeon[randomy, randomx] = obj;
                        break;
                    }
                }
            }
        }
    }
}

List<(int x, int y)> FindBlockingObject(char[,] dungeon, bool[,] visited, List<Room> rooms)
{
    List<(int x, int y)> blockingObjects = new List<(int x, int y)>();

    int[] dx = { 1, -1, 0, 0 };
    int[] dy = { 0, 0, 1, -1 };

    for (int row = 0; row < visited.GetLength(0); row++)
    {
        for (int col = 0; col < visited.GetLength(1); col++)
        {
            if (visited[row, col])
            {
                for (int i = 0; i < 4; i++)
                {
                    int nx = col + dx[i];
                    int ny = row + dy[i];

                    if (nx < dungeon.GetLength(1) && ny < dungeon.GetLength(0) && nx >= 0 && ny >= 0
                    )
                    {
                        if (dungeon[ny, nx] == 'C' || dungeon[ny, nx] == 'B'
                        )
                        {
                            if (!blockingObjects.Contains((nx, ny)))
                            {
                                blockingObjects.Add((nx, ny));
                            }
                        }
                    }
                }
            }
        }
    }

    return blockingObjects;
}

void MoveObject(char[,] dungeon, Random random, List<(int x, int y)> blockingObjects, List<Room> rooms)
{
    bool valid = false;

    foreach (var obj in blockingObjects)
    {
        valid = false;

        foreach (Room room in rooms)
        {
            if (obj.x >= room.X && obj.x < room.X + room.Width && obj.y >= room.Y && obj.y < room.Y + room.Height)
            {
                char block = dungeon[obj.y, obj.x];
                dungeon[obj.y, obj.x] = '.';

                for (int i = 0; i < 20; i++)
                {
                    int x = random.Next(room.X, room.X + room.Width);

                    int y = random.Next(room.Y, room.Y + room.Height);

                    if (dungeon[y, x] == '.')
                    {
                        dungeon[y, x] = block;
                        valid = true;
                        break;
                    }
                }

                break;
            }
        }

        if (!valid)
        {
            continue;
        }
    }
}


public class Room
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public Room(int x, int y, int roomwidth, int roomheight)
    {
        X = x;
        Y = y;
        Width = roomwidth;
        Height = roomheight;
    }
}

