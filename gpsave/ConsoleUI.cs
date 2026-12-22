using System;
using System.Collections.Generic;
using System.Text;

namespace gpsave
{
    public sealed class ConsoleUI
    {
        private struct ConsoleTemplate()
        {
            public ConsoleColor textColor = ConsoleColor.White;

            public ConsoleColor secondaryColor = ConsoleColor.Gray;

            public ConsoleColor mutedColor = ConsoleColor.DarkGray;

            public ConsoleColor successColor = ConsoleColor.Green;

            public ConsoleColor dangerColor = ConsoleColor.Red;

            public ConsoleColor highlightColor = ConsoleColor.Yellow;
        }

        private static readonly ConsoleTemplate _template = new ConsoleTemplate();

        public static bool DisableColor { get; set; } = false;

        private ConsoleUI() { }

        public static void Text(string text, string endLine = "\n")
        {
            if (!DisableColor)
            {
                Console.ForegroundColor = _template.textColor;
            }
            WriteText(text, endLine);
        }

        public static void Error(string text, string endLine = "\n")
        {
            if (!DisableColor)
            {
                Console.ForegroundColor = _template.dangerColor;
            }
            WriteText(text, endLine);
        }


        private static void WriteText(string text, string endLine = "\n")
        {
            if (!string.IsNullOrEmpty(text))
            {
                int index = 0;

                while (index < text.Length)
                {
                    int start = text.IndexOf('#', index);
                    if (start == -1)
                    {
                        Console.Write(text.Substring(index));
                        break;
                    }

                    int end = text.IndexOf('#', start + 1);
                    if (end == -1)
                    {
                        Console.Write(text.Substring(index));
                        break;
                    }

                    string tag = text.Substring(start, end - start + 1);
                    ConsoleColor? color = tag switch
                    {
                        "#text#" => _template.textColor,
                        "#secondary#" => _template.secondaryColor,
                        "#muted#" => _template.mutedColor,
                        "#success#" => _template.successColor,
                        "#danger#" => _template.dangerColor,
                        "#highlight#" => _template.highlightColor,
                        _ => null
                    };

                    if (color.HasValue)
                    {
                        if (start > index)
                        {
                            Console.Write(text.Substring(index, start - index));
                        }

                        if (!DisableColor)
                        {
                            Console.ForegroundColor = color.Value;
                        }
                        index = end + 1;
                    }
                    else
                    {
                        Console.Write(text.Substring(index, start - index + 1));
                        index = start + 1;
                    }
                }
            }

            if (!string.IsNullOrEmpty(endLine))
            {
                Console.Write(endLine);
            }
        }
    }
}
