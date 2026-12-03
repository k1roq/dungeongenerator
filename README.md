# dungeongenerator
A console-based procedural dungeon generator written in C#. Generates random rooms, connects them with corridors, places objects, and validates dungeon connectivity using BFS.
# Procedural Dungeon Generator

A procedural dungeon generation project written in C#.

## Features

- Random rectangular room generation
- Room overlap detection
- Automatic corridor generation
- 2D array-based dungeon representation
- Random object placement (chests, barrels, torches, remains)
- BFS-based pathfinding and connectivity validation
- Detection and relocation of objects blocking paths

## Technologies

- C#
- .NET
- 2D Arrays
- Lists and Queues
- Random Number Generation
- Breadth-First Search (BFS)

## Project Overview

The generator creates a dungeon consisting of randomly positioned rooms connected by corridors. Objects are placed inside rooms, and a BFS algorithm checks whether the generated dungeon remains connected.

If objects block the path between rooms, the program attempts to relocate them.

## Project Status

Work in progress.

This project is part of my C# learning journey, with a focus on procedural generation, algorithms, and problem-solving.
