using ECommons.EzIpcManager;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace ECommons.IPC.Subscribers.MappingTheRealm;

using static MappingTheRealmIPC.Delegates;
using MeshStatus = (uint TerritoryId, bool GroundReady, bool FlightReady, bool JumpsReady, bool IsBuilding, float Progress);
using MovementPolicy = (bool UseMount, bool UseMountRoulette, uint MountId, bool UseFlight, bool UseSprint, uint MinMountDistance, uint MinRunDistance);
using Destination = (uint TerritoryId, Vector3 Position);
using PartialPathResult = (bool ReachedDestination, uint TerritoryId, Vector3 Position);
using Address = (int Id, string Name, uint TerritoryId, Vector3 Position, int? Ward);
using Mender = (uint BaseId, string Name, uint TerritoryId, Vector3 Position);
using Unlock = (byte Kind, uint DataId, uint UnlockId, Vector3 Position, bool Unlocked, bool Available);
using LandmarkArea = (Vector3 Center, Vector3 Size, float Yaw, bool Cylinder);

public class MappingTheRealmIPC : IPCBase
{
    public MappingTheRealmIPC()
    {
    }

    public MappingTheRealmIPC(SafeWrapper wrapper) : base(wrapper)
    {
    }

    public override string InternalName { get; } = "MappingTheRealm";

    public static class Delegates
    {
        public delegate Vector3? GetNearestPointOnMesh(Vector3 point, float horizontalRange = 5, float verticalRange = 5);
        public delegate Vector3? GetFloor(Vector3 point, bool allowUnreachable = false, float radius = 5);
        public delegate Task<Vector3[]> CalculatePath(Vector3 from, Vector3 to, bool fly, CancellationToken token = default);
        public delegate Task<float?> GetPathDistance(Vector3 from, Vector3 to, bool fly, CancellationToken token = default);
        public delegate Task MoveTo(Vector3 point, bool fly);
        public delegate Task MoveToWithOptions(Vector3 point, bool fly, MovementOptions? options = null);
        public delegate Task MoveAlongPath(Vector3[] points, bool fly);
        public delegate Task FollowNpc(uint baseId, float minDistance, float maxDistance);
        public delegate Task FollowObject(ulong objectId, float minDistance, float maxDistance, bool approachOnly = false, MovementOptions? options = null);

        public delegate Task<string> SimulateRoute(uint territoryId, Vector3 position, CancellationToken token = default);
        public delegate Task<bool> CanReach(uint territoryId, Vector3 position, CancellationToken token = default, MovementOptions? options = null);
        public delegate Task<int> FindClosestDestination(Destination[] destinations, CancellationToken token = default);
        public delegate Task PathToTerritory(uint territoryId, MovementOptions? options = null);
        public delegate Task PathTo(uint territoryId, Vector3 position, MovementOptions? options = null);
        public delegate Task<PartialPathResult> PathToAllowPartial(uint territoryId, Vector3 position, MovementOptions? options = null);
        public delegate Task PathToArea(uint territoryId, Vector3 center, float radius, bool includeHeight, MovementOptions? options = null);

        public delegate Task<Destination[]> GetObjectLocations(uint baseId, CancellationToken token = default);
        public delegate Task PathToInteractable(uint territoryId, Vector3 position, uint baseId, float range = 0, MovementOptions? options = null);
        public delegate Task PathToInteractableById(uint territoryId, uint baseId, float range = 0, MovementOptions? options = null);
        public delegate Task PathToAnyInteractable(uint territoryId, Vector3 position, uint[] baseIds, MovementOptions? options = null);
        public delegate Task PathToEnpc(uint enpcId, MovementOptions? options = null);
        public delegate Task PathToNearestEnpc(uint[] enpcIds, MovementOptions? options = null);
        public delegate Task PathToNearestEobj(uint[] eobjIds, MovementOptions? options = null);
        public delegate Task PathToNearestInteractable(uint[] baseIds, MovementOptions? options = null);

