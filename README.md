# 🎮 CSharp Arcade

A collection of classic console games built with **C#** and **.NET 8**.

The program starts from a central arcade menu where players can select a game, replay it, or return to the main menu.

## 🕹️ Included Games

### Tic-Tac-Toe

A two-player Tic-Tac-Toe game played on a 3×3 board.

* Two-player local gameplay
* Turn-based input
* Win and draw detection
* Replay option

### Hangman

Guess the hidden word before running out of attempts.

* Random word selection
* Letter validation
* Used-letter tracking
* Remaining-attempt display
* ASCII hangman graphics

### Blackjack

A console version of the classic Blackjack card game.

* Player and dealer hands
* Hit and stand actions
* Automatic dealer turns
* Ace value adjustment
* Win, loss, tie, and Blackjack detection

### Tetris

A console-based implementation of Tetris.

* Falling tetromino blocks
* Block movement and rotation
* Line-clearing system
* Score tracking
* Keyboard controls
* Game-over detection

## ✨ Features

* Central arcade-style game menu
* Four games in one console application
* Colored console interface
* ASCII-based visual design
* Input validation
* Replay menu after each game
* Organized object-oriented project structure
* Shared console utility functions

## 🛠️ Built With

* C#
* .NET 8
* Console Application
* Object-Oriented Programming

## 📁 Project Structure

```text
CSharp-Arcade/
├── Games/
│   ├── BlackjackGame.cs
│   ├── HangmanGame.cs
│   ├── TetrisGame.cs
│   └── TicTacToeGame.cs
├── Helpers/
│   └── ConsoleHelper.cs
├── Models/
│   ├── Card.cs
│   └── Deck.cs
├── Program.cs
├── CSharp-Arcade.csproj
├── LICENSE
└── README.md
```

## 🚀 Getting Started

### Requirements

Install the **.NET 8 SDK** before running the project.

Check whether .NET is installed:

```bash
dotnet --version
```

### Clone the Repository

```bash
git clone https://github.com/eun346/CSharp-Arcade.git
cd CSharp-Arcade
```

### Run the Application

```bash
dotnet run
```

## 🎯 Main Menu

After launching the program, choose a game by entering its menu number:

```text
1. Tic-Tac-Toe
2. Hangman
3. Blackjack
4. Tetris
5. Exit
```

After finishing a game, you can replay the same game or return to the main menu.

## 🎮 Controls

### Tic-Tac-Toe

Enter the number of the board position where you want to place your mark.

### Hangman

Enter one letter at a time to guess the hidden word.

### Blackjack

Follow the displayed options to hit or stand.

### Tetris

Use the keyboard controls displayed inside the game to move, rotate, and drop blocks.

For the best experience, run the project in a terminal that supports ANSI colors and standard keyboard input.

## 📚 What I Practiced

This project was created to practice:

* C# syntax and program flow
* Classes and objects
* Methods and constructors
* Lists and arrays
* Loops and conditional statements
* User-input validation
* Console UI design
* Separating code into games, helpers, and models
* Building multiple features under one main application

## 🔮 Possible Future Improvements

* High-score saving
* Difficulty settings
* Computer opponent for Tic-Tac-Toe
* More Hangman word categories
* Blackjack betting system
* Tetris level progression
* Sound effects
* Additional console games
