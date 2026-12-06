using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dota2ConfigCloner
{
	// Escolha da conta que serve de modelo para as outras.
	internal class BaseDialog : Form
	{
		private readonly List<AccountTile> tiles = new List<AccountTile>();

		private readonly SquareButton choose;

		public SteamAccount Selected { get; private set; }

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			Theme.DarkTitleBar(this);
		}

		public BaseDialog(IEnumerable accounts, string currentId, Func<string, Image> loadAvatar, Image placeholder)
		{
			Text = "Conta base";
			StartPosition = FormStartPosition.CenterParent;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			ShowInTaskbar = false;
			BackColor = Theme.Background;
			ForeColor = Theme.Bone;
			Font = new Font("Segoe UI", 9f);

			Label title = new Label();
			title.Text = "Qual conta é o seu modelo?";
			title.Font = new Font("Segoe UI Semibold", 13f);
			title.Location = new Point(18, 14);
			title.Size = new Size(468, 28);

			Label hint = new Label();
			hint.Text = "Uma cópia das configurações dela é salva na pasta dotabaseconfig.";
			hint.ForeColor = Theme.Mist;
			hint.Location = new Point(20, 44);
			hint.Size = new Size(466, 20);

			FlowLayoutPanel grid = new FlowLayoutPanel();
			grid.Location = new Point(20, 76);
			grid.AutoScroll = true;
			grid.BackColor = Theme.Background;
			Theme.DarkScrollBars(grid);

			foreach (SteamAccount account in accounts)
			{
				AccountTile tile = new AccountTile();
				tile.Account = account;
				tile.Avatar = placeholder;
				tile.IsCurrentBase = account.SteamId == currentId;
				tile.AccessibleName = account.Nick + " " + account.SteamId;
				tile.Click += delegate
				{
					Select(tile);
				};
				tile.DoubleClick += delegate
				{
					Select(tile);
					DialogResult = DialogResult.OK;
				};
				tiles.Add(tile);
				grid.Controls.Add(tile);
			}

			// Tres por linha; passando de duas linhas, rola.
			int rows = Math.Max(1, (tiles.Count + 2) / 3);
			grid.Size = new Size(3 * 160 + SystemInformation.VerticalScrollBarWidth, Math.Min(rows, 2) * 184);
			ClientSize = new Size(grid.Width + 28, grid.Bottom + 58);

			SquareButton cancel = Theme.CreateButton("Cancelar", ClientSize.Width - 258, grid.Bottom + 10, 90, 34, false);
			cancel.DialogResult = DialogResult.Cancel;
			choose = Theme.CreateButton("Salvar como base", ClientSize.Width - 160, grid.Bottom + 10, 140, 34, true);
			choose.DialogResult = DialogResult.OK;
			choose.Enabled = false;

			Controls.Add(title);
			Controls.Add(hint);
			Controls.Add(grid);
			Controls.Add(cancel);
			Controls.Add(choose);
			AcceptButton = choose;
			CancelButton = cancel;

			foreach (AccountTile tile in tiles)
			{
				if (tile.IsCurrentBase)
				{
					Select(tile);
				}
			}

			Shown += delegate
			{
				if (loadAvatar != null)
				{
					foreach (AccountTile tile in tiles)
					{
						LoadInto(tile, loadAvatar);
					}
				}
			};
		}

		private void Select(AccountTile selected)
		{
			foreach (AccountTile tile in tiles)
			{
				tile.Chosen = tile == selected;
			}
			Selected = selected.Account;
			choose.Enabled = true;
		}

		private async void LoadInto(AccountTile tile, Func<string, Image> loadAvatar)
		{
			string id = tile.Account.SteamId64;
			Image image = await Task.Run(() => loadAvatar(id));
			if (image != null && !IsDisposed)
			{
				tile.Avatar = image;
			}
		}
	}
}