        public delegate Unlock[] GetUnlocks(uint territoryId);
        public delegate Task<byte[]> GetUndiscoveredRegions(uint territoryId);
        public delegate Task ExploreRegion(uint territoryId, byte region);
        public delegate Task<Dictionary<uint, string>> GetLandmarks(uint territoryId);
        public delegate Task<LandmarkArea[]> GetLandmarkAreas(uint territoryId, uint landmarkId);
        public delegate Task<uint[]> LandmarksAt(uint territoryId, Vector3 position);
        public delegate Task TravelToLandmark(uint territoryId, uint landmarkId);
        public delegate uint[] GetFishingWaterBodies(uint territoryId);
        public delegate Task TravelToFishingWaterBody(uint territoryId, uint waterBodyId);
        public delegate Task<string> AddAvoidanceArea(uint territoryId, Vector2[] points, float radius, byte modes = 3, float penalty = 0);
    }

    /// <summary>Returns the MappingTheRealm IPC version.</summary>
    [EzIPC("ApiVersion")] public Func<int> ApiVersion { get; private set; }
    /// <summary>Checks whether the navigator and player are ready for travel.</summary>
    [EzIPC("IsReady")] public Func<bool> IsReady { get; private set; }
    /// <summary>Checks whether any route is active.</summary>
    [EzIPC("IsPathing")] public Func<bool> IsPathing { get; private set; }
    /// <summary>Checks whether the calling plugin owns the active route.</summary>
    [EzIPC("IsPathingForCaller")] public Func<bool> IsPathingForCaller { get; private set; }
    /// <summary>Checks whether the local path follower has waypoints left.</summary>
    [EzIPC("IsMoving")] public Func<bool> IsMoving { get; private set; }
    /// <summary>Checks whether a local path search is in progress.</summary>
    [EzIPC("IsPathfinding")] public Func<bool> IsPathfinding { get; private set; }
    /// <summary>Returns the current navigation state, such as Walking or Teleporting.</summary>
    [EzIPC("GetNavigationStatus")] public Func<string> GetNavigationStatus { get; private set; }
    /// <summary>Returns the caller's last route failure, or empty strings if none was recorded.</summary>
    [EzIPC("GetLastRouteFailure")] public Func<(string Code, string Message, string Report)> GetLastRouteFailure { get; private set; }
    /// <summary>Requests cancellation of the caller's active and queued routes.</summary>
    [EzIPC("Stop")] public Action Stop { get; private set; }
    /// <summary>Cancels the caller's routes and waits for them to stop.</summary>
    [EzIPC("StopAsync")] public Func<Task> StopAsync { get; private set; }

    /// <summary>Returns the configured travel profile names.</summary>
    [EzIPC("GetProfiles")] public Func<string[]> GetProfiles { get; private set; }
    /// <summary>Returns the current travel settings as JSON.</summary>
    [EzIPC("GetTravelSettings")] public Func<string> GetTravelSettings { get; private set; }
    /// <summary>Returns the configured mount, flight and sprint settings.</summary>
    [EzIPC("GetMovementPolicy")] public Func<MovementPolicy> GetMovementPolicy { get; private set; }

    /// <summary>Returns mesh readiness and build progress for the current territory.</summary>
    [EzIPC("GetMeshStatus")] public Func<MeshStatus> GetMeshStatus { get; private set; }
    /// <summary>Checks whether ground routes can use jumps.</summary>
    [EzIPC("GetJumpsEnabled")] public Func<bool> GetJumpsEnabled { get; private set; }
    /// <summary>Rebuilds jump connections for the current territory.</summary>
    [EzIPC("BuildJumps")] public Func<Task> BuildJumps { get; private set; }
    /// <summary>Checks whether the player can fly here.</summary>
    [EzIPC("CanFly")] public Func<bool> CanFly { get; private set; }
    /// <summary>Checks whether the player can land at a point, or returns null if unknown.</summary>
    [EzIPC("IsLandable")] public Func<Vector3, bool?> IsLandable { get; private set; }
    /// <summary>Returns the ground position of a flag in the current territory, or null.</summary>
    [EzIPC("GetMapFlagPosition")] public Func<Vector3?> GetMapFlagPosition { get; private set; }
    /// <summary>Finds the nearest mesh point within the horizontal and vertical search ranges.</summary>
    [EzIPC("GetNearestPointOnMesh")] public GetNearestPointOnMesh GetNearestPointOnMesh { get; private set; }
    /// <summary>Finds a floor point within the radius, optionally including unreachable ground.</summary>
    [EzIPC("GetFloor")] public GetFloor GetFloor { get; private set; }
    /// <summary>Calculates local ground or flight waypoints without moving.</summary>
    [EzIPC("CalculatePath")] public CalculatePath CalculatePath { get; private set; }
    /// <summary>Returns the local path length, or null for an empty path.</summary>
    [EzIPC("GetPathDistance")] public GetPathDistance GetPathDistance { get; private set; }

