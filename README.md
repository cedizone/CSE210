# Tic-Tac-Toe

**A classic game for the console**

## What it is

Tic-tac-toe for two players in a terminal window, written in C#. It was an early project in my degree.

## The problem it solves

A small game is a good way to practice breaking a problem into parts: showing the board, taking a turn, and deciding when the game is over.

## How it works

1. The board is a list of nine squares, numbered 1 to 9.
2. The players take turns typing the number of a square.
3. The program places an x or an o and shows the board again.
4. A square that is taken, or anything that is not a number from 1 to 9, is refused, and the same player tries again.
5. After each turn it checks for a win or a full board, and it names the winner at the end.
6. Each step is its own small function, so `Main` reads almost like the rules of the game.

## What you need

- **Language:** C# with the .NET SDK (the project targets .NET 5)
- **Editor:** Visual Studio Code or Visual Studio
- **Computer:** Windows, Mac or Linux

## Build it yourself

1. Clone the repository and open the `tictactoe` folder.
2. If you have a newer .NET version, change `net5.0` in `tictactoe.csproj` to match it.
3. Run `dotnet run`.
4. To go further, let the players start a new game without restarting the program.

---

More of my work: [ebenezermensah.com](https://ebenezermensah.com/projects/)
