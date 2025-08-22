# 🐦 Flappy Bird - Unity Game

A classic Flappy Bird game built with Unity, featuring smooth gameplay, obstacle spawning, and a scoring system.

![Unity Version](https://img.shields.io/badge/Unity-2022.3%2B-blue)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Mac%20%7C%20Linux-lightgrey)
![License](https://img.shields.io/badge/License-MIT-green)

## 🎮 Game Overview

Flappy Bird is a simple yet addictive game where players control a bird, making it flap through pipes by clicking or tapping. The goal is to navigate through as many obstacles as possible without hitting them.

### Features
- **Simple Controls**: Click or tap to make the bird flap
- **Dynamic Obstacle Generation**: Randomly spawned pipes with varying heights
- **Score System**: Track your current score and best score
- **Smooth Physics**: Realistic bird movement with rotation based on velocity
- **Clean UI**: Intuitive menu system with start/restart functionality

## 🚀 Getting Started

### Prerequisites
- **Unity 2022.3 LTS** or newer
- Basic knowledge of Unity Editor

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/flappy-bird-unity.git
   cd flappy-bird-unity
   ```

2. **Open in Unity**
   - Launch Unity Hub
   - Click "Open" and select the project folder
   - Wait for Unity to import all assets

3. **Run the Game**
   - Open the `Assets/Scenes/GameScene.unity` scene
   - Click the Play button in Unity Editor
   - Or build and run the project

## 🎯 How to Play

1. **Start the Game**: Click the "Start" button in the main menu
2. **Control the Bird**: Click or tap to make the bird flap upward
3. **Navigate Obstacles**: Avoid hitting the pipes by timing your flaps
4. **Score Points**: Pass through pipes to earn points
5. **Game Over**: When you hit an obstacle, the game ends and shows your score

## 🏗️ Project Structure

```
Assets/
├── Scripts/           # C# game logic scripts
│   ├── PlayerController.cs      # Bird movement and collision handling
│   ├── UserInterfaceHandler.cs  # UI management and game flow
│   ├── ObstacleSpawner.cs      # Pipe spawning system
│   └── ObstacleHandler.cs      # Pipe movement and cleanup
├── Scenes/            # Unity scenes
│   └── GameScene.unity         # Main game scene
├── Prefabs/           # Reusable game objects
│   └── Obstacle.prefab        # Pipe obstacle prefab
├── Animations/        # Bird animation controller
├── Textures/          # Game art assets
└── TextMesh Pro/      # UI text rendering
```

## 🔧 Scripts Overview

### PlayerController.cs
- Handles bird physics and jumping mechanics
- Manages collision detection with obstacles
- Tracks player score
- Controls player activation/deactivation

### UserInterfaceHandler.cs
- Manages UI elements (score display, menu)
- Handles game start/restart logic
- Tracks best score
- Controls player positioning

### ObstacleSpawner.cs
- Generates pipes at random intervals
- Spawns obstacles only when player is alive
- Configurable spawn frequency and height range

### ObstacleHandler.cs
- Moves pipes from right to left
- Automatically destroys pipes when off-screen
- Configurable movement speed

## 🎨 Customization

### Adjusting Game Difficulty
- **Jump Force**: Modify `_jumpForce` in `PlayerController.cs`
- **Spawn Frequency**: Change `_spawnFrequency` in `ObstacleSpawner.cs`
- **Obstacle Speed**: Adjust `_moveSpeed` in `ObstacleHandler.cs`
- **Obstacle Heights**: Modify `_yoffsetMin` and `_yoffsetMax` in `ObstacleSpawner.cs`

### Visual Customization
- Replace sprites in the `Textures/` folder
- Modify animations in the `Animations/` folder
- Adjust UI elements in the scene

## 🏗️ Building the Project

### For Windows
1. Go to `File > Build Settings`
2. Select `PC, Mac & Linux Standalone`
3. Choose `Windows` as target platform
4. Click `Build` and select output directory

### For WebGL
1. Go to `File > Build Settings`
2. Select `WebGL`
3. Click `Build` and select output directory
4. Host the built files on a web server

## 🐛 Troubleshooting

### Common Issues
- **Scripts not compiling**: Ensure Unity version compatibility
- **Physics not working**: Check that Rigidbody2D components are attached
- **UI not displaying**: Verify TextMesh Pro is properly imported
- **Build errors**: Ensure all required packages are installed

### Performance Tips
- Keep obstacle spawn frequency reasonable (3-5 seconds)
- Limit maximum number of active obstacles
- Use object pooling for better performance in extended gameplay

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

### How to Contribute
1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Inspired by the original Flappy Bird game
- Built with Unity game engine
- Uses TextMesh Pro for UI text rendering
- 2D physics system for realistic gameplay

## 📞 Support

If you have any questions or need help:
- Open an issue on GitHub
- Check the Unity documentation
- Review the script comments for implementation details

---

**Happy Flapping! 🐦✨**
