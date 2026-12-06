using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace Dota2ConfigCloner
{
	internal class MainForm : Form
	{
		private const int CollapsedHeight = 584;

		private const int ExpandedHeight = 732;

		private static readonly string[] CommonPaths = new string[9] { "C:\\Program Files (x86)\\Steam\\userdata", "D:\\Program Files (x86)\\Steam\\userdata", "E:\\Program Files (x86)\\Steam\\userdata", "C:\\Steam\\userdata", "D:\\Steam\\userdata", "E:\\Steam\\userdata", "F:\\Steam\\userdata", "C:\\Program Files\\Steam\\userdata", "D:\\Program Files\\Steam\\userdata" };

		// Um lado da tela: origem ou destino.
		private class AccountCard
		{
			public CardPanel Panel;

			public PictureBox Picture;

			public ComboBox Combo;

			// Em "Copiar de" escolhe a conta base; em "Para" faz backup.
			public SquareButton LeftButton;

			public SquareButton Restore;

			public Label Info;

			public SteamAccount Account
			{
				get { return Combo.SelectedItem as SteamAccount; }
			}
		}

		private AccountCard origem;

		private AccountCard destino;

		private TextBox txtSteamPath;

		private SquareButton btnBrowseSteam;

		private SquareButton btnRefresh;

		private SquareButton btnCopiar;

		private Label lblWarning;

		private ProgressBar progressBar;

		private LinkLabel lnkDetails;

		private RichTextBox txtLog;

		private Label statusLabel;

		private string steamUserdataPath;

		private readonly string cacheDir;

		private readonly string backupDir;

		// Pasta do exe: backups e dotabaseconfig ficam ao lado dele.
		private readonly string appDir;

		// Null quando ainda nao ha config base.
		private BaseConfig baseConfig;

		private bool isBusy;

		private Bitmap defaultAvatar;

		private readonly Image logo;

		public MainForm()
		{
			cacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Dota2ConfigCloner");
			appDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			backupDir = Path.Combine(appDir, "backups");
			Directory.CreateDirectory(cacheDir);
			defaultAvatar = CreateDefaultAvatar();
			logo = LoadLogo();
			InitializeComponent();
			// A janela precisa existir antes de as tarefas em segundo plano falarem com ela.
			Shown += delegate
			{
				BringOldBackups();
				DetectSteam();
			};
		}

		private static Image LoadLogo()
		{
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png"))
			{
				if (stream == null)
				{
					return null;
				}
				using (Image image = Image.FromStream(stream))
				{
					return new Bitmap(image);
				}
			}
		}

		private static Bitmap CreateDefaultAvatar()
		{
			Bitmap bitmap = new Bitmap(96, 96);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.Clear(Theme.Field);
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (SolidBrush brush = new SolidBrush(Theme.Mist))
				{
					graphics.FillEllipse(brush, 32, 18, 32, 32);
					graphics.FillPie(brush, 16, 56, 64, 64, 180, 180);
				}
			}
			return bitmap;
		}

		private static Label CreateLabel(string text, int x, int y, Color color, Font font)
		{
			Label label = new Label();
			label.Text = text;
			label.Location = new Point(x, y);
			label.AutoSize = true;
			label.ForeColor = color;
			label.BackColor = Color.Transparent;
			label.Font = font;
			label.UseMnemonic = false;
			return label;
		}

		private void InitializeComponent()
		{
			Text = "Dota 2 Sync";
			Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			ClientSize = new Size(720, CollapsedHeight);
			StartPosition = FormStartPosition.CenterScreen;
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = false;
			DoubleBuffered = true;
			BackColor = Theme.Background;
			ForeColor = Theme.Bone;
			Font = new Font("Segoe UI", 9f);

			PictureBox picLogo = new PictureBox();
			picLogo.Location = new Point(24, 20);
			picLogo.Size = new Size(54, 54);
			picLogo.SizeMode = PictureBoxSizeMode.Zoom;
			picLogo.BackColor = Color.Transparent;
			picLogo.Image = logo;
			Controls.Add(picLogo);
			Controls.Add(CreateLabel("Dota 2 Sync", 90, 18, Color.White, new Font("Segoe UI", 18f, FontStyle.Bold)));
			Controls.Add(CreateLabel("Copie as configurações de uma conta para outra", 93, 53, Theme.Mist, Font));

			CardPanel folder = new CardPanel();
			folder.Location = new Point(24, 96);
			folder.Size = new Size(672, 82);
			folder.Controls.Add(CreateLabel("Pasta userdata da Steam", 15, 14, Theme.Mist, Font));
			Panel pathBox = new Panel();
			pathBox.Location = new Point(18, 38);
			pathBox.Size = new Size(326, 30);
			pathBox.BackColor = Theme.Field;
			txtSteamPath = new TextBox();
			txtSteamPath.Location = new Point(8, 7);
			txtSteamPath.Width = 310;
			txtSteamPath.ReadOnly = true;
			txtSteamPath.BackColor = Theme.Field;
			txtSteamPath.ForeColor = Theme.Bone;
			txtSteamPath.BorderStyle = BorderStyle.None;
			pathBox.Controls.Add(txtSteamPath);
			folder.Controls.Add(pathBox);
			btnBrowseSteam = Theme.CreateButton("Procurar...", 354, 38, 94, 30, false);
			btnBrowseSteam.Click += BtnBrowseSteam_Click;
			folder.Controls.Add(btnBrowseSteam);
			btnRefresh = Theme.CreateButton("Atualizar", 454, 38, 84, 30, false);
			btnRefresh.Click += delegate
			{
				DetectSteam();
			};
			folder.Controls.Add(btnRefresh);
			SquareButton btnOpenBackups = Theme.CreateButton("Abrir backups", 544, 38, 112, 30, false);
			btnOpenBackups.Click += BtnOpenBackups_Click;
			folder.Controls.Add(btnOpenBackups);
			Controls.Add(folder);

			origem = CreateCard("Copiar de", 24, true);
			destino = CreateCard("Para", 412, false);

			// Seta entre os dois cartoes.
			Panel arrow = new Panel();
			arrow.Location = new Point(332, 301);
			arrow.Size = new Size(56, 44);
			arrow.BackColor = Color.Transparent;
			arrow.Paint += delegate(object sender, PaintEventArgs e)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (Pen pen = new Pen(Theme.Gold, 4f))
				{
					pen.StartCap = LineCap.Round;
					pen.EndCap = LineCap.Round;
					pen.LineJoin = LineJoin.Round;
					e.Graphics.DrawLine(pen, 8, 22, 46, 22);
					e.Graphics.DrawLines(pen, new Point[] { new Point(32, 8), new Point(46, 22), new Point(32, 36) });
				}
			};
			Controls.Add(arrow);
			lblWarning = new Label();
			lblWarning.Location = new Point(24, 466);
			lblWarning.Size = new Size(672, 20);
			lblWarning.TextAlign = ContentAlignment.MiddleCenter;
			lblWarning.BackColor = Color.Transparent;
			lblWarning.ForeColor = Theme.Gold;
			lblWarning.UseMnemonic = false;
			lblWarning.AutoEllipsis = true;
			Controls.Add(lblWarning);

			btnCopiar = Theme.CreateButton("Copiar configurações", 230, 494, 260, 44, true);
			btnCopiar.Font = new Font("Segoe UI Semibold", 11f);
			btnCopiar.Click += BtnCopiar_Click;
			Controls.Add(btnCopiar);

			progressBar = new ProgressBar();
			progressBar.Location = new Point(230, 544);
			progressBar.Size = new Size(260, 4);
			progressBar.Style = ProgressBarStyle.Marquee;
			progressBar.Visible = false;
			Controls.Add(progressBar);


			lnkDetails = new LinkLabel();
			lnkDetails.Text = "Ver detalhes";
			lnkDetails.Location = new Point(22, 556);
			lnkDetails.AutoSize = true;
			lnkDetails.BackColor = Color.Transparent;
			lnkDetails.LinkColor = Theme.Mist;
			lnkDetails.ActiveLinkColor = Color.White;
			lnkDetails.LinkClicked += delegate
			{
				ShowDetails(ClientSize.Height == CollapsedHeight);
			};
			Controls.Add(lnkDetails);

			statusLabel = new Label();
			statusLabel.Location = new Point(196, 556);
			statusLabel.Size = new Size(500, 18);
			statusLabel.TextAlign = ContentAlignment.TopRight;
			statusLabel.BackColor = Color.Transparent;
			statusLabel.ForeColor = Theme.Mist;
			statusLabel.Text = "Pronto";
			statusLabel.AutoEllipsis = true;
			statusLabel.UseMnemonic = false;
			Controls.Add(statusLabel);

			txtLog = new RichTextBox();
			txtLog.Location = new Point(24, 584);
			txtLog.Size = new Size(672, 138);
			txtLog.ReadOnly = true;
			txtLog.BackColor = Theme.PanelBottom;
			txtLog.ForeColor = Theme.Bone;
			txtLog.Font = new Font("Consolas", 9f);
			txtLog.BorderStyle = BorderStyle.None;
			txtLog.Visible = false;
			Theme.DarkScrollBars(txtLog);
			Controls.Add(txtLog);
			ShowDetails(true);

			UpdateState();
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

		private AccountCard CreateCard(string title, int x, bool isSource)
		{
			AccountCard card = new AccountCard();
			card.Panel = new CardPanel();
			card.Panel.Title = title;
			card.Panel.Location = new Point(x, 190);
			card.Panel.Size = new Size(284, 266);

			card.Picture = new PictureBox();
			card.Picture.Location = new Point(94, 46);
			card.Picture.Size = new Size(96, 96);
			card.Picture.SizeMode = PictureBoxSizeMode.Zoom;
			card.Picture.BackColor = Color.Transparent;
			card.Picture.Image = defaultAvatar;

			card.Combo = new DarkCombo();
			card.Combo.Location = new Point(18, 156);
			card.Combo.Width = 248;

			card.Combo.SelectedIndexChanged += delegate
			{
				if (card.Account != null)
				{
					UpdateAvatarAsync(card, card.Account.SteamId64);
				}
				UpdateState();
			};

			card.LeftButton = Theme.CreateButton(isSource ? "Escolher base" : "Fazer backup", 18, 198, 120, 32, false);
			card.LeftButton.Click += delegate
			{
				if (isSource)
				{
					ChooseBase();
				}
				else
				{
					MakeBackup(card);
				}
			};
			card.Restore = Theme.CreateButton("Restaurar...", 146, 198, 120, 32, false);
			card.Restore.Click += delegate
			{
				RestoreBackup(card);
			};

			card.Info = new Label();
			card.Info.Location = new Point(18, 238);
			card.Info.Size = new Size(248, 18);
			card.Info.TextAlign = ContentAlignment.MiddleCenter;
			card.Info.BackColor = Color.Transparent;
			card.Info.ForeColor = Theme.Mist;
			card.Info.Font = new Font("Segoe UI", 8f);

			card.Panel.Controls.Add(card.Picture);
			card.Panel.Controls.Add(card.Combo);
			card.Panel.Controls.Add(card.LeftButton);
			card.Panel.Controls.Add(card.Restore);
			card.Panel.Controls.Add(card.Info);
			Controls.Add(card.Panel);
			return card;
		}

		private void ShowDetails(bool show)
		{
			txtLog.Visible = show;
			ClientSize = new Size(720, show ? ExpandedHeight : CollapsedHeight);
			lnkDetails.Text = show ? "Ocultar detalhes" : "Ver detalhes";
		}

		// Liga e desliga botoes e textos conforme a selecao atual.
		private void UpdateState()
		{
			if (btnCopiar == null || destino == null)
			{
				return;
			}
			SteamAccount from = origem.Account;
			SteamAccount to = destino.Account;
			bool fromBase = from != null && from.BaseFolder != null;
			bool different = from != null && to != null && (fromBase || from.SteamId != to.SteamId);

			foreach (AccountCard card in new AccountCard[] { origem, destino })
			{
				List<BackupInfo> backups = new List<BackupInfo>();
				if (card.Account != null && card.Account.BaseFolder == null)
				{
					try
					{
						backups = BackupService.List(backupDir, card.Account.SteamId);
					}
					catch (Exception ex)
					{
						Log("ERRO ao ler backups: " + ex.Message);
					}
				}
				card.Combo.Enabled = !isBusy;
				card.LeftButton.Enabled = !isBusy && card.Account != null;
				card.Restore.Enabled = !isBusy && backups.Count > 0;
				card.Info.Text = backups.Count > 0 ? "Último backup: " + backups[0].Date.ToString("dd/MM/yyyy HH:mm") : "Nenhum backup ainda";
			}

			origem.Info.Text = DescribeBase();
			origem.LeftButton.Text = baseConfig == null ? "Criar base" : "Favoritar";
			origem.LeftButton.Enabled = !isBusy && destino.Combo.Items.Count > 0;

			btnCopiar.Enabled = !isBusy && different;
			if (different)
			{
				lblWarning.Text = "As configurações de " + to.Nick + " serão substituídas. Um backup é feito antes.";
			}
			else if (from != null && to != null)
			{
				lblWarning.Text = "Escolha duas contas diferentes para copiar.";
			}
			else
			{
				lblWarning.Text = "";
			}
		}

		// Versoes anteriores guardavam os backups no AppData. Copia sem apagar.
		private void BringOldBackups()
		{
			string old = Path.Combine(cacheDir, "backups");
			try
			{
				if (!Directory.Exists(backupDir) && Directory.Exists(old))
				{
					BackupService.CopyDirectory(old, backupDir);
					Log("Backups antigos copiados para " + backupDir);
				}
			}
			catch (Exception ex)
			{
				Log("ERRO ao copiar os backups antigos: " + ex.Message);
			}
		}

		private string DescribeBase()
		{
			if (baseConfig == null)
			{
				return "Nenhuma config base criada";
			}
			if (origem.Account != null && origem.Account.BaseFolder != null)
			{
				return baseConfig.Date.Length > 0 ? "Salva em " + baseConfig.Date : "Config base encontrada";
			}
			return "Config base salva: " + baseConfig.Nick;
		}

		private static string ToSteamId64(string id)
		{
			long number;
			return long.TryParse(id, out number) ? (number + 76561197960265728L).ToString() : "";
		}

		// Seleciona a origem e garante um destino diferente dela.
		private void SelectSource(int index)
		{
			if (index < 0 || index >= origem.Combo.Items.Count)
			{
				return;
			}
			origem.Combo.SelectedIndex = index;
			if (destino.Combo.Items.Count == 0)
			{
				return;
			}
			SteamAccount from = origem.Account;
			int other = destino.Combo.SelectedIndex;
			if (other < 0 || (from.BaseFolder == null && ((SteamAccount)destino.Combo.Items[other]).SteamId == from.SteamId))
			{
				other = 0;
				// Prefere uma conta que nao seja a propria origem.
				for (int i = 0; i < destino.Combo.Items.Count; i++)
				{
					if (((SteamAccount)destino.Combo.Items[i]).SteamId != from.SteamId)
					{
						other = i;
						break;
					}
				}
			}
			destino.Combo.SelectedIndex = other;
		}

		private void ChooseBase()
		{
			if (isBusy || destino.Combo.Items.Count == 0)
			{
				return;
			}
			SteamAccount chosen;
			using (BaseDialog dialog = new BaseDialog(destino.Combo.Items, baseConfig != null ? baseConfig.SteamId : null, LoadAvatar, defaultAvatar))
			{
				if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Selected == null)
				{
					return;
				}
				chosen = dialog.Selected;
			}
			string userdata = steamUserdataPath;
			if (!BackupService.HasConfigs(Path.Combine(userdata, chosen.SteamId, "570")))
			{
				MessageBox.Show(this, chosen.Nick + " ainda não tem configurações do Dota 2 para salvar.", "Nada para salvar", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			if (baseConfig != null)
			{
				string question = "Trocar a config base atual pela de " + chosen.Nick + "?\n\nA anterior fica guardada dentro da pasta backups.";
				if (MessageBox.Show(this, question, "Favoritar", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
				{
					return;
				}
			}
			RunBusy("Salvando config base...", "Config base salva a partir de " + chosen.Nick, delegate
			{
				BaseConfig.Save(appDir, backupDir, userdata, chosen.SteamId, chosen.Nick);
			}, delegate
			{
				LoadAccounts();
			});
		}
		private void Log(string message)
		{
			if (txtLog.InvokeRequired)
			{
				txtLog.BeginInvoke((Action)delegate
				{
					Log(message);
				});
				return;
			}
			txtLog.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + "\n");
			txtLog.ScrollToCaret();
		}

		private void DetectSteam()
		{
			Log("Procurando instalação da Steam...");
			// A pasta de onde a base saiu vem primeiro, mesmo que tenha sido escolhida a mao.
			BaseConfig saved = BaseConfig.Find(appDir);
			if (saved != null && saved.Userdata.Length > 0 && Directory.Exists(saved.Userdata))
			{
				SetSteamPath(saved.Userdata);
				return;
			}
			foreach (string path in CommonPaths)
			{
				if (Directory.Exists(path))
				{
					SetSteamPath(path);
					return;
				}
			}
			Log("Nenhuma instalação encontrada. Clique em 'Procurar...'.");
			LoadAccounts();
			txtSteamPath.Text = "Não encontrada. Clique em Procurar...";
			statusLabel.Text = "Pasta da Steam não encontrada";
		}

		private void SetSteamPath(string path)
		{
			steamUserdataPath = path;
			txtSteamPath.Text = path;
			Log("Pasta: " + path);
			try
			{
				LoadAccounts();
			}
			catch (Exception ex)
			{
				Log("ERRO: " + ex.Message);
				statusLabel.Text = "Não foi possível ler a pasta";
			}
		}

		private void LoadAccounts()
		{
			origem.Combo.Items.Clear();
			destino.Combo.Items.Clear();
			origem.Picture.Image = defaultAvatar;
			destino.Picture.Image = defaultAvatar;
			baseConfig = BaseConfig.Find(appDir);
			if (baseConfig != null)
			{
				Log("Config base: " + baseConfig.FolderPath);
				SteamAccount entry = new SteamAccount();
				entry.SteamId = baseConfig.SteamId;
				entry.Nick = baseConfig.Nick;
				entry.SteamId64 = ToSteamId64(baseConfig.SteamId);
				entry.BaseFolder = baseConfig.FolderPath;
				origem.Combo.Items.Add(entry);
				origem.Combo.SelectedIndex = 0;
			}
			UpdateState();
			if (string.IsNullOrEmpty(steamUserdataPath) || !Directory.Exists(steamUserdataPath))
			{
				Log("Pasta userdata inválida ou não encontrada.");
				return;
			}
			foreach (string dir in Directory.GetDirectories(steamUserdataPath))
			{
				if (!Directory.Exists(Path.Combine(dir, "570")))
				{
					continue;
				}
				string id = Path.GetFileName(dir);
				SteamAccount account = new SteamAccount();
				account.SteamId = id;
				account.Nick = GetNick(id);
				account.SteamId64 = ToSteamId64(id);
				origem.Combo.Items.Add(account);
				destino.Combo.Items.Add(account);
			}
			int count = destino.Combo.Items.Count;
			SelectSource(0);
			UpdateState();
			string summary = count + " conta(s) com Dota 2 encontrada(s)";
			Log(summary);
			statusLabel.Text = summary;
		}

		private string GetNick(string steamId)
		{
			string path = Path.Combine(steamUserdataPath, steamId, "config", "localconfig.vdf");
			if (!File.Exists(path))
			{
				return "Desconhecido";
			}
			try
			{
				foreach (string line in File.ReadLines(path))
				{
					if (line.IndexOf("PersonaName", StringComparison.OrdinalIgnoreCase) < 0)
					{
						continue;
					}
					string[] parts = line.Split(new char[1] { '\t' }, StringSplitOptions.RemoveEmptyEntries);
					for (int i = parts.Length - 1; i >= 0; i--)
					{
						string value = parts[i].Trim('"');
						if (!string.IsNullOrEmpty(value) && !value.Equals("PersonaName", StringComparison.OrdinalIgnoreCase))
						{
							return value;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log("Não foi possível ler o nick de " + steamId + ": " + ex.Message);
			}
			return "Desconhecido";
		}

		private string GetAvatarUrl(string steamId64)
		{
			try
			{
				using (WebClient client = new WebClient())
				{
					client.Headers[HttpRequestHeader.UserAgent] = "Dota2ConfigCloner";
					XmlDocument document = new XmlDocument();
					document.LoadXml(client.DownloadString("https://steamcommunity.com/profiles/" + steamId64 + "?xml=1"));
					XmlNode node = document.SelectSingleNode("//avatarFull");
					if (node != null && node.InnerText.Trim().StartsWith("http"))
					{
						return node.InnerText.Trim();
					}
					Log("Perfil privado ou sem avatar: " + steamId64);
				}
			}
			catch (Exception ex)
			{
				Log("Erro ao buscar avatar: " + ex.Message);
			}
			return null;
		}

		// Devolve uma copia solta, sem prender o arquivo nem o stream.
		private static Image ImageFromBytes(byte[] bytes)
		{
			using (MemoryStream stream = new MemoryStream(bytes))
			{
				using (Image image = Image.FromStream(stream))
				{
					return new Bitmap(image);
				}
			}
		}

		private Image LoadAvatar(string steamId64)
		{
			if (string.IsNullOrEmpty(steamId64))
			{
				return null;
			}
			try
			{
				string file = Path.Combine(cacheDir, "avatars", steamId64 + ".jpg");
				if (File.Exists(file) && (DateTime.Now - File.GetLastWriteTime(file)).TotalHours < 24.0)
				{
					return ImageFromBytes(File.ReadAllBytes(file));
				}
				string url = GetAvatarUrl(steamId64);
				if (url == null)
				{
					return null;
				}
				using (WebClient client = new WebClient())
				{
					client.Headers[HttpRequestHeader.UserAgent] = "Dota2ConfigCloner";
					byte[] bytes = client.DownloadData(url);
					Image image = ImageFromBytes(bytes);
					Directory.CreateDirectory(Path.GetDirectoryName(file));
					File.WriteAllBytes(file, bytes);
					return image;
				}
			}
			catch (Exception ex)
			{
				Log("Erro ao carregar avatar: " + ex.Message);
				return null;
			}
		}

		private async void UpdateAvatarAsync(AccountCard card, string steamId64)
		{
			card.Picture.Image = defaultAvatar;
			Image avatar = await Task.Run(() => LoadAvatar(steamId64));
			// A selecao pode ter mudado enquanto o avatar baixava.
			if (avatar != null && !IsDisposed && card.Account != null && card.Account.SteamId64 == steamId64)
			{
				card.Picture.Image = avatar;
			}
		}

		// Roda o trabalho fora da tela, com os botoes travados.
		private async void RunBusy(string status, string done, Action work, Action after = null)
		{
			isBusy = true;
			btnBrowseSteam.Enabled = false;
			btnRefresh.Enabled = false;
			progressBar.Visible = true;
			statusLabel.Text = status;
			UpdateState();
			string error = null;
			try
			{
				await Task.Run(work);
			}
			catch (Exception ex)
			{
				error = ex.Message;
			}
			isBusy = false;
			btnBrowseSteam.Enabled = true;
			btnRefresh.Enabled = true;
			progressBar.Visible = false;
			if (error == null && after != null)
			{
				after();
			}
			UpdateState();
			if (error == null)
			{
				statusLabel.Text = done;
				Log(done);
			}
			else
			{
				statusLabel.Text = "Falhou. Veja os detalhes.";
				Log("ERRO: " + error);
				ShowDetails(true);
				MessageBox.Show(this, error + "\n\nFeche o Dota 2 e a Steam e tente de novo.", "Não foi possível concluir", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private void MakeBackup(AccountCard card)
		{
			SteamAccount account = card.Account;
			if (isBusy || account == null)
			{
				return;
			}
			string userdata = steamUserdataPath;
			if (!BackupService.HasConfigs(Path.Combine(userdata, account.SteamId, "570")))
			{
				MessageBox.Show(this, account.Nick + " ainda não tem configurações do Dota 2 para guardar.", "Nada para guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			RunBusy("Fazendo backup...", "Backup de " + account.Nick + " criado", delegate
			{
				BackupService.Create(backupDir, userdata, account.SteamId, account.Nick, BackupService.Manual);
			});
		}

		private void RestoreBackup(AccountCard card)
		{
			SteamAccount account = card.Account;
			if (isBusy || account == null || account.BaseFolder != null)
			{
				return;
			}
			List<BackupInfo> backups = BackupService.List(backupDir, account.SteamId);
			if (backups.Count == 0)
			{
				return;
			}
			BackupInfo chosen;
			using (BackupDialog dialog = new BackupDialog(account.Nick, backups))
			{
				if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Selected == null)
				{
					return;
				}
				chosen = dialog.Selected;
			}
			string question = "Voltar as configurações de " + account.Nick + " para como estavam em " + chosen.Date.ToString("dd/MM/yyyy HH:mm") + "?\n\nO estado atual será guardado em um novo backup.";
			if (MessageBox.Show(this, question, "Restaurar backup", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
			{
				return;
			}
			string userdata = steamUserdataPath;
			RunBusy("Restaurando...", "Backup de " + account.Nick + " restaurado", delegate
			{
				BackupService.Restore(backupDir, userdata, account.SteamId, account.Nick, chosen);
			});
		}

		private void BtnBrowseSteam_Click(object sender, EventArgs e)
		{
			using (FolderBrowserDialog dialog = new FolderBrowserDialog())
			{
				dialog.Description = "Selecione a pasta Steam\\userdata";
				dialog.ShowNewFolderButton = false;
				if (!string.IsNullOrEmpty(steamUserdataPath) && Directory.Exists(steamUserdataPath))
				{
					dialog.SelectedPath = steamUserdataPath;
				}
				if (dialog.ShowDialog(this) == DialogResult.OK)
				{
					SetSteamPath(dialog.SelectedPath);
				}
			}
		}

		private void BtnOpenBackups_Click(object sender, EventArgs e)
		{
			try
			{
				Directory.CreateDirectory(backupDir);
				Process.Start("explorer.exe", "\"" + backupDir + "\"");
			}
			catch (Exception ex)
			{
				Log("ERRO: " + ex.Message);
			}
		}

		private void BtnCopiar_Click(object sender, EventArgs e)
		{
			SteamAccount from = origem.Account;
			SteamAccount to = destino.Account;
			if (isBusy || from == null || to == null || (from.BaseFolder == null && from.SteamId == to.SteamId))
			{
				return;
			}
			string userdata = steamUserdataPath;
			string source = from.BaseFolder ?? Path.Combine(userdata, from.SteamId, "570");
			string target = Path.Combine(userdata, to.SteamId, "570");
			if (!BackupService.HasConfigs(source))
			{
				MessageBox.Show(this, from.Nick + " não tem configurações do Dota 2 para copiar.", "Nada para copiar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			using (ConfirmDialog dialog = new ConfirmDialog(origem.Picture.Image, destino.Picture.Image, from.BaseFolder != null ? "Config base (" + from.Nick + ")" : from.Nick, to.Nick, from.SteamId, to.SteamId))
			{
				if (dialog.ShowDialog(this) != DialogResult.Yes)
				{
					Log("Cópia cancelada.");
					return;
				}
			}
			RunBusy("Copiando...", "Configurações copiadas. Reinicie o Dota 2.", delegate
			{
				// Se o backup falhar, a copia nem comeca.
				BackupInfo backup = BackupService.Create(backupDir, userdata, to.SteamId, to.Nick, BackupService.BeforeCopy);
				Log(backup != null ? "Backup do destino criado." : "O destino ainda não tinha configurações.");
				foreach (string folder in new string[] { "local", "remote" })
				{
					string src = Path.Combine(source, folder);
					if (Directory.Exists(src))
					{
						BackupService.CopyDirectory(src, Path.Combine(target, folder));
						Log("Pasta " + folder + " copiada.");
					}
					else
					{
						Log("A origem não tem a pasta " + folder + ".");
					}
				}
			}, delegate
			{
				// Abre depois que a tela ja voltou ao normal.
				BeginInvoke((Action)delegate
				{
					using (SuccessDialog dialog = new SuccessDialog(from.BaseFolder != null ? "Config base" : from.Nick, to.Nick))
					{
						dialog.ShowDialog(this);
					}
				});
			});
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			if (isBusy)
			{
				// Fechar no meio deixaria os arquivos pela metade.
				e.Cancel = true;
				return;
			}
			base.OnFormClosing(e);
		}
	}
}
