using System;
using System.Collections.Generic;
using Meitou.Data.Gameplay.Bodies;
using Meitou.Data.Ui;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Movement;
using Meitou.Simulation.Player;
using Meitou.Simulation.Production;

namespace ActivityIconsMeitou;

public sealed class Options
{
    [Setting("Чёрный крест при потере сознания",
        Hint="Показывать чёрный крест поверх портрета персонажа без сознания. Маленькая стрелка и подсказка остаются видимыми всегда.")]
    public bool ShowUnconsciousCross { get; set; } = false;
}

public sealed class Entry : IMod
{
    internal static readonly Options Settings = new();

    public void Initialize(ModContext context)
    {
        context.AddSettings(Settings);
        context.AddSystem("work-details", _ => new WorkReader(), SystemAnchor.End);
        context.MeitouUi.AddPortraitOverlay(Draw);
    }

    internal static void Draw(MeitouHudContext hud, CharacterSnapshot member, IMeitouCanvas ui, UiRect frame)
    {
        // Use the portrait frame alone (the name lives below it). Keep the
        // badge and its small hover target independent of this visual layer.
        if (member.Body?.Dead == true) return;
        if (Settings.ShowUnconsciousCross && member.Body?.Unconscious == true)
            ui.Image("icons/unconscious.png", frame);

        // The native cross and unconscious indicator occupy the opposite corner.
        float side = MathF.Min(frame.Width, frame.Height);
        float size = MathF.Round(MathF.Min(side * .34f, 22 * ui.Scale));
        if (size < 6) return;
        float pad = MathF.Max(1, MathF.Round(2 * ui.Scale));
        var rect = new UiRect(MathF.Round(frame.X + pad), MathF.Round(frame.Y + pad), size, size);
        var details = hud.Snapshot.Extra<WorkDetails>();
        var info = Describe(member, details?.GetValueOrDefault(member.Id) ?? default);
        ui.Image(info.File, rect);
        ui.Tooltip(rect, info.Text);
    }