    /// <summary>Plans and follows a local path to a point.</summary>
    [EzIPC("MoveTo")] public MoveTo MoveTo { get; private set; }
    /// <summary>Plans and follows a local path with movement overrides.</summary>
    [EzIPC("MoveToWithOptions")] public MoveToWithOptions MoveToWithOptions { get; private set; }
    /// <summary>Follows the supplied waypoints in order.</summary>
    [EzIPC("MoveAlongPath")] public MoveAlongPath MoveAlongPath { get; private set; }
    /// <summary>Follows a nearby NPC by base ID within the specified distance range.</summary>
    [EzIPC("FollowNpc")] public FollowNpc FollowNpc { get; private set; }
    /// <summary>Follows a game object by ID, or stops once in range if approachOnly is set.</summary>
    [EzIPC("FollowObject")] public FollowObject FollowObject { get; private set; }

    /// <summary>Previews a route as JSON with steps, costs and requirements.</summary>
    [EzIPC("SimulateRoute")] public SimulateRoute SimulateRoute { get; private set; }
    /// <summary>Checks whether a destination is reachable without starting a route.</summary>
    [EzIPC("CanReach")] public CanReach CanReach { get; private set; }
    /// <summary>Returns the closest reachable destination's index, or -1 if none is reachable.</summary>
    [EzIPC("FindClosestDestination")] public FindClosestDestination FindClosestDestination { get; private set; }
    /// <summary>Travels to a territory without specifying a final position.</summary>
    [EzIPC("PathToTerritory")] public PathToTerritory PathToTerritory { get; private set; }
    /// <summary>Travels to a position in the specified territory.</summary>
    [EzIPC("PathTo")] public PathTo PathTo { get; private set; }
    /// <summary>Allows a partial route and reports the final position and arrival status.</summary>
    [EzIPC("PathToAllowPartial")] public PathToAllowPartial PathToAllowPartial { get; private set; }
    /// <summary>Travels within the given radius, optionally counting height toward distance.</summary>
    [EzIPC("PathToArea")] public PathToArea PathToArea { get; private set; }
    /// <summary>Travels to the current map flag, including across territories.</summary>
    [EzIPC("PathToMapFlag")] public Func<Task> PathToMapFlag { get; private set; }
    /// <summary>Returns saved addresses ordered by ID.</summary>
    [EzIPC("GetAddresses")] public Func<Address[]> GetAddresses { get; private set; }
    /// <summary>Travels to a saved address by ID.</summary>
    [EzIPC("PathToAddress")] public Func<int, Task> PathToAddress { get; private set; }
    /// <summary>Uses World Visit to travel to the specified world ID.</summary>
    [EzIPC("VisitWorld")] public Func<uint, Task> VisitWorld { get; private set; }
    /// <summary>Travels to Vesper Bay using a ticket.</summary>
    [EzIPC("TravelToVesperBay")] public Func<MovementOptions?, Task> TravelToVesperBay { get; private set; }

