using IPA;
using SiraUtil.Extras;
using SiraUtil.Objects.Beatmap;
using SiraUtil.Objects.Beatmap.Debris;
using SiraUtil.Sabers;
using SiraUtil.Suite.Installers;
using SiraUtil.Suite.Tests.Installers;
using SiraUtil.Suite.Tests.Sabers;
using SiraUtil.Suite.Tests.Web;
using SiraUtil.Zenject;
using UnityEngine;
using IPALogger = IPA.Logging.Logger;

namespace SiraUtil.Suite
{
    [Plugin(RuntimeOptions.DynamicInit), NoEnableDisable]
    public class Plugin
    {
        internal static IPALogger Log { get; set; } = null!;

        [Init]
        public Plugin(IPALogger logger, Zenjector zenjector)
        {
            Log = logger;
            zenjector.UseAutoBinder();
            zenjector.Install<GenericCustomInstaller>(Location.Menu);
            zenjector.Install<MonoCustomInstaller>(Location.Tutorial);
            zenjector.Install<OtherCustomInstaller, GameplayCoreInstaller>();
            zenjector.Install<ParameterCustomInstaller>(Location.App, logger);
            zenjector.InstallAsyncInstaller<GenericAsyncInstaller>(Location.App);

            zenjector.Install(Location.Menu, Container => { });
            zenjector.Install<MainSettingsMenuViewControllersInstaller>(Container => { });

            zenjector.Expose<FlickeringNeonSign>();
            zenjector.Mutate<PlatformLeaderboardViewController>((ctx, plvc) => { });

            zenjector.Install<AffinityTestInstaller>(Location.App);
            zenjector.UseLogger(logger);
            zenjector.UseHttpService();

            zenjector.UseSiraSync(Web.SiraSync.SiraSyncServiceType.GitHub, "Auros", "SiraUtil");
            zenjector.Install(Location.Menu, Container => Container.BindInterfacesTo<WebTest>().AsSingle());

            zenjector.Install(Location.Player | Location.Tutorial, Container =>
            {
                Container.BindInterfacesTo<SpawnDefaultSabersTest>().AsSingle();

                Container.BindInterfacesTo<SpawnFullSaberTest>().AsSingle();
                Container.BindInstance(SaberModelRegistration.Create<TestSaberModelController>(100));

                Container.RegisterRedecorator(new BasicNoteRegistration(Create2, 20));
                Container.RegisterRedecorator(new NormalNoteDebrisHDRegistration(Create3, 20));
                Container.RegisterRedecorator(new NormalNoteDebrisLWRegistration(Create3, 20));
            });
            zenjector.Install(Location.ConnectedPlayer, Container =>
            {
                Container.RegisterRedecorator(new ConnectedPlayerNoteRegistration(Create));
            });
        }

        private NoteDebris Create3(NoteDebris before)
        {
            Log.Info("hii :3");

            Transform t = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            t.SetParent(before.transform.GetChild(0));
            t.localPosition = Vector3.zero;
            t.localScale = new Vector3(0.5f, 0.5f, 0.5f);

            AddToPropertyBlockController(before, t);

            return before;
        }

        private GameNoteController Create2(GameNoteController before)
        {
            Log.Info("ASEklsgkjpesrg");

            Transform t = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            t.SetParent(before.transform.GetChild(0));
            t.localPosition = Vector3.zero;
            t.localScale = new Vector3(0.05f, 0.05f, 0.6f);

            AddToPropertyBlockController(before, t);

            return before;
        }

        private MultiplayerConnectedPlayerGameNoteController Create(MultiplayerConnectedPlayerGameNoteController before)
        {
            Log.Info("hello");

            Transform t = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            t.transform.SetParent(before.transform.GetChild(0));
            t.transform.localPosition = new Vector3(0f, 0f, 0);
            t.transform.localScale *= 3f;

            AddToPropertyBlockController(before, t);

            return before;
        }

        private static void AddToPropertyBlockController(Component before, Transform transform)
        {
            MaterialPropertyBlockController controller = before.GetComponentInChildren<MaterialPropertyBlockController>(true);
            Renderer renderer = transform.GetComponent<Renderer>();
            renderer.sharedMaterial = controller._renderers[0].sharedMaterial;
            controller._renderers = [.. controller._renderers, renderer];
        }
    }
}