using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using Godot;
using System.IO;
using System.Buffers;

namespace doctornoodlearms.TheVessel.Relics;
public class CursedFinger : RelicModel{

    Vector2[] points = [
        new Vector2(0,0),
        new Vector2(20,2),
        new Vector2(50,7),
        new Vector2(75,20),
        new Vector2(90,50)
        ];

    Curve scaleCurve = new Curve(){
        MinDomain = 0,
        MaxDomain = 100,
        MinValue = 0,
        MaxValue = 100,
        PointCount = 5,
    };

    public CursedFinger(){

        foreach(Vector2 point in points){
            scaleCurve.AddPoint(point);
        }
    }

    public override RelicRarity Rarity => RelicRarity.Starter;

    public override Task AfterObtained(){

        if(Owner.Relics.Count <= 0) return Task.CompletedTask;

        RelicModel startingRelic = Owner.Relics[0];
        
        if(startingRelic.Rarity == RelicRarity.Starter){
            Owner.RemoveRelicInternal(startingRelic);
        }
        return Task.CompletedTask;
    }

    public override Task AfterCurrentHpChanged(Creature creature, decimal delta){
        
        if(creature.IsPlayer){

            if(creature.Player.Character == Owner.Character){
                
                float missingHealth = creature.MaxHp - creature.CurrentHp;
                int percentMissingHealth = Mathf.RoundToInt(missingHealth / creature.MaxHp * 100);

                PowerCmd.SetAmount<BlackSparkPower>(creature, percentMissingHealth, null, null);
            }
        }
        else{

            Log.Info($"Creature isnt player: {creature.Name}");
        }

        return base.AfterCurrentHpChanged(creature, delta);
    }

    public override decimal ModifyDamageMultiplicative(Creature target, decimal amount, ValueProp props, Creature dealer, CardModel cardSource){

        if(target == null){

            return base.ModifyDamageMultiplicative(target,amount,props,dealer,cardSource);
        }

        if(target.IsPlayer){

            return base.ModifyDamageMultiplicative(target, amount, props, dealer, cardSource);
        }



        if(!target.IsPlayer){

            if(Owner.Creature.HasPower<BlackSparkPower>()){

                int powerCount = Owner.Creature.GetPowerAmount<BlackSparkPower>();

                int randValue = GD.RandRange(0,100);
                float critCheck = scaleCurve.Sample(powerCount);
                bool doesCrit = critCheck > randValue;

                Log.Info("------");
                Log.Info($"Crit: {doesCrit}");
                Log.Info($"Random Roll: {critCheck}");
                Log.Info($"Crit Value: {randValue}");
                Log.Info("------");

                if(doesCrit) return 2m;
            }
        }

        return 1m;
    }
}