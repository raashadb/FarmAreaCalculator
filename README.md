# Farm Area Calculator

A C# console application that calculates the total area of multiple rectangular farm plots.

## Description

This program helps farmers calculate the combined area of their rectangular land plots. It takes the number of plots and their dimensions as input, then outputs the total area.

## How It Works

1. Enter the number of rectangular areas (1-100)
2. For each area, enter width and length separated by a space
3. The program validates all inputs and calculates the sum of all areas

## Input

- First line: Number of rectangular areas `K` (1 ≤ K ≤ 100)
- Next K lines: Width and length of each rectangle (1 ≤ value ≤ 100)

## Output

The total combined area of all rectangles.

## Usage

```bash
dotnet run
```

## Example

```
3
10 20
5 5
8 12
321
```

## Files

- `Program.cs` - Main application source code
