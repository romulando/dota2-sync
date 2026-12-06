using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Dota2ConfigCloner
{
	// Cartao clicavel de uma conta, com foto. E um Button para funcionar no teclado.
	internal class AccountTile : Button
	{
		private bool hover;

		private bool chosen;

		private Image avatar;

		public SteamAccount Account { get; set; }

		public bool IsCurrentBase { get; set; }

		public Image Avatar
		{
			get { return avatar; }
			set
			{
				avatar = value;
				Invalidate();
			}
		}

		public bool Chosen
		{
			get { return chosen; }
			set
			{
				chosen = value;
				Invalidate();
			}
		}

		public AccountTile()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, true);
			FlatStyle = FlatStyle.Flat;
			FlatAppearance.BorderSize = 0;
			BackColor = Color.Transparent;
			Cursor = Cursors.Hand;
			Size = new Size(148, 172);
			Margin = new Padding(0, 0, 12, 12);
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
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

			RectangleF area = new RectangleF(1f, 1f, Width - 3f, Height - 3f);
			using (GraphicsPath path = Theme.Rounded(area, 14f))
			{
				using (LinearGradientBrush fill = new LinearGradientBrush(ClientRectangle, Theme.PanelTop, Theme.PanelBottom, LinearGradientMode.Vertical))
				{
					graphics.FillPath(fill, path);
				}
				Color border = Chosen ? Color.White : (hover ? Color.FromArgb(90, 100, 118) : Theme.Border);
				using (Pen pen = new Pen(border, Chosen ? 2f : 1f))
				{
					graphics.DrawPath(pen, path);
				}
			}
			if (Focused && ShowFocusCues)
			{
				using (GraphicsPath ring = Theme.Rounded(new RectangleF(5f, 5f, Width - 11f, Height - 11f), 10f))
				{
					using (Pen pen = new Pen(Theme.Gold))
					{
						graphics.DrawPath(pen, ring);
					}
				}
			}

			Rectangle photo = new Rectangle((Width - 88) / 2, 16, 88, 88);
			if (Avatar != null)
			{
				using (GraphicsPath clip = Theme.Rounded(photo, 10f))
				{
					GraphicsState state = graphics.Save();
					graphics.SetClip(clip);
					graphics.DrawImage(Avatar, photo);
					graphics.Restore(state);
				}
			}

			TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
			using (Font nick = new Font("Segoe UI Semibold", 10f))
			{
				TextRenderer.DrawText(graphics, Account.Nick, nick, new Rectangle(8, 112, Width - 16, 20), Theme.Bone, flags);
			}
			using (Font small = new Font("Segoe UI", 8f))
			{
				TextRenderer.DrawText(graphics, Account.SteamId, small, new Rectangle(8, 133, Width - 16, 16), Theme.Mist, flags);
				if (IsCurrentBase)
				{
					TextRenderer.DrawText(graphics, "★ base atual", small, new Rectangle(8, 150, Width - 16, 16), Theme.Gold, flags);
				}
			}

			if (Chosen)
			{
				using (SolidBrush white = new SolidBrush(Color.White))
				{
					graphics.FillEllipse(white, Width - 31, 9, 20, 20);
				}
				using (Pen tick = new Pen(Color.Black, 2f))
				{
					graphics.DrawLines(tick, new Point[] { new Point(Width - 26, 19), new Point(Width - 22, 23), new Point(Width - 16, 15) });
				}
			}
		}
	}
}
