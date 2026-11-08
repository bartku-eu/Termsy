using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Termsy.Core;
namespace Termsy.Infrastructure;
public static class PlatformSecretStore
{
    public static ISecretStore Create() => OperatingSystem.IsWindows()?new WindowsSecretStore():OperatingSystem.IsLinux()?new LinuxSecretStore():new UnavailableSecretStore();
}
public class WindowsSecretStore : ISecretStore
{
    static string Target(Guid id)=>"Termsy/"+id.ToString("D");
    public Task StoreAsync(Guid id,string secret,CancellationToken cancellationToken=default) => Task.Run(()=> {
        if(!OperatingSystem.IsWindows())throw new SecretStoreUnavailableException();
        var bytes=Encoding.Unicode.GetBytes(secret);IntPtr buffer=IntPtr.Zero;
        try {
            if(bytes.Length>2560)throw new SecretStoreUnavailableException();
            buffer=Marshal.AllocCoTaskMem(bytes.Length);Marshal.Copy(bytes,0,buffer,bytes.Length);
            var credential=new Credential {Type=1,TargetName=Target(id),CredentialBlobSize=(uint)bytes.Length,CredentialBlob=buffer,Persist=2,UserName="Termsy"};
            if(!CredWriteW(ref credential,0))throw new SecretStoreUnavailableException();
        } finally {if(buffer!=IntPtr.Zero){Marshal.Copy(new byte[bytes.Length],0,buffer,bytes.Length);Marshal.FreeCoTaskMem(buffer);}CryptographicOperations.ZeroMemory(bytes);}
    },cancellationToken);
    public Task<string?> ReadAsync(Guid id,CancellationToken cancellationToken=default) => Task.Run(()=> {
        if(!OperatingSystem.IsWindows())throw new SecretStoreUnavailableException();
        if(!CredReadW(Target(id),1,0,out var pointer)) {if(Marshal.GetLastWin32Error()==1168)return null;throw new SecretStoreUnavailableException();}
        try {var cred=Marshal.PtrToStructure<Credential>(pointer);if(cred.CredentialBlobSize>2560)throw new SecretStoreUnavailableException();return Marshal.PtrToStringUni(cred.CredentialBlob,(int)cred.CredentialBlobSize/2);}finally{CredFree(pointer);}
    },cancellationToken);
    public Task DeleteAsync(Guid id,CancellationToken cancellationToken=default) => Task.Run(()=> {
        if(!OperatingSystem.IsWindows()||(!CredDeleteW(Target(id),1,0)&&Marshal.GetLastWin32Error()!=1168))throw new SecretStoreUnavailableException();
    },cancellationToken);
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Credential
    {
        public uint Flags,Type;[MarshalAs(UnmanagedType.LPWStr)] public string TargetName;
        public IntPtr Comment;public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
        public uint CredentialBlobSize;public IntPtr CredentialBlob;public uint Persist,AttributeCount;public IntPtr Attributes,TargetAlias;
        [MarshalAs(UnmanagedType.LPWStr)]public string UserName;
    }
    [DllImport("advapi32.dll",CharSet=CharSet.Unicode,SetLastError=true)][return:MarshalAs(UnmanagedType.Bool)]static extern bool CredWriteW(ref Credential credential,uint flags);
    [DllImport("advapi32.dll",CharSet=CharSet.Unicode,SetLastError=true)][return:MarshalAs(UnmanagedType.Bool)]static extern bool CredReadW(string target,uint type,uint flags,out IntPtr credential);
    [DllImport("advapi32.dll",CharSet=CharSet.Unicode,SetLastError=true)][return:MarshalAs(UnmanagedType.Bool)]static extern bool CredDeleteW(string target,uint type,uint flags);
    [DllImport("advapi32.dll")]static extern void CredFree(IntPtr pointer);
}
public class LinuxSecretStore : ISecretStore
{
    public async Task StoreAsync(Guid id,string secret,CancellationToken cancellationToken=default) {await RunAsync("store",id,secret,cancellationToken);}
    public async Task<string?> ReadAsync(Guid id,CancellationToken cancellationToken=default) => await RunAsync("lookup",id,null,cancellationToken);
    public async Task DeleteAsync(Guid id,CancellationToken cancellationToken=default) {await RunAsync("clear",id,null,cancellationToken);}
    static async Task<string?> RunAsync(string operation,Guid id,string? secret,CancellationToken cancellationToken)
    {
        // Fixed absolute executable paths prevent PATH replacement from intercepting secrets.
        var executable=new[]{"/usr/bin/secret-tool","/bin/secret-tool"}.FirstOrDefault(File.Exists);
        if(!OperatingSystem.IsLinux()||executable is null)throw new SecretStoreUnavailableException();
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);timeout.CancelAfter(TimeSpan.FromSeconds(15));
        var start=new ProcessStartInfo(executable) {UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardInputEncoding=new UTF8Encoding(false),StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8};
        start.ArgumentList.Add(operation);if(operation=="store")start.ArgumentList.Add("--label=Termsy SSH credential");
        foreach(var argument in new[]{"application","Termsy","credential",id.ToString("D")})start.ArgumentList.Add(argument);
        using var process=new Process {StartInfo=start};
        try {
            if(!process.Start())throw new SecretStoreUnavailableException();
            var output=process.StandardOutput.ReadToEndAsync(timeout.Token);var errors=process.StandardError.ReadToEndAsync(timeout.Token);
            if(secret is not null)await process.StandardInput.WriteAsync(secret.AsMemory(),timeout.Token);
            process.StandardInput.Close();await process.WaitForExitAsync(timeout.Token);
            var result=await output;var error=await errors;
            if(process.ExitCode!=0) {if(operation is "lookup" or "clear"&&process.ExitCode==1&&result.Length==0&&error.Length==0)return null;throw new SecretStoreUnavailableException();}
            // secret-tool appends a newline only for a TTY; redirected output is exact.
            return operation=="lookup"?result:null;
        } catch(Exception e) when(e is Win32Exception or IOException or OperationCanceledException) {
            try{if(!process.HasExited)process.Kill(true);}catch(InvalidOperationException){}
            throw new SecretStoreUnavailableException();
        }
    }
}
