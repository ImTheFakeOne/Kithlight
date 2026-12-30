using System.Net; using System.Net.Sockets; using System.Runtime.InteropServices; using System.Security.Cryptography; using Kithlight.Core.Net;

const string Help = """
    A Kithlight world for your friends to meet in.

    Usage: dotnet Kithlight.Server.dll [options]

      --port <number>          Port to listen on, 1 to 65535. Default 47800.
      --password <text>        What friends type to join. Better kept in a file or in the KITHLIGHT_PASSWORD
                               environment variable, since other people on this computer can see command lines.
      --password-file <path>   Read the password from the first line of this file.
      --open                   Let anyone in without a password.
      --max <number>           Most Keepers at once, 2 to 1000. Default 200.
      --per-address <number>   Most connections from one home, 1 to 1000. Default 8.
      --bind <address>         Listen on one address only, such as 127.0.0.1. Default: every address, IPv4 and IPv6.
      --data <folder>          Where the world keeps its files. Default: kithlight-world in the current folder.
      --quiet                  Only report problems.
      --help                   Show this.

    Without a password or --open, one is made up the first time and kept in password.txt in the data folder.
    The data folder also holds trades.log, which lets trades finish properly after a crash. Keep it.
    The log shows character names, never addresses or passwords. The connection is not encrypted.
    Stop it with Ctrl+C.
    """;

string? password = Environment.GetEnvironmentVariable("KITHLIGHT_PASSWORD"), passwordFile = null, bind = null; string data = "kithlight-world"; int port = 47800, max = 200, perAddress = 8; bool open = false, quiet = false;
int Wrong(string s) { Console.Error.WriteLine($"{s}\nTry --help."); return 2; }
for (int i = 0; i < args.Length; i++)
{
    string a = args[i]; if (a is "--help" or "-h" or "-?" or "/?") { Console.WriteLine(Help); return 0; } if (a == "--open") { open = true; continue; } if (a == "--quiet") { quiet = true; continue; }
    if (a is not ("--port" or "--password" or "--password-file" or "--max" or "--per-address" or "--bind" or "--data")) return Wrong($"Unknown option {a}."); if (++i >= args.Length) return Wrong($"{a} needs a value."); string v = args[i];
    bool Number(int from, int to, out int n) => int.TryParse(v, out n) && n >= from && n <= to;
    switch (a)
    {
        case "--port": if (!Number(1, 65535, out port)) return Wrong("--port must be 1 to 65535."); break; case "--max": if (!Number(2, 1000, out max)) return Wrong("--max must be 2 to 1000."); break; case "--per-address": if (!Number(1, 1000, out perAddress)) return Wrong("--per-address must be 1 to 1000."); break;
        case "--password": password = v; break; case "--password-file": passwordFile = v; break; case "--bind": bind = v; break; case "--data": data = v; break;
    }
}
IPAddress? address = null; if (bind is not null && !IPAddress.TryParse(bind, out address)) return Wrong("--bind needs an address such as 127.0.0.1 or ::1.");
void Say(string m) { if (!quiet) Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {m}"); }
try
{
    data = Path.GetFullPath(data); Directory.CreateDirectory(data); if (passwordFile is not null) password = File.ReadLines(passwordFile).FirstOrDefault()?.Trim() ?? "";
    if (open) { if (!string.IsNullOrEmpty(password)) return Wrong("Choose either a password or --open."); password = ""; Say("No password: anyone who knows the address can join."); }
    else if (string.IsNullOrEmpty(password))
    {
        string kept = Path.Combine(data, "password.txt"); if (File.Exists(kept)) password = File.ReadLines(kept).FirstOrDefault()?.Trim();
        if (string.IsNullOrEmpty(password))
        {
            password = RandomNumberGenerator.GetString("abcdefghjkmnpqrstuvwxyz23456789", 12); var how = new FileStreamOptions { Mode = FileMode.Create, Access = FileAccess.Write }; if (!OperatingSystem.IsWindows()) how.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            using var f = new StreamWriter(kept, how); f.WriteLine(password);
        }
        Say($"Friends need the password in {kept}");
    }
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { Console.Error.WriteLine($"Can't use those files: {e.Message}"); return 1; }

using var stop = new ManualResetEventSlim(); void Close(PosixSignalContext c) { c.Cancel = true; stop.Set(); }
using var s1 = PosixSignalRegistration.Create(PosixSignal.SIGINT, Close); using var s2 = PosixSignalRegistration.Create(PosixSignal.SIGTERM, Close); using var s3 = PosixSignalRegistration.Create(PosixSignal.SIGHUP, Close);
using var world = new WorldServer(port, password!, max) { PerIp = perAddress, Bind = address, LedgerPath = Path.Combine(data, "trades.log") }; world.Log += Say;
try { world.Start(); } catch (SocketException e) { Console.Error.WriteLine(e.SocketErrorCode switch { SocketError.AddressAlreadyInUse => $"Port {port} is already in use. Is another world running?", SocketError.AccessDenied => $"This computer doesn't let you use port {port}. Try one above 1024.", _ => $"Can't listen there: {e.Message}" }); return 1; }
stop.Wait(); world.Stop(); return 0;
