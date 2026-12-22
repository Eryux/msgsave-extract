using System.CommandLine;
using System.Text;

namespace gpsave
{
    public static class InteractiveShell
    {
        public static void Run(RootCommand rootCmd, Option<bool> noColorOption, bool baseNoColor)
        {
            ConsoleUI.Text("#secondary#Interactive mode. Type 'help' or '?' for commands, 'quit' or 'exit' to exit.\n");

            void OnCancelKeyPress(object sender, ConsoleCancelEventArgs e)
            {
                if (!ConsoleUI.DisableColor)
                {
                    Console.ResetColor();
                }
            }

            Console.CancelKeyPress += OnCancelKeyPress;

            try
            {
                while (true)
                {
                    ConsoleUI.Text("> ", "");
                    string line = Console.ReadLine();

                    if (line == null)
                    {
                        break;
                    }

                    string trimmed = line.Trim();
                    if (trimmed.Length == 0)
                    {
                        continue;
                    }

                    if (trimmed.Equals("quit", StringComparison.OrdinalIgnoreCase)
                        || trimmed.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    if (trimmed.Equals("?", StringComparison.Ordinal)
                        || trimmed.Equals("help", StringComparison.OrdinalIgnoreCase))
                    {
                        rootCmd.Parse(["--help"]).Invoke();
                        ConsoleUI.Text("Interactive commands:");
                        ConsoleUI.Text("  help, ?       Show this help and available commands.");
                        ConsoleUI.Text("  quit, exit    Exit interactive mode (or press Ctrl+C).");
                        Console.Write("\n");
                        continue;
                    }

                    string[] cmdArgs = SplitArguments(trimmed);
                    if (cmdArgs.Length == 0)
                    {
                        continue;
                    }

                    try
                    {
                        ParseResult cmdResult = rootCmd.Parse(cmdArgs);
                        ConsoleUI.DisableColor = baseNoColor || cmdResult.GetValue(noColorOption);

                        cmdResult.Invoke();
                    }
                    catch (Exception ex)
                    {
                        ConsoleUI.Error($"Error: {ex.Message}");
                    }
                    finally
                    {
                        ConsoleUI.DisableColor = baseNoColor;
                    }

                    Console.Write("\n");
                }
            }
            finally
            {
                Console.CancelKeyPress -= OnCancelKeyPress;
            }
        }

        private static string[] SplitArguments(string input)
        {
            List<string> args = new List<string>();
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;
            char quoteChar = '\0';

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if (inQuotes)
                {
                    if (c == '\\' && i + 1 < input.Length && input[i + 1] == quoteChar)
                    {
                        current.Append(quoteChar);
                        i++;
                    }
                    else if (c == quoteChar)
                    {
                        inQuotes = false;
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
                else
                {
                    if (c == '"' || c == '\'')
                    {
                        inQuotes = true;
                        quoteChar = c;
                    }
                    else if (char.IsWhiteSpace(c))
                    {
                        if (current.Length > 0)
                        {
                            args.Add(current.ToString());
                            current.Clear();
                        }
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }

            if (current.Length > 0)
            {
                args.Add(current.ToString());
            }

            return args.ToArray();
        }
    }
}
