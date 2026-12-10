# Detection-of-the-contours-of-objects-in-the-picture

**Detection-of-the-contours-of-objects-in-the-picture** is a Windows desktop application built in C# (.NET Framework 4.8) designed to detect and extract object contours (edges) in digital images in real time using a brightness-based variation of the "Difference Edge Detection" algorithm.

---

## 🚀 Key Features

- **Real-Time Edge Detection:** 
- Compares brightness differences across four pairs of opposing neighboring pixels (horizontal, vertical, and both diagonals) with multi-threaded processing (`Parallel.For`) and debounced controls.
- **Broad Image Format Support:** 
- Load and save images in **JPEG (`.jpg`, `.jpeg`), PNG, BMP, GIF, and TIFF** formats with automatic conversion to 24-bit RGB while preserving EXIF orientation and DPI metadata.
- **Multiple Display Modes & Inversion:** 
- Switch instantly between **RGB Color**, **Black and White**, and **Grayscale** modes, or invert black and white edge colors with a single click.
- **Drag & Drop & Responsive UI:** 
- Drag and drop image files directly from Windows Explorer onto the source panel and resize the window with proportional dual-panel scaling.

---

## Getting Started

### Prerequisites

- Windows 7 / 8 / 10 / 11
- .NET Framework 4.8
- Microsoft Visual Studio 2022 or 2026 (to build from source)

### Installation

- Clone the repository: `git clone https://github.com/periczeljkosmederevo/Detection-of-the-contours-of-objects-in-the-picture.git`
- Open the `.sln` solution file in Visual Studio.
- Build and run the project (`F5` or `Ctrl + F5`).

---

## Usage

1. Click on the left image panel (or drag and drop an image file onto it) to load a source picture.
2. Adjust the lower and upper brightness difference limits (`0.00` – `1.00`) to fine-tune contour sensitivity in real time.
3. Choose the desired display mode (**RGB Color**, **Black and White**, or **Gray scale**) and optionally enable **Invert edge color**.
4. Click on the right image panel to save the processed contour image in your preferred format.

---

## License

- This project is licensed under the [CC0-1.0 license (Public Domain)](LICENSE.txt).
- To the extent possible under law, the author(s) have dedicated all copyright and related rights to this software to the public domain worldwide.
- Feel free to use, modify, and distribute the code without any restrictions.
- For more details, see the [LICENSE](LICENSE.txt) file or view the full legal text at [Creative Commons CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/).

---

## Support

For technical inquiries or administrative follow-ups, please contact:

- **Name:** Željko Perić
- **Email:** periczeljkosmederevo@yahoo.com

---