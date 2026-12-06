using System;
using System.Collections.Generic;
using System.Reflection;

internal static class FacilityReplacement
{
    private static readonly FieldInfo RoomPackage = typeof(SefiraIsolate).GetField("modid");
    private static readonly FieldInfo SortedNodes = typeof(PassageObjectModel).GetField(
        "_sortedList", BindingFlags.Instance | BindingFlags.NonPublic);

    internal static bool HasRoom(CreatureModel model)
    {
        return model != null && model.metaInfo != null && model.sefira != null &&
            model.isolateRoomData != null && model.entryNode != null && model.entryNode.connectedCreature == model &&
            model.sefira.creatureList.Contains(model) && model.GetRoomNode() != null;
    }

    internal static string RoomLabel(CreatureModel model)
    {
        return SefiraName.GetLocalizingSefiraName(model.sefira.sefiraEnum) + "  ·  " +
            model.entryNodeId + "  ·  " + AbnormalityCatalog.NameOf(model.metaInfo);
    }

    private static T ReadField<T>(object instance, string name, Type declaringType) where T : class
    {
        var field = declaringType.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        T value = field == null ? default(T) : (T)field.GetValue(instance);
        if (value == null) throw new InvalidOperationException("当前游戏版本无法访问收容位数据 " + name);
        return value;
    }

    internal static void Apply(CreatureModel old, AbnormalityEntry incoming)
    {
        var manager = CreatureManager.instance;
        if (!HasRoom(old) || Array.IndexOf(manager.GetCreatureList(), old) < 0 ||
            !AbnormalityCatalog.IsExtractable(incoming) || old.metaInfo == incoming.TypeInfo)
            throw new InvalidOperationException("收容位或候选异想体已变化，请重新选择");

        var room = old.isolateRoomData;
        var entry = old.entryNode;
        var corridor = entry.GetAttachedPassage();
        var inside = old.GetRoomNode().GetAttachedPassage();
        var passages = ReadField<Dictionary<string, PassageObjectModel>>(MapGraph.instance, "passageTable", typeof(MapGraph));
        var nodes = ReadField<List<MapNode>>(corridor, "mapNodeList", typeof(PassageObjectModel));
        var doors = ReadField<List<DoorObjectModel>>(corridor, "doorObjectList", typeof(PassageObjectModel));
        var edges = ReadField<List<MapEdge>>(entry, "edges", typeof(MapNode));
        var roster = ReadField<List<CreatureModel>>(manager, "creatureList", typeof(CreatureManager));
        var department = old.sefira.creatureList;
        var outer = nodes.Find(n => n.GetId() == room.nodeId + "@outter");
        PassageObjectModel registered;
        if (inside == null || !passages.TryGetValue(inside.GetId(), out registered) || registered != inside ||
            inside.GetId() != room.nodeId + "@creature" || outer == null || !doors.Contains(outer.GetDoor()))
            throw new InvalidOperationException("收容室地图已被其他 Mod 修改，无法定位原有出入口");

        MethodInfo addQualified = null;
        if (incoming.PackageId != null)
        {
            addQualified = typeof(CreatureManager).GetMethod("AddCreature_Mod",
                new[] { incoming.PackageId.GetType(), typeof(SefiraIsolate), typeof(string) });
            if (addQualified == null || RoomPackage == null)
                throw new InvalidOperationException("当前加载器缺少按包标识生成异想体的接口");
        }
        var oldNodes = nodes.ToArray();
        var oldDoors = doors.ToArray();
        var oldEdges = edges.ToArray();
        var oldRoster = roster.ToArray();
        var oldDepartment = department.ToArray();
        long oldRoomId = room.creatureId;
        object oldPackage = RoomPackage == null ? null : RoomPackage.GetValue(room);
        bool wasActive = old.GetMovableNode().isActive;
        try
        {
            // The normal BaseMod builder resolves external scripts and constructs the incoming
            // type's own room/work nodes. The DLC replacement routine reuses the old nodes.
            passages.Remove(inside.GetId());
            nodes.Remove(outer);
            doors.Remove(outer.GetDoor());
            edges.RemoveAll(edge => edge.node1 == outer || edge.node2 == outer);
            room.creatureId = incoming.NumericId;
            if (RoomPackage != null) RoomPackage.SetValue(room, incoming.PackageId == null ? null : incoming.Source);
            CreatureModel added = addQualified == null ? manager.AddCreature(incoming.NumericId, room, old.sefiraNum) :
                (CreatureModel)addQualified.Invoke(manager, new object[] { incoming.PackageId, room, old.sefiraNum });
            if (!HasRoom(added) || added.metaInfo != incoming.TypeInfo || added.isolateRoomData != room ||
                added.script == null || added.GetRoomNode().GetAttachedPassage() == inside)
                throw new InvalidOperationException("游戏未能在原收容室初始化所选异想体");
            var newOuter = nodes.Find(n => n.GetId() == outer.GetId());
            if (newOuter == null) throw new InvalidOperationException("新收容室缺少通道入口");
            manager.UnRegisterCreature(old);
            // Keep the order used by the facility, department and serialized roster.
            roster.Remove(added);
            roster.Insert(Array.IndexOf(oldRoster, old), added);
            department.Remove(added);
            department[department.IndexOf(old)] = added;
            if (SortedNodes != null) SortedNodes.SetValue(corridor, null);
            if (corridor.centerNode == outer) corridor.centerNode = newOuter;
        }
        catch
        {
            // The game's AddCreature may throw from an external script after registration.
            foreach (var model in roster.ToArray())
                if (model != old && model.isolateRoomData == room && Array.IndexOf(oldRoster, model) < 0)
                    model.GetMovableNode().SetActive(false);
            Restore(roster, oldRoster);
            Restore(department, oldDepartment);
            Restore(nodes, oldNodes);
            Restore(doors, oldDoors);
            Restore(edges, oldEdges);
            if (SortedNodes != null) SortedNodes.SetValue(corridor, null);
            passages[inside.GetId()] = inside;
            entry.connectedCreature = old;
            room.creatureId = oldRoomId;
            if (RoomPackage != null) RoomPackage.SetValue(room, oldPackage);
            if (old.GetMovableNode().isActive != wasActive) old.GetMovableNode().SetActive(wasActive);
            throw;
        }
    }

    private static void Restore<T>(List<T> list, T[] prior)
    {
        list.Clear();
        list.AddRange(prior);
    }
}
