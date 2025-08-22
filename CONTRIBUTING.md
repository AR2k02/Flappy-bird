# Contributing to Flappy Bird Unity Game

Thank you for your interest in contributing to the Flappy Bird Unity Game! This document provides guidelines and information for contributors.

## 🤝 How to Contribute

### Reporting Bugs
- Use the GitHub issue tracker
- Provide detailed steps to reproduce the bug
- Include Unity version and platform information
- Attach screenshots or videos if applicable

### Suggesting Features
- Open a new issue with the "enhancement" label
- Describe the feature and its benefits
- Provide mockups or examples if possible

### Code Contributions
1. Fork the repository
2. Create a feature branch (`git checkout -b feature/YourFeature`)
3. Make your changes
4. Test thoroughly
5. Commit with clear messages (`git commit -m 'Add feature: description'`)
6. Push to your branch (`git push origin feature/YourFeature`)
7. Open a Pull Request

## 📋 Development Guidelines

### Code Style
- Follow C# coding conventions
- Use meaningful variable and function names
- Add comments for complex logic
- Keep functions focused and concise

### Unity Best Practices
- Use SerializeField for inspector variables
- Implement proper component separation
- Follow Unity's naming conventions
- Use events for loose coupling

### Script Organization
- Keep scripts in appropriate folders
- Use namespaces if adding many scripts
- Follow the existing project structure
- Document public methods and properties

## 🧪 Testing

### Before Submitting
- Test in Unity Editor
- Verify on different screen resolutions
- Check for performance issues
- Ensure no console errors

### Testing Checklist
- [ ] Game starts correctly
- [ ] Bird movement works as expected
- [ ] Obstacles spawn properly
- [ ] Collision detection works
- [ ] Score system functions
- [ ] UI elements display correctly
- [ ] Game restart works

## 📁 Project Structure

Maintain the existing folder structure:
```
Assets/
├── Scripts/           # C# scripts
├── Scenes/            # Unity scenes
├── Prefabs/           # Game object prefabs
├── Animations/        # Animation files
├── Textures/          # Image assets
└── TextMesh Pro/      # UI text assets
```

## 🚫 What Not to Commit

- Build files and executables
- Unity Library folder
- Temporary files
- Personal IDE settings
- Large binary assets (use Git LFS if needed)

## 📝 Pull Request Process

1. **Title**: Use clear, descriptive titles
2. **Description**: Explain what and why, not how
3. **Testing**: Describe how you tested your changes
4. **Screenshots**: Include before/after images if UI changes
5. **Related Issues**: Link to relevant issues

## 🏷️ Issue Labels

- `bug`: Something isn't working
- `enhancement`: New feature or request
- `documentation`: Documentation improvements
- `good first issue`: Good for newcomers
- `help wanted`: Extra attention needed

## 📞 Getting Help

- Check existing issues and discussions
- Ask questions in issue comments
- Review Unity documentation
- Join Unity community forums

## 📜 Code of Conduct

- Be respectful and inclusive
- Focus on constructive feedback
- Help others learn and grow
- Follow Unity's community guidelines

## 🎯 Contribution Ideas

### Beginner Friendly
- Fix typos in documentation
- Improve code comments
- Add more game features
- Enhance UI elements

### Intermediate
- Implement sound effects
- Add particle effects
- Create new obstacle types
- Implement power-ups

### Advanced
- Add multiplayer support
- Create level editor
- Implement save system
- Add achievements

## 🙏 Recognition

Contributors will be recognized in:
- README.md contributors section
- Release notes
- Project documentation

Thank you for contributing to making this game better! 🐦✨
