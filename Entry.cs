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

public interface IOptions
{
    bool ShowUnconsciousCross { get; set; }
}

public sealed class Options : IOptions
{
    [Setting("Black X when unconscious",
        Hint="Show a black X over the portrait of an unconscious character. The small red arrow and tooltip remain visible either way.")]
    public bool ShowUnconsciousCross { get; set; }
}

public sealed class RussianOptions : IOptions
{
    [Setting("Чёрный крест при потере сознания",
        Hint="Показывать чёрный крест поверх портрета персонажа без сознания. Маленькая стрелка и подсказка остаются видимыми всегда.")]
    public bool ShowUnconsciousCross { get; set; } = false;
}

public sealed class ChineseOptions : IOptions
{
    [Setting("昏迷时显示黑色叉号",
        Hint="在昏迷角色的头像上显示黑色叉号。无论是否启用此选项，红色小箭头和提示都会保留。")]
    public bool ShowUnconsciousCross { get; set; }
}

public sealed class SpanishOptions : IOptions
{
    [Setting("X negra al perder el conocimiento",
        Hint="Muestra una X negra sobre el retrato del personaje inconsciente. La flecha roja y el texto de ayuda se mantienen aunque desactives esta opción.")]
    public bool ShowUnconsciousCross { get; set; }
}

public sealed class Entry : IMod
{
    internal static IOptions Settings = new Options();

    internal static string Locale(string language)
    {
        var code = (language ?? "").Replace('_', '-').ToLowerInvariant();
        if (code == "ru" || code.StartsWith("ru-", StringComparison.Ordinal)) return "ru";
        if (code == "es" || code.StartsWith("es-", StringComparison.Ordinal)) return "es";
        if (code is "zh" or "zh-cn" or "zh-sg" or "zh-hans" ||
            code.StartsWith("zh-hans-", StringComparison.Ordinal)) return "zh";
        return "en";
    }

    static string T(string english) => Settings switch
    {
        RussianOptions => Russian.Translate(english),
        ChineseOptions => Chinese.Translate(english),
        SpanishOptions => Spanish.Translate(english),
        _ => english
    };

