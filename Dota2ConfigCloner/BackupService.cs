using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Dota2ConfigCloner
{
	public class BackupInfo
	{
		public string FolderPath { get; set; }

		public DateTime Date { get; set; }

		public string Reason { get; set; }

		public override string ToString()
		{
			string label = "feito por você";
			if (Reason == BackupService.BeforeCopy)
			{
				label = "automático, antes de copiar";
			}
			else if (Reason == BackupService.BeforeRestore)
			{
				label = "automático, antes de restaurar";
			}
			return Date.ToString("dd/MM/yyyy HH:mm:ss") + "   " + label;
		}
	}

	// Copia e devolve as pastas 570\local e 570\remote de uma conta.
	public static class BackupService
	{
		public const string Manual = "manual";

		public const string BeforeCopy = "antes-de-copiar";

		public const string BeforeRestore = "antes-de-restaurar";

		private const string DateFormat = "yyyy-MM-dd_HH-mm-ss-fff";

		private const string Incomplete = ".incompleto";

		private const string Staged = ".d2sync-novo";

		private const string Previous = ".d2sync-antigo";

		private static readonly string[] Folders = new string[] { "local", "remote" };

		// Nome da pasta da conta: "Nick (id)". So o id e usado para reencontrar.
		private static string AccountFolder(string nick, string steamId)
		{
			string clean = nick ?? "";
			foreach (char invalid in Path.GetInvalidFileNameChars())
			{
				clean = clean.Replace(invalid, '_');
			}
			clean = clean.Trim();
			if (clean.Length > 40)
			{
				clean = clean.Substring(0, 40).Trim();
			}
			if (clean.Length == 0)
			{
				clean = "Sem nick";
			}
			return clean + " (" + steamId + ")";
		}

		// Todas as pastas da conta, mesmo que o nick tenha mudado.
		private static List<string> AccountFolders(string backupRoot, string steamId)
		{
			List<string> result = new List<string>();
			if (!Directory.Exists(backupRoot))
			{
				return result;
			}
			foreach (string path in Directory.GetDirectories(backupRoot))
			{
				string name = Path.GetFileName(path);
				// O nome so com o id e o formato antigo.
				if (name == steamId || name.EndsWith(" (" + steamId + ")", StringComparison.Ordinal))
				{
					result.Add(path);
				}
			}
			return result;
		}

		// Retorna null quando a conta nao tem nada para guardar.
		public static BackupInfo Create(string backupRoot, string userdata, string steamId, string nick, string reason)
		{
			string dota = Path.Combine(userdata, steamId, "570");
			if (!HasConfigs(dota))
			{
				return null;
			}
			DateTime now = DateTime.Now;
			string name = now.ToString(DateFormat, CultureInfo.InvariantCulture) + "_" + reason;
			string final = Path.Combine(backupRoot, AccountFolder(nick, steamId), name);
			// So vira backup valido depois que tudo foi copiado.
			string temp = final + Incomplete;
			Directory.CreateDirectory(temp);
			foreach (string folder in Folders)
			{
				string source = Path.Combine(dota, folder);
				if (Directory.Exists(source))
				{
					CopyDirectory(source, Path.Combine(temp, folder));
				}
			}
			Directory.Move(temp, final);
			BackupInfo info = new BackupInfo();
			info.FolderPath = final;
			info.Date = now;
			info.Reason = reason;
			return info;
		}

		// Do mais novo para o mais antigo.
		public static List<BackupInfo> List(string backupRoot, string steamId)
		{
			List<BackupInfo> result = new List<BackupInfo>();
			foreach (string accountDir in AccountFolders(backupRoot, steamId))
			{
				foreach (string path in Directory.GetDirectories(accountDir))
				{
					string name = Path.GetFileName(path);
					DateTime date;
					if (name.EndsWith(Incomplete) || name.Length <= DateFormat.Length + 1 || !DateTime.TryParseExact(name.Substring(0, DateFormat.Length), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
					{
						continue;
					}
					BackupInfo info = new BackupInfo();
					info.FolderPath = path;
					info.Date = date;
					info.Reason = name.Substring(DateFormat.Length + 1);
					result.Add(info);
				}
			}
			result.Sort(delegate(BackupInfo a, BackupInfo b)
			{
				return b.Date.CompareTo(a.Date);
			});
			return result;
		}

		// Deixa a conta exatamente como estava no backup. Antes, guarda o estado atual.
		public static void Restore(string backupRoot, string userdata, string steamId, string nick, BackupInfo backup)
		{
			if (!HasConfigs(backup.FolderPath))
			{
				throw new IOException("O backup está vazio ou não existe mais.");
			}
			Create(backupRoot, userdata, steamId, nick, BeforeRestore);
			string dota = Path.Combine(userdata, steamId, "570");
			Directory.CreateDirectory(dota);

			// Prepara tudo antes de tocar nas pastas atuais.
			foreach (string folder in Folders)
			{
				string staged = Path.Combine(dota, folder + Staged);
				DeleteDirectory(staged);
				DeleteDirectory(Path.Combine(dota, folder + Previous));
				string source = Path.Combine(backup.FolderPath, folder);
				if (Directory.Exists(source))
				{
					CopyDirectory(source, staged);
				}
			}

			List<string> touched = new List<string>();
			try
			{
				foreach (string folder in Folders)
				{
					string target = Path.Combine(dota, folder);
					string staged = target + Staged;
					if (Directory.Exists(target))
					{
						Directory.Move(target, target + Previous);
					}
					touched.Add(target);
					if (Directory.Exists(staged))
					{
						Directory.Move(staged, target);
					}
				}
			}
			catch
			{
				// Volta as pastas que ja tinham sido trocadas.
				foreach (string target in touched)
				{
					if (Directory.Exists(target))
					{
						Directory.Move(target, target + Staged);
					}
					if (Directory.Exists(target + Previous))
					{
						Directory.Move(target + Previous, target);
					}
				}
				throw;
			}

			foreach (string folder in Folders)
			{
				DeleteDirectory(Path.Combine(dota, folder + Previous));
			}
		}

		public static bool HasConfigs(string dir)
		{
			foreach (string folder in Folders)
			{
				if (Directory.Exists(Path.Combine(dir, folder)))
				{
					return true;
				}
			}
			return false;
		}

		public static void CopyDirectory(string sourceDir, string destDir)
		{
			Directory.CreateDirectory(destDir);
			DirectoryInfo source = new DirectoryInfo(sourceDir);
			foreach (FileInfo file in source.GetFiles())
			{
				file.CopyTo(Path.Combine(destDir, file.Name), true);
			}
			foreach (DirectoryInfo child in source.GetDirectories())
			{
				CopyDirectory(child.FullName, Path.Combine(destDir, child.Name));
			}
		}

		public static void DeleteDirectory(string path)
		{
			if (!Directory.Exists(path))
			{
				return;
			}
			// Arquivos marcados como somente leitura impedem a exclusao.
			foreach (string file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
			{
				File.SetAttributes(file, FileAttributes.Normal);
			}
			Directory.Delete(path, true);
		}
	}
}
