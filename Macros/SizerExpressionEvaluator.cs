using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WindowX.Engine;

namespace WindowX.Macros
{
    public sealed class SizerScriptException : Exception
    {
        public SizerScriptException(string message)
            : base(message)
        {
        }
    }

    public sealed class SizerEvalContext
    {
        // The window being resized; "win" and "client" dimensions read it.
        public IntPtr Window { get; set; }

        // The foreground window; it decides which monitor is the "active" one.
        public IntPtr ActiveWindow { get; set; }

        public bool CompensateDwmFrame { get; set; } = true;

        public Dictionary<string, double> Variables { get; } =
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
    }

    public static class SizerExpressionEvaluator
    {
        private const int MaxNesting = 64;
        private const int ActiveMonitor = 0;
        private const int PrimaryMonitor = -1;

        private static readonly WindowSizingEngine Engine = new WindowSizingEngine();

        internal delegate double Node(SizerEvalContext context);

        public static int Evaluate(string expr, SizerEvalContext ctx)
        {
            ArgumentNullException.ThrowIfNull(expr);
            ArgumentNullException.ThrowIfNull(ctx);
            return ToInt(Parse(expr)(ctx));
        }

        public static bool TryValidateSyntax(string expr, out string error)
        {
            try
            {
                Parse(expr ?? string.Empty);
                error = string.Empty;
                return true;
            }
            catch (SizerScriptException ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // True when there are no variables or dimensions, so the value is known without a window.
        internal static bool IsConstant(string expr) =>
            !new SizerTokenReader(expr).Contains(SizerTokenKind.Variable, SizerTokenKind.Name);

        internal static int ToInt(double value)
        {
            double rounded = Math.Round(value, MidpointRounding.AwayFromZero);
            if (!(rounded >= int.MinValue && rounded <= int.MaxValue))
            {
                throw new SizerScriptException("the result is out of range");
            }

            return (int)rounded;
        }

        internal static Node ReadExpression(SizerTokenReader reader) => ReadChain(reader, "+-", ReadFactor);

        private static Node Parse(string expr)
        {
            var reader = new SizerTokenReader(expr);
            Node node = ReadExpression(reader);
            if (reader.Current.Kind != SizerTokenKind.End)
            {
                throw reader.Unexpected("an operator");
            }

            return node;
        }

        private static Node ReadFactor(SizerTokenReader reader) => ReadChain(reader, "*/\\%", ReadUnary);

        // Operators of one precedence are kept in a list, so a long formula cannot overflow the stack.
        private static Node ReadChain(SizerTokenReader reader, string operators, Func<SizerTokenReader, Node> readOperand)
        {
            Node first = readOperand(reader);
            var rest = new List<(char Operator, Node Operand)>();
            while (reader.Current.Kind == SizerTokenKind.Symbol && operators.Contains(reader.Current.Text[0]))
            {
                char symbol = reader.Take().Text[0];
                rest.Add((symbol, readOperand(reader)));
            }

            if (rest.Count == 0)
            {
                return first;
            }

            return context =>
            {
                double value = first(context);
                foreach ((char symbol, Node operand) in rest)
                {
                    value = Combine(symbol, value, operand(context));
                }

                return value;
            };
        }

        private static double Combine(char symbol, double left, double right)
        {
            if (right == 0 && symbol is '/' or '\\' or '%')
            {
                throw new SizerScriptException("division by zero");
            }

            double result = symbol switch
            {
                '+' => left + right,
                '-' => left - right,
                '*' => left * right,
                '/' => left / right,
                '\\' => Math.Floor(left / right),
                _ => left % right
            };
            return double.IsFinite(result) ? result : throw new SizerScriptException("the result is out of range");
        }

        private static Node ReadUnary(SizerTokenReader reader)
        {
            bool negate = false;
            while (reader.IsSymbol('-') || reader.IsSymbol('+'))
            {
                negate ^= reader.Take().Text == "-";
            }

            Node term = ReadTerm(reader);
            return negate ? context => -term(context) : term;
        }

        private static Node ReadTerm(SizerTokenReader reader)
        {
            SizerToken token = reader.Current;
            switch (token.Kind)
            {
                case SizerTokenKind.Number:
                    reader.Take();
                    double number = double.Parse(token.Text, CultureInfo.InvariantCulture);
                    return double.IsFinite(number) ? _ => number : throw reader.Error("the number is too large");
                case SizerTokenKind.Variable:
                    reader.Take();
                    return context => context.Variables.TryGetValue(token.Text, out double value)
                        ? value
                        : throw new SizerScriptException($"{token.Text} has not been given a value");
                case SizerTokenKind.Name:
                    return ReadDimension(reader);
                default:
                    if (!reader.TryTake('('))
                    {
                        throw reader.Unexpected("a number, variable or dimension");
                    }

                    reader.Nesting++;
                    if (reader.Nesting > MaxNesting)
                    {
                        throw reader.Error("too many nested brackets");
                    }

                    Node inner = ReadExpression(reader);
                    reader.Expect(')');
                    reader.Nesting--;
                    return inner;
            }
        }

        // t|l|r|b|w|h : win|client|mon|workarea [: active|primary|<1-based monitor>]
        private static Node ReadDimension(SizerTokenReader reader)
        {
            string edge = reader.Current.Text.ToLowerInvariant();
            if (edge is not ("t" or "l" or "r" or "b" or "w" or "h"))
            {
                throw reader.Unexpected("a number, variable or dimension");
            }

            reader.Take();
            reader.Expect(':');
            string source = reader.Current.Text.ToLowerInvariant();
            if (source is not ("win" or "client" or "mon" or "workarea"))
            {
                throw reader.Unexpected("win, client, mon or workarea");
            }

            reader.Take();
            bool isWindow = source is "win" or "client";
            bool useActiveWindow = false;
            int monitor = ActiveMonitor;
            if (reader.TryTake(':'))
            {
                if (reader.IsName("active") || reader.IsName("current"))
                {
                    useActiveWindow = true;
                }
                else if (!isWindow && reader.IsName("primary"))
                {
                    monitor = PrimaryMonitor;
                }
                else if (isWindow || !int.TryParse(reader.Current.Text, NumberStyles.None, CultureInfo.InvariantCulture, out monitor) || monitor < 1)
                {
                    throw reader.Unexpected(isWindow ? "active" : "active, primary or a monitor number");
                }

                reader.Take();
            }

            return context =>
            {
                Rectangle area = isWindow
                    ? MeasureWindow(context, source == "client", useActiveWindow)
                    : MeasureMonitor(context, source == "workarea", monitor);
                return edge switch
                {
                    "t" => area.Top,
                    "l" => area.Left,
                    "r" => area.Right,
                    "b" => area.Bottom,
                    "w" => area.Width,
                    _ => area.Height
                };
            };
        }

        private static Rectangle MeasureWindow(SizerEvalContext context, bool client, bool useActiveWindow)
        {
            IntPtr window = useActiveWindow ? context.ActiveWindow : context.Window;
            Rectangle bounds = Engine.GetVisibleWindowBounds(window, context.CompensateDwmFrame);
            if (bounds.IsEmpty)
            {
                throw new SizerScriptException("there is no window to measure");
            }

            if (!client)
            {
                return bounds;
            }

            var origin = new Point();
            if (!GetClientRect(window, out CLIENTRECT size) || !ClientToScreen(window, ref origin))
            {
                throw new SizerScriptException("the window's client area could not be read");
            }

            return new Rectangle(origin.X, origin.Y, size.Right, size.Bottom);
        }

        private static Rectangle MeasureMonitor(SizerEvalContext context, bool workArea, int monitor)
        {
            Screen? screen;
            if (monitor > 0)
            {
                Screen[] screens = Screen.AllScreens;
                screen = monitor <= screens.Length
                    ? screens[monitor - 1]
                    : throw new SizerScriptException($"there is no monitor {monitor}");
            }
            else
            {
                screen = monitor == ActiveMonitor && context.ActiveWindow != IntPtr.Zero
                    ? Screen.FromHandle(context.ActiveWindow)
                    : Screen.PrimaryScreen;
            }

            if (screen is null)
            {
                throw new SizerScriptException("no monitor was found");
            }

            return workArea ? screen.WorkingArea : screen.Bounds;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct CLIENTRECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetClientRect(IntPtr hWnd, out CLIENTRECT lpRect);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ClientToScreen(IntPtr hWnd, ref Point lpPoint);
    }

    internal enum SizerTokenKind
    {
        Number,
        Name,
        Variable,
        Text,
        Symbol,
        End
    }

    internal readonly record struct SizerToken(SizerTokenKind Kind, string Text, int Line);

    // Line breaks are plain white space, so formulas and macro statements may wrap freely.
    internal sealed class SizerTokenReader
    {
        private const string Symbols = "+-*/\\%()=:";

        private readonly List<SizerToken> _tokens = new List<SizerToken>();
        private int _index;
        private int _lines = 1;

        public SizerTokenReader(string source)
        {
            int i = 0;
            while (i < source.Length)
            {
                char c = source[i];
                int start = i;
                if (char.IsWhiteSpace(c))
                {
                    _lines += c == '\n' ? 1 : 0;
                    i++;
                }
                else if (char.IsAsciiDigit(c) || (c == '.' && i + 1 < source.Length && char.IsAsciiDigit(source[i + 1])))
                {
                    i = SkipDigits(source, i);
                    if (i + 1 < source.Length && source[i] == '.' && char.IsAsciiDigit(source[i + 1]))
                    {
                        i = SkipDigits(source, i + 1);
                    }

                    Add(SizerTokenKind.Number, source[start..i]);
                }
                else if (char.IsAsciiLetter(c) || c == '_' || c == '$')
                {
                    i++;
                    while (i < source.Length && (char.IsAsciiLetterOrDigit(source[i]) || source[i] == '_'))
                    {
                        i++;
                    }

                    if (c == '$' && i == start + 1)
                    {
                        throw Fail("a variable name must follow \"$\"", _lines);
                    }

                    Add(c == '$' ? SizerTokenKind.Variable : SizerTokenKind.Name, source[start..i]);
                }
                else if (c == '[')
                {
                    i = ReadBracketText(source, i);
                }
                else if (Symbols.Contains(c))
                {
                    Add(SizerTokenKind.Symbol, c.ToString());
                    i++;
                }
                else
                {
                    throw Fail($"unexpected character \"{c}\"", _lines);
                }
            }

            Add(SizerTokenKind.End, string.Empty);
        }

        public int Nesting { get; set; }

        public SizerToken Current => _tokens[_index];

        public SizerToken Next => _tokens[Math.Min(_index + 1, _tokens.Count - 1)];

        public SizerToken Take()
        {
            SizerToken token = Current;
            if (token.Kind != SizerTokenKind.End)
            {
                _index++;
            }

            return token;
        }

        public bool IsSymbol(char symbol) => Current.Kind == SizerTokenKind.Symbol && Current.Text[0] == symbol;

        public bool IsName(string name) =>
            Current.Kind == SizerTokenKind.Name && Current.Text.Equals(name, StringComparison.OrdinalIgnoreCase);

        public bool TryTake(char symbol)
        {
            if (!IsSymbol(symbol))
            {
                return false;
            }

            Take();
            return true;
        }

        public void Expect(char symbol)
        {
            if (!TryTake(symbol))
            {
                throw Unexpected($"\"{symbol}\"");
            }
        }

        public bool Contains(SizerTokenKind first, SizerTokenKind second) =>
            _tokens.Exists(token => token.Kind == first || token.Kind == second);

        public SizerScriptException Unexpected(string expected)
        {
            string found = Current.Kind == SizerTokenKind.End ? "the end" : $"\"{Current.Text}\"";
            return Error($"expected {expected} but found {found}");
        }

        public SizerScriptException Error(string message) => Fail(message, Current.Line);

        private SizerScriptException Fail(string message, int line) =>
            new SizerScriptException(line > 1 ? $"{message} on line {line}" : message);

        private static int SkipDigits(string source, int i)
        {
            while (i < source.Length && char.IsAsciiDigit(source[i]))
            {
                i++;
            }

            return i;
        }

        // [text] or ["text"], used by proc and cap. Returns the position after "]".
        private int ReadBracketText(string source, int open)
        {
            int i = open + 1;
            while (i < source.Length && char.IsWhiteSpace(source[i]))
            {
                i++;
            }

            bool quoted = i < source.Length && source[i] == '"';
            int start = quoted ? i + 1 : i;
            int end = source.IndexOf(quoted ? '"' : ']', start);
            int close = end;
            if (quoted && end >= 0)
            {
                close = end + 1;
                while (close < source.Length && char.IsWhiteSpace(source[close]))
                {
                    close++;
                }
            }

            if (end < 0 || close >= source.Length || source[close] != ']')
            {
                throw Fail("\"[\" is not closed", _lines);
            }

            string text = quoted ? source[start..end] : source[start..end].Trim();
            if (text.Length == 0)
            {
                throw Fail("the text in [ ] is empty", _lines);
            }

            Add(SizerTokenKind.Text, text);
            return close + 1;
        }

        private void Add(SizerTokenKind kind, string text) => _tokens.Add(new SizerToken(kind, text, _lines));
    }
}
