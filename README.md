RenderWareFile is a library for reading, editing, and writing RenderWare binary files. It supports sections such as worlds, atomics, clumps, geometry, materials, and texture dictionaries, as well as native data (GameCube and PlayStation 2) and common plugins.

### Corpus tester

Run the corpus tester with a single file or a directory. Directories are searched recursively, every file is tested.

```powershell
dotnet run --project RenderWareCorpusTester\RenderWareCorpusTester.csproj -- "path\to\corpus" --log "renderware-report.txt"
```

Omit `--log` to create a timestamped report in the current directory.

The report lists files with load or rewrite failures, including exception details, and files whose rewritten bytes differ, including the first differing byte offset. The summary distinguishes loaded files, successful rewrites, byte-identical rewrites, and failures. Nested generic sections may be present and are not considered by metrics.