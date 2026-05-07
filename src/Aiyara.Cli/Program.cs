// Aiyara CLI entry point.
// Full argument parsing wired in Feature 001 (Ollama core).
// CommandResultFormatter.WriteToConsole(result, useJson: args.Contains("--json"))
// is the pattern every subcommand uses to render output.
using Aiyara.Cli.Output;

bool useJson = args.Contains("--json");
_ = useJson; // consumed by subcommand dispatch (pending Feature 001)

Console.WriteLine("Aiyara — AI developer assistant");
Console.WriteLine("Run `aiyara db --help` for database subcommands.");
return 0;