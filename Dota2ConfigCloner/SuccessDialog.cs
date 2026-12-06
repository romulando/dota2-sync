using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Dota2ConfigCloner
{
	// Aviso de que a copia terminou.
	internal class SuccessDialog : Form
	{
		public SuccessDialog(string from, string to)
		{
			Text = "Dota 2 Sync";
			ClientSize = new Size(420, 252);
			StartPosition = FormStartPosition.CenterParent;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			ShowInTaskbar = false;
			DoubleBuffered = true;
			BackColor = Theme.Background;
			ForeColor = Theme.Bone;
			Font = new Font("Segoe UI", 9f);

			Panel check = new Panel();
			check.Location = new Point(182, 22);
			check.Size = new Size(56, 56);
			check.BackColor = Color.Transparent;
			check.Paint += delegate(object sender, PaintEventArgs e)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (SolidBrush green = new SolidBrush(Color.FromArgb(63, 191, 107)))
				{
					e.Graphics.FillEllipse(green, 1, 1, 53, 53);
				}
				using (Pen tick = new Pen(Theme.Background, 5f))
				{
					tick.StartCap = LineCap.Round;
					tick.EndCap = LineCap.Round;
					tick.LineJoin = LineJoin.Round;
					e.Graphics.DrawLines(tick, new Point[] { new Point(16, 28), new Point(24, 37), new Point(40, 19) });
				}
			};
			Controls.Add(check);

			Controls.Add(CreateText("Configurações copiadas", 90, 28, Color.White, new Font("Segoe UI Semibold", 14f)));
			Controls.Add(CreateText("De " + from + " para " + to + ".", 124, 20, Theme.Bone, Font));
			Controls.Add(CreateText("Reinicie o Dota 2 para aplicar as mudanças.", 146, 20, Theme.Mist, Font));

			SquareButton ok = Theme.CreateButton("OK", 140, 192, 140, 38, true);
			ok.DialogResult = DialogResult.OK;
			Controls.Add(ok);
			AcceptButton = ok;
			CancelButton = ok;
		}

		private static Label CreateText(string text, int y, int height, Color color, Font font)
		{
			Label label = new Label();
			label.Text = text;
			label.Location = new Point(16, y);
			label.Size = new Size(388, height);
			label.TextAlign = ContentAlignment.MiddleCenter;
			label.BackColor = Color.Transparent;
			label.ForeColor = color;
			label.Font = font;
			label.AutoEllipsis = true;
			label.UseMnemonic = false;
			return label;
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			Theme.DarkTitleBar(this);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			Theme.PaintBackground(e.Graphics, ClientRectangle);
		}
	}
}
