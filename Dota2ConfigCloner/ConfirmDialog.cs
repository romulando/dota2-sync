using System;
using System.Drawing;
using System.Windows.Forms;

namespace Dota2ConfigCloner
{
	internal class ConfirmDialog : Form
	{
		public ConfirmDialog(Image avatarOrigem, Image avatarDestino, string nickOrigem, string nickDestino, string steamIdOrigem, string steamIdDestino)
		{
			Text = "Confirmar cópia";
			ClientSize = new Size(520, 294);
			StartPosition = FormStartPosition.CenterParent;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			ShowInTaskbar = false;
			DoubleBuffered = true;
			BackColor = Theme.Background;
			ForeColor = Theme.Bone;
			Font = new Font("Segoe UI", 9f);

			Controls.Add(CreateCard("Copiar de", 20, avatarOrigem, nickOrigem, steamIdOrigem));
			Controls.Add(CreateCard("Para", 280, avatarDestino, nickDestino, steamIdDestino));

			Label warning = new Label();
			warning.Text = "As configurações de " + nickDestino + " serão substituídas. Um backup é feito antes.";
			warning.Location = new Point(20, 204);
			warning.Size = new Size(480, 34);
			warning.TextAlign = ContentAlignment.MiddleCenter;
			warning.BackColor = Color.Transparent;
			warning.ForeColor = Theme.Gold;
			warning.UseMnemonic = false;
			Controls.Add(warning);

			SquareButton cancel = Theme.CreateButton("Cancelar", 252, 246, 100, 34, false);
			cancel.DialogResult = DialogResult.Cancel;
			SquareButton copy = Theme.CreateButton("Copiar", 362, 246, 138, 34, true);
			copy.DialogResult = DialogResult.Yes;
			Controls.Add(cancel);
			Controls.Add(copy);
			CancelButton = cancel;
		}

		private static CardPanel CreateCard(string title, int x, Image avatar, string nick, string steamId)
		{
			CardPanel card = new CardPanel();
			card.Title = title;
			card.Location = new Point(x, 18);
			card.Size = new Size(220, 180);

			PictureBox picture = new PictureBox();
			picture.Location = new Point(74, 44);
			picture.Size = new Size(72, 72);
			picture.SizeMode = PictureBoxSizeMode.Zoom;
			picture.BackColor = Color.Transparent;
			picture.Image = avatar;
			card.Controls.Add(picture);
			card.Controls.Add(CreateText(nick, 124, Theme.Bone, new Font("Segoe UI Semibold", 10f)));
			card.Controls.Add(CreateText(steamId, 148, Theme.Mist, new Font("Segoe UI", 8f)));
			return card;
		}

		private static Label CreateText(string text, int y, Color color, Font font)
		{
			Label label = new Label();
			label.Text = text;
			label.Location = new Point(8, y);
			label.Size = new Size(204, 20);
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
