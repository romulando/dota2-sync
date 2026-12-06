using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Dota2ConfigCloner
{
	// Copia fixa das configuracoes modelo, guardada na pasta "dotabaseconfig".
	// So muda quando a pessoa salva de novo, e pode ser levada para outro PC.
	public class BaseConfig
	{
		public const string FolderName = "dotabaseconfig";

		private const string InfoFile = "info.txt";

		private const int MaxDepth = 4;

		private const int MaxFolders = 3000;

		public string FolderPath { get; set; }

		public string SteamId { get; set; }

		public string Nick { get; set; }

		public string Date { get; set; }

		// Pasta userdata de onde a base saiu. Pode nao existir em outro PC.
		public string Userdata { get; set; }

		// Procura na pasta do app e nas subpastas. A mais proxima vence.
		public static BaseConfig Find(string appDir)
		{
			Queue<KeyValuePair<string, int>> queue = new Queue<KeyValuePair<string, int>>();
			queue.Enqueue(new KeyValuePair<string, int>(appDir, 0));
			int visited = 0;
			while (queue.Count > 0 && visited < MaxFolders)
			{
				KeyValuePair<string, int> current = queue.Dequeue();
				visited++;
				if (string.Equals(Path.GetFileName(current.Key), FolderName, StringComparison.OrdinalIgnoreCase) && BackupService.HasConfigs(current.Key))
				{
					return Read(current.Key);
				}
				if (current.Value >= MaxDepth)
				{
					continue;
				}
				try
				{
					string[] children = Directory.GetDirectories(current.Key);
					Array.Sort(children, StringComparer.OrdinalIgnoreCase);
					foreach (string child in children)
					{
						// Atalhos de pasta podem formar voltas sem fim.
						if ((File.GetAttributes(child) & FileAttributes.ReparsePoint) == 0)
						{
							queue.Enqueue(new KeyValuePair<string, int>(child, current.Value + 1));
						}
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (IOException)
				{
				}
			}
			return null;
		}

		private static BaseConfig Read(string folder)
		{
			string[] lines = new string[0];
			string info = Path.Combine(folder, InfoFile);
			try
			{
				if (File.Exists(info))
				{
					lines = File.ReadAllLines(info);
				}
			}
			catch (IOException)
			{
				// Sem o info.txt a base ainda pode ser copiada.
			}
			BaseConfig result = new BaseConfig();
			result.FolderPath = folder;
			result.SteamId = lines.Length > 0 ? lines[0] : "";
			result.Nick = lines.Length > 1 ? lines[1] : "sem nome";
			result.Date = lines.Length > 2 ? lines[2] : "";
			result.Userdata = lines.Length > 3 ? lines[3] : "";
			return result;
		}

		// Salva em appDir\dotabaseconfig. A base anterior vai para dentro de backups.
		public static BaseConfig Save(string appDir, string backupDir, string userdata, string steamId, string nick)
		{
			string source = Path.Combine(userdata, steamId, "570");
			if (!BackupService.HasConfigs(source))
			{
				throw new IOException(nick + " não tem configurações do Dota 2 para salvar.");
			}
			string target = Path.Combine(appDir, FolderName);
			// Monta fora do lugar final para nunca deixar uma base pela metade.
			string temp = target + ".incompleto";
			BackupService.DeleteDirectory(temp);
			Directory.CreateDirectory(temp);
			foreach (string folder in new string[] { "local", "remote" })
			{
				string from = Path.Combine(source, folder);
				if (Directory.Exists(from))
				{
					BackupService.CopyDirectory(from, Path.Combine(temp, folder));
				}
			}
			DateTime now = DateTime.Now;
			File.WriteAllLines(Path.Combine(temp, InfoFile), new string[] { steamId, nick, now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture), userdata });
			if (Directory.Exists(target))
			{
				string old = Path.Combine(backupDir, FolderName + "-antigas");
				Directory.CreateDirectory(old);
				Directory.Move(target, Path.Combine(old, now.ToString("yyyy-MM-dd_HH-mm-ss-fff", CultureInfo.InvariantCulture)));
			}
			Directory.Move(temp, target);
			return Read(target);
		}
	}
}
