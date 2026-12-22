using EvilHop.Assets.Serialization;
using EvilHop.Common;
using EvilHop.Primitives;
using EvilHop.Serialization;

namespace EvilHop.Assets;

/// <summary>
/// A <see cref="Motion"/> stored in the Motion block the format shares between
/// <see cref="AssetType.Platform"/> and <see cref="AssetType.Button"/>, moving its entity by itself.
/// </summary>
public abstract partial class EntityMotion : Motion
{
    private protected EntityMotion() { }

    /// <summary>
    /// The type this motion stores in its Motion block.
    /// </summary>
    private protected abstract Kind Type { get; }

    /// <remarks>
    /// Every <see cref="Kind"/> but <see cref="Kind.None"/> shares its value with the
    /// <see cref="Assets.PlatformType"/> it drives.
    /// </remarks>
    internal sealed override PlatformType PlatformType => (PlatformType)Type;

    /// <summary>
    /// The size, in bytes, of a Motion block under <paramref name="game"/>.
    /// </summary>
    internal static int BlockSize(GameVersion game) => IsBFBBOrEarlier(game) ? 0x30 : 0x3C;

    /// <summary>
    /// Reads one Motion block.
    /// </summary>
    /// <exception cref="InvalidDataException">The block's type is <see cref="Kind.None"/> or unknown.</exception>
    internal static EntityMotion Read(EndianReader reader, FormatProfile profile)
    {
        long start = reader.BaseStream.Position;
        var type = reader.ReadByte<Kind>(nameof(Type));
        bool useBanking = false;
        if (type is Kind.MovePoint) useBanking = reader.ReadByte(nameof(MovePoint.UseBanking)) == 1;
        else reader.SkipPadding(1); // use_banking, unused outside MovePoint
        var flags = reader.ReadUInt16<Behavior>(nameof(Flags));

        EntityMotion motion = type switch
        {
            Kind.ExtendRetract => ExtendRetract.Read(reader, profile),
            Kind.Orbit => Orbit.Read(reader, profile),
            Kind.Spline => Spline.Read(reader, profile),
            Kind.MovePoint => MovePoint.Read(reader, profile),
            Kind.Mechanism => Mechanism.Read(reader, profile),
            Kind.Pendulum => Pendulum.Read(reader, profile),
            _ => throw new InvalidDataException($"Motion type 0x{(byte)type:X2} has no {nameof(EntityMotion)}."),
        };
        reader.EndBlock(start, BlockSize(profile.Game));

        if (motion is MovePoint movePoint)
            movePoint.UseBanking = useBanking;
        motion.Flags = flags;
        return motion;
    }

    /// <summary>
    /// Writes this motion as one Motion block.
    /// </summary>
    /// <exception cref="InvalidOperationException">The motion's fields run past its block.</exception>
    internal static void Write(EntityMotion value, EndianWriter writer, FormatProfile profile)
    {
        long start = writer.Position;
        writer.Write((byte)value.Type);
        writer.Write((byte)(value is MovePoint { UseBanking: true } ? 1 : 0));
        writer.Write((ushort)value.Flags);
        switch (value)
        {
            case ExtendRetract m: ExtendRetract.Write(m, writer, profile); break;
            case Orbit m: Orbit.Write(m, writer, profile); break;
            case Spline m: Spline.Write(m, writer, profile); break;
            case MovePoint m: MovePoint.Write(m, writer, profile); break;
            case Mechanism m: Mechanism.Write(m, writer, profile); break;
            case Pendulum m: Pendulum.Write(m, writer, profile); break;
        }
        writer.EndBlock(start, BlockSize(profile.Game));
    }

    /// <summary>
    /// Reads a Motion block of type <see cref="Kind.None"/>, as stored alongside a
    /// <see cref="PlatformMotion"/>, returning the only thing it holds - its flags.
    /// </summary>
    /// <exception cref="InvalidDataException">The block's type isn't <see cref="Kind.None"/>.</exception>
    internal static Behavior ReadEmpty(EndianReader reader, FormatProfile profile)
    {
        long start = reader.BaseStream.Position;
        var type = reader.ReadByte<Kind>(nameof(Type));
        if (type is not Kind.None)
            throw new InvalidDataException($"Expected an empty Motion block, found motion type 0x{(byte)type:X2}.");

        reader.SkipPadding(1); // use_banking, always zero
        var flags = reader.ReadUInt16<Behavior>(nameof(Flags));
        reader.EndBlock(start, BlockSize(profile.Game));
        return flags;
    }

    /// <summary>
    /// Writes a Motion block of type <see cref="Kind.None"/> holding only <paramref name="flags"/>.
    /// </summary>
    internal static void WriteEmpty(EndianWriter writer, FormatProfile profile, Behavior flags)
    {
        writer.Write((byte)Kind.None);
        writer.Write((byte)0); // use_banking
        writer.Write((ushort)flags);
        writer.WriteZeros(BlockSize(profile.Game) - 4);
    }

    /// <summary>
    /// Every type a Motion block can store, as the field <c>Motion.Type</c> of a <see cref="FieldMap"/>.
    /// </summary>
    /// <remarks>No member holds one: the class of an <see cref="EntityMotion"/> says which it is.</remarks>
    public enum Kind : byte
    {
        /// <summary>An <see cref="EntityMotion.ExtendRetract"/>.</summary>
        ExtendRetract = 0,
        /// <summary>An <see cref="EntityMotion.Orbit"/>.</summary>
        Orbit = 1,
        /// <summary>An <see cref="EntityMotion.Spline"/>.</summary>
        Spline = 2,
        /// <summary>An <see cref="EntityMotion.MovePoint"/>.</summary>
        MovePoint = 3,
        /// <summary>An <see cref="EntityMotion.Mechanism"/>.</summary>
        Mechanism = 4,
        /// <summary>An <see cref="EntityMotion.Pendulum"/>.</summary>
        Pendulum = 5,
        /// <summary>No <see cref="EntityMotion"/>: the block of an entity with none, or with a <see cref="PlatformMotion"/>.</summary>
        None = 6,
    }
}