    public void Initialize(ModContext context)
    {
        // Meitou reads the label and hint from the concrete settings type.
        // The stored property name is shared across all languages.
        Settings = Locale(context.Language) switch
        {
            "ru" => new RussianOptions(),
            "zh" => new ChineseOptions(),
            "es" => new SpanishOptions(),
            _ => new Options()
        };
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
        if (c.Body?.Unconscious == true) return new("icons/down.png", T("Unconscious"));
        if (c.Body?.PlayingDead == true) return new("icons/down.png", T("Playing dead"));
        if (c.Asleep) return new("icons/sleep.png", T("Sleeping"));
        if (!c.CarriedBy.IsNone) return new("icons/carry.png", T("Being carried"));
        if (c.Down) return new("icons/down.png", T("Knocked down"));
        if (c.Attacking || task == CharacterTask.Attack || activity == "Shooting")
            return new("icons/fight.png", c.Turret != null || activity == "Shooting" ? T("Shooting") : T("Attacking"));
        if (c.PickingLock || c.WorkingShackles)
            return new("icons/lock.png", c.WorkingShackles ? T("Removing shackles") : T("Picking a lock"));
        if (c.Imprisoned) return new("icons/cage.png", T("In a cage"));
        if (task == CharacterTask.Treat)
            return new("icons/aid.png", Detail(w.Splint ? T("Applying a splint") : T("Giving first aid"), w.Patient));
        if (c.Turret != null) return new("icons/guard.png", T("Manning a turret"));
        if (c.Engineering) return new("icons/build.png", Detail(T("Repairing"), w.Building));
        if (task == CharacterTask.Operate && w.Operating) return AtWork(w);
        if (task == CharacterTask.GoTo || task == CharacterTask.Wander ||
            (c.Path?.Count > 0 && !w.Operating && c.WorkEvents == null &&
             task is CharacterTask.Operate or CharacterTask.Build or CharacterTask.Sleep or CharacterTask.Rest))
            return new("icons/move.png", task switch {
                CharacterTask.Operate => Detail(T("Going to work"), w.Station),
                CharacterTask.Build => Detail(T("Heading to the construction site"), w.Building),
                CharacterTask.Sleep or CharacterTask.Rest => T("Going to rest"),
                _ => activity is "Running away" or "Retreating" or "Retreating fast" ? T("Retreating") :
                     !c.Carrying.IsNone ? T("Carrying someone") : T("Moving")
            });
        if (c.InBed) return new("icons/sleep.png", T("Resting in bed"));
        switch (task)
        {
            case CharacterTask.Operate:
                if (w.Station != null && c.WorkEvents == null)
                    return new("icons/work.png", Detail(T("At the workstation"), w.Station));
                return AtWork(w with { Stat = c.Hud?.Skill?.Stat ?? w.Stat });
            case CharacterTask.Haul:
                return new("icons/haul.png", Detail(w.Collecting ? T("Collecting cargo") : T("Hauling cargo"), w.Haul));
            case CharacterTask.FetchMaterials: return new("icons/haul.png", Detail(T("Gathering materials"), w.Fetch));
            case CharacterTask.DeliverMaterials: return new("icons/haul.png", Detail(T("Delivering materials"), w.Building));
            case CharacterTask.Build: return new("icons/build.png", Detail(T("Building"), w.Building));
            case CharacterTask.Dismantle: return new("icons/build.png", Detail(T("Dismantling"), w.Building));
            case CharacterTask.Prospect: return new("icons/mine.png", T("Prospecting"));
            case CharacterTask.Follow:
                return w.Guarding || activity == "Bodyguard"
                    ? new("icons/guard.png", Detail(T("Guarding"), w.Leader))
                    : new("icons/follow.png", Detail(T("Following"), w.Leader));
            case CharacterTask.Talk: return new("icons/talk.png", T("Talking"));
            case CharacterTask.Rest: return new("icons/sleep.png", T("Resting"));
            case CharacterTask.Sleep: return new("icons/sleep.png", T("Going to sleep"));
            case CharacterTask.Loot: return new("icons/haul.png", T("Looting"));
            case CharacterTask.PickUp: return new("icons/carry.png", T("Picking someone up"));
            case CharacterTask.PutDown: return new("icons/carry.png", T("Putting someone down"));
            case CharacterTask.StealthKo: return new("icons/fight.png", T("Attempting a knockout"));
        }
        if (c.InCombat) return new("icons/fight.png", T("In combat"));
        if (!c.Carrying.IsNone) return new("icons/carry.png", T("Carrying someone on shoulders"));
        switch (activity)
        {
            case "Bodyguard": case "Static guard": case "Gate guard": case "Turret guard":
            case "Static guard indoors": case "Static town guard": case "Protect allies":
            case "Protect close allies": return new("icons/guard.png", T("Guarding"));
            case "Patrolling": case "Patrolling town": return new("icons/guard.png", T("Patrolling"));
            case "Training": return new("icons/train.png", T("Training"));
            case "Repairing": return new("icons/build.png", T("Repairing"));
            case "First aid": case "Splinting": return new("icons/aid.png", T("Giving first aid"));
            case "Relaxing": case "Sitting around": return new("icons/sleep.png", T("Resting"));
            case "Talking": return new("icons/talk.png", T("Talking"));
            case "Holding position": return new("icons/guard.png", T("Holding position"));
            case "Moving": case "Running": case "Move order": return new("icons/move.png", T("Moving"));
            case null: case "": case "Idleness": case "Standing": case "Standing still": break;
            default: return new("icons/other.png", activity);
        }
        if (c.WorkEvents != null) return AtWork(w);
        if ((c.Orders & (CharacterOrders.Jobs | CharacterOrders.AllJobsOff)) == CharacterOrders.Jobs &&
            c.JobsStuck is {} problems)
            for (int i = 0; i < problems.Count; i++)
                if (problems[i].Shown) return new("icons/stuck.png", Detail(T("Job blocked"), problems[i].Text));
        return new("icons/idle.png", T("Idle"));
    }

