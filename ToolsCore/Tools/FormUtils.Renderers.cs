using System.Drawing.Imaging;

namespace ToolsCore.Tools;

/// <summary>
/// Vykreslovanie ponuk a panelov nastrojov podla stylu programu.
/// </summary>
public static partial class FormUtils
{
    private sealed class MyColorTable : ProfessionalColorTable
    {
        // zvyraznenie ako systemovy vzhlad (ProfessionalColorTable zo systemovych farieb): nadych farby zvyraznenia na farbe
        // boxu - pod mysou 30 %, stlacene 50 % - s ramom farbou zvyraznenia, text polozky ostava
        private static Color Box => GlobSettings.UsingStyle.ControlsColorScheme.Box.BackColor;
        private static Color Edge => GlobSettings.UsingStyle.ControlsColorScheme.Highlight.BackColor;
        private static Color Hover => Blend(Box, Edge, 0.3);
        private static Color Down => Blend(Box, Edge, 0.5);

        public override Color MenuItemSelected => Hover;
        public override Color MenuBorder => GlobSettings.UsingStyle.ControlsColorScheme.Border.ForeColor;
        public override Color ToolStripBorder => GlobSettings.UsingStyle.ControlsColorScheme.Border.ForeColor;
        public override Color SeparatorDark => GlobSettings.UsingStyle.ControlsColorScheme.Border.ForeColor;
        public override Color SeparatorLight => Color.Transparent;
        public override Color MenuItemBorder => Edge;
        public override Color GripDark => GlobSettings.UsingStyle.ControlsColorScheme.Border.ForeColor;
        public override Color GripLight => Color.Transparent;
        public override Color MenuStripGradientBegin => GlobSettings.UsingStyle.ControlsColorScheme.Border.ForeColor;
        public override Color MenuStripGradientEnd => GlobSettings.UsingStyle.ControlsColorScheme.Border.ForeColor;

        // rozbalena ponuka je zoznam - farba boxu (vo svetlej scheme biela ako vo Windows)
        public override Color ToolStripDropDownBackground => GlobSettings.UsingStyle.ControlsColorScheme.Box.BackColor;
        public override Color ToolStripGradientBegin => GlobSettings.UsingStyle.ControlsColorScheme.Panel.BackColor;
        public override Color ToolStripGradientEnd => GlobSettings.UsingStyle.ControlsColorScheme.Panel.BackColor;
        public override Color ToolStripGradientMiddle => GlobSettings.UsingStyle.ControlsColorScheme.Panel.BackColor;

        public override Color MenuItemSelectedGradientBegin => Hover;
        public override Color MenuItemSelectedGradientEnd => Hover;

        // polozka menu s otvorenou ponukou sa spoji s ponukou - farba ponuky s jej ramom (MenuBorder)
        public override Color MenuItemPressedGradientBegin => Box;
        public override Color MenuItemPressedGradientMiddle => Box;
        public override Color MenuItemPressedGradientEnd => Box;

        public override Color ImageMarginGradientBegin => GlobSettings.UsingStyle.ControlsColorScheme.Box.BackColor;
        public override Color ImageMarginGradientEnd => GlobSettings.UsingStyle.ControlsColorScheme.Box.BackColor;
        public override Color ImageMarginGradientMiddle => GlobSettings.UsingStyle.ControlsColorScheme.Box.BackColor;

        public override Color ButtonSelectedHighlight => Hover;
        public override Color ButtonSelectedHighlightBorder => Edge;

        public override Color ButtonSelectedGradientBegin => Hover;
        public override Color ButtonSelectedGradientEnd => Hover;
        public override Color ButtonSelectedGradientMiddle => Hover;
        public override Color ButtonSelectedBorder => Edge;

        public override Color ButtonPressedHighlight => Down;
        public override Color ButtonPressedHighlightBorder => Edge;
        public override Color ButtonPressedGradientBegin => Down;
        public override Color ButtonPressedGradientEnd => Down;
        public override Color ButtonPressedGradientMiddle => Down;
        public override Color ButtonPressedBorder => Edge;

        // zapnute tlacidlo (CheckOnClick) - inak systemova B5D7F3 aj v tmavej scheme
        public override Color ButtonCheckedHighlight => Hover;
        public override Color ButtonCheckedHighlightBorder => Edge;

        public override Color CheckBackground => Hover;
        public override Color CheckSelectedBackground => Down;
        public override Color CheckPressedBackground => Down;
    }

    public class LightColorTable : ProfessionalColorTable
    {
        public override Color ImageMarginGradientBegin => Color.White;
        public override Color ImageMarginGradientEnd => Color.White;
        public override Color ImageMarginGradientMiddle => Color.White;
    }

    public class MyMenuRenderer : ToolStripProfessionalRenderer
    {
        private bool WithBorder { get; }
        public MyMenuRenderer(ProfessionalColorTable table, bool withBorder) : base(table)
        {
            WithBorder = withBorder;
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            // rozbalena ponuka ma ram vzdy - polozka menu s otvorenou ponukou ma ram farbou MenuBorder a nadvazuje na nu
            if (WithBorder || e.ToolStrip is ToolStripDropDown)
            {
                base.OnRenderToolStripBorder(e);
            }
        }

