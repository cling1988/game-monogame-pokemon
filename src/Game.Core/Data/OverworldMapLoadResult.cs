using System.Numerics;
using Game.Core.World;

namespace Game.Core.Data;

public sealed record OverworldMapLoadResult(
	string MapId,
	OverworldMap Map,
	Vector2 SpawnPosition,
	IReadOnlyList<MapTransitionPoint> Transitions,
	IReadOnlyList<MapNpcDefinition> Npcs);

public sealed record MapTransitionPoint(
	int X,
	int Y,
	int Width,
	int Height,
	string TargetMapId,
	Vector2 TargetPosition);

public sealed record MapNpcDefinition(
	string Id,
	string Name,
	int X,
	int Y,
	IReadOnlyList<string> Dialogue);