using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Axure.DocumentAPI;
using Axure.Generators.Generators;
using Axure.Platform;
using Axure.Platform.Win32;

internal static class ExportAxureHtml
{
    private sealed class QuietExportServices : WxPlatformServices
    {
        public override void OpenPrototype(string url, Axure.Platform.Browser browser)
        {
            Console.WriteLine("Skipped automatic browser launch (local HTML export).");
        }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        string installation = args[0];
        AppDomain.CurrentDomain.AssemblyResolve += (sender, request) =>
        {
            string path = Path.Combine(installation, new AssemblyName(request.Name).Name + ".dll");
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        };
        Environment.SetEnvironmentVariable("PATH", installation + ";" + Environment.GetEnvironmentVariable("PATH"));
        try
        {
            Export(installation, args[1], args[2]);
            Console.WriteLine("Exported " + args[2]);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void Export(string installation, string source, string output)
    {
        System.Windows.Forms.Application.EnableVisualStyles();
        Axure.Platform.Win32.Direct2d.Dx.Init();
        AxPlatform.RegisterPlatformInformation(new W32PlatformInformation());
        AxPlatform.RegisterPlatformServiceProvider(new QuietExportServices());
        var appFiles = AxPlatform.ApplicationFiles;
        appFiles.GetType().GetProperty("StartupPath").GetSetMethod(true).Invoke(appFiles, new object[] { installation });
        appFiles.Initialize();
        lk.a(new abf());

        // The internal names below apply to Axure RP 9.0.0.3665.
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        var document = RPDocument.Load(source);
        var fileField = typeof(RPDocument).GetFields(flags).Single(field => field.FieldType == typeof(ach));
        var file = (ach)fileField.GetValue(document);
        var rootMethod = typeof(ach).GetMethods(flags).Single(method =>
            method.Name == "a" && method.ReturnType == typeof(oj) && method.GetParameters().Length == 0);
        var configuration = new on((x3)rootMethod.Invoke(file, null));
        typeof(on).GetMethod("e", flags, null, new[] { typeof(string) }, null)
            .Invoke(configuration, new object[] { output });
        Directory.CreateDirectory(output);
        if (!new HtmlPrototypeGenerator(configuration).Generate(file))
            throw new InvalidOperationException("Axure did not finish generating HTML.");
    }
}
