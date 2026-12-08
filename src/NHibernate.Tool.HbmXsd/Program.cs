using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

namespace NHibernate.Tool.HbmXsd
{
	public class Program
	{
		private static int Main(string[] args)
		{
			var options = args.Where(a => a.StartsWith("--")).ToList();
			var paths = args.Where(a => !a.StartsWith("--")).ToList();

			if (options.Count > 1 || paths.Count > 1)
			{
				Console.Error.WriteLine("Invalid arguments: specify at most one of --legacy or --legacy-compat, and at most one target path.");
				return -1;
			}

			XmlTextNodeMode textMode;
			switch (options.SingleOrDefault())
			{
				case null:
					textMode = XmlTextNodeMode.Default;
					break;
				case "--legacy":
					textMode = XmlTextNodeMode.Legacy;
					break;
				case "--legacy-compat":
					textMode = XmlTextNodeMode.LegacyCompat;
					break;
				default:
					Console.Error.WriteLine($"Unsupported option '{options[0]}'");
					return -1;
			}

			string outFile = Path.GetFullPath(paths.Count == 0
				? Path.Combine("..", "..", "..", "..", "NHibernate", "Cfg", "MappingSchema", "Hbm.generated.cs")
				: paths[0]);
			if (!Directory.Exists(Path.GetDirectoryName(outFile)))
			{
				Console.Error.WriteLine("Invalid target path: directory does not exist.");
				Console.Error.WriteLine(outFile);
				return -1;
			}

			var currentUiCulture = new CultureInfo("en-us");
			Thread.CurrentThread.CurrentCulture = currentUiCulture;
			Thread.CurrentThread.CurrentUICulture = currentUiCulture;
			new HbmCodeGenerator(textMode).Execute(outFile);
			Console.WriteLine("Done");
			return 0;
		}
	}
}
