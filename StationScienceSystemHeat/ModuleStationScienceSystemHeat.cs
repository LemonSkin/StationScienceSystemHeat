using KSP.Localization;
using SystemHeat;

namespace StationScienceSystemHeat
{
    // Module to connect to System Heat without replacement
    public class ModuleStationScienceSystemHeat : PartModule
    {
        private const string EfficiencyKey = "StationScienceSystemHeat";

        [KSPField] public string moduleID = "converter1";
        [KSPField] public string systemHeatModuleID = "heat";
        [KSPField] public float systemPower = 150f;              // kW
        [KSPField] public float systemOutletTemperature = 320f;  // K
        [KSPField] public float shutdownTemperature = 354f;      // K

        // Map loop temperature (K) to converter efficiency (0-1.0)
        [KSPField] public FloatCurve systemEfficiency = new FloatCurve();

        [KSPField(guiActive = true, guiFormat = "P1")]
        public float efficiency = 1f;

        private ModuleSystemHeat heat;
        private ModuleResourceConverter converter;

        public override void OnStart(StartState state)
        {
            base.OnStart(state);
            heat = part.Modules.GetModules<ModuleSystemHeat>()
                .Find(m => m.moduleID == systemHeatModuleID);

            converter = part.Modules.GetModules<ModuleResourceConverter>()
                .Find(m => m.GetType().Name == "StationScienceModule");

            if (converter != null)
                Fields["efficiency"].guiName = Localizer.Format(
                    "#LOC_SystemHeat_ModuleSystemHeatConverter_Field_Efficiency", converter.ConverterName);
        }

        // The converter clears its modifiers in OnStart, so wait until every module has started.
        // This has to be set before its first update, which catches up on time spent unloaded.
        public override void OnStartFinished(StartState state)
        {
            base.OnStartFinished(state);
            if (HighLogic.LoadedSceneIsFlight && heat != null && converter != null)
                UpdateEfficiency();
        }

        public void FixedUpdate()
        {
            if (heat == null || converter == null)
                return;

            // Always show the full load in editor so radiators can be sized
            if (HighLogic.LoadedSceneIsEditor)
            {
                heat.AddFlux(moduleID, systemOutletTemperature, systemPower, true);
                return;
            }

            UpdateEfficiency();

            if (converter.IsActivated && heat.currentLoopTemperature > shutdownTemperature)
            {
                converter.StopResourceConverter();
                ScreenMessages.PostScreenMessage(part.partInfo.title + " overheated and shut down",
                    3f, ScreenMessageStyle.UPPER_CENTER);
            }

            if (converter.IsActivated)
            {
                // No heat while stalled, e.g. out of power or nowhere to put the output
                float power = converter.lastTimeFactor > 0 ? systemPower : 0f;
                heat.AddFlux(moduleID, systemOutletTemperature, power, true);
            }
            else
            {
                heat.AddFlux(moduleID, 0f, 0f, false);
            }
        }

        private void UpdateEfficiency()
        {
            efficiency = systemEfficiency.Evaluate(heat.currentLoopTemperature);
            // Multiplies with the crew bonus that StationScienceModule sets
            converter.EfficiencyModifiers[EfficiencyKey] = efficiency;
            converter.TallyEfficiencyModifiers();
        }
    }
}
