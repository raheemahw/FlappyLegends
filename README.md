# Flappy Legends 🎮

A side-scrolling arcade game developed using **C# and Windows Forms**, featuring animated characters, obstacle generation, collision detection, audio integration and persistent leaderboards.

## About the Project

Flappy Legends is a desktop arcade game inspired by classic side-scrolling games. Players can select their character, navigate through obstacles, avoid collisions and compete to achieve the highest score.

The application combines interactive gameplay mechanics, animated graphics, audio functionality and data persistence to create an engaging desktop gaming experience.

## Features

- **Character Selection** – Choose between three animated playable characters.
- **Interactive Gameplay** – Control character movement using gravity-based mechanics.
- **Obstacle Generation** – Navigate randomly generated obstacles.
- **Collision Detection** – Detect collisions between characters and obstacles.
- **Scoring System** – Earn points by successfully navigating obstacles.
- **Persistent Leaderboard** – Save and display the top five scores.
- **Audio Integration** – Background music and sound effects using NAudio.
- **Audio Controls** – Toggle background music and sound effects.
- **Settings Menu** – Access game settings and options.
- **Pause Functionality** – Pause gameplay when needed.
- **Parallax Scrolling** – Multiple background layers create a scrolling environment.
- **Window Resizing** – Adapt the game interface when the application window is resized.

## Screenshots

### Main Menu
![Main Menu](Screenshots/menu.webp)

### Gameplay
![Gameplay](Screenshots/gameplay.webp)

### Character Selection
![Character Selection](Screenshots/superhero.webp)

### Options Menu
![Options Menu](Screenshots/options.webp)

### Sound Settings
![Sound Settings](Screenshots/sound.webp)

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Core application and game logic |
| .NET Framework 4.7.2 | Application framework |
| Windows Forms | Desktop graphical user interface |
| NAudio | Audio playback and sound integration |
| XML Serialisation | Persistent storage of game data |
| LINQ | Data querying and collection operations |
| Visual Studio | Development environment |

## Technical Concepts Demonstrated

- Object-oriented programming (OOP)
- Classes, properties and methods
- Event-driven programming
- Timer-based game loops
- Gravity and movement mechanics
- Collision detection
- Random number generation
- Arrays and collections
- LINQ
- File handling and data persistence
- XML serialisation and deserialisation
- External library integration
- GUI development
- Sprite animation
- Parallax scrolling

## Project Structure

```text
FlappyLegends/
│
├── Screenshots/
│   ├── gameplay.webp
│   ├── menu.webp
│   ├── options.webp
│   ├── sound.webp
│   └── superhero.webp
│
├── packages/
│
├── programming project/
│   ├── Properties/
│   ├── Resources/
│   ├── MainGame.cs
│   ├── MainGame.Designer.cs
│   ├── MainGame.resx
│   ├── Program.cs
│   ├── FlappyLegends.csproj
│   ├── packages.config
│   ├── App.config
│   ├── crash.wav
│   ├── music.wav
│   └── obstacle.wav
│
├── .gitignore
├── Background.pdn
├── FlappyLegends.sln
└── README.md
```

## Running the Application

1. Clone the repository:

   ```bash
   git clone https://github.com/raheemahw/FlappyLegends.git
   ```

2. Open `FlappyLegends.sln` in Visual Studio.
3. Restore the NuGet packages if prompted.
4. Build the solution.
5. Run the application.

### Requirements

- Windows operating system
- Visual Studio
- .NET Framework 4.7.2
- NAudio dependency (restored through NuGet)

## Development Highlights

Developing Flappy Legends involved combining programming concepts to create an interactive desktop application.

The project involved implementing game mechanics, managing animated character sprites, handling collision detection, integrating audio playback and maintaining persistent game data.

It also provided practical experience in object-oriented programming, event-driven development, GUI design and integrating external libraries into a C# application.

## Author

**Developed by Raheemah**

