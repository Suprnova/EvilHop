using EvilHop.Common;

namespace EvilHop.Assets.Serialization;

/// <summary>
/// The inputs that between them take each codec down every branch that reads a field, for <see cref="FieldPaths"/>.
/// </summary>
/// <remarks>
/// Every codec also reads <see cref="FieldInput.Zero"/> and one link, so only a branch that takes more is here: a count
/// of one for each list, and each kind with a layout of its own, though its fields share their names with another's. An
/// input the codec rejects under a profile adds nothing to that profile's paths.
/// </remarks>
internal static class FieldInputs
{
    private static readonly FieldInput OneLink = new("Physical.LinkCount=1");

    private static readonly Dictionary<AssetType, FieldInput[]> ByType = new()
    {
        [AssetType.Animation] = Inputs(
            "Physical.BoneCount=1 Physical.TimeCount=2",
            "Physical.TimeCount=1 Physical.KeyCount=1",
            "Physical.TranslationCount=1"),
        // An effect is where the state before it ends, which is past more fields in some games than others.
        [AssetType.AnimationTable] = Inputs(
            "Physical.FileCount=1 Files[0].NumAnimsX=1 Files[0].NumAnimsY=1 Files[0].Physical.RawDataOffset=52",
            "Physical.RawCount=1",
            "Physical.StateCount=1 States[0].Physical.EffectCount=1 States[0].Physical.EffectOffset=48 States[0].Effects[0].Kind=1 States[0].Effects[0].Physical.DataLength=24",
            "Physical.StateCount=1 States[0].Physical.EffectCount=1 States[0].Physical.EffectOffset=48 States[0].Effects[0].Kind=2 States[0].Effects[0].Physical.DataLength=8",
            "Physical.StateCount=1 States[0].Physical.EffectCount=1 States[0].Physical.EffectOffset=44 States[0].Effects[0].Kind=1 States[0].Effects[0].Physical.DataLength=24",
            "Physical.StateCount=1 States[0].Physical.EffectCount=1 States[0].Physical.EffectOffset=44 States[0].Effects[0].Kind=2 States[0].Effects[0].Physical.DataLength=8",
            "Physical.StateCount=1 States[0].Physical.EffectCount=1 States[0].Physical.EffectOffset=40 States[0].Effects[0].Kind=1 States[0].Effects[0].Physical.DataLength=24",
            "Physical.StateCount=1 States[0].Physical.EffectCount=1 States[0].Physical.EffectOffset=40 States[0].Effects[0].Kind=2 States[0].Effects[0].Physical.DataLength=8",
            "Physical.StateCount=1 States[0].Physical.EffectCount=1 States[0].Physical.EffectOffset=36 States[0].Effects[0].Kind=1 States[0].Effects[0].Physical.DataLength=24",
            "Physical.StateCount=1 States[0].Physical.EffectCount=1 States[0].Physical.EffectOffset=36 States[0].Effects[0].Kind=2 States[0].Effects[0].Physical.DataLength=8"),
        [AssetType.AttackTable] = Inputs(
            "Physical.EntryCount=1",
            "Physical.SectionCount=1",
            "Physical.StateCount=1",
            "Physical.TransitionCount=1"),
        [AssetType.Button] = Inputs("Physical.LinkCount=1 Motion.Type=4"),
        [AssetType.Camera] = Inputs(
            "Physical.LinkCount=1 Kind=1",
            "Physical.LinkCount=1 Kind=2",
            "Physical.LinkCount=1 Kind=3",
            "Physical.LinkCount=1 Kind=4",
            "Physical.LinkCount=1 Kind=5"),
        [AssetType.CameraCurve] = Inputs("Physical.NumBeads=1"),
        [AssetType.CollisionTable] = Inputs("Physical.Count=1"),
        [AssetType.Credits] = Inputs(
            "Sections[0].Presets.Length=1",
            "Sections[0].Presets.Length=1 Sections[0].Presets[0].Alignment=4",
            "Sections[0].Physical.Size=88 Sections[0].Hunks[0].Physical.Size=32 Sections[0].Hunks[0].Physical.Text1Offset=104 Sections[0].Hunks[0].Physical.Text2Offset=108"),
        [AssetType.Cutscene] = Inputs("Physical.NumData=1 Physical.HeaderSize=512"),
        [AssetType.CutsceneTable] = Inputs(
            "Physical.Count=1 Cutscenes[0].Physical.NumData=1 Cutscenes[0].Physical.HeaderSize=512",
            "Physical.Count=1 Cutscenes[0].Physical.HeaderSize=512 Cutscenes[0].Physical.VisCount=1 Cutscenes[0].Physical.VisSize=3 Cutscenes[0].Physical.BreakCount=1"),
        [AssetType.DashTrack] = Inputs("Physical.TriangleCount=1", "Physical.VertexCount=1"),
        [AssetType.DestructibleAsset] = Inputs(
            "Physical.StateCount=1 States[0].AnimationIds.Length=1",
            // The padding at the end is named for the field before it.
            "Physical.StateCount=1"),
        [AssetType.DiscoFloor] = Inputs(
            "Physical.LinkCount=1 Physical.OffPrefixOffset=68 Physical.TransitionPrefixOffset=72 Physical.OnPrefixOffset=76 "
            + "Physical.TileCount=1 Physical.StatesOffset=80 Physical.StateCount=1 Physical.StateOffsets[0]=84"),
        [AssetType.GrassMesh] = Inputs("Physical.FaceCount=1", "Physical.VertexCount=1"),
        [AssetType.Group] = Inputs("Physical.ItemCount=1"),
        [AssetType.JawDataTable] = Inputs("Physical.Count=1 Entries[0].Physical.DataLength=9"),
        [AssetType.LODTable] = Inputs("Physical.Count=1"),
        [AssetType.LightKit] = Inputs("Physical.LightCount=1"),
        [AssetType.ModelInfo] = Inputs("Physical.ModelInstanceCount=1"),
        [AssetType.MorphTarget] = Inputs("Physical.TargetCount=1 Physical.VertexCount=1"),
        [AssetType.MovePoint] = Inputs("Physical.NumPoints=1"),
        [AssetType.NPCSettings] = Inputs("Physical.ParameterCount=1"),
        [AssetType.NavigationMesh] = Inputs(
            "Physical.SubMeshCount=1 SubMeshes[0].Exits.Length=1",
            "Physical.SubMeshCount=1 SubMeshes[0].Objects.Length=1",
            "Physical.SubMeshCount=1 SubMeshes[0].Triangles.Length=2",
            "Physical.SubMeshCount=1 SubMeshes[0].Vertices.Length=1"),
        [AssetType.OneLiner] = Inputs("Physical.EntryCount=1"),
        [AssetType.ParticleEmitter] = Inputs(
            "Kind=1",
            "Kind=3",
            "Kind=5",
            "Kind=6",
            "Kind=7",
            "Kind=9",
            "Kind=12",
            "Kind=15",
            "Kind=16"),
        [AssetType.ParticleSystem] = Inputs("Physical.CommandData.Length=1"),
        [AssetType.Pendulum] = Inputs("Physical.LinkCount=1 Motion.Type=5"),
        [AssetType.PickupTable] = Inputs("Physical.EntryCount=1"),
        [AssetType.PickupTypes] = Inputs("Physical.RowCount=1"),
        [AssetType.PipeInfoTable] = Inputs("Physical.Count=1"),
        [AssetType.Platform] = Inputs(
            "Motion.Type=1",
            "Motion.Type=2",
            "Motion.Type=3",
            "Motion.Type=4",
            "Motion.Type=5",
            "Physical.PlatformType=6 Motion.Type=6",
            "Physical.PlatformType=7 Motion.Type=6",
            "Physical.PlatformType=8 Motion.Type=6",
            "Physical.PlatformType=9 Motion.Type=6",
            "Physical.PlatformType=10 Motion.Type=6",
            "Physical.PlatformType=11 Motion.Type=6",
            "Physical.PlatformType=12 Motion.Orientations.Length=1 Motion.Type=6",
            "Physical.PlatformType=12 Motion.Type=6"),
        [AssetType.ProgressScript] = Inputs("Physical.EventCount=1"),
        [AssetType.ReactiveAnimation] = Inputs("Physical.RowCount=1"),
        [AssetType.Script] = Inputs("Physical.EventCount=1"),
        [AssetType.Shrapnel] = Inputs("Physical.FragCount=1 Frags[0].Kind=2"),
        [AssetType.SimpleShadowTable] = Inputs("Physical.Count=1"),
        [AssetType.SoundGroup] = Inputs("Physical.EntryCount=1"),
        [AssetType.SoundInfo] = Inputs(
            "Physical.CutsceneCount=1",
            "Physical.EffectCount=1",
            // A bank of no samples, which is its FSB3 magic and 20 bytes of zeros.
            "Physical.FooterOffset=24 Physical.SoundBankCount=1 Unnamed=859984710",
            "Physical.SoundCount=1",
            "Physical.StreamCount=1"),
        [AssetType.SplinePath] = Inputs("Physical.BackwardCount=1", "Physical.ForwardCount=1"),
        [AssetType.Subtitles] = Inputs("Physical.NumLines=1 Physical.ByteCount=13"),
        [AssetType.SurfaceMapper] = Inputs("Physical.Count=1"),
        [AssetType.Text] = Inputs("Physical.Length=2"),
        [AssetType.ThrowableTable] = Inputs("Version=3 Physical.RowCount=1"),
        [AssetType.UIMotion] = Inputs(
            "Physical.CommandCount=1",
            "Physical.CommandCount=1 Commands[0].Type=1",
            "Physical.CommandCount=1 Commands[0].Type=2",
            "Physical.CommandCount=1 Commands[0].Type=3",
            "Physical.CommandCount=1 Commands[0].Type=4",
            "Physical.CommandCount=1 Commands[0].Type=5",
            "Physical.CommandCount=1 Commands[0].Type=6",
            "Physical.CommandCount=1 Commands[0].Type=7"),
        [AssetType.Volume] = Inputs("Physical.LinkCount=1 Shape.Kind=1", "Shape.Kind=2", "Shape.Kind=3"),
        [AssetType.Wireframe] = Inputs("Physical.LineCount=1", "Physical.VertexCount=1"),
    };