    /// <summary>Returns known NPC and event object locations for a base ID.</summary>
    [EzIPC("GetObjectLocations")] public GetObjectLocations GetObjectLocations { get; private set; }
    /// <summary>Approaches an object by base ID near the supplied position.</summary>
    [EzIPC("PathToInteractable")] public PathToInteractable PathToInteractable { get; private set; }
    /// <summary>Locates and approaches an object by base ID in a territory.</summary>
    [EzIPC("PathToInteractableById")] public PathToInteractableById PathToInteractableById { get; private set; }
    /// <summary>Approaches any matching base ID near the supplied position.</summary>
    [EzIPC("PathToAnyInteractable")] public PathToAnyInteractable PathToAnyInteractable { get; private set; }
    /// <summary>Travels to an event NPC by ID, preferring the current territory.</summary>
    [EzIPC("PathToEnpc")] public PathToEnpc PathToEnpc { get; private set; }
    /// <summary>Approaches the nearest reachable event NPC matching the supplied IDs.</summary>
    [EzIPC("PathToNearestEnpc")] public PathToNearestEnpc PathToNearestEnpc { get; private set; }
    /// <summary>Approaches the nearest reachable event object matching the supplied IDs.</summary>
    [EzIPC("PathToNearestEobj")] public PathToNearestEobj PathToNearestEobj { get; private set; }
    /// <summary>Approaches the nearest reachable NPC or event object matching the base IDs.</summary>
    [EzIPC("PathToNearestInteractable")] public PathToNearestInteractable PathToNearestInteractable { get; private set; }
    /// <summary>Returns known menders and their locations.</summary>
    [EzIPC("GetMenders")] public Func<CancellationToken, Task<Mender[]>> GetMenders { get; private set; }
    /// <summary>Travels to the nearest reachable mender.</summary>
    [EzIPC("PathToNearestMender")] public Func<MovementOptions?, Task> PathToNearestMender { get; private set; }

    /// <summary>Returns territory travel unlocks and their availability. Call on the framework thread.</summary>
    [EzIPC("GetUnlocks")] public GetUnlocks GetUnlocks { get; private set; }
    /// <summary>Returns the IDs of undiscovered map regions in a territory.</summary>
    [EzIPC("GetUndiscoveredRegions")] public GetUndiscoveredRegions GetUndiscoveredRegions { get; private set; }
    /// <summary>Explores a map region. Use 0 to explore all undiscovered regions.</summary>
    [EzIPC("ExploreRegion")] public ExploreRegion ExploreRegion { get; private set; }
    /// <summary>Returns landmark names keyed by ID for a territory.</summary>
    [EzIPC("GetLandmarks")] public GetLandmarks GetLandmarks { get; private set; }
    /// <summary>Returns the shapes and bounds of a landmark's areas.</summary>
    [EzIPC("GetLandmarkAreas")] public GetLandmarkAreas GetLandmarkAreas { get; private set; }
    /// <summary>Returns the IDs of landmarks containing a position.</summary>
    [EzIPC("LandmarksAt")] public LandmarksAt LandmarksAt { get; private set; }
    /// <summary>Travels to a landmark by territory and landmark ID.</summary>
    [EzIPC("TravelToLandmark")] public TravelToLandmark TravelToLandmark { get; private set; }

    /// <summary>Rebuilds fishing positions in the current territory and returns their count.</summary>
    [EzIPC("BuildFishingSpots")] public Func<Task<int>> BuildFishingSpots { get; private set; }
    /// <summary>Returns distinct fishing water body IDs for a territory.</summary>
    [EzIPC("GetFishingWaterBodies")] public GetFishingWaterBodies GetFishingWaterBodies { get; private set; }
    /// <summary>Travels to a fishing position and faces the selected water body.</summary>
    [EzIPC("TravelToFishingWaterBody")] public TravelToFishingWaterBody TravelToFishingWaterBody { get; private set; }

    /// <summary>Adds a circle or convex polygon and returns its ID. Modes are 1 for ground, 2 for flight or 3 for both.</summary>
    [EzIPC("AddAvoidanceArea")] public AddAvoidanceArea AddAvoidanceArea { get; private set; }
    /// <summary>Removes an avoidance area by ID if the caller owns it.</summary>
    [EzIPC("RemoveAvoidanceArea")] public Func<string, Task<bool>> RemoveAvoidanceArea { get; private set; }
}
