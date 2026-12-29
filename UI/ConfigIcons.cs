using System.Drawing.Drawing2D;
using WindowX.Config;

namespace WindowX.UI
{
    // 16x16 icons drawn in code, so the project needs no image files.
    internal static class ConfigIcons
    {
        public const string Menu = "Menu";
        public const string Registered = "Registered";
        public const string Failed = "Failed";

        private static readonly Color Ink = Color.FromArgb(64, 64, 64);
        private static readonly Color Accent = Color.FromArgb(0, 102, 204);

        public static void AddMenuIcons(ImageList list)
        {
            // Images added before the handle exists are lost if the source bitmap is disposed.
            _ = list.Handle;
            Add(list, Menu, DrawMenu);
            Add(list, nameof(MenuItemKind.Size), DrawSize);
            Add(list, nameof(MenuItemKind.Macro), DrawMacro);
            Add(list, nameof(MenuItemKind.Group), DrawGroup);
            Add(list, nameof(MenuItemKind.Separator), DrawSeparator);
            Add(list, nameof(MenuItemKind.Configure), DrawConfigure);
            Add(list, nameof(MenuItemKind.CurrentAsNewEntry), DrawCurrentSize);
        }

        public static void AddHotKeyIcons(ImageList list)
        {
            _ = list.Handle;
            Add(list, Registered, DrawRegistered);
            Add(list, Failed, DrawFailed);
        }

        private static void Add(ImageList list, string key, Action<Graphics> draw)
        {
            using Bitmap bitmap = new(16, 16);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                draw(graphics);
            }

            list.Images.Add(key, bitmap);
        }

        private static void DrawMenu(Graphics graphics)
        {
            using Pen pen = new(Ink);
            using Brush title = new SolidBrush(Accent);
            graphics.DrawRectangle(pen, 2, 1, 11, 13);
            graphics.FillRectangle(title, 3, 2, 10, 3);
            graphics.DrawLine(pen, 4, 8, 11, 8);
            graphics.DrawLine(pen, 4, 11, 11, 11);
        }

        private static void DrawSize(Graphics graphics)
        {
            using Pen pen = new(Ink);
            using Brush title = new SolidBrush(Accent);
            graphics.DrawRectangle(pen, 1, 2, 13, 11);
            graphics.FillRectangle(title, 2, 3, 12, 3);
        }

        private static void DrawMacro(Graphics graphics)
        {
            using Brush brush = new SolidBrush(Accent);
            graphics.FillPolygon(brush, new Point[] { new(4, 2), new(13, 8), new(4, 14) });
        }

        private static void DrawGroup(Graphics graphics)
        {
            using Pen pen = new(Color.FromArgb(160, 120, 30));
            using Brush folder = new SolidBrush(Color.FromArgb(240, 200, 90));
            graphics.FillRectangle(folder, 1, 3, 6, 3);
            graphics.FillRectangle(folder, 1, 5, 13, 8);
            graphics.DrawRectangle(pen, 1, 5, 13, 8);
        }

        private static void DrawSeparator(Graphics graphics)
        {
            using Pen pen = new(Color.Gray, 2);
            graphics.DrawLine(pen, 2, 8, 14, 8);
        }

        private static void DrawConfigure(Graphics graphics)
        {
            using Pen teeth = new(Ink, 2);
            using Pen ring = new(Ink, 3);
            for (int spoke = 0; spoke < 8; spoke++)
            {
                double angle = spoke * Math.PI / 4;
                float x = (float)Math.Cos(angle);
                float y = (float)Math.Sin(angle);
                graphics.DrawLine(teeth, 8 + (4 * x), 8 + (4 * y), 8 + (7 * x), 8 + (7 * y));
            }

            graphics.DrawEllipse(ring, 4, 4, 8, 8);
        }

        private static void DrawCurrentSize(Graphics graphics)
        {
            using Pen pen = new(Ink);
            using Pen plus = new(Color.FromArgb(30, 140, 50), 2);
            graphics.DrawRectangle(pen, 1, 2, 10, 9);
            graphics.DrawLine(plus, 7, 11, 15, 11);
            graphics.DrawLine(plus, 11, 7, 11, 15);
        }

        private static void DrawRegistered(Graphics graphics)
        {
            using Pen pen = new(Color.FromArgb(30, 150, 50), 3);
            graphics.DrawLines(pen, new Point[] { new(2, 8), new(6, 12), new(14, 3) });
        }

        private static void DrawFailed(Graphics graphics)
        {
            using Brush circle = new SolidBrush(Color.FromArgb(200, 40, 40));
            using Pen cross = new(Color.White, 2);
            graphics.FillEllipse(circle, 1, 1, 14, 14);
            graphics.DrawLine(cross, 5, 5, 11, 11);
            graphics.DrawLine(cross, 11, 5, 5, 11);
        }
    }
}