    static string Detail(string action, string what) => string.IsNullOrWhiteSpace(what) ? action : action + " · " + what;

    static Badge AtWork(Work w)
    {
        if (w.Training) return new("icons/train.png", Detail(T("Training"), w.Station));
        // Some smithies reuse the mining motion. An active recipe is stronger
        // evidence than animation or the skill trained by that machine.
        if (w.Recipe != null) return new("icons/work.png", Detail(Detail(T("Crafting"), w.Recipe), w.Station));
        if (w.Research || w.Stat == StatsEnumerated.Science)
            return new("icons/research.png", Detail(T("Researching"), w.Station));
        if (w.Farm || w.Stat == StatsEnumerated.Farming)
            return new("icons/farm.png", Detail(T("Farming"), w.Station));
        if (w.Mining) return new("icons/mine.png", Detail(T("Mining"), w.Station));
        return new("icons/work.png", Detail(w.Stat == StatsEnumerated.Cooking ? T("Cooking") : T("Working"), w.Station));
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


// Only translate mod-owned labels. Names, recipes and job details come from the client.
internal static class Russian
{
    internal static string Translate(string english) => english switch
    {
        "Unconscious" => "Без сознания",
        "Playing dead" => "Притворяется мёртвым",
        "Sleeping" => "Спит",
        "Being carried" => "Его несут",
        "Knocked down" => "Сбит с ног",
        "Shooting" => "Стреляет",
        "Attacking" => "Атакует",
        "Removing shackles" => "Снимает кандалы",
        "Picking a lock" => "Взламывает замок",
        "In a cage" => "В клетке",
        "Applying a splint" => "Накладывает шину",
        "Giving first aid" => "Оказывает помощь",
        "Manning a turret" => "За турелью",
        "Repairing" => "Ремонтирует",
        "Going to work" => "Идёт к рабочему месту",
        "Heading to the construction site" => "Идёт на стройку",
        "Going to rest" => "Идёт отдыхать",
        "Retreating" => "Отступает",
        "Carrying someone" => "Несёт персонажа",
        "Moving" => "Перемещается",
        "Resting in bed" => "Отдыхает в постели",
        "At the workstation" => "У рабочего места",
        "Collecting cargo" => "Забирает груз",
        "Hauling cargo" => "Переносит груз",
        "Gathering materials" => "Собирает материалы",
        "Delivering materials" => "Доставляет материалы",
        "Building" => "Строит",
        "Dismantling" => "Разбирает",
        "Prospecting" => "Ищет залежи ресурсов",
        "Guarding" => "Охраняет",
        "Following" => "Следует за целью",
        "Talking" => "Разговаривает",
        "Resting" => "Отдыхает",
        "Going to sleep" => "Укладывается спать",
        "Looting" => "Собирает добычу",
        "Picking someone up" => "Поднимает",
        "Putting someone down" => "Опускает",
        "Attempting a knockout" => "Пытается оглушить",
        "In combat" => "В бою",
        "Carrying someone on shoulders" => "Держит персонажа на плечах",
        "Patrolling" => "Патрулирует",
        "Training" => "Тренируется",
        "Holding position" => "Удерживает позицию",
        "Job blocked" => "Задание недоступно",
        "Idle" => "Бездействует",
        "Crafting" => "Изготавливает",
        "Researching" => "Ведёт исследование",
        "Farming" => "Работает на поле",
        "Mining" => "Добывает ресурсы",
        "Cooking" => "Готовит",
        "Working" => "Работает",
        _ => english
    };
}

internal static class Chinese
{
    internal static string Translate(string english) => english switch
    {
        "Unconscious" => "昏迷",
        "Playing dead" => "装死",
        "Sleeping" => "睡觉",
        "Being carried" => "正被背着",
        "Knocked down" => "被击倒",
        "Shooting" => "射击",
        "Attacking" => "攻击",
        "Removing shackles" => "正在解除镣铐",
        "Picking a lock" => "正在撬锁",
        "In a cage" => "被关在笼子里",
        "Applying a splint" => "固定夹板",
        "Giving first aid" => "急救",
        "Manning a turret" => "操作炮塔",
        "Repairing" => "修理",
        "Going to work" => "前往工作地点",
        "Heading to the construction site" => "前往施工地点",
        "Going to rest" => "前去休息",
        "Retreating" => "撤退",
        "Carrying someone" => "背着他人移动",
        "Moving" => "移动",
        "Resting in bed" => "卧床休息",
        "At the workstation" => "在工作台旁",
        "Collecting cargo" => "收取货物",
        "Hauling cargo" => "搬运货物",
        "Gathering materials" => "收集材料",
        "Delivering materials" => "运送材料",
        "Building" => "建造",
        "Dismantling" => "拆除",
        "Prospecting" => "勘探资源",
        "Guarding" => "护卫",
        "Following" => "跟随",
        "Talking" => "交谈",
        "Resting" => "休息",
        "Going to sleep" => "准备睡觉",
        "Looting" => "搜刮战利品",
        "Picking someone up" => "背起他人",
        "Putting someone down" => "放下背着的人",
        "Attempting a knockout" => "试图击昏目标",
        "In combat" => "战斗中",
        "Carrying someone on shoulders" => "背着他人",
        "Patrolling" => "巡逻",
        "Training" => "训练",
        "Holding position" => "坚守阵地",
        "Job blocked" => "任务受阻",
        "Idle" => "空闲",
        "Crafting" => "制作",
        "Researching" => "研究",
        "Farming" => "耕作",
        "Mining" => "采矿",
        "Cooking" => "烹饪",
        "Working" => "工作",
        _ => english
    };
}

internal static class Spanish
{
    internal static string Translate(string english) => english switch
    {
        "Unconscious" => "Sin conocimiento",
        "Playing dead" => "Fingiendo estar muerto",
        "Sleeping" => "Durmiendo",
        "Being carried" => "A hombros de otra persona",
        "Knocked down" => "En el suelo",
        "Shooting" => "Disparando",
        "Attacking" => "Atacando",
        "Removing shackles" => "Quitándose los grilletes",
        "Picking a lock" => "Forzando una cerradura",
        "In a cage" => "En una jaula",
        "Applying a splint" => "Colocando una férula",
        "Giving first aid" => "Prestando primeros auxilios",
        "Manning a turret" => "Manejando una torreta",
        "Repairing" => "Reparando",
        "Going to work" => "De camino al trabajo",
        "Heading to the construction site" => "De camino a la obra",
        "Going to rest" => "De camino a descansar",
        "Retreating" => "En retirada",
        "Carrying someone" => "Transportando a alguien",
        "Moving" => "En movimiento",
        "Resting in bed" => "Descansando en la cama",
        "At the workstation" => "En el puesto de trabajo",
        "Collecting cargo" => "Recogiendo mercancías",
        "Hauling cargo" => "Transportando mercancías",
        "Gathering materials" => "Recogiendo materiales",
        "Delivering materials" => "Entregando materiales",
        "Building" => "Construyendo",
        "Dismantling" => "Desmantelando",
        "Prospecting" => "Prospectando",
        "Guarding" => "Protegiendo",
        "Following" => "Siguiendo",
        "Talking" => "Hablando",
        "Resting" => "Descansando",
        "Going to sleep" => "Preparándose para dormir",
        "Looting" => "Saqueando",
        "Picking someone up" => "Levantando a alguien",
        "Putting someone down" => "Dejando a alguien en el suelo",
        "Attempting a knockout" => "Intentando dejar a alguien inconsciente",
        "In combat" => "En combate",
        "Carrying someone on shoulders" => "Con alguien a hombros",
        "Patrolling" => "Patrullando",
        "Training" => "Entrenando",
        "Holding position" => "Manteniendo la posición",
        "Job blocked" => "Tarea bloqueada",
        "Idle" => "Sin hacer nada",
        "Crafting" => "Fabricando",
        "Researching" => "Investigando",
        "Farming" => "Trabajando en el campo",
        "Mining" => "Extrayendo minerales",
        "Cooking" => "Cocinando",
        "Working" => "Trabajando",
        _ => english
    };
}
