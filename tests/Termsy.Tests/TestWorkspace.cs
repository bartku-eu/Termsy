using Termsy.Core;
namespace Termsy.Tests;
static class TestWorkspace
{
    public static Workspace Create()
    {
        var w=new Workspace();
        foreach(var host in new Host[]{new("Home Lab","192.168.1.10","bartosz",Favorite:true),new("Prod Server","prod.example.com","root",Favorite:true),new("NAS","192.168.1.20","admin",Favorite:true),new("Dev Server","dev.example.com","bartosz"),new("Staging","staging.example.com","deploy"),new("Debian","192.168.1.50","bartosz")}) w.SaveHostAsync(host).GetAwaiter().GetResult();
        return w;
    }
}
