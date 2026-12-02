using System;
using System.Collections.Generic;
using project_war.Models.Interfaces;

namespace project_war.Engine.Interfaces
{
    public interface IGameService
    {
        IArmy CreateRandomArmy(int budget, string name);
        IArmy CreateManualArmy(int budget, string name, Dictionary<Type, int> config);

        (IArmy army1, IArmy army2, int roundNumber, string formationType) LoadGame(string path);

        void SaveGame(IArmy army1, IArmy army2, int round, string formationType, string path);

        IBattlefield StartBattle(IArmy army1, IArmy army2, string? formationType = null);

        string GetStateSnapshot(IArmy army1, IArmy army2, int roundNumber, string formationType);

        void ApplySnapshotToArmies(string snapshot, IArmy targetArmy1, IArmy targetArmy2, Action<int, string>? updateRoundAndFormation = null);
    }
}