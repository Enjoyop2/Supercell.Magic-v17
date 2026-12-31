namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicUpdateAllianceCastleCommand : LogicCommand
    {
        private LogicArrayList<LogicUnitSlot> m_units;
        private int m_type;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_units = null;

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();

                if (count > (long) (stream.GetLength() - stream.GetOffset()) * 8)
                {
                    Debugger.Error("Too many items in array decode, var:tmpvar__6");
                }

                this.m_units = new LogicArrayList<LogicUnitSlot>();

                for (int i = 0; i < count; i++)
                {
                    LogicUnitSlot slot = null;

                    if (stream.ReadBoolean())
                    {
                        slot = new LogicUnitSlot(null, 0, 0);
                        slot.Decode(stream);
                    }

                    this.m_units.Add(slot);
                }
            }

            this.m_type = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_units != null);

            if (this.m_units != null)
            {
                encoder.WriteVInt(this.m_units.Size());

                for (int i = 0; i < this.m_units.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_units[i] != null);
                    this.m_units[i]?.Encode(encoder);
                }
            }

            encoder.WriteVInt(this.m_type);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_ALLIANCE_CASTLE;
        }

        public override int Execute(LogicLevel level)
        {
            LogicAvatar homeOwnerAvatar = level?.GetHomeOwnerAvatar();
            if (homeOwnerAvatar == null)
                return -14;

            if (this.m_units != null)
            {
                // Validate every slot before replacing the castle.
                if (this.m_units.Size() > 50)
                    return -15;
                var castle = level.GetGameObjectManagerAt(0).GetAllianceCastle();
                int castleLevel = castle == null || castle.IsLocked() ? -1 : homeOwnerAvatar.GetAllianceCastleLevel();
                int remaining = castleLevel < 0 ? 0 : homeOwnerAvatar.GetAllianceCastleTotalCapacity();
                for (int i = 0; i < this.m_units.Size(); i++)
                {
                    var slot = this.m_units[i];
                    if (slot == null)
                        return -10;
                    if (!(slot.GetData() is LogicCombatItemData data))
                        return -3;
                    if (data.GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER || data.GetVillageType() != 0 || !data.CanBeDonated())
                        return -4;
                    if (data.DisallowDonation(0, castleLevel))
                        return -7;
                    if (data.IsEnableByCalendar() && !level.GetCalendar().IsEnabled(data))
                        return -16;
                    int space = data.GetHousingSpace();
                    if (space < 1)
                        return -17;
                    if (slot.GetLevel() < System.Math.Max(0, data.GetMinDonationLevel()) || slot.GetLevel() > data.GetMaxDonationLevel(castleLevel))
                        return -18;
                    if (slot.GetCount() < 1)
                        return -6;
                    if (slot.GetCount() > remaining / space)
                        return -5;
                    remaining -= slot.GetCount() * space;
                }
            }

            if (this.m_type == 1)
            {
                level.SetLegendLeagueClanCastleUnits(this.m_units);
                level.GetGameListener()?.UpdatedLegendaryDefenceSetup();
            }
            else if (this.m_type == 0)
            {
                level.SetFriendlyChallengeClanCastleUnits(this.m_units);
                level.GetGameListener()?.UpdatedFriendlyChallengeAllianceCastle();
            }
            else
            {
                return -6;
            }

            return 0;
        }
    }
}
