using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Dota2ConfigCloner
{
	internal class BackupDialog : Form
	{
		private readonly ListBox list;

		public BackupInfo Selected
		{
			get { return list.SelectedItem as BackupInfo; }
		}

		protected override void OnHandleCreated(System.EventArgs e)
		{
			base.OnHandleCreated(e);
			Theme.DarkTitleBar(this);
		}

		public BackupDialog(string nick, List<BackupInfo> backups)
		{
			Text = "Restaurar backup";
			ClientSize = new Size(440, 330);
			StartPosition = FormStartPosition.CenterParent;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			ShowInTaskbar = false;
			BackColor = Theme.Background;
			ForeColor = Theme.Bone;
			Font = new Font("Segoe UI", 9f);

			Label title = new Label();
			title.Text = "Backups de " + nick;
			title.Font = new Font("Segoe UI Semibold", 13f);
			title.Location = new Point(16, 12);
			title.Size = new Size(408, 28);
			title.AutoEllipsis = true;
			title.UseMnemonic = false;

			list = new ListBox();
			list.Location = new Point(18, 48);
			list.Size = new Size(404, 220);
			list.BackColor = Theme.Field;
			list.ForeColor = Theme.Bone;
			list.BorderStyle = BorderStyle.None;
			list.IntegralHeight = false;
			Theme.DarkScrollBars(list);
			foreach (BackupInfo backup in backups)
			{
				list.Items.Add(backup);
			}
			list.SelectedIndex = 0;
			list.DoubleClick += delegate
			{
				if (Selected != null)
				{
					DialogResult = DialogResult.OK;
				}
			};

			SquareButton cancel = Theme.CreateButton("Cancelar", 200, 282, 90, 34, false);
			cancel.DialogResult = DialogResult.Cancel;
			SquareButton restore = Theme.CreateButton("Restaurar este", 298, 282, 124, 34, true);
			restore.DialogResult = DialogResult.OK;

			Controls.Add(title);
			Controls.Add(list);
			Controls.Add(cancel);
			Controls.Add(restore);
			CancelButton = cancel;
		}
	}
}
