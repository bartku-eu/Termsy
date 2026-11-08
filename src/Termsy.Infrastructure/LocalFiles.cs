using System.Security.Cryptography;
using System.Text;
namespace Termsy.Infrastructure;
public static class LocalFiles
{
    public static string DirectoryPath => Path.Combine(OperatingSystem.IsWindows() ? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) : Environment.GetEnvironmentVariable("XDG_CONFIG_HOME") is {Length:>0} xdg && Path.IsPathRooted(xdg) ? xdg : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".config"),"Termsy");
    public static FileStream Lock(string path)
    {
        var directory=Path.GetDirectoryName(path)!;Directory.CreateDirectory(directory);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(directory,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        return new FileStream(path+".lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
    }
    public static string? Read(string path) => File.Exists(path)?File.ReadAllText(path,Encoding.UTF8):null;
    public static string? Fingerprint(string? value) => value is null?null:Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    public static void WriteAtomic(string path,string content)
    {
        var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try {
            using(var file=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None,4096,FileOptions.WriteThrough)) {
                if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temp,UnixFileMode.UserRead|UnixFileMode.UserWrite);
                var bytes=Encoding.UTF8.GetBytes(content);file.Write(bytes);file.Flush(true);
            }
            File.Move(temp,path,true);
        } finally {if(File.Exists(temp))File.Delete(temp);}
    }
    public static void Backup(string path,int schema)
    {
        var backup=path+".schema"+schema+".bak";
        if(!File.Exists(backup)) {File.Copy(path,backup);if(!OperatingSystem.IsWindows())File.SetUnixFileMode(backup,UnixFileMode.UserRead|UnixFileMode.UserWrite);}
    }
}
