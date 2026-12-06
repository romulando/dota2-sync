using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Dota2ConfigCloner
{
	// Lista suspensa desenhada no estilo do app. Teclado e mouse seguem os do Windows.
	internal class DarkCombo : ComboBox
	{
		[StructLayout(LayoutKind.Sequential)]
		private struct ComboBoxInfo
		{
			public int Size;

			public int ItemLeft, ItemTop, ItemRight, ItemBottom;

			public int ButtonLeft, ButtonTop, ButtonRight, ButtonBottom;

			public int ButtonState;

			public IntPtr Combo;

			public IntPtr Item;

			public IntPtr List;
		}

		[DllImport("user32.dll")]
		private static extern bool GetComboBoxInfo(IntPtr combo, ref ComboBoxInfo info);

		private bool hover;

		public DarkCombo()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
			DropDownStyle = ComboBoxStyle.DropDownList;
			DrawMode = DrawMode.OwnerDrawFixed;
			ItemHeight = 22;
			BackColor = Theme.Field;
			ForeColor = Theme.Bone;
			Cursor = Cursors.Hand;
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			// A lista aberta e outra janela: a barra de rolagem escura vai nela.
			ComboBoxInfo info = new ComboBoxInfo();
			info.Size = Marshal.SizeOf(typeof(ComboBoxInfo));
			if (GetComboBoxInfo(Handle, ref info))
			{
				Theme.DarkScrollBars(info.List);
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			graphics.Clear(Theme.Field);
			Color border = Focused ? Theme.Mist : (hover && Enabled ? Color.FromArgb(70, 80, 98) : Theme.Border);
			using (Pen pen = new Pen(border))
			{
				graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
			}
			if (SelectedItem != null)
			{
				Rectangle text = new Rectangle(8, 0, Width - 36, Height);
				TextRenderer.DrawText(graphics, SelectedItem.ToString(), Font, text, Enabled ? Theme.Bone : Theme.Mist, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
			}
			int x = Width - 18;
			int y = Height / 2 - 2;
			using (Pen arrow = new Pen(Enabled ? Theme.Bone : Theme.Mist, 1.6f))
			{
				graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
				graphics.DrawLines(arrow, new Point[] { new Point(x, y), new Point(x + 4, y + 4), new Point(x + 8, y) });
			}
		}

		protected override void OnDrawItem(DrawItemEventArgs e)
		{
			bool selected = (e.State & DrawItemState.Selected) != 0;
			using (SolidBrush brush = new SolidBrush(selected ? Theme.Border : Theme.Field))
			{
				e.Graphics.FillRectangle(brush, e.Bounds);
			}
			if (e.Index >= 0)
			{
				Rectangle text = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
				TextRenderer.DrawText(e.Graphics, Items[e.Index].ToString(), Font, text, Theme.Bone, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
			}
		}

		protected override void OnSelectedIndexChanged(EventArgs e)
		{
			Invalidate();
			base.OnSelectedIndexChanged(e);
		}

		protected override void OnGotFocus(EventArgs e)
		{
			Invalidate();
			base.OnGotFocus(e);
		}

		protected override void OnLostFocus(EventArgs e)
		{
			Invalidate();
			base.OnLostFocus(e);
		}

		protected override void OnEnabledChanged(EventArgs e)
		{
			Invalidate();
			base.OnEnabledChanged(e);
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
	}
}
