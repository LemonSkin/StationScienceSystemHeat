using SystemHeat;

namespace StationScienceSystemHeat
{
    // Module to connect to System Heat without replacement
    public class ModuleStationScienceSystemHeat : PartModule
    {
        [KSPField] public string moduleID = "converter1";
        [KSPField] public string systemHeatModuleID = "heat";
        [KSPField] public float systemPower = 150f;              // kW
        [KSPField] public float systemOutletTemperature = 320f;  // K
        [KSPField] public float shutdownTemperature = 354f;      // K

        private ModuleSystemHeat heat;
        private ModuleResourceConverter converter;

        public override void OnStart(StartState state)
        {
            base.OnStart(state);
            heat = part.Modules.GetModules<ModuleSystemHeat>()
                .Find(m => m.moduleID == systemHeatModuleID);

            converter = part.Modules.GetModules<ModuleResourceConverter>()
                .Find(m => m.GetType().Name == "StationScienceModule");
        }

        public void FixedUpdate()
        {
            if (heat == null || converter == null)
                return;

            // Always show the load in editor so radiators can be sized
            bool active = HighLogic.LoadedSceneIsEditor || converter.IsActivated;

            if (HighLogic.LoadedSceneIsFlight && active
                && heat.currentLoopTemperature > shutdownTemperature)
            {
                converter.StopResourceConverter();
                ScreenMessages.PostScreenMessage(part.partInfo.title + " overheated and shut down",
                    3f, ScreenMessageStyle.UPPER_CENTER);
                active = false;
            }

            heat.AddFlux(moduleID,
                active ? systemOutletTemperature : 0f,
                active ? systemPower : 0f,
                active);
        }
    }
}
