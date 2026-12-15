using ParticleOverdrive.Misc;
using System.Collections;
using System.Linq;
using UnityEngine;
using Zenject;

namespace ParticleOverdrive.Controllers;

internal class DustParticleController : IInitializable
{
    private readonly ParticleConfig config;
    private readonly ICoroutineStarter coroutineStarter;
    
    private DustParticleController(
        ParticleConfig config,
        ICoroutineStarter coroutineStarter,
        [InjectOptional] EnvironmentSceneSetupData? environmentData)
    {
        this.config = config;
        this.coroutineStarter = coroutineStarter;
        dustParticlesName = environmentData?.environmentSerializedName switch
        {
            "BritneyEnvironment" => "DustBritney",
            _ => "DustPS"
        };
    }

    private static string? dustParticlesName;
    private static ParticleSystem? dustPS;

    public void Initialize()
    {
        // only has to be done in a coroutine because of MultiPlayer being like a frame too early...
        coroutineStarter.StartCoroutine(InitializeCoroutine());
    }

    private static readonly float StartTime = Time.time;
    private readonly WaitUntil waitForParticleSystem = new(() =>
    {
        dustPS = Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)
            .FirstOrDefault(p => p.name == dustParticlesName);
        return dustPS != null || Time.time - StartTime >= 1f;
    });
    
    private IEnumerator InitializeCoroutine()
    {
        yield return waitForParticleSystem;
        if (dustPS != null) dustPS.gameObject.SetActive(config.DustParticles);
    }
}