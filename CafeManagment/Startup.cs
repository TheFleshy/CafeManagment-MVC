using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(CafeManagment.Startup))]
namespace CafeManagment
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
