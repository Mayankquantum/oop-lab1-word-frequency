# OOP Laboratory Work — Word Frequency Counter

A C# command-line application that reads `.txt` files from a directory, counts word frequencies using OOP principles, and prints the results.

**Author:** Mayank Dwivedi
**University:** Vilnius University Šiauliai Academy
**Course:** Object-Oriented Programming
**Semester:** 2

---

## Repository structure

```
.
├── Version1/                 # Basic word counting
│   └── WordFrequencyCounter/
│       ├── FileReader.cs
│       ├── TextProcessor.cs
│       ├── WordCounter.cs
│       ├── Program.cs
│       └── WordFrequencyCounter.csproj
├── Version2/                 # Adds N/M trimming for stem-grouping
│   └── WordFrequencyCounter/
│       ├── FileReader.cs
│       ├── TextProcessor.cs
│       ├── TrimmingTextProcessor.cs   # New: extends TextProcessor
│       ├── WordCounter.cs
│       ├── Program.cs
│       └── WordFrequencyCounter.csproj
├── TestFiles/                # Four .txt input files, each >1 MB
└── Report/                   # Testing report PDF
```

## OOP design

Three responsibility classes plus the `Program` entry point:

| Class | Responsibility |
|---|---|
| `FileReader` | Locate `.txt` files in a directory; read their contents. |
| `TextProcessor` | Split text into lowercase tokens, strip punctuation. |
| `WordCounter` | Maintain `Dictionary<string,int>` and report results. |
| `TrimmingTextProcessor` (V2 only) | Extends `TextProcessor`; trims trailing `M` chars off words longer than `N`. |

V2 demonstrates **inheritance** and the **open/closed principle** — V1 logic is reused unchanged, and new behaviour is added through overriding.

## Build instructions

You will need the .NET 8 SDK (or any newer release that still supports `net8.0`).

```bash
cd Version1/WordFrequencyCounter
dotnet build -c Debug

cd ../../Version2/WordFrequencyCounter
dotnet build -c Debug
```

The compiled binaries land in `bin/Debug/net8.0/`.

## Run instructions

### Version 1
```bash
dotnet run --project Version1/WordFrequencyCounter -- ../TestFiles
dotnet run --project Version1/WordFrequencyCounter -- ../TestFiles --top 50
```

### Version 2
```bash
dotnet run --project Version2/WordFrequencyCounter -- ../TestFiles
dotnet run --project Version2/WordFrequencyCounter -- ../TestFiles --n 5 --m 2 --top 30
dotnet run --project Version2/WordFrequencyCounter -- ../TestFiles --n 6 --m 3
```

### Arguments
| Flag | Default | Meaning |
|---|---|---|
| `<directory>` | required | Folder containing `.txt` files |
| `--top T` | 30 | Print the top T most frequent words |
| `--n N` (V2) | 5 | Trim words longer than N characters |
| `--m M` (V2) | 2 | Number of trailing characters to remove |

## License

Coursework — for academic submission only.
