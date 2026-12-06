using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Dota2ConfigCloner
{
	internal static class Theme
	{
		public static readonly Color Background = Color.FromArgb(7, 9, 13);

		public static readonly Color PanelTop = Color.FromArgb(24, 29, 39);

		public static readonly Color PanelBottom = Color.FromArgb(12, 15, 21);

		public static readonly Color Border = Color.FromArgb(34, 41, 53);

		public static readonly Color Field = Color.FromArgb(26, 31, 41);

		public static readonly Color Bone = Color.FromArgb(232, 226, 212);

		public static readonly Color Mist = Color.FromArgb(144, 151, 166);

		public static readonly Color Gold = Color.FromArgb(232, 160, 32);

		[DllImport("dwmapi.dll")]
		private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
		private static extern int SetWindowTheme(IntPtr hwnd, string app, string idList);

		public static void DarkScrollBars(IntPtr handle)
		{
			SetWindowTheme(handle, "DarkMode_Explorer", null);
		}

		// Aplica quando a janela do controle for criada.
		public static void DarkScrollBars(Control control)
		{
			control.HandleCreated += delegate
			{
				DarkScrollBars(control.Handle);
			};
		}

		// Barra de titulo escura. Windows antigos simplesmente ignoram.
		public static void DarkTitleBar(Form form)
		{
			int on = 1;
			DwmSetWindowAttribute(form.Handle, 20, ref on, 4);
		}

		public static GraphicsPath Rounded(RectangleF area, float radius)
		{
			float d = radius * 2f;
			GraphicsPath path = new GraphicsPath();
			path.AddArc(area.X, area.Y, d, d, 180, 90);
			path.AddArc(area.Right - d, area.Y, d, d, 270, 90);
			path.AddArc(area.Right - d, area.Bottom - d, d, d, 0, 90);
			path.AddArc(area.X, area.Bottom - d, d, d, 90, 90);
			path.CloseFigure();
			return path;
		}

		// Fundo quase preto com um brilho vermelho no canto de cima.
		public static void PaintBackground(Graphics graphics, Rectangle area)
		{
			graphics.Clear(Background);
			using (GraphicsPath ellipse = new GraphicsPath())
			{
				ellipse.AddEllipse(-340, -300, 900, 560);
				using (PathGradientBrush glow = new PathGradientBrush(ellipse))
				{
					glow.CenterColor = Color.FromArgb(62, 200, 64, 43);
					glow.SurroundColors = new Color[] { Color.FromArgb(0, 200, 64, 43) };
					graphics.FillPath(glow, ellipse);
				}
			}
		}

		public static SquareButton CreateButton(string text, int x, int y, int width, int height, bool primary)
		{
			SquareButton button = new SquareButton();
			button.Primary = primary;
			button.Text = text;
			button.Location = new Point(x, y);
			button.Size = new Size(width, height);
			return button;
		}
	}

	// Painel cinza em degrade.
	internal class CardPanel : Panel
	{
		public string Title { get; set; }

		public CardPanel()
		{
			DoubleBuffered = true;
			ResizeRedraw = true;
			BackColor = Color.Transparent;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Graphics graphics = e.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			RectangleF area = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
			using (GraphicsPath path = Theme.Rounded(area, 14f))
			{
				using (LinearGradientBrush fill = new LinearGradientBrush(ClientRectangle, Theme.PanelTop, Theme.PanelBottom, LinearGradientMode.Vertical))
				{
					graphics.FillPath(fill, path);
				}
				using (Pen pen = new Pen(Theme.Border))
				{
					graphics.DrawPath(pen, path);
				}
			}
			if (!string.IsNullOrEmpty(Title))
			{
				using (Font font = new Font("Segoe UI Semibold", 12f))
				{
					TextRenderer.DrawText(graphics, Title, font, new Point(14, 12), Theme.Bone, TextFormatFlags.NoPrefix);
				}
			}
		}
	}

	internal class SquareButton : Button
	{
		private bool hover;

		public bool Primary { get; set; }

		public SquareButton()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
			FlatStyle = FlatStyle.Flat;
			FlatAppearance.BorderSize = 0;
			BackColor = Color.Transparent;
			Cursor = Cursors.Hand;
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			hover = true;
			Invalidate();
			base.OnMouseEnter(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			hover = false;
			Invalidate();
			base.OnMouseLeave(e);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			base.OnPaintBackground(e);
			bool lit = hover && Enabled;
			Color fill;
			Color text;
			Color border;
			if (Primary)
			{
				fill = Enabled ? (lit ? Color.White : Color.FromArgb(236, 236, 238)) : Color.FromArgb(70, 74, 82);
				text = Enabled ? Color.Black : Color.FromArgb(150, 154, 162);
				border = fill;
			}
			else
			{
				fill = Color.FromArgb(lit ? 34 : 13, 255, 255, 255);
				text = Enabled ? Color.White : Color.FromArgb(100, 106, 118);
				border = Color.FromArgb(Enabled ? 56 : 24, 255, 255, 255);
			}
			if (Focused && ShowFocusCues)
			{
				border = Theme.Gold;
			}
			Rectangle area = new Rectangle(0, 0, Width - 1, Height - 1);
			using (SolidBrush brush = new SolidBrush(fill))
			{
				graphics.FillRectangle(brush, area);
			}
			using (Pen pen = new Pen(border))
			{
				graphics.DrawRectangle(pen, area);
			}
			TextRenderer.DrawText(graphics, Text, Font, ClientRectangle, text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
		}
	}
}
