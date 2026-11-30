using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(FYP_Portal.App_Start.Startup))]
namespace FYP_Portal.App_Start
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