    internal readonly record struct Badge(string File, string Text);
    internal static Badge Describe(CharacterSnapshot c, Work w)
    {
        var task = c.Task;
        string activity = c.Activity?.Trim();
        if (c.Body?.Unconscious == true) return new("icons/down.png", "Без сознания");
        if (c.Body?.PlayingDead == true) return new("icons/down.png", "Притворяется мёртвым");
        if (c.Asleep) return new("icons/sleep.png", "Спит");
        if (!c.CarriedBy.IsNone) return new("icons/carry.png", "Его несут");
        if (c.Down) return new("icons/down.png", "Сбит с ног");
        if (c.Attacking || task == CharacterTask.Attack || activity == "Shooting")
            return new("icons/fight.png", c.Turret != null || activity == "Shooting" ? "Стреляет" : "Атакует");
        if (c.PickingLock || c.WorkingShackles)
            return new("icons/lock.png", c.WorkingShackles ? "Снимает кандалы" : "Взламывает замок");
        if (c.Imprisoned) return new("icons/cage.png", "В клетке");
        if (task == CharacterTask.Treat)
            return new("icons/aid.png", Detail(w.Splint ? "Накладывает шину" : "Оказывает помощь", w.Patient));
        if (c.Turret != null) return new("icons/guard.png", "За турелью");
        if (c.Engineering) return new("icons/build.png", Detail("Ремонтирует", w.Building));
        if (task == CharacterTask.Operate && w.Operating) return AtWork(w);
        if (task == CharacterTask.GoTo || task == CharacterTask.Wander ||
            (c.Path?.Count > 0 && !w.Operating && c.WorkEvents == null &&
             task is CharacterTask.Operate or CharacterTask.Build or CharacterTask.Sleep or CharacterTask.Rest))
            return new("icons/move.png", task switch {
                CharacterTask.Operate => Detail("Идёт к рабочему месту", w.Station),
                CharacterTask.Build => Detail("Идёт на стройку", w.Building),
                CharacterTask.Sleep or CharacterTask.Rest => "Идёт отдыхать",
                _ => activity is "Running away" or "Retreating" or "Retreating fast" ? "Отступает" :
                     !c.Carrying.IsNone ? "Несёт персонажа" : "Перемещается"
            });
        if (c.InBed) return new("icons/sleep.png", "Отдыхает в постели");
        switch (task)
        {
            case CharacterTask.Operate:
                if (w.Station != null && c.WorkEvents == null)
                    return new("icons/work.png", Detail("У рабочего места", w.Station));
                return AtWork(w with { Stat = c.Hud?.Skill?.Stat ?? w.Stat });
            case CharacterTask.Haul:
                return new("icons/haul.png", Detail(w.Collecting ? "Забирает груз" : "Переносит груз", w.Haul));
            case CharacterTask.FetchMaterials: return new("icons/haul.png", Detail("Собирает материалы", w.Fetch));
            case CharacterTask.DeliverMaterials: return new("icons/haul.png", Detail("Доставляет материалы", w.Building));
            case CharacterTask.Build: return new("icons/build.png", Detail("Строит", w.Building));
            case CharacterTask.Dismantle: return new("icons/build.png", Detail("Разбирает", w.Building));
            case CharacterTask.Prospect: return new("icons/mine.png", "Ищет залежи ресурсов");
            case CharacterTask.Follow:
                return w.Guarding || activity == "Bodyguard"
                    ? new("icons/guard.png", Detail("Охраняет", w.Leader))
                    : new("icons/follow.png", Detail("Следует за целью", w.Leader));
            case CharacterTask.Talk: return new("icons/talk.png", "Разговаривает");
            case CharacterTask.Rest: return new("icons/sleep.png", "Отдыхает");
            case CharacterTask.Sleep: return new("icons/sleep.png", "Укладывается спать");
            case CharacterTask.Loot: return new("icons/haul.png", "Собирает добычу");
            case CharacterTask.PickUp: return new("icons/carry.png", "Поднимает");
            case CharacterTask.PutDown: return new("icons/carry.png", "Опускает");
            case CharacterTask.StealthKo: return new("icons/fight.png", "Пытается оглушить");
        }
        if (c.InCombat) return new("icons/fight.png", "В бою");
        if (!c.Carrying.IsNone) return new("icons/carry.png", "Держит персонажа на плечах");
        switch (activity)
        {
            case "Bodyguard": case "Static guard": case "Gate guard": case "Turret guard":
            case "Static guard indoors": case "Static town guard": case "Protect allies":
            case "Protect close allies": return new("icons/guard.png", "Охраняет");
            case "Patrolling": case "Patrolling town": return new("icons/guard.png", "Патрулирует");
            case "Training": return new("icons/train.png", "Тренируется");
            case "Repairing": return new("icons/build.png", "Ремонтирует");
            case "First aid": case "Splinting": return new("icons/aid.png", "Оказывает помощь");
            case "Relaxing": case "Sitting around": return new("icons/sleep.png", "Отдыхает");
            case "Talking": return new("icons/talk.png", "Разговаривает");
            case "Holding position": return new("icons/guard.png", "Удерживает позицию");
            case "Moving": case "Running": case "Move order": return new("icons/move.png", "Перемещается");
            case null: case "": case "Idleness": case "Standing": case "Standing still": break;
            default: return new("icons/other.png", activity);
        }
        if (c.WorkEvents != null) return AtWork(w);
        if ((c.Orders & (CharacterOrders.Jobs | CharacterOrders.AllJobsOff)) == CharacterOrders.Jobs &&
            c.JobsStuck is {} problems)
            for (int i = 0; i < problems.Count; i++)
                if (problems[i].Shown) return new("icons/stuck.png", Detail("Задание недоступно", problems[i].Text));
        return new("icons/idle.png", "Бездействует");
    }

    static string Detail(string action, string what) => string.IsNullOrWhiteSpace(what) ? action : action + " · " + what;

