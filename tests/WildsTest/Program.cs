using Kithlight.Core;
int fail = 0; void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n} {i}"); if (!ok) fail++; } string only = Environment.GetEnvironmentVariable("ONLY") ?? "";
if (only is "" or "land") LandTest.Run(Check); if (only is "" or "live") LiveTest.Run(Check); if (only is "" or "files") FilesTest.Run(Check); if (only is "" or "hour") HourTest.Run(Check);
Console.WriteLine(fail == 0 ? "ALL PASS" : $"{fail} FAILED"); return fail;