    private static readonly Dictionary<DynamicKind, FieldInput[]> ByKind = new()
    {
        [DynamicKind.EffectParticleGenerator] = Inputs(
            "Physical.AttachType=1",
            "Physical.AttachType=2",
            "Physical.MotionType=1",
            "Physical.SystemType=1",
            "Physical.SystemType=2",
            "Physical.SystemType=3",
            "Physical.SystemType=4",
            "Physical.SystemType=5",
            "Physical.SystemType=6",
            "Physical.SystemType=7",
            "Physical.SystemType=8",
            "Physical.SystemType=9",
            "Physical.VolumeType=1",
            "Physical.VolumeType=2",
            "Physical.VolumeType=3",
            "Physical.VolumeType=4",
            "Physical.VolumeType=5"),
        [DynamicKind.LaserBeam] = Inputs("Physical.ColorAnimType=1", "Physical.ColorAnimType=2"),
        [DynamicKind.RingControl] = Inputs("Physical.RingCount=1"),
        [DynamicKind.RubbleGenerator] = Inputs(
            "Physical.ModelCount=1 Physical.ModelOffset=60",
            "Physical.ModelCount=1 Physical.ModelOffset=68"),
        [DynamicKind.TextBox] = Inputs("End=136"),
    };

    /// <summary>The inputs for the codec of <paramref name="type"/>.</summary>
    public static IEnumerable<FieldInput> For(AssetType type) => [FieldInput.Zero, OneLink, .. ByType.GetValueOrDefault(type, [])];

    /// <summary>The inputs for the codec of <paramref name="kind"/>, beside its prefix.</summary>
    public static IEnumerable<FieldInput> For(DynamicKind kind) => [FieldInput.Zero, OneLink, .. ByKind.GetValueOrDefault(kind, [])];

    private static FieldInput[] Inputs(params string[] inputs) => [.. inputs.Select(input => new FieldInput(input))];
}