    static Badge AtWork(Work w)
    {
        if (w.Training) return new("icons/train.png", Detail("Тренируется", w.Station));
        // Some smithies reuse the mining motion. An active recipe is stronger
        // evidence than animation or the skill trained by that machine.
        if (w.Recipe != null) return new("icons/work.png", Detail(Detail("Изготавливает", w.Recipe), w.Station));
        if (w.Research || w.Stat == StatsEnumerated.Science)
            return new("icons/research.png", Detail("Ведёт исследование", w.Station));
        if (w.Farm || w.Stat == StatsEnumerated.Farming)
            return new("icons/farm.png", Detail("Работает на поле", w.Station));
        if (w.Mining) return new("icons/mine.png", Detail("Добывает ресурсы", w.Station));
        return new("icons/work.png", Detail(w.Stat == StatsEnumerated.Cooking ? "Готовит" : "Работает", w.Station));
    }
}

internal readonly record struct Work(bool Operating, StatsEnumerated Stat, string Station,
    string Recipe, bool Farm, bool Research, bool Training, bool Mining,
    string Building, string Fetch, string Haul, bool Collecting, string Patient, bool Splint,
    string Leader, bool Guarding);
internal sealed class WorkDetails : Dictionary<CharacterId, Work> { }

// Only copy values while the simulation publishes its snapshot. The HUD must
// never hold mutable characters, machines or inventory references between ticks.
internal sealed class WorkReader : ITickSystem, ISnapshotSource
{
    public object Publish(World world)
    {
        var rows = new WorkDetails();
        string Site(string key) => string.IsNullOrEmpty(key) ? null :
            world.Machines.Find(key)?.Data.Name ?? world.Buildings.Find(key)?.Name;
        string Person(CharacterId id) => id.IsNone || !world.Characters.TryResolveNext(id, out _)
            ? null : world.Characters.NameOf(id);
        foreach (var squad in world.Squads.All)
        {
            if (squad.Faction != world.Player.Faction) continue;
            foreach (var id in squad.Members)
            {
                if (!world.Characters.TryResolveNext(id, out int slot)) continue;
                var c = world.Characters.Cold(slot);
                if (c == null || (c.OperateSite == null && c.BuildSite == null && c.FetchSite == null &&
                    c.HaulSite == null && c.HaulTo == null && c.HaulFetch == null && c.HaulItem == null &&
                    c.TreatTarget.IsNone && c.FollowOrder.IsNone && !c.Guarding)) continue;
                var m = c.OperateSite == null ? null : world.Machines.Find(c.OperateSite);
                var data = m?.Data;
                var queue = m?.Craft?.Queue;
                var pickup = c.HaulItem is int item ? world.GroundItems.Find(item)?.Item?.Name : null;
                bool collecting = c.HaulItem.HasValue || c.HaulFetch != null && c.HaulSite == c.HaulFetch;
                rows[id] = new Work(c.Operating, (StatsEnumerated)c.OperateStat,
                    data?.Name ?? Site(c.OperateSite), queue?.Count > 0 ? queue[0].Recipe?.Name : null,
                    data?.Farm != null, data?.IsResearch == true, data?.IsTraining == true,
                    data?.IsCrafting != true && (StatsEnumerated)c.OperateStat == StatsEnumerated.Labouring &&
                        (IsMine(c.OperateFunctionality, c.OperateClip) || IsMine(data?.Functionality, data?.Animation)),
                    Site(c.BuildSite), Site(c.FetchSite), pickup ?? Site(c.HaulSite ?? c.HaulTo),
                    collecting, Person(c.TreatTarget), c.TreatSplint, Person(c.FollowOrder), c.Guarding);
            }
        }
        return rows;
    }

    // Built-in copper, iron and stone use the same "stonemine" action.
    static bool IsMine(string function, string clip) =>
        function is "42251-gamedata.base" or "1869-gamedata.base" or "1517-gamedata.base" ||
        clip is "208-gamedata.base" || clip?.Contains("stonemine", StringComparison.OrdinalIgnoreCase) == true ||
        clip?.Contains("mining", StringComparison.OrdinalIgnoreCase) == true;
}
