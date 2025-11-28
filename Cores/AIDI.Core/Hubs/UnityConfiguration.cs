using AIDI.Core.Services.Users;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using Microsoft.AspNet.SignalR.Hubs;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;
using Unity.Lifetime;

namespace AIDI.Core.Hubs
{
    public class UnityConfiguration
    {
        #region Unity Container
        private static Lazy<IUnityContainer> container = new Lazy<IUnityContainer>(() =>
        {
            var container = new UnityContainer();
            RegisterTypes(container);
            return container;
        });

        public static IUnityContainer GetConfiguredContainer()
        {
            return container.Value;
        }
        #endregion

        public static void RegisterTypes(IUnityContainer container)
        {
            // container.RegisterType<IExampleHub, ExampleHub>(new ContainerControlledLifetimeManager());

            container.RegisterType<IHubActivator, UnityHubActivator>(new ContainerControlledLifetimeManager());

            container.RegisterType<IAIDIContext, AIDIContext>();

            container.RegisterType<IUserService, UserService>();

        }
    }
}