        /// <summary>
        /// Okraj popisu stavoveho riadka (<see cref="ToolStripStatusLabel.BorderSides" />) ako oddelovac panela nastrojov.
        /// WinForms ho kresli ako 3D okraj systemovymi farbami - v tmavom style by bol biely a dvojity.
        /// </summary>
        protected override void OnRenderLabelBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item is not ToolStripStatusLabel { BorderSides: not ToolStripStatusLabelBorderSides.None } label)
            {
                base.OnRenderLabelBackground(e);
                return;
            }

            var bounds = new Rectangle(Point.Empty, label.Size);
            if (label.BackColor != label.Owner?.BackColor)
            {
                using var brush = new SolidBrush(label.BackColor);
                e.Graphics.FillRectangle(brush, bounds);
            }

            // rovnake odsadenie ako zvisly oddelovac panela - ciara nesiaha az po okraj riadka
            var inset = label.Owner?.LogicalToDeviceUnits(3) ?? 3;
            var sides = label.BorderSides;
            DrawSeparatorLine(e.Graphics, sides.HasFlag(ToolStripStatusLabelBorderSides.Left), bounds.Left, bounds.Top + inset, bounds.Left, bounds.Bottom - inset - 1);
            DrawSeparatorLine(e.Graphics, sides.HasFlag(ToolStripStatusLabelBorderSides.Right), bounds.Right - 1, bounds.Top + inset, bounds.Right - 1, bounds.Bottom - inset - 1);
            DrawSeparatorLine(e.Graphics, sides.HasFlag(ToolStripStatusLabelBorderSides.Top), bounds.Left, bounds.Top, bounds.Right - 1, bounds.Top);
            DrawSeparatorLine(e.Graphics, sides.HasFlag(ToolStripStatusLabelBorderSides.Bottom), bounds.Left, bounds.Bottom - 1, bounds.Right - 1, bounds.Bottom - 1);
        }

        private void DrawSeparatorLine(Graphics graphics, bool draw, int x1, int y1, int x2, int y2)
        {
            if (!draw)
                return;

            using var pen = new Pen(ColorTable.SeparatorDark);
            graphics.DrawLine(pen, x1, y1, x2, y2);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            if (e.Item?.Enabled == true)
            {
                e.ArrowColor = GlobSettings.UsingStyle.ControlsColorScheme.Button.ForeColor;
            }

            base.OnRenderArrow(e);
        }

        protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
        {
            if (e.Item is not { Enabled: false } item || e.Image is not { } image || e.ImageRectangle.IsEmpty)
            {
                base.OnRenderItemImage(e);
                return;
            }

            // neaktivna ikona siva a polopriehladna ako v IntelliJ - CreateDisabledImage ju zosvetli, na tmavom pozadi svieti
            using var attributes = new ImageAttributes();
            attributes.SetColorMatrix(DisabledImageMatrix);
            var source = item.ImageScaling == ToolStripItemImageScaling.None ? e.ImageRectangle.Size : image.Size;
            e.Graphics.DrawImage(image, e.ImageRectangle, 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
        }

        private static readonly ColorMatrix DisabledImageMatrix = new(
        [
            [0.30f, 0.30f, 0.30f, 0, 0],
            [0.59f, 0.59f, 0.59f, 0, 0],
            [0.11f, 0.11f, 0.11f, 0, 0],
            [0, 0, 0, 0.35f, 0],
            [0, 0, 0, 0, 1]
        ]);

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            RenderCheckBackground(e);

            using var bitmap = new Bitmap(e.Image!);

            // znacka farbou znacky schemy
            var colorMap = new ColorMap[1];
            colorMap[0] = new ColorMap
            {
                OldColor = Color.FromArgb(4, 2, 4),
                NewColor = GlobSettings.UsingStyle.ControlsColorScheme.Mark.ForeColor
            };
            using var attr = new ImageAttributes();
            attr.SetRemapTable(colorMap);

            e.Graphics.DrawImage(bitmap, e.ImageRectangle, 0, 0, e.ImageRectangle.Width, e.ImageRectangle.Height, GraphicsUnit.Pixel, attr);
        }

        /// <summary>
        /// Podklad znacky ako ToolStripProfessionalRenderer (ten ho kresli v OnRenderItemCheck, ktoru tu nahradza prefarbenie
        /// znacky): obdlznik okolo znacky farbou CheckBackground, pod mysou CheckSelectedBackground, stlacene
        /// CheckPressedBackground, s ramom ButtonSelectedBorder.
        /// </summary>
        private void RenderCheckBackground(ToolStripItemImageRenderEventArgs e)
        {
            var image = e.ImageRectangle;
            // pri 96 DPI cez celu vysku polozky (bez bodu hore a dole), inak len okolo znacky
            var bounds = (e.ToolStrip?.DeviceDpi ?? 96) == 96
                ? new Rectangle(image.Left - 2, 1, image.Width + 4, e.Item.Height - 2)
                : new Rectangle(image.Left - 2, (e.Item.Height - image.Height) / 2 - 1, image.Width + 4, image.Height + 2);
            var back = e.Item.Pressed ? ColorTable.CheckPressedBackground
                : e.Item.Selected ? ColorTable.CheckSelectedBackground
                : ColorTable.CheckBackground;
            using (var brush = new SolidBrush(back))
                e.Graphics.FillRectangle(brush, bounds);
            using var pen = new Pen(ColorTable.ButtonSelectedBorder);
            e.Graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
        }
    }
}
