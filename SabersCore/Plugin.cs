using System;
using System.Reflection;
using IPA;
using IPA.Loader;
using IPA.Logging;
using SabersCore.Installers;
using SabersCore.Utilities.Common;
using SiraUtil.Zenject;

namespace SabersCore;

[Plugin(RuntimeOptions.DynamicInit), NoEnableDisable]
internal class Plugin
{
    public static Logger Log { get; private set; } = null!;
    public static PluginMetadata Metadata { get; private set; } = null!;

    [Init]
    public Plugin(Logger logger, Zenjector zenjector, PluginMetadata metadata)
    {
        Log = logger;
        Metadata = metadata;
        
        if (!LoadEmbeddedDependency("CustomSaber.dll"))
        {
            logger.Critical("Failed to load embedded dependencies. Plugin will not initialize");
            return;
        }
        
        zenjector.UseLogger(logger);
        zenjector.Install<AppInstaller>(Location.App);
        zenjector.Install<PlayerInstaller>(Location.Player);
    }

    private static bool LoadEmbeddedDependency(string name)
    {
        try
        {
            var resource = ResourceLoading.GetResource($"SabersCore.Resources.{name}");
            if (resource is []) throw new("Resource not found.");
            var assemblyName = Assembly.Load(resource).GetName();
            Log.Info($"Loaded embedded dependency: {assemblyName.Name}, {assemblyName.Version}");
            return true;
        }
        catch (Exception ex)
        {
            Log.Error($"Problem encountered when trying to load '{name}'\n{ex}");
            return false;
        }
    }
}   