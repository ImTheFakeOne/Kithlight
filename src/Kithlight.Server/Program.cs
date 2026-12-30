using Kithlight.Core.Net;
string Arg(string n, string d) { int i = Array.IndexOf(args, n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : d; }
if (!int.TryParse(Arg("--port", "47800"), out int port) || !int.TryParse(Arg("--max", "200"), out int max)) { Console.WriteLine("Usage: dotnet Kithlight.Server.dll [--port 47800] [--password secret] [--max 200]"); return 1; }
using var s = new WorldServer(port, Arg("--password", ""), max); s.Log += m => Console.WriteLine($"{DateTime.Now:HH:mm:ss} {m}"); s.Start();
var stop = new ManualResetEventSlim(); Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Set(); }; AppDomain.CurrentDomain.ProcessExit += (_, _) => stop.Set(); stop.Wait(); return 0;
