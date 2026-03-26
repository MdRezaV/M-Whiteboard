# M-Whiteboard

A simple yet powerful whiteboard application designed for digital pen input. Built with C# and WPF. Draw freehand, insert shapes, adjust stroke smoothness and size, and manage your canvas with keyboard shortcuts.

---

## Screenshots

![Screenshot 1](Screenshots/1.jpg)

![Screenshot 2](Screenshots/2.jpg)

---

## Features

- **Freehand drawing** with adjustable smoothness and stroke size.
- **Shape tools**:
  - Circle
  - Sine wave
  - Rectangle
  - Line
- **Stroke management**:
  - Copy / paste strokes
  - Undo / redo
  - Delete last added item
- **Canvas options**:
  - Toggle line grid
  - Toggle dark/light theme
- **Export**: Print the canvas directly.
- **Keyboard shortcuts** for all actions (see table below).

---

## Keyboard Shortcuts

| Shortcut         | Action                 |
|------------------|------------------------|
| `Ctrl` + `Q`     | Circle                 |
| `Ctrl` + `W`     | Sine Wave              |
| `Ctrl` + `E`     | Rectangle              |
| `Ctrl`           | Line                   |
| `Ctrl` + `C`     | Copy Stroke            |
| `Ctrl` + `V`     | Paste Stroke           |
| `Ctrl` + `Z`     | Undo                   |
| `Ctrl` + `Y`     | Redo                   |
| `Ctrl` + `P`     | Print                  |
| `Ctrl` + `O`     | Toggle Lines (grid)    |
| `Ctrl` + `I`     | Toggle Theme           |
| `Ctrl` + `G`     | Delete last added item |

---

## How to Use

1. **Draw**: Click and drag with the mouse or digital pen to draw freehand.
2. **Adjust stroke**: Use the top‑left controls to change stroke smoothness and size – hover over the slider and scroll with the mouse wheel.
3. **Shapes**: Hold the corresponding shortcut while dragging to create a shape (e.g., hold `Ctrl`+`Q` and drag to draw a circle).
4. **Undo/Redo**: Press `Ctrl+Z` to undo, `Ctrl+Y` to redo.
5. **Manage strokes**: Copy any stroke with `Ctrl+C` and paste it with `Ctrl+V`.
6. **Toggle grid/theme**: Use `Ctrl+O` to show/hide the line grid, and `Ctrl+I` to switch between light and dark mode.

---

## Getting Started

### Prerequisites
- Windows operating system
- [.NET Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet) (version 6.0 or later)

### Running the Application

**From source**:

1. Clone this repository:
   ```bash
   git clone https://github.com/MdRezaV/M-Whiteboard.git
   ```
2. Navigate to the project directory:
   ```bash
   cd M-Whiteboard
   ```
3. Build and run the application using the .NET CLI:
   ```bash
   dotnet run
   ```

**Pre‑built executable**: Download the latest release from the [Releases](https://github.com/MdRezaV/M-Whiteboard/releases) page and run it.

---

## Contributing

Contributions are welcome. If you have ideas for new features or find bugs, please open an issue or submit a pull request.

---

## License

This project is licensed under the MIT License – see the [LICENSE](LICENSE) file for details.
