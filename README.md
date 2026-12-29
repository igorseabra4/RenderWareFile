RenderWareFile is a library for working with RenderWare binary files.

### Corpus tester

Run the corpus tester with a single file or a directory. Directories are searched recursively, every file is tested.

```powershell
dotnet run --project RenderWareCorpusTester\RenderWareCorpusTester.csproj -- "D:\Projects\RenderWareDump\gc\bfbb" --log "D:\Projects\renderware-report.txt"
```

Omit `--log` to create a timestamped report in the current directory.

The report lists files with load or rewrite failures, including exception details, and files whose rewritten bytes differ, including the first differing byte offset. The summary distinguishes loaded files, successful rewrites, byte-identical rewrites, and failures. Nested generic sections may be present and are not considered by metrics.