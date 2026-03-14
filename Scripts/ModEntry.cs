using doctornoodlearms.TheVessel.Relics;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace doctornoodlearms.TheVessel;

[ModInitializer("Init")]
public static class ModEntry{

	public static void Init(){

		AtlasManager.LoadAtlas("ndl_vessel_relic_atlas");
		AtlasManager.LoadAtlas("ndl_vessel_relic_outline_atlas");
		AtlasManager.LoadAtlas("ndl_vessel_power_atlas");

		ModHelper.AddModelToPool<SharedRelicPool, CursedFinger>();
	}
}
